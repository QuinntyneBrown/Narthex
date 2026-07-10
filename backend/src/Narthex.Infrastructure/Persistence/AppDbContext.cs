using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Narthex.Application.Abstractions;
using Narthex.Domain;

namespace Narthex.Infrastructure.Persistence;

/// <summary>
/// The EF Core context. A model-building convention applies a WorkspaceId global query filter to every
/// entity implementing <see cref="ITenantScoped"/>, driven by the request's <see cref="ITenantContext"/>, so
/// a tenant entity cannot silently opt out of isolation (L2-023). The filter reads
/// <see cref="CurrentWorkspaceId"/> — an instance member — so EF re-evaluates it per query rather than baking
/// a value into the model.
/// </summary>
public sealed class AppDbContext : DbContext, IAppDbContext
{
    private static readonly MethodInfo ApplyTenantFilterMethod =
        typeof(AppDbContext).GetMethod(nameof(ApplyTenantFilter), BindingFlags.Instance | BindingFlags.NonPublic)!;

    private readonly ITenantContext _tenantContext;

    public AppDbContext(DbContextOptions<AppDbContext> options, ITenantContext tenantContext)
        : base(options)
    {
        _tenantContext = tenantContext;
    }

    public DbSet<Workspace> Workspaces => Set<Workspace>();

    public DbSet<User> Users => Set<User>();

    public DbSet<WorkspaceMembership> WorkspaceMemberships => Set<WorkspaceMembership>();

    public DbSet<Group> Groups => Set<Group>();

    public DbSet<GroupMembership> GroupMemberships => Set<GroupMembership>();

    public DbSet<Gathering> Gatherings => Set<Gathering>();

    public DbSet<GatheringOccurrence> GatheringOccurrences => Set<GatheringOccurrence>();

    public DbSet<Rsvp> Rsvps => Set<Rsvp>();

    public DbSet<InviteLink> InviteLinks => Set<InviteLink>();

    public DbSet<OtpChallenge> OtpChallenges => Set<OtpChallenge>();

    public DbSet<AuditEvent> AuditEvents => Set<AuditEvent>();

    public DbSet<UserConsent> UserConsents => Set<UserConsent>();

    public DbSet<ReminderDispatch> ReminderDispatches => Set<ReminderDispatch>();

    public DbSet<NotificationPreference> NotificationPreferences => Set<NotificationPreference>();

    /// <summary>
    /// The workspace the current request is scoped to, or <see cref="Guid.Empty"/> when unresolved. Empty
    /// matches no real row, so an unauthenticated or workspace-less request sees nothing.
    /// </summary>
    private Guid CurrentWorkspaceId => _tenantContext.WorkspaceId ?? Guid.Empty;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (typeof(ITenantScoped).IsAssignableFrom(entityType.ClrType))
            {
                ApplyTenantFilterMethod
                    .MakeGenericMethod(entityType.ClrType)
                    .Invoke(this, new object[] { modelBuilder });
            }
        }

        base.OnModelCreating(modelBuilder);
    }

    private void ApplyTenantFilter<TEntity>(ModelBuilder modelBuilder)
        where TEntity : class, ITenantScoped
    {
        modelBuilder.Entity<TEntity>().HasQueryFilter(e => e.WorkspaceId == CurrentWorkspaceId);
    }
}
