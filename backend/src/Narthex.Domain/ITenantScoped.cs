namespace Narthex.Domain;

/// <summary>
/// Marks an entity as belonging to a single workspace (tenant). Every implementor carries a
/// <see cref="WorkspaceId"/> that the persistence layer stamps on write and filters on read, so no
/// entity can silently opt out of tenant isolation (L2-022..026).
/// </summary>
public interface ITenantScoped
{
    Guid WorkspaceId { get; set; }
}
