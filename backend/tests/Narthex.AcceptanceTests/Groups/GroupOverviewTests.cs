// Traces to: L2-017, L2-025, L2-035
using System.Net;
using System.Net.Http.Json;
using Narthex.AcceptanceTests.Fixtures;
using Narthex.AcceptanceTests.Support;
using Xunit;

namespace Narthex.AcceptanceTests.Groups;

/// <summary>
/// Minimal group overview (contract route 10): an active member sees the overview; a non-member, a caller in
/// another workspace, and a nonexistent id all get the identical generic 404, so a direct-id probe cannot
/// distinguish them (extends the leakage rule to the Group aggregate, L2-025/L2-035).
/// </summary>
[Collection(DatabaseCollection.Name)]
public sealed class GroupOverviewTests
{
    private readonly PostgresFixture _fixture;

    public GroupOverviewTests(PostgresFixture fixture)
    {
        _fixture = fixture;
    }

    [SkippableFact]
    public async Task Member_sees_group_overview()
    {
        Skip.IfNot(_fixture.DockerAvailable, _fixture.SkipReason);

        var workspaceId = await TestData.SeedWorkspaceAsync(_fixture);
        var stewardId = await TestData.SeedUserAsync(_fixture, "Priya");
        using var client = ApiFlows.AuthedClient(_fixture.Factory!, stewardId, workspaceId);

        var created = await ApiFlows.CreateGroupAsync(client, "Morning Prayer");

        var overview = await client.GetFromJsonAsync<GroupOverviewResponse>($"/api/groups/{created.GroupId}");

        Assert.NotNull(overview);
        Assert.Equal(created.GroupId, overview!.GroupId);
        Assert.Equal("Morning Prayer", overview.Name);
        Assert.Equal("Steward", overview.Role);
        Assert.Equal(0, overview.AttendingCount);
        Assert.Null(overview.NextOccurrence);
        Assert.Null(overview.RecentCancellation);
    }

    [SkippableFact]
    public async Task Non_member_gets_generic_404()
    {
        Skip.IfNot(_fixture.DockerAvailable, _fixture.SkipReason);

        var workspaceId = await TestData.SeedWorkspaceAsync(_fixture);
        var stewardId = await TestData.SeedUserAsync(_fixture);
        var outsiderId = await TestData.SeedUserAsync(_fixture);

        using var stewardClient = ApiFlows.AuthedClient(_fixture.Factory!, stewardId, workspaceId);
        var created = await ApiFlows.CreateGroupAsync(stewardClient);

        // Same workspace, but the outsider is not a member of the group.
        using var outsiderClient = ApiFlows.AuthedClient(_fixture.Factory!, outsiderId, workspaceId);
        using var response = await outsiderClient.GetAsync($"/api/groups/{created.GroupId}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [SkippableFact]
    public async Task Cross_workspace_and_nonexistent_ids_are_indistinguishable()
    {
        Skip.IfNot(_fixture.DockerAvailable, _fixture.SkipReason);

        // Workspace A owns a real group.
        var workspaceA = await TestData.SeedWorkspaceAsync(_fixture);
        var stewardA = await TestData.SeedUserAsync(_fixture);
        using var clientA = ApiFlows.AuthedClient(_fixture.Factory!, stewardA, workspaceA);
        var group = await ApiFlows.CreateGroupAsync(clientA);

        // Workspace B caller probes A's real group id and a nonexistent id.
        var workspaceB = await TestData.SeedWorkspaceAsync(_fixture);
        var userB = await TestData.SeedUserAsync(_fixture);
        using var clientB = ApiFlows.AuthedClient(_fixture.Factory!, userB, workspaceB);

        using var crossTenant = await clientB.GetAsync($"/api/groups/{group.GroupId}");
        using var nonexistent = await clientB.GetAsync($"/api/groups/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, crossTenant.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, nonexistent.StatusCode);

        // Identical body, so the response cannot confirm the foreign group exists (L2-025 c2, L2-035 c1).
        var crossBody = await crossTenant.Content.ReadFromJsonAsync<ErrorResponse>();
        var missingBody = await nonexistent.Content.ReadFromJsonAsync<ErrorResponse>();
        Assert.Equal(missingBody!.Message, crossBody!.Message);
    }
}
