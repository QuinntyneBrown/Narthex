// Traces to: L2-007, L2-010
using System.Net;
using System.Net.Http.Json;
using Narthex.AcceptanceTests.Fixtures;
using Narthex.AcceptanceTests.Support;
using Xunit;

namespace Narthex.AcceptanceTests.Groups;

/// <summary>
/// Group update (contract route 11) is Steward-only, enforced server-side: a Steward can rename/retimezone the
/// group; an active Member calling the same endpoint is rejected with a 403-equivalent (L2-010 c3), while a
/// non-member gets the generic 404 — so the two rejections leak nothing about role vs. existence beyond what
/// the caller already knows.
/// </summary>
[Collection(DatabaseCollection.Name)]
public sealed class GroupUpdateAndRoleTests
{
    private readonly PostgresFixture _fixture;

    public GroupUpdateAndRoleTests(PostgresFixture fixture)
    {
        _fixture = fixture;
    }

    [SkippableFact]
    public async Task Steward_can_update_name_and_timezone()
    {
        Skip.IfNot(_fixture.DockerAvailable, _fixture.SkipReason);

        var workspaceId = await TestData.SeedWorkspaceAsync(_fixture);
        var stewardId = await TestData.SeedUserAsync(_fixture);
        using var client = ApiFlows.AuthedClient(_fixture.Factory!, stewardId, workspaceId);

        var created = await ApiFlows.CreateGroupAsync(client, "Old Name", "America/Toronto");

        using var response = await client.PutAsJsonAsync(
            $"/api/groups/{created.GroupId}", new { name = "New Name", timezone = "America/Vancouver" });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var summary = await response.Content.ReadFromJsonAsync<GroupSummaryResponse>();
        Assert.Equal("New Name", summary!.Name);
        Assert.Equal("America/Vancouver", summary.Timezone);
        Assert.Equal("Steward", summary.Role);
    }

    [SkippableFact]
    public async Task Member_calling_update_is_rejected_server_side()
    {
        Skip.IfNot(_fixture.DockerAvailable, _fixture.SkipReason);

        var workspaceId = await TestData.SeedWorkspaceAsync(_fixture);
        var stewardId = await TestData.SeedUserAsync(_fixture);
        var memberId = await TestData.SeedUserAsync(_fixture);

        using var stewardClient = ApiFlows.AuthedClient(_fixture.Factory!, stewardId, workspaceId);
        var created = await ApiFlows.CreateGroupAsync(stewardClient);

        // The member joins via the invite, then attempts a Steward-only update.
        var token = TestData.ExtractToken(created.InviteUrl);
        using var memberClient = ApiFlows.AuthedClient(_fixture.Factory!, memberId, workspaceId);
        using (var accept = await memberClient.PostAsync($"/api/invitations/{token}/accept", null))
        {
            accept.EnsureSuccessStatusCode();
        }

        using var response = await memberClient.PutAsJsonAsync(
            $"/api/groups/{created.GroupId}", new { name = "Hijacked", timezone = "America/Toronto" });

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);

        // And no state changed: the name is still what the Steward set.
        var overview = await stewardClient.GetFromJsonAsync<GroupOverviewResponse>($"/api/groups/{created.GroupId}");
        Assert.Equal("Morning Prayer", overview!.Name);
    }

    [SkippableFact]
    public async Task Non_member_calling_update_gets_generic_404()
    {
        Skip.IfNot(_fixture.DockerAvailable, _fixture.SkipReason);

        var workspaceId = await TestData.SeedWorkspaceAsync(_fixture);
        var stewardId = await TestData.SeedUserAsync(_fixture);
        var outsiderId = await TestData.SeedUserAsync(_fixture);

        using var stewardClient = ApiFlows.AuthedClient(_fixture.Factory!, stewardId, workspaceId);
        var created = await ApiFlows.CreateGroupAsync(stewardClient);

        using var outsiderClient = ApiFlows.AuthedClient(_fixture.Factory!, outsiderId, workspaceId);
        using var response = await outsiderClient.PutAsJsonAsync(
            $"/api/groups/{created.GroupId}", new { name = "Nope", timezone = "America/Toronto" });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
