// Traces to: L2-007, D6
using System.Net;
using System.Net.Http.Json;
using Narthex.AcceptanceTests.Fixtures;
using Narthex.AcceptanceTests.Support;
using Xunit;

namespace Narthex.AcceptanceTests.Groups;

/// <summary>
/// The groups list (contract route 8) returns only the caller's own active memberships — never a workspace-wide
/// listing (decision D6: unlisted groups, no discovery). Role is reflected per membership; nextOccurrence is
/// null until the gatherings vertical materializes occurrences.
/// </summary>
[Collection(DatabaseCollection.Name)]
public sealed class GroupListTests
{
    private readonly PostgresFixture _fixture;

    public GroupListTests(PostgresFixture fixture)
    {
        _fixture = fixture;
    }

    [SkippableFact]
    public async Task List_returns_only_the_callers_active_memberships()
    {
        Skip.IfNot(_fixture.DockerAvailable, _fixture.SkipReason);

        var workspaceId = await TestData.SeedWorkspaceAsync(_fixture);
        var stewardId = await TestData.SeedUserAsync(_fixture, "Priya");
        var otherId = await TestData.SeedUserAsync(_fixture, "Marcus");

        using var stewardClient = ApiFlows.AuthedClient(_fixture.Factory!, stewardId, workspaceId);
        using var otherClient = ApiFlows.AuthedClient(_fixture.Factory!, otherId, workspaceId);

        // Priya creates a group; Marcus creates a different group in the same workspace.
        var priyaGroup = await ApiFlows.CreateGroupAsync(stewardClient, "Priya's Group");
        var marcusGroup = await ApiFlows.CreateGroupAsync(otherClient, "Marcus's Group");

        var priyaList = await stewardClient.GetFromJsonAsync<List<GroupSummaryResponse>>("/api/workspaces/me/groups");

        Assert.NotNull(priyaList);
        // Priya sees only her own group — not Marcus's, even though it is in the same workspace (no discovery).
        var only = Assert.Single(priyaList!);
        Assert.Equal(priyaGroup.GroupId, only.GroupId);
        Assert.Equal("Steward", only.Role);
        Assert.Null(only.NextOccurrence);
        Assert.DoesNotContain(priyaList!, g => g.GroupId == marcusGroup.GroupId);
    }

    [SkippableFact]
    public async Task List_requires_workspace_verification()
    {
        Skip.IfNot(_fixture.DockerAvailable, _fixture.SkipReason);

        var userId = await TestData.SeedUserAsync(_fixture);
        using var client = ApiFlows.AuthedClient(_fixture.Factory!, userId, workspaceId: null);

        using var response = await client.GetAsync("/api/workspaces/me/groups");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }
}
