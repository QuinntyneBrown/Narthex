using NodaTime;

namespace Narthex.Domain;

/// <summary>
/// A gathering community inside a workspace. In the MVP every group is <c>Unlisted</c> — reachable by
/// invite link only — so visibility is not modeled as a mutable field (decision D6, L2-007 c5).
/// </summary>
public sealed class Group : ITenantScoped
{
    public Guid Id { get; set; }

    public Guid WorkspaceId { get; set; }

    /// <summary>Group name, 1..100 characters (L2-007 c4).</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>IANA timezone, defaulted from the workspace, used as the default for the group's gatherings.</summary>
    public string Timezone { get; set; } = string.Empty;

    public Guid CreatedByUserId { get; set; }

    public Instant CreatedOnUtc { get; set; }
}
