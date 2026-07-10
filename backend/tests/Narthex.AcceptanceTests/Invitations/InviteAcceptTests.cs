// Traces to: L2-009, L2-025, L2-029
using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Narthex.AcceptanceTests.Fixtures;
using Narthex.AcceptanceTests.Support;
using Narthex.Domain;
using Xunit;

namespace Narthex.AcceptanceTests.Invitations;

/// <summary>
/// Invite accept (contract route 14): a verified user in the group's workspace joins as an active Member and
/// the join is audited (L2-009 c2, L2-029); re-accepting is idempotent with no duplicate membership (c5); a
/// token belonging to another workspace and an invalid token both return the identical generic 404, so accept
/// is workspace-gated and non-leaky (c4, L2-025).
/// </summary>
[Collection(DatabaseCollection.Name)]
public sealed class InviteAcceptTests
{
    private readonly PostgresFixture _fixture;

    public InviteAcceptTests(PostgresFixture fixture)
    {
        _fixture = fixture;
    }

    [SkippableFact]
    public async Task Accepting_creates_an_active_member_and_audits_the_join()
    {
        Skip.IfNot(_fixture.DockerAvailable, _fixture.SkipReason);

        var workspaceId = await TestData.SeedWorkspaceAsync(_fixture);
        var stewardId = await TestData.SeedUserAsync(_fixture, "Priya");
        var joinerId = await TestData.SeedUserAsync(_fixture, "Marcus");

        using var steward = ApiFlows.AuthedClient(_fixture.Factory!, stewardId, workspaceId);
        var created = await ApiFlows.CreateGroupAsync(steward);
        var token = TestData.ExtractToken(created.InviteUrl);

        using var joiner = ApiFlows.AuthedClient(_fixture.Factory!, joinerId, workspaceId);
        using var acceptResponse = await joiner.PostAsync($"/api/invitations/{token}/accept", null);

        Assert.Equal(HttpStatusCode.OK, acceptResponse.StatusCode);
        var accepted = await acceptResponse.Content.ReadFromJsonAsync<AcceptResponse>();
        Assert.Equal(created.GroupId, accepted!.GroupId);

        // The joiner appears in the member list as an active Member.
        var members = await joiner.GetFromJsonAsync<List<MemberResponse>>($"/api/groups/{created.GroupId}/members");
        Assert.Equal(2, members!.Count);
        var joinerMember = Assert.Single(members, m => m.UserId == joinerId);
        Assert.Equal("Member", joinerMember.Role);
        Assert.True(joinerMember.IsSelf);

        await using var db = _fixture.CreateAdminContext(new FixedTenantContext(workspaceId));
        var joinEvents = await db.AuditEvents
            .Where(e => e.GroupId == created.GroupId && e.EventType == AuditEventType.MemberJoined)
            .ToListAsync();
        Assert.Contains(joinEvents, e => e.ActorUserId == joinerId && e.WorkspaceId == workspaceId);
    }

    [SkippableFact]
    public async Task Re_accepting_is_idempotent_and_creates_no_duplicate_membership()
    {
        Skip.IfNot(_fixture.DockerAvailable, _fixture.SkipReason);

        var workspaceId = await TestData.SeedWorkspaceAsync(_fixture);
        var stewardId = await TestData.SeedUserAsync(_fixture);
        var joinerId = await TestData.SeedUserAsync(_fixture);

        using var steward = ApiFlows.AuthedClient(_fixture.Factory!, stewardId, workspaceId);
        var created = await ApiFlows.CreateGroupAsync(steward);
        var token = TestData.ExtractToken(created.InviteUrl);

        using var joiner = ApiFlows.AuthedClient(_fixture.Factory!, joinerId, workspaceId);
        using (var first = await joiner.PostAsync($"/api/invitations/{token}/accept", null))
        {
            Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        }

        using var secondResponse = await joiner.PostAsync($"/api/invitations/{token}/accept", null);
        Assert.Equal(HttpStatusCode.OK, secondResponse.StatusCode);
        var second = await secondResponse.Content.ReadFromJsonAsync<AcceptResponse>();
        Assert.Equal(created.GroupId, second!.GroupId);

        // Exactly one membership row for the joiner — no duplicate.
        await using var db = _fixture.CreateAdminContext(new FixedTenantContext(workspaceId));
        var count = await db.GroupMemberships
            .CountAsync(m => m.GroupId == created.GroupId && m.UserId == joinerId);
        Assert.Equal(1, count);
    }

    [SkippableFact]
    public async Task Cross_workspace_and_invalid_tokens_are_indistinguishable_404()
    {
        Skip.IfNot(_fixture.DockerAvailable, _fixture.SkipReason);

        // Group lives in workspace A.
        var workspaceA = await TestData.SeedWorkspaceAsync(_fixture);
        var stewardA = await TestData.SeedUserAsync(_fixture);
        using var steward = ApiFlows.AuthedClient(_fixture.Factory!, stewardA, workspaceA);
        var created = await ApiFlows.CreateGroupAsync(steward);
        var validTokenForA = TestData.ExtractToken(created.InviteUrl);

        // A user verified in workspace B tries the real token, and an invalid token.
        var workspaceB = await TestData.SeedWorkspaceAsync(_fixture);
        var userB = await TestData.SeedUserAsync(_fixture);
        using var outsider = ApiFlows.AuthedClient(_fixture.Factory!, userB, workspaceB);

        using var crossWorkspace = await outsider.PostAsync($"/api/invitations/{validTokenForA}/accept", null);
        using var invalid = await outsider.PostAsync($"/api/invitations/no-such-token/accept", null);

        Assert.Equal(HttpStatusCode.NotFound, crossWorkspace.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, invalid.StatusCode);

        var crossBody = await crossWorkspace.Content.ReadFromJsonAsync<ErrorResponse>();
        var invalidBody = await invalid.Content.ReadFromJsonAsync<ErrorResponse>();
        Assert.Equal(invalidBody!.Message, crossBody!.Message);
    }
}
