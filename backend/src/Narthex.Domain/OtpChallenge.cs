using NodaTime;

namespace Narthex.Domain;

/// <summary>
/// A single one-time-passcode challenge, shared by the personal sign-in and work-verification flows. Only
/// salted hashes of the destination address and the code are stored; expiry, single-use, attempt counting,
/// and lockout implement the abuse-hardening rules (L2-033). Not tenant-scoped: a challenge exists before
/// any workspace context does.
/// </summary>
public sealed class OtpChallenge
{
    public Guid Id { get; set; }

    public OtpPurpose Purpose { get; set; }

    /// <summary>Salted hash of the address the code was sent to. The plaintext (especially a work address) is never stored (L2-006).</summary>
    public string DestinationHash { get; set; } = string.Empty;

    /// <summary>Salted hash of the issued code.</summary>
    public string CodeHash { get; set; } = string.Empty;

    public Instant CreatedOnUtc { get; set; }

    /// <summary>The code no longer validates after this instant (10 minutes after issue, L2-033 c1).</summary>
    public Instant ExpiresOnUtc { get; set; }

    /// <summary>Consecutive failed attempts; 5 failures lock validation (L2-033 c3).</summary>
    public int AttemptCount { get; set; }

    /// <summary>Set the first time the code validates successfully; a consumed code cannot be reused (L2-033 c2).</summary>
    public Instant? ConsumedOnUtc { get; set; }

    /// <summary>When set and in the future, validation for this challenge is locked (L2-033 c3).</summary>
    public Instant? LockedUntilUtc { get; set; }

    /// <summary>The existing user this sign-in challenge belongs to, when known; null for work verification or unknown addresses.</summary>
    public Guid? UserId { get; set; }
}
