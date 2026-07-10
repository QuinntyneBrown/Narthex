namespace Narthex.Domain;

/// <summary>
/// The two reminder windows a member can toggle: T-15 minutes (default on) and T-12 hours (default off) (L2-020).
/// </summary>
public enum ReminderKind
{
    FifteenMinutesBefore = 0,
    TwelveHoursBefore = 1,
}
