using Narthex.Application.Abstractions;
using NodaTime;
using NodaTime.TimeZones;

namespace Narthex.Infrastructure.Time;

/// <summary>
/// Resolves a local wall-clock date+time in an IANA zone to a UTC <see cref="Instant"/> using NodaTime as the
/// sole DST authority (L2-016). The <see cref="Resolvers.LenientResolver"/> encodes the two MVP decisions
/// exactly: a skipped local time (spring-forward gap) is shifted forward by the length of the gap, so 02:30
/// becomes 03:30 (decision D1); an ambiguous local time (fall-back repeat) resolves to the earlier of the two
/// instants (decision D2).
/// </summary>
public sealed class NodaOccurrenceTimeResolver : IOccurrenceTimeResolver
{
    public Instant ResolveToUtc(LocalDate localDate, LocalTime localTime, string ianaZoneId)
    {
        var zone = DateTimeZoneProviders.Tzdb[ianaZoneId];
        var local = localDate + localTime;
        return zone.ResolveLocal(local, Resolvers.LenientResolver).ToInstant();
    }
}
