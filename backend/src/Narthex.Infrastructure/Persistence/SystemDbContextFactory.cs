using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Narthex.Application.Abstractions;

namespace Narthex.Infrastructure.Persistence;

/// <summary>
/// Builds contexts on the <c>narthex_system</c> (BYPASSRLS) connection for background jobs and the invite
/// preview. No tenancy interceptors are attached: RLS is bypassed on this connection, jobs set WorkspaceId
/// explicitly on writes, and cross-workspace reads opt out of the query filter with <c>IgnoreQueryFilters()</c>.
/// </summary>
internal sealed class SystemDbContextFactory : ISystemDbContextFactory
{
    private readonly IConfiguration _configuration;

    public SystemDbContextFactory(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public IAppDbContext CreateDbContext()
    {
        var connectionString = _configuration.GetConnectionString(InfrastructureConnections.System)
            ?? throw new InvalidOperationException(
                $"Connection string '{InfrastructureConnections.System}' is not configured.");

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(connectionString, npgsql =>
            {
                npgsql.UseNodaTime();
                npgsql.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName);
            })
            .Options;

        return new AppDbContext(options, new SystemTenantContext());
    }
}
