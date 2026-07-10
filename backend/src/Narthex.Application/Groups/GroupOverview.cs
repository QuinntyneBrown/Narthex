namespace Narthex.Application.Groups;

/// <summary>
/// The minimal group overview (contract route 10): the summary fields flattened, plus the attending count for
/// the next occurrence and the most recent cancellation. Both the count and the cancellation may legitimately be
/// empty until the gatherings/RSVP verticals produce data.
/// </summary>
public sealed record GroupOverview(
    Guid GroupId,
    string Name,
    string Timezone,
    string Role,
    NextOccurrence? NextOccurrence,
    int AttendingCount,
    RecentCancellation? RecentCancellation);
