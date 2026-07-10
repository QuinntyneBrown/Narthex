using NodaTime;

namespace Narthex.Application.Gatherings;

/// <summary>
/// Turns a recurrence preset into the RRULE pattern that is persisted, and composes the stored recurrence
/// string. The stored form is <c>DTSTART:yyyyMMdd\nRRULE:...</c> with a <b>date-only, zone-less</b> anchor:
/// the DTSTART is the gathering's first date, which keeps the rolling materialization window from ever
/// backfilling occurrences before it and keeps INTERVAL&gt;1 rules anchored stably across job runs. Time and
/// zone live on the gathering itself and are applied by NodaTime per occurrence (L2-014, L2-016).
/// </summary>
public static class GatheringRecurrenceFactory
{
    public static string BuildPattern(RecurrencePreset preset, string? byDay, string? customRrule) => preset switch
    {
        RecurrencePreset.Weekdays => "FREQ=WEEKLY;BYDAY=MO,TU,WE,TH,FR",
        RecurrencePreset.MonWedFri => "FREQ=WEEKLY;BYDAY=MO,WE,FR",
        RecurrencePreset.WeeklyOn => $"FREQ=WEEKLY;BYDAY={NormalizeByDay(byDay)}",
        RecurrencePreset.Custom => NormalizeCustom(customRrule),
        _ => throw new ArgumentOutOfRangeException(nameof(preset), preset, "Unknown recurrence preset."),
    };

    public static string ComposeRecurrence(string pattern, LocalDate firstDate)
    {
        var anchor = $"{firstDate.Year:D4}{firstDate.Month:D2}{firstDate.Day:D2}";
        return $"DTSTART:{anchor}\nRRULE:{pattern}";
    }

    private static string NormalizeByDay(string? byDay) =>
        (byDay ?? string.Empty).Replace(" ", string.Empty, StringComparison.Ordinal).ToUpperInvariant();

    private static string NormalizeCustom(string? customRrule)
    {
        var value = (customRrule ?? string.Empty).Trim();
        if (value.StartsWith("RRULE:", StringComparison.OrdinalIgnoreCase))
        {
            value = value["RRULE:".Length..].Trim();
        }

        return value;
    }
}
