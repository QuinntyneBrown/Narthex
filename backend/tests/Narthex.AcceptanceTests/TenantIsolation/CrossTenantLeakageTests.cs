// Traces to: L2-025
using Microsoft.EntityFrameworkCore;
using Narthex.AcceptanceTests.Fixtures;
using Npgsql;
using Xunit;

namespace Narthex.AcceptanceTests.TenantIsolation;

/// <summary>
/// Seeds two workspaces and asserts zero leakage in both directions, through both enforcement layers: the EF
/// global query filter (via the superuser connection, which bypasses RLS so the filter is the layer under
/// test) and PostgreSQL row-level security (via the RLS-subject runtime role running predicate-free raw SQL).
/// A direct-id lookup of a foreign resource is indistinguishable from a nonexistent one (L2-025).
/// </summary>
[Collection(DatabaseCollection.Name)]
public sealed class CrossTenantLeakageTests
{
    private readonly PostgresFixture _fixture;

    public CrossTenantLeakageTests(PostgresFixture fixture)
    {
        _fixture = fixture;
    }

    [SkippableFact]
    public async Task Query_filter_returns_only_the_callers_workspace_via_ef()
    {
        Skip.IfNot(_fixture.DockerAvailable, _fixture.SkipReason);

        var seed = await WorkspaceSeeder.SeedTwoWorkspacesAsync(_fixture);

        await using (var contextA = _fixture.CreateAdminContext(new FixedTenantContext(seed.WorkspaceA)))
        {
            var groups = await contextA.Groups.ToListAsync();
            Assert.All(groups, g => Assert.Equal(seed.WorkspaceA, g.WorkspaceId));
            Assert.Contains(groups, g => g.Id == seed.GroupA);
            Assert.DoesNotContain(groups, g => g.Id == seed.GroupB);

            // Direct id lookup of a foreign resource returns nothing — indistinguishable from a bad id (L2-025 c2).
            var foreignById = await contextA.Groups.FirstOrDefaultAsync(g => g.Id == seed.GroupB);
            Assert.Null(foreignById);

            var foreignMembership = await contextA.GroupMemberships.FirstOrDefaultAsync(m => m.GroupId == seed.GroupB);
            Assert.Null(foreignMembership);
        }

        await using (var contextB = _fixture.CreateAdminContext(new FixedTenantContext(seed.WorkspaceB)))
        {
            var groups = await contextB.Groups.ToListAsync();
            Assert.All(groups, g => Assert.Equal(seed.WorkspaceB, g.WorkspaceId));
            Assert.DoesNotContain(groups, g => g.Id == seed.GroupA);
        }
    }

    [SkippableFact]
    public async Task Row_level_security_returns_only_the_scoped_workspace_via_raw_sql()
    {
        Skip.IfNot(_fixture.DockerAvailable, _fixture.SkipReason);

        var seed = await WorkspaceSeeder.SeedTwoWorkspacesAsync(_fixture);

        // With app.workspace_id = A, a predicate-free scan sees only A's single group.
        Assert.Equal(1L, await CountGroupsAsync(seed.WorkspaceA, whereId: null));
        Assert.Equal(1L, await CountGroupsAsync(seed.WorkspaceA, whereId: seed.GroupA));
        Assert.Equal(0L, await CountGroupsAsync(seed.WorkspaceA, whereId: seed.GroupB));

        Assert.Equal(1L, await CountGroupsAsync(seed.WorkspaceB, whereId: null));
        Assert.Equal(1L, await CountGroupsAsync(seed.WorkspaceB, whereId: seed.GroupB));
        Assert.Equal(0L, await CountGroupsAsync(seed.WorkspaceB, whereId: seed.GroupA));
    }

    [SkippableFact]
    public async Task Row_level_security_returns_zero_rows_when_no_workspace_is_set()
    {
        Skip.IfNot(_fixture.DockerAvailable, _fixture.SkipReason);

        await WorkspaceSeeder.SeedTwoWorkspacesAsync(_fixture);

        // A pristine (unpooled) runtime-role connection with app.workspace_id unset: current_setting -> NULL,
        // so RLS returns nothing (L2-024 c2).
        await using var connection = _fixture.CreateAppConnection(pooling: false);
        await connection.OpenAsync();

        await using var command = new NpgsqlCommand("SELECT COUNT(*) FROM \"Groups\"", connection);
        var count = (long)(await command.ExecuteScalarAsync())!;

        Assert.Equal(0L, count);
    }

    [SkippableFact]
    public async Task Interceptor_scopes_app_role_reads_to_the_workspace_end_to_end()
    {
        Skip.IfNot(_fixture.DockerAvailable, _fixture.SkipReason);

        var seed = await WorkspaceSeeder.SeedTwoWorkspacesAsync(_fixture);

        // The real runtime role + WorkspaceSessionInterceptor, with no explicit transaction (the interceptor sets
        // app.workspace_id on ConnectionOpened): RLS and the query filter agree that only workspace A is visible.
        await using var context = _fixture.CreateAppContext(new FixedTenantContext(seed.WorkspaceA));

        var groups = await context.Groups.ToListAsync();

        Assert.NotEmpty(groups);
        Assert.All(groups, g => Assert.Equal(seed.WorkspaceA, g.WorkspaceId));
        Assert.DoesNotContain(groups, g => g.Id == seed.GroupB);
    }

    private async Task<long> CountGroupsAsync(Guid appWorkspaceId, Guid? whereId)
    {
        // Unpooled so each call starts from a clean backend, then set the session GUC exactly as the runtime
        // interceptor does (session-scoped set_config, is_local => false).
        await using var connection = _fixture.CreateAppConnection(pooling: false);
        await connection.OpenAsync();

        await using (var setCommand = new NpgsqlCommand(
            "SELECT set_config('app.workspace_id', @workspace, false)", connection))
        {
            setCommand.Parameters.AddWithValue("workspace", appWorkspaceId.ToString());
            await setCommand.ExecuteScalarAsync();
        }

        var sql = whereId is null
            ? "SELECT COUNT(*) FROM \"Groups\""
            : "SELECT COUNT(*) FROM \"Groups\" WHERE \"Id\" = @id";

        await using var command = new NpgsqlCommand(sql, connection);
        if (whereId is not null)
        {
            command.Parameters.AddWithValue("id", whereId.Value);
        }

        return (long)(await command.ExecuteScalarAsync())!;
    }
}
