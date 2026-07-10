using Narthex.Application.Abstractions;

namespace Narthex.Infrastructure.Tenancy;

/// <summary>
/// Scoped, per-request holder of the resolved workspace identity. Populated once by the tenant middleware
/// from the validated token's <c>workspace_id</c> claim and read by the persistence layer to filter and
/// stamp tenant data (L2-022).
/// </summary>
public sealed class TenantContext : ITenantContext
{
    private Guid? _workspaceId;

    public Guid? WorkspaceId => _workspaceId;

    public bool IsResolved => _workspaceId.HasValue;

    public void SetWorkspace(Guid workspaceId)
    {
        if (workspaceId == Guid.Empty)
        {
            throw new ArgumentException("Workspace id must not be empty.", nameof(workspaceId));
        }

        if (_workspaceId.HasValue && _workspaceId.Value != workspaceId)
        {
            throw new InvalidOperationException("The workspace context has already been set for this request.");
        }

        _workspaceId = workspaceId;
    }
}
