// Traces to: L2-024
using Narthex.AcceptanceTests.Fixtures;
using Npgsql;
using Xunit;

namespace Narthex.AcceptanceTests.TenantIsolation;

/// <summary>
/// The BYPASSRLS system role (background jobs, invite preview) must see rows across workspaces without setting
/// app.workspace_id — otherwise the materializer and reminder jobs would run under RLS, see zero rows, and
/// reminders would silently never send. Confirms the role split's escape hatch works (L2-024).
/// </summary>
[Collection(DatabaseCollection.Name)]
public sealed class SystemRoleBypassTests
{
    private readonly PostgresFixture _fixture;

    public SystemRoleBypassTests(PostgresFixture fixture)
    {
        _fixture = fixture;
    }

    [SkippableFact]
    public async Task System_role_sees_rows_across_workspaces()
    {
        Skip.IfNot(_fixture.DockerAvailable, _fixture.SkipReason);

        var seed = await WorkspaceSeeder.SeedTwoWorkspacesAsync(_fixture);

        await using var connection = _fixture.CreateSystemConnection();
        await connection.OpenAsync();

        await using var command = new NpgsqlCommand(
            "SELECT COUNT(*) FROM \"Groups\" WHERE \"Id\" = ANY(@ids)", connection);
        command.Parameters.AddWithValue("ids", new[] { seed.GroupA, seed.GroupB });

        var count = (long)(await command.ExecuteScalarAsync())!;

        Assert.Equal(2L, count);
    }
}
