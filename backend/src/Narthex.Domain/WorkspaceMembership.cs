using NodaTime;

namespace Narthex.Domain;

/// <summary>
/// A user's proven belonging to a workspace. The plaintext work address is never stored; only a salted
/// hash is retained, used solely for duplicate prevention and re-verification (L2-006).
/// </summary>
public sealed class WorkspaceMembership : ITenantScoped
{
    public Guid Id { get; set; }

    public Guid WorkspaceId { get; set; }

    public Guid UserId { get; set; }

    /// <summary>Salted hash of the full verified work address. No column, log, or audit record holds the plaintext (L2-006 c1).</summary>
    public string WorkAddressHash { get; set; } = string.Empty;

    public Instant VerifiedOnUtc { get; set; }
}
