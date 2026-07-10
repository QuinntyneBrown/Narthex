using NodaTime;

namespace Narthex.Domain;

/// <summary>
/// A group's invite link. Each group has exactly one active link at a time; rotation issues a new link and
/// immediately, permanently invalidates the previous one (L2-008). Only a hash of the high-entropy token is
/// stored, so the database never holds the bearer secret in plaintext.
/// </summary>
public sealed class InviteLink : ITenantScoped
{
    public Guid Id { get; set; }

    public Guid WorkspaceId { get; set; }

    public Guid GroupId { get; set; }

    /// <summary>Salted hash of the invite token (token carries at least 128 bits of entropy, L2-008 c1).</summary>
    public string TokenHash { get; set; } = string.Empty;

    /// <summary>Exactly one active link per group; rotation flips the previous link to inactive.</summary>
    public bool IsActive { get; set; } = true;

    public Guid CreatedByUserId { get; set; }

    public Instant CreatedOnUtc { get; set; }

    /// <summary>Set when this link is superseded by a rotation; null while active.</summary>
    public Instant? RotatedOnUtc { get; set; }
}
