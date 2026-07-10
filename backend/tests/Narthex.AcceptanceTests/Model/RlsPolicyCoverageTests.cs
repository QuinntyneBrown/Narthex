// Traces to: L2-024
using Microsoft.EntityFrameworkCore;
using Narthex.AcceptanceTests.Fixtures;
using Narthex.Application.Abstractions;
using Narthex.Domain;
using Npgsql;
using Xunit;

namespace Narthex.AcceptanceTests.Model;

/// <summary>
/// Scans the live database and asserts that every tenant-scoped table (derived from the EF model, so a new
/// tenant table cannot be forgotten) has row-level security enabled and forced, and at least one policy —
/// while non-tenant tables have none (L2-024 c3). This is the automated check that fails CI if a tenant table
/// ships without a policy.
/// </summary>
[Collection(DatabaseCollection.Name)]
public sealed class RlsPolicyCoverageTests
{
    private readonly PostgresFixture _fixture;

    public RlsPolicyCoverageTests(PostgresFixture fixture)
    {
        _fixture = fixture;
    }

    [SkippableFact]
    public async Task Every_tenant_scoped_table_has_rls_enabled_forced_and_a_policy()
    {
        Skip.IfNot(_fixture.DockerAvailable, _fixture.SkipReason);

        var tenantTables = GetTableNames(isTenantScoped: true);
        Assert.NotEmpty(tenantTables);

        await using var connection = _fixture.CreateAppConnection();
        await connection.OpenAsync();

        foreach (var table in tenantTables)
        {
            var security = await ReadTableSecurityAsync(connection, table);
            Assert.True(security.RowSecurityEnabled, $"Row-level security is not enabled on tenant table \"{table}\".");
            Assert.True(security.RowSecurityForced, $"Row-level security is not FORCED on tenant table \"{table}\".");
            Assert.True(security.PolicyCount >= 1, $"Tenant table \"{table}\" has no RLS policy.");
        }
    }

    [SkippableFact]
    public async Task Non_tenant_tables_do_not_have_row_level_security()
    {
        Skip.IfNot(_fixture.DockerAvailable, _fixture.SkipReason);

        var nonTenantTables = GetTableNames(isTenantScoped: false);
        Assert.NotEmpty(nonTenantTables);

        await using var connection = _fixture.CreateAppConnection();
        await connection.OpenAsync();

        foreach (var table in nonTenantTables)
        {
            var security = await ReadTableSecurityAsync(connection, table);
            Assert.False(security.RowSecurityEnabled, $"Non-tenant table \"{table}\" unexpectedly has RLS enabled.");
        }
    }

    private IReadOnlyList<string> GetTableNames(bool isTenantScoped)
    {
        using var context = _fixture.CreateAdminContext(new FixedTenantContext());

        return context.Model.GetEntityTypes()
            .Where(e => typeof(ITenantScoped).IsAssignableFrom(e.ClrType) == isTenantScoped)
            .Select(e => e.GetTableName())
            .Where(name => name is not null)
            .Select(name => name!)
            .Distinct()
            .ToList();
    }

    private static async Task<TableSecurity> ReadTableSecurityAsync(NpgsqlConnection connection, string table)
    {
        const string sql =
            "SELECT c.relrowsecurity, c.relforcerowsecurity, " +
            "(SELECT COUNT(*) FROM pg_policies p WHERE p.schemaname = 'public' AND p.tablename = @table) " +
            "FROM pg_class c " +
            "JOIN pg_namespace n ON n.oid = c.relnamespace " +
            "WHERE n.nspname = 'public' AND c.relname = @table;";

        await using var command = new NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("table", table);

        await using var reader = await command.ExecuteReaderAsync();
        Assert.True(await reader.ReadAsync(), $"Table \"{table}\" was not found in the database.");

        return new TableSecurity(reader.GetBoolean(0), reader.GetBoolean(1), Convert.ToInt32(reader.GetInt64(2)));
    }

    private sealed record TableSecurity(bool RowSecurityEnabled, bool RowSecurityForced, int PolicyCount);
}
