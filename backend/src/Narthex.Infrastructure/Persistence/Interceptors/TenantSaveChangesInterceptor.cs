using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Narthex.Application.Abstractions;
using Narthex.Domain;

namespace Narthex.Infrastructure.Persistence.Interceptors;

/// <summary>
/// Stamps <see cref="ITenantScoped.WorkspaceId"/> from the request's tenant context onto every newly added
/// tenant-scoped entity, overriding any client-supplied value (L2-023 c3), and freezes WorkspaceId on updates
/// so an entity can never be moved to another tenant.
/// </summary>
public sealed class TenantSaveChangesInterceptor : SaveChangesInterceptor
{
    private readonly ITenantContext _tenantContext;

    public TenantSaveChangesInterceptor(ITenantContext tenantContext)
    {
        _tenantContext = tenantContext;
    }

    public override InterceptionResult<int> SavingChanges(
        DbContextEventData eventData,
        InterceptionResult<int> result)
    {
        StampTenant(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        StampTenant(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private void StampTenant(DbContext? context)
    {
        if (context is null)
        {
            return;
        }

        var workspaceId = _tenantContext.WorkspaceId;

        foreach (var entry in context.ChangeTracker.Entries<ITenantScoped>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    if (!workspaceId.HasValue)
                    {
                        throw new InvalidOperationException(
                            "Cannot persist a tenant-scoped entity without a resolved workspace context.");
                    }

                    entry.Entity.WorkspaceId = workspaceId.Value;
                    break;

                case EntityState.Modified:
                    // WorkspaceId is immutable; never let a write move an entity across tenants.
                    entry.Property(nameof(ITenantScoped.WorkspaceId)).IsModified = false;
                    break;
            }
        }
    }
}
