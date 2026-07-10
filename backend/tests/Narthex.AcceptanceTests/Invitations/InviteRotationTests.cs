// Traces to: L2-008, L2-029
using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Narthex.AcceptanceTests.Fixtures;
using Narthex.AcceptanceTests.Support;
using Narthex.Domain;
using Xunit;

namespace Narthex.AcceptanceTests.Invitations;

/// <summary>
/// Invite rotation (contract route 12) is Steward-only and immediately, permanently invalidates the previous
/// link (L2-008): after rotation the old token no longer admits anyone, while the new one does. A Member's
/// rotate attempt is rejected server-side (c4), and each rotation writes an authority audit event (L2-029).
/// </summary>
[Collection(DatabaseCollection.Name)]
public sealed class InviteRotationTests
{
    private readonly PostgresFixture _fixture;

    public InviteRotationTests(PostgresFixture fixture)
    {
        _fixture = fixture;
    }

    [SkippableFact]
    public async Task Rotation_issues_a_new_link_and_kills_the_old_one_immediately()
    {
        Skip.IfNot(_fixture.DockerAvailable, _fixture.SkipReason);

        var workspaceId = await TestData.SeedWorkspaceAsync(_fixture);
        var stewardId = await TestData.SeedUserAsync(_fixture);
        using var steward = ApiFlows.AuthedClient(_fixture.Factory!, stewardId, workspaceId);

        var created = await ApiFlows.CreateGroupAsync(steward);
        var oldToken = TestData.ExtractToken(created.InviteUrl);

        using var rotateResponse = await steward.PostAsync($"/api/groups/{created.GroupId}/invitations", null);
        Assert.Equal(HttpStatusCode.Created, rotateResponse.StatusCode);
        var rotated = await rotateResponse.Content.ReadFromJsonAsync<InviteUrlResponse>();
        var newToken = TestData.ExtractToken(rotated!.Url);
        Assert.NotEqual(oldToken, newToken);

        // The old token no longer admits anyone; the new one does. (Accept is workspace-scoped, so no system
        // connection is needed to prove liveness.)
        var staleJoiner = await TestData.SeedUserAsync(_fixture);
        var freshJoiner = await TestData.SeedUserAsync(_fixture);
        using var staleClient = ApiFlows.AuthedClient(_fixture.Factory!, staleJoiner, workspaceId);
        using var freshClient = ApiFlows.AuthedClient(_fixture.Factory!, freshJoiner, workspaceId);

        using var staleAccept = await staleClient.PostAsync($"/api/invitations/{oldToken}/accept", null);
        using var freshAccept = await freshClient.PostAsync($"/api/invitations/{newToken}/accept", null);

        Assert.Equal(HttpStatusCode.NotFound, staleAccept.StatusCode);
        Assert.Equal(HttpStatusCode.OK, freshAccept.StatusCode);
    }

    [SkippableFact]
    public async Task Member_cannot_rotate_the_invite()
    {
        Skip.IfNot(_fixture.DockerAvailable, _fixture.SkipReason);

        var workspaceId = await TestData.SeedWorkspaceAsync(_fixture);
        var stewardId = await TestData.SeedUserAsync(_fixture);
        var memberId = await TestData.SeedUserAsync(_fixture);

        using var steward = ApiFlows.AuthedClient(_fixture.Factory!, stewardId, workspaceId);
        var created = await ApiFlows.CreateGroupAsync(steward);
        var token = TestData.ExtractToken(created.InviteUrl);

        using var member = ApiFlows.AuthedClient(_fixture.Factory!, memberId, workspaceId);
        using (var accept = await member.PostAsync($"/api/invitations/{token}/accept", null))
        {
            accept.EnsureSuccessStatusCode();
        }

        using var response = await member.PostAsync($"/api/groups/{created.GroupId}/invitations", null);
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [SkippableFact]
    public async Task Non_member_rotating_gets_generic_404()
    {
        Skip.IfNot(_fixture.DockerAvailable, _fixture.SkipReason);

        var workspaceId = await TestData.SeedWorkspaceAsync(_fixture);
        var stewardId = await TestData.SeedUserAsync(_fixture);
        var outsiderId = await TestData.SeedUserAsync(_fixture);

        using var steward = ApiFlows.AuthedClient(_fixture.Factory!, stewardId, workspaceId);
        var created = await ApiFlows.CreateGroupAsync(steward);

        using var outsider = ApiFlows.AuthedClient(_fixture.Factory!, outsiderId, workspaceId);
        using var response = await outsider.PostAsync($"/api/groups/{created.GroupId}/invitations", null);
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [SkippableFact]
    public async Task Rotation_writes_an_invite_rotated_audit_event()
    {
        Skip.IfNot(_fixture.DockerAvailable, _fixture.SkipReason);

        var workspaceId = await TestData.SeedWorkspaceAsync(_fixture);
        var stewardId = await TestData.SeedUserAsync(_fixture);
        using var steward = ApiFlows.AuthedClient(_fixture.Factory!, stewardId, workspaceId);

        var created = await ApiFlows.CreateGroupAsync(steward);
        using (var rotate = await steward.PostAsync($"/api/groups/{created.GroupId}/invitations", null))
        {
            rotate.EnsureSuccessStatusCode();
        }

        await using var db = _fixture.CreateAdminContext(new FixedTenantContext(workspaceId));
        var events = await db.AuditEvents.Where(e => e.GroupId == created.GroupId).ToListAsync();

        Assert.Contains(events, e =>
            e.EventType == AuditEventType.InviteRotated &&
            e.ActorUserId == stewardId &&
            e.WorkspaceId == workspaceId);
    }
}
