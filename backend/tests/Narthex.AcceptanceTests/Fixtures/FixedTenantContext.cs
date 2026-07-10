using Narthex.Application.Abstractions;

namespace Narthex.AcceptanceTests.Fixtures;

/// <summary>
/// Test <see cref="ITenantContext"/> with a caller-controlled workspace, used to drive the query filter and
/// the tenancy interceptors from tests. A null workspace models an unauthenticated / setup context.
/// </summary>
public sealed class FixedTenantContext : ITenantContext
{
    public FixedTenantContext(Guid? workspaceId = null)
    {
        WorkspaceId = workspaceId;
    }

    public Guid? WorkspaceId { get; private set; }

    public bool IsResolved => WorkspaceId.HasValue;

    public void SetWorkspace(Guid workspaceId) => WorkspaceId = workspaceId;
}
