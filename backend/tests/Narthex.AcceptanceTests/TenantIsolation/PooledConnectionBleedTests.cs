// Traces to: L2-024
using Microsoft.EntityFrameworkCore;
using Narthex.AcceptanceTests.Fixtures;
using Xunit;

namespace Narthex.AcceptanceTests.TenantIsolation;

/// <summary>
/// The pooling-safety proof for the RLS session variable. Two tenants issue interleaved reads over a runtime
/// (RLS-subject) connection string capped at <c>Maximum Pool Size = 2</c>, so both are forced to share and
/// reuse the same physical connections. Because <c>WorkspaceSessionInterceptor</c> re-runs
/// <c>set_config('app.workspace_id', ...)</c> on every ConnectionOpened, a reused connection is never queried
/// under the wrong workspace, and no cross-tenant row ever appears (L2-024).
/// </summary>
[Collection(DatabaseCollection.Name)]
public sealed class PooledConnectionBleedTests
{
    private readonly PostgresFixture _fixture;

    public PooledConnectionBleedTests(PostgresFixture fixture)
    {
        _fixture = fixture;
    }

    [SkippableFact]
    public async Task Interleaved_reads_by_two_tenants_over_a_pool_of_two_never_bleed()
    {
        Skip.IfNot(_fixture.DockerAvailable, _fixture.SkipReason);

        var seed = await WorkspaceSeeder.SeedTwoWorkspacesAsync(_fixture);

        const int iterationsPerTenant = 30;
        var tasks = new List<Task>(iterationsPerTenant * 2);

        for (var i = 0; i < iterationsPerTenant; i++)
        {
            tasks.Add(ReadAndAssertAsync(seed.WorkspaceA, seed.GroupA, seed.GroupB));
            tasks.Add(ReadAndAssertAsync(seed.WorkspaceB, seed.GroupB, seed.GroupA));
        }

        await Task.WhenAll(tasks);
    }

    private async Task ReadAndAssertAsync(Guid workspace, Guid expectedGroup, Guid forbiddenGroup)
    {
        // Max Pool Size = 2 across all iterations forces reuse of physical connections between the two tenants.
        await using var context = _fixture.CreateAppContext(new FixedTenantContext(workspace), maxPoolSize: 2);

        var groups = await context.Groups.AsNoTracking().ToListAsync();

        Assert.All(groups, g => Assert.Equal(workspace, g.WorkspaceId));
        Assert.Contains(groups, g => g.Id == expectedGroup);
        Assert.DoesNotContain(groups, g => g.Id == forbiddenGroup);
    }
}
