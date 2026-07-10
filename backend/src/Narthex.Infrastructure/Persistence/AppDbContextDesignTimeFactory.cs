using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Narthex.Infrastructure.Persistence;

/// <summary>
/// Lets EF tooling (<c>dotnet ef migrations</c>) construct the context without the full application host.
/// The connection string is only used to select the provider; no database connection is opened to scaffold a
/// migration.
/// </summary>
public sealed class AppDbContextDesignTimeFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
        optionsBuilder.UseNpgsql(
            "Host=localhost;Port=5432;Database=narthex;Username=postgres;Password=postgres",
            npgsql =>
            {
                npgsql.UseNodaTime();
                npgsql.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName);
            });

        return new AppDbContext(optionsBuilder.Options, new DesignTimeTenantContext());
    }
}
