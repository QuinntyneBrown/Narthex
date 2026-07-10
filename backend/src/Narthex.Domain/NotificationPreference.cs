namespace Narthex.Domain;

/// <summary>
/// A user's two reminder toggles: T-15 minutes (default on) and T-12 hours (default off) (L2-020 c1).
/// One row per user. Tied to the account, not tenant-scoped.
/// </summary>
public sealed class NotificationPreference
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public bool FifteenMinutesBeforeEnabled { get; set; } = true;

    public bool TwelveHoursBeforeEnabled { get; set; }
}
