using NodaTime;

namespace Narthex.Domain;

/// <summary>
/// A recorded express consent event captured at onboarding before any profile or workspace data is stored
/// (L2-027). Because participation discloses religious belief, consent is unchecked by default and its text
/// version is retained. Tied to the account, not tenant-scoped.
/// </summary>
public sealed class UserConsent
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    /// <summary>Version identifier of the consent text the user agreed to (L2-027 c3).</summary>
    public string ConsentTextVersion { get; set; } = string.Empty;

    public Instant GrantedOnUtc { get; set; }
}
