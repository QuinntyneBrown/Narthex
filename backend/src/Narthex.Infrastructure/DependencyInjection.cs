using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Narthex.Application.Abstractions;
using Narthex.Application.Invitations;
using Narthex.Application.Occurrences;
using Narthex.Infrastructure.Email;
using Narthex.Infrastructure.Identity;
using Narthex.Infrastructure.Invitations;
using Narthex.Infrastructure.Persistence;
using Narthex.Infrastructure.Persistence.Interceptors;
using Narthex.Infrastructure.Recurrence;
using Narthex.Infrastructure.Tenancy;
using Narthex.Infrastructure.Time;

namespace Narthex.Infrastructure;

/// <summary>
/// Registers the Infrastructure layer: the tenant context, clock, the two tenancy interceptors, and the
/// PostgreSQL-backed <see cref="AppDbContext"/> exposed to the Application layer as <see cref="IAppDbContext"/>.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<ITenantContext, TenantContext>();
        services.AddSingleton<IClock, SystemClock>();

        services.AddScoped<TenantSaveChangesInterceptor>();
        services.AddScoped<WorkspaceSessionInterceptor>();

        // Fail fast at startup if the runtime connection string is missing.
        _ = configuration.GetConnectionString(InfrastructureConnections.Runtime)
            ?? throw new InvalidOperationException(
                $"Connection string '{InfrastructureConnections.Runtime}' is not configured.");

        services.AddDbContext<AppDbContext>((serviceProvider, options) =>
        {
            // Resolve from the final configuration so test hosts can override the connection string.
            var connectionString = serviceProvider.GetRequiredService<IConfiguration>()
                .GetConnectionString(InfrastructureConnections.Runtime)!;

            options.UseNpgsql(connectionString, npgsql =>
            {
                npgsql.UseNodaTime();
                npgsql.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName);
            });

            options.AddInterceptors(
                serviceProvider.GetRequiredService<TenantSaveChangesInterceptor>(),
                serviceProvider.GetRequiredService<WorkspaceSessionInterceptor>());
        });

        services.AddScoped<IAppDbContext>(serviceProvider => serviceProvider.GetRequiredService<AppDbContext>());

        // Cross-tenant path for background jobs and the invite preview (BYPASSRLS system role). Plumbed now;
        // consumed by the Quartz jobs in weeks 2-3.
        services.AddSingleton<ISystemDbContextFactory, SystemDbContextFactory>();

        // Recurrence + DST resolution + occurrence materialization (gatherings vertical, L2-014/015/016).
        // All stateless; the materializer takes its DbContext per call so it serves both the request-scoped
        // inline path and the cross-tenant Quartz job.
        services.AddSingleton<IRruleExpander, RruleExpander>();
        services.AddSingleton<IOccurrenceTimeResolver, NodaOccurrenceTimeResolver>();
        services.AddSingleton<OccurrenceMaterializer>();

        // Identity + email (auth vertical).
        services.AddSingleton<ISecretHasher, HmacSecretHasher>();
        services.AddSingleton<IJwtTokenIssuer, JwtTokenIssuer>();
        services.AddScoped<IOtpService, OtpService>();
        services.AddTransient<IEmailSender, SmtpEmailSender>();

        // Invitations (groups vertical): high-entropy invite tokens (hash-only storage), the invite URL builder,
        // and the anonymous cross-tenant preview reader over the system connection (L2-008, L2-009).
        services.AddSingleton<IInviteTokenGenerator, InviteTokenGenerator>();
        services.AddSingleton<IInviteUrlFactory, InviteUrlFactory>();
        services.AddScoped<ISystemInviteReader, SystemInviteReader>();

        return services;
    }
}
