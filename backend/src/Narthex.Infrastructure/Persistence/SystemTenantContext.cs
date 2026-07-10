using Narthex.Application.Abstractions;

namespace Narthex.Infrastructure.Persistence;

/// <summary>
/// The tenant context for a system (BYPASSRLS) context: no workspace is resolved, so the EF query filter
/// matches nothing until the caller opts out with <c>IgnoreQueryFilters()</c>. It cannot be set to a
/// workspace — the system path is deliberately cross-tenant.
/// </summary>
internal sealed class SystemTenantContext : ITenantContext
{
    public Guid? WorkspaceId => null;

    public bool IsResolved => false;

    public void SetWorkspace(Guid workspaceId) =>
        throw new NotSupportedException("The system database context is cross-tenant and cannot be scoped to a workspace.");
}
