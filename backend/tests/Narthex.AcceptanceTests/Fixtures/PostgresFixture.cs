using Microsoft.EntityFrameworkCore;
using Narthex.Application.Abstractions;
using Narthex.Infrastructure.Persistence;
using Narthex.Infrastructure.Persistence.Interceptors;
using Npgsql;
using Testcontainers.PostgreSql;
using Xunit;

namespace Narthex.AcceptanceTests.Fixtures;

/// <summary>
/// Spins up a throwaway <c>postgres:16</c> container, applies migrations as the superuser owner, then creates
/// the two non-owner login roles the runtime uses so row-level security is genuinely enforced in tests (a
/// superuser or table owner would bypass RLS and make the backstop untestable):
/// <list type="bullet">
///   <item><c>narthex_app</c> - NOSUPERUSER NOBYPASSRLS; subject to RLS. Runtime + leakage raw SQL.</item>
///   <item><c>narthex_system</c> - BYPASSRLS; the background-job / invite-preview role that sees all workspaces.</item>
/// </list>
/// Migrations and any Respawn cleanup must use <see cref="AdminConnectionString"/> (the owner) — RLS would
/// otherwise filter the deletes and cross-contaminate tests.
///
/// If the Docker daemon is unavailable, <see cref="DockerAvailable"/> stays false and the container is never
/// started; the Docker-dependent tests skip rather than fail. This is deliberate: it does not fake green.
/// </summary>
public sealed class PostgresFixture : IAsyncLifetime
{
    private const string AppRole = "narthex_app";
    private const string AppPassword = "narthex_app_pw";
    private const string SystemRole = "narthex_system";
    private const string SystemPassword = "narthex_system_pw";

    // Built lazily in InitializeAsync: PostgreSqlBuilder.Build() itself probes Docker and throws when the
    // daemon is unavailable, so it must run inside the try/catch that decides whether to skip.
    private PostgreSqlContainer? _container;

    public bool DockerAvailable { get; private set; }

    public string SkipReason { get; private set; } = "Docker is not available on this machine.";

    /// <summary>Superuser/owner connection: used to migrate, seed base data, and clean up. Bypasses RLS.</summary>
    public string AdminConnectionString { get; private set; } = string.Empty;

    /// <summary>Runtime role connection: NOSUPERUSER NOBYPASSRLS, so it is subject to RLS.</summary>
    public string AppConnectionString { get; private set; } = string.Empty;

    /// <summary>System role connection: BYPASSRLS, models the background-job / invite-preview path.</summary>
    public string SystemConnectionString { get; private set; } = string.Empty;

    public NarthexApiFactory? Factory { get; private set; }

    public async Task InitializeAsync()
    {
        try
        {
            _container = new PostgreSqlBuilder()
                .WithImage("postgres:16")
                .WithDatabase("narthex")
                .WithUsername("postgres")
                .WithPassword("postgres")
                .Build();

            await _container.StartAsync();
        }
        catch (Exception exception)
        {
            DockerAvailable = false;
            SkipReason = $"Docker is not available on this machine: {exception.Message}";
            return;
        }

        DockerAvailable = true;
        AdminConnectionString = _container.GetConnectionString();

        await using (var admin = CreateContext(AdminConnectionString, new FixedTenantContext()))
        {
            await admin.Database.MigrateAsync();
        }

        await CreateRolesAsync();
        AppConnectionString = BuildConnectionString(AdminConnectionString, AppRole, AppPassword);
        SystemConnectionString = BuildConnectionString(AdminConnectionString, SystemRole, SystemPassword);

        Factory = new NarthexApiFactory(AppConnectionString, SystemConnectionString);
    }

    public async Task DisposeAsync()
    {
        if (Factory is not null)
        {
            await Factory.DisposeAsync();
        }

        if (_container is not null)
        {
            await _container.DisposeAsync();
        }
    }

    /// <summary>A context over the RLS-subject runtime role, wired with both tenancy interceptors.</summary>
    /// <param name="maxPoolSize">When set, caps the connection pool so pooled-connection reuse is exercised.</param>
    public AppDbContext CreateAppContext(ITenantContext tenantContext, int? maxPoolSize = null) =>
        CreateContext(WithPool(AppConnectionString, maxPoolSize), tenantContext);

    /// <summary>A context over the superuser owner (bypasses RLS); used for seeding and query-filter checks.</summary>
    public AppDbContext CreateAdminContext(ITenantContext tenantContext) =>
        CreateContext(AdminConnectionString, tenantContext);

    /// <summary>A raw connection over the RLS-subject runtime role, for backstop assertions without EF.</summary>
    /// <param name="pooling">Disable pooling to guarantee a pristine backend with no inherited GUC.</param>
    public NpgsqlConnection CreateAppConnection(bool pooling = true) =>
        new(WithPooling(AppConnectionString, pooling));

    /// <summary>A raw connection over the BYPASSRLS system role.</summary>
    public NpgsqlConnection CreateSystemConnection() => new(SystemConnectionString);

    private static AppDbContext CreateContext(string connectionString, ITenantContext tenantContext)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(connectionString, o => o.UseNodaTime())
            .AddInterceptors(
                new TenantSaveChangesInterceptor(tenantContext),
                new WorkspaceSessionInterceptor(tenantContext))
            .Options;

        return new AppDbContext(options, tenantContext);
    }

    private async Task CreateRolesAsync()
    {
        await using var connection = new NpgsqlConnection(AdminConnectionString);
        await connection.OpenAsync();

        const string sql = $"""
            DROP ROLE IF EXISTS {AppRole};
            DROP ROLE IF EXISTS {SystemRole};
            CREATE ROLE {AppRole} LOGIN PASSWORD '{AppPassword}' NOSUPERUSER NOBYPASSRLS;
            CREATE ROLE {SystemRole} LOGIN PASSWORD '{SystemPassword}' NOSUPERUSER BYPASSRLS;
            GRANT USAGE ON SCHEMA public TO {AppRole}, {SystemRole};
            GRANT SELECT, INSERT, UPDATE, DELETE ON ALL TABLES IN SCHEMA public TO {AppRole}, {SystemRole};
            GRANT USAGE, SELECT ON ALL SEQUENCES IN SCHEMA public TO {AppRole}, {SystemRole};
            """;

        await using var command = new NpgsqlCommand(sql, connection);
        await command.ExecuteNonQueryAsync();
    }

    private static string BuildConnectionString(string adminConnectionString, string role, string password)
    {
        var builder = new NpgsqlConnectionStringBuilder(adminConnectionString)
        {
            Username = role,
            Password = password,
        };

        return builder.ConnectionString;
    }

    private static string WithPool(string connectionString, int? maxPoolSize)
    {
        if (maxPoolSize is null)
        {
            return connectionString;
        }

        var builder = new NpgsqlConnectionStringBuilder(connectionString)
        {
            Pooling = true,
            MaxPoolSize = maxPoolSize.Value,
        };

        return builder.ConnectionString;
    }

    private static string WithPooling(string connectionString, bool pooling)
    {
        var builder = new NpgsqlConnectionStringBuilder(connectionString) { Pooling = pooling };
        return builder.ConnectionString;
    }
}
