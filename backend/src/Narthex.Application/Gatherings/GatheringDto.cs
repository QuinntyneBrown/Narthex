namespace Narthex.Application.Gatherings;

/// <summary>
/// The created gathering as returned to the caller (route 19). <see cref="StartTimeLocal"/> is the local
/// wall-clock time as <c>HH:mm</c> and <see cref="Timezone"/> the IANA zone — never a UTC time-of-day
/// (L2-014 c2). <see cref="OccurrenceCount"/> reflects the occurrences materialized inline so the schedule is
/// visible immediately (L2-015 c3).
/// </summary>
public sealed record GatheringDto(
    Guid GatheringId,
    Guid GroupId,
    string Title,
    string StartTimeLocal,
    string Timezone,
    int DurationMinutes,
    string LocationType,
    string? Room,
    string? MeetingUrl,
    int OccurrenceCount);
