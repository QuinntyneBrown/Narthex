namespace Narthex.Application.Abstractions;

/// <summary>
/// The per-request workspace identity, populated exclusively from the validated access token's
/// <c>workspace_id</c> claim — never from a header, route, query string, or body (L2-022). The persistence
/// layer reads this to drive the EF global query filter and to stamp WorkspaceId on writes.
/// </summary>
public interface ITenantContext
{
    /// <summary>The resolved workspace id, or null when the request carries no workspace claim.</summary>
    Guid? WorkspaceId { get; }

    /// <summary>True once a workspace has been resolved for this request.</summary>
    bool IsResolved { get; }

    /// <summary>
    /// Sets the workspace for the current request. Called once, by the tenant middleware, from the validated
    /// token only. Throws if a different workspace has already been set for this request.
    /// </summary>
    void SetWorkspace(Guid workspaceId);
}
