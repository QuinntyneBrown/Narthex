using Narthex.Application.Abstractions;

namespace Narthex.Infrastructure.Persistence;

/// <summary>
/// A no-tenant <see cref="ITenantContext"/> used only when EF tooling builds the model at design time
/// (migrations). It resolves no workspace and is never used at runtime.
/// </summary>
internal sealed class DesignTimeTenantContext : ITenantContext
{
    public Guid? WorkspaceId => null;

    public bool IsResolved => false;

    public void SetWorkspace(Guid workspaceId) =>
        throw new NotSupportedException("The design-time tenant context is read-only.");
}
