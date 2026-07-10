// Traces to: L2-010, L2-035
using System.Net;
using System.Net.Http.Json;
using Narthex.AcceptanceTests.Fixtures;
using Narthex.AcceptanceTests.Support;
using Xunit;

namespace Narthex.AcceptanceTests.Memberships;

/// <summary>
/// Member list (contract route 15): any active member sees the group's active members with their role, join
/// date, and an <c>isSelf</c> flag evaluated per caller (L2-010). A non-member gets the generic 404 (L2-035).
/// </summary>
[Collection(DatabaseCollection.Name)]
public sealed class MemberListTests
{
    private readonly PostgresFixture _fixture;

    public MemberListTests(PostgresFixture fixture)
    {
        _fixture = fixture;
    }

    [SkippableFact]
    public async Task Member_list_reports_role_join_date_and_self_flag_per_caller()
    {
        Skip.IfNot(_fixture.DockerAvailable, _fixture.SkipReason);

        var workspaceId = await TestData.SeedWorkspaceAsync(_fixture);
        var stewardId = await TestData.SeedUserAsync(_fixture, "Priya");
        var memberId = await TestData.SeedUserAsync(_fixture, "Marcus");

        using var steward = ApiFlows.AuthedClient(_fixture.Factory!, stewardId, workspaceId);
        var created = await ApiFlows.CreateGroupAsync(steward);
        var token = TestData.ExtractToken(created.InviteUrl);

        using var member = ApiFlows.AuthedClient(_fixture.Factory!, memberId, workspaceId);
        using (var accept = await member.PostAsync($"/api/invitations/{token}/accept", null))
        {
            accept.EnsureSuccessStatusCode();
        }

        var asSteward = await steward.GetFromJsonAsync<List<MemberResponse>>($"/api/groups/{created.GroupId}/members");
        Assert.Equal(2, asSteward!.Count);

        var stewardRow = Assert.Single(asSteward, m => m.UserId == stewardId);
        Assert.Equal("Steward", stewardRow.Role);
        Assert.True(stewardRow.IsSelf);
        Assert.NotEqual(default, stewardRow.JoinedOnUtc);

        var memberRow = Assert.Single(asSteward, m => m.UserId == memberId);
        Assert.Equal("Member", memberRow.Role);
        Assert.False(memberRow.IsSelf);

        // isSelf is relative to the caller: from the member's view, only their own row is self.
        var asMember = await member.GetFromJsonAsync<List<MemberResponse>>($"/api/groups/{created.GroupId}/members");
        Assert.True(Assert.Single(asMember!, m => m.UserId == memberId).IsSelf);
        Assert.False(Assert.Single(asMember!, m => m.UserId == stewardId).IsSelf);
    }

    [SkippableFact]
    public async Task Non_member_cannot_list_members()
    {
        Skip.IfNot(_fixture.DockerAvailable, _fixture.SkipReason);

        var workspaceId = await TestData.SeedWorkspaceAsync(_fixture);
        var stewardId = await TestData.SeedUserAsync(_fixture);
        var outsiderId = await TestData.SeedUserAsync(_fixture);

        using var steward = ApiFlows.AuthedClient(_fixture.Factory!, stewardId, workspaceId);
        var created = await ApiFlows.CreateGroupAsync(steward);

        using var outsider = ApiFlows.AuthedClient(_fixture.Factory!, outsiderId, workspaceId);
        using var response = await outsider.GetAsync($"/api/groups/{created.GroupId}/members");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
