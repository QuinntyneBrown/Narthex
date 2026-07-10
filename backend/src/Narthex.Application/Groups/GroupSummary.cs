namespace Narthex.Application.Groups;

/// <summary>
/// A group as it appears in the caller's own list and after an update (contract routes 8, 11). <see cref="Role"/>
/// is the caller's role in this group ("Steward" or "Member"), evaluated per membership, not globally (L2-010 c4).
/// </summary>
public sealed record GroupSummary(
    Guid GroupId,
    string Name,
    string Timezone,
    string Role,
    NextOccurrence? NextOccurrence);
