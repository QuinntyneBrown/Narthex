namespace Narthex.Application.Gatherings;

/// <summary>
/// The recurrence choices offered when authoring a gathering (L2-014). Each maps to an RFC 5545 RRULE:
/// the first three are fixed weekly patterns; <see cref="Custom"/> carries a caller-supplied RRULE that is
/// validated against the supported subset.
/// </summary>
public enum RecurrencePreset
{
    /// <summary>Every weekday: <c>FREQ=WEEKLY;BYDAY=MO,TU,WE,TH,FR</c>.</summary>
    Weekdays = 0,

    /// <summary>Mondays, Wednesdays, and Fridays: <c>FREQ=WEEKLY;BYDAY=MO,WE,FR</c>.</summary>
    MonWedFri = 1,

    /// <summary>Weekly on the chosen day(s), supplied via <c>byDay</c>.</summary>
    WeeklyOn = 2,

    /// <summary>A validated custom RRULE.</summary>
    Custom = 3,
}
