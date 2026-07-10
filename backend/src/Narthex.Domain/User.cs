using NodaTime;

namespace Narthex.Domain;

/// <summary>
/// A person's account, identified by a personal email used for OTP sign-in (L2-001). A user is global
/// identity, not tenant-scoped; workspace belonging is expressed via <see cref="WorkspaceMembership"/>.
/// The onboarding profile (display name, notification email, timezone) is completed before first use (L2-003).
/// </summary>
public sealed class User
{
    public Guid Id { get; set; }

    /// <summary>Personal email address used to request and receive sign-in OTPs. This is the account key.</summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>Display name, set at onboarding. Null until the profile is completed.</summary>
    public string? DisplayName { get; set; }

    /// <summary>
    /// Personal notification address. Every product email except the work-verification OTP is delivered
    /// here, never to the work address (L2-028). Null until the profile is completed.
    /// </summary>
    public string? NotificationEmail { get; set; }

    /// <summary>IANA timezone, defaulted from the browser at onboarding. Null until the profile is completed.</summary>
    public string? Timezone { get; set; }

    public Instant CreatedOnUtc { get; set; }

    /// <summary>Set when the onboarding profile becomes complete; null marks a user still in onboarding (L2-003 c1).</summary>
    public Instant? OnboardingCompletedOnUtc { get; set; }
}
