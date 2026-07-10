using NodaTime;

namespace Narthex.Application.Abstractions;

/// <summary>
/// Expands an RFC 5545 RRULE into the local dates it produces within a window, and validates that a supplied
/// RRULE is syntactically valid and within the supported preset/custom subset (L2-014 c5).
/// </summary>
public interface IRruleExpander
{
    /// <summary>Returns the local dates the recurrence produces from <paramref name="windowStart"/> to <paramref name="windowEnd"/> inclusive.</summary>
    IReadOnlyList<LocalDate> Expand(string rrule, LocalDate windowStart, LocalDate windowEnd);

    /// <summary>Returns true when the RRULE is well-formed and supported.</summary>
    bool IsValid(string rrule);
}
