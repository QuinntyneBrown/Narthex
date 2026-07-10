using System.Globalization;
using Ical.Net;
using Ical.Net.CalendarComponents;
using Ical.Net.DataTypes;
using Narthex.Application.Abstractions;
using NodaTime;

namespace Narthex.Infrastructure.Recurrence;

/// <summary>
/// Expands an RFC 5545 recurrence into the local dates it produces, backed by Ical.Net. Ical.Net is fed a
/// <b>zone-less, date-only</b> anchor and pattern and its output is read purely as local calendar dates — it
/// is never allowed to run its own timezone engine and never produces UTC instants. NodaTime alone resolves
/// those dates to instants at materialization (L2-016), so Ical.Net cannot become a second opinion at the DST
/// edges that matter.
///
/// The input string is the gathering's stored recurrence: an optional <c>DTSTART:yyyyMMdd</c> line (the stable
/// anchor / first date, so a rolling window never backfills before it and INTERVAL&gt;1 rules stay stable
/// across job runs) followed by an <c>RRULE:</c> line. A bare RRULE with no DTSTART is accepted too and
/// anchored at the window start.
/// </summary>
public sealed class RruleExpander : IRruleExpander
{
    public IReadOnlyList<LocalDate> Expand(string rrule, LocalDate windowStart, LocalDate windowEnd)
    {
        if (windowEnd < windowStart || string.IsNullOrWhiteSpace(rrule))
        {
            return Array.Empty<LocalDate>();
        }

        var pattern = ExtractPattern(rrule);
        if (pattern is null)
        {
            return Array.Empty<LocalDate>();
        }

        var anchor = ExtractAnchor(rrule) ?? windowStart;

        var calendarEvent = new CalendarEvent
        {
            // Date-only, floating (no TzId): Ical.Net stays a pure calendar calculator.
            Start = new CalDateTime(anchor.Year, anchor.Month, anchor.Day),
        };
        calendarEvent.RecurrenceRules.Add(new RecurrencePattern(pattern));

        // Two Ical.Net behaviours are compensated here so its output maps cleanly onto our semantics:
        //  - GetOccurrences treats the start boundary as exclusive, so an occurrence landing exactly on
        //    windowStart is dropped — search from a day earlier and clip by date ourselves.
        //  - It force-includes the DTSTART instance even when off-pattern (e.g. a Monday first date for a
        //    "weekly on Wednesday" rule), so we drop any date whose weekday is not in the rule's BYDAY set.
        var searchStart = new DateTime(windowStart.Year, windowStart.Month, windowStart.Day, 0, 0, 0, DateTimeKind.Unspecified).AddDays(-1);
        var searchEnd = new DateTime(windowEnd.Year, windowEnd.Month, windowEnd.Day, 0, 0, 0, DateTimeKind.Unspecified).AddDays(1);
        var allowedDays = ParseByDay(pattern);

        var dates = new SortedSet<LocalDate>();
        foreach (var occurrence in calendarEvent.GetOccurrences(searchStart, searchEnd))
        {
            var value = occurrence.Period.StartTime.Value;
            var date = new LocalDate(value.Year, value.Month, value.Day);
            if (date < windowStart || date > windowEnd)
            {
                continue;
            }

            if (allowedDays.Count > 0 && !allowedDays.Contains(date.DayOfWeek))
            {
                continue;
            }

            dates.Add(date);
        }

        return dates.ToList();
    }

    public bool IsValid(string rrule)
    {
        var pattern = ExtractPattern(rrule);
        if (pattern is null)
        {
            return false;
        }

        try
        {
            var parsed = new RecurrencePattern(pattern);

            // MVP supported subset: daily or weekly cadences only (morning-prayer rhythms). Monthly/yearly and
            // sub-daily frequencies are rejected as unsupported (L2-014 c5).
            return parsed.Frequency is FrequencyType.Daily or FrequencyType.Weekly;
        }
        catch (Exception exception) when (exception is FormatException or ArgumentException)
        {
            return false;
        }
    }

    /// <summary>Parses the weekdays named by a rule's <c>BYDAY</c> part; empty when the rule has no BYDAY.</summary>
    private static HashSet<IsoDayOfWeek> ParseByDay(string pattern)
    {
        var days = new HashSet<IsoDayOfWeek>();
        foreach (var part in pattern.Split(';'))
        {
            if (!part.StartsWith("BYDAY=", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            foreach (var token in part["BYDAY=".Length..]
                         .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            {
                // Tokens may carry an ordinal prefix (e.g. "2MO"); the trailing two letters are the weekday.
                var code = new string(token.Where(char.IsLetter).ToArray()).ToUpperInvariant();
                var day = code switch
                {
                    "MO" => IsoDayOfWeek.Monday,
                    "TU" => IsoDayOfWeek.Tuesday,
                    "WE" => IsoDayOfWeek.Wednesday,
                    "TH" => IsoDayOfWeek.Thursday,
                    "FR" => IsoDayOfWeek.Friday,
                    "SA" => IsoDayOfWeek.Saturday,
                    "SU" => IsoDayOfWeek.Sunday,
                    _ => (IsoDayOfWeek?)null,
                };

                if (day is not null)
                {
                    days.Add(day.Value);
                }
            }
        }

        return days;
    }

    /// <summary>Pulls the RRULE pattern out of a bare pattern, an <c>RRULE:</c> line, or a DTSTART+RRULE blob.</summary>
    private static string? ExtractPattern(string recurrence)
    {
        if (string.IsNullOrWhiteSpace(recurrence))
        {
            return null;
        }

        foreach (var rawLine in recurrence.Split('\n', '\r'))
        {
            var line = rawLine.Trim();
            if (line.Length == 0)
            {
                continue;
            }

            if (line.StartsWith("RRULE:", StringComparison.OrdinalIgnoreCase))
            {
                return line["RRULE:".Length..].Trim();
            }

            if (line.StartsWith("DTSTART", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            // A bare pattern line (e.g. "FREQ=WEEKLY;BYDAY=MO").
            if (line.Contains("FREQ=", StringComparison.OrdinalIgnoreCase))
            {
                return line;
            }
        }

        return null;
    }

    /// <summary>Reads the <c>DTSTART</c> anchor date if present; tolerates a date-only or date-time value.</summary>
    private static LocalDate? ExtractAnchor(string recurrence)
    {
        foreach (var rawLine in recurrence.Split('\n', '\r'))
        {
            var line = rawLine.Trim();
            if (!line.StartsWith("DTSTART", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            var value = line[(line.LastIndexOf(':') + 1)..].Trim();
            if (value.Length >= 8
                && int.TryParse(value.AsSpan(0, 4), NumberStyles.None, CultureInfo.InvariantCulture, out var year)
                && int.TryParse(value.AsSpan(4, 2), NumberStyles.None, CultureInfo.InvariantCulture, out var month)
                && int.TryParse(value.AsSpan(6, 2), NumberStyles.None, CultureInfo.InvariantCulture, out var day))
            {
                try
                {
                    return new LocalDate(year, month, day);
                }
                catch (ArgumentOutOfRangeException)
                {
                    return null;
                }
            }
        }

        return null;
    }
}
