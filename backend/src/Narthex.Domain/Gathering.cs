using NodaTime;

namespace Narthex.Domain;

/// <summary>
/// A recurring meeting. The DST-critical contract is to store the local wall-clock start time plus the
/// IANA zone and the RRULE — never a UTC time-of-day or a fixed offset — and resolve to UTC per occurrence
/// at materialization (L2-016).
/// </summary>
public sealed class Gathering : ITenantScoped
{
    public Guid Id { get; set; }

    public Guid WorkspaceId { get; set; }

    public Guid GroupId { get; set; }

    /// <summary>Defaults to "Morning Prayer" (decision D5, L2-014 c1).</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>RFC 5545 RRULE describing the recurrence.</summary>
    public string Rrule { get; set; } = string.Empty;

    /// <summary>Local wall-clock start time (e.g. 07:40). Stored as a zone-independent time of day.</summary>
    public LocalTime StartTimeLocal { get; set; }

    public int DurationMinutes { get; set; }

    /// <summary>IANA timezone identifier the local time is interpreted in (e.g. <c>America/Toronto</c>).</summary>
    public string Timezone { get; set; } = string.Empty;

    public LocationType LocationType { get; set; }

    /// <summary>Free-text room or place. Optional.</summary>
    public string? Room { get; set; }

    /// <summary>Meeting URL, required for <see cref="LocationType.Virtual"/> and <see cref="LocationType.Hybrid"/> (L2-014 c3).</summary>
    public string? MeetingUrl { get; set; }

    /// <summary>When false, no new occurrences are materialized for this gathering (L2-015 c4).</summary>
    public bool IsActive { get; set; } = true;
}
