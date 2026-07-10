using NodaTime;

namespace Narthex.Application.Abstractions;

/// <summary>
/// Resolves a local wall-clock date and time in an IANA zone to a UTC <see cref="Instant"/>, applying the
/// DST rules: nonexistent local times shift forward by the gap length (decision D1), ambiguous local times
/// resolve to the earlier instant (decision D2) (L2-016).
/// </summary>
public interface IOccurrenceTimeResolver
{
    Instant ResolveToUtc(LocalDate localDate, LocalTime localTime, string ianaZoneId);
}
