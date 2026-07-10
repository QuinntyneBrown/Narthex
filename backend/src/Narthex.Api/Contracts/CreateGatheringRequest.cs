namespace Narthex.Api.Contracts;

/// <summary>
/// Request body for POST /api/groups/{groupId}/gatherings (route 19). Every field is carried as a string (or a
/// plain int) so malformed values surface as 400 validation errors through the pipeline rather than as
/// model-binding failures. Frozen shape per docs/api-contract.md.
/// </summary>
public sealed record CreateGatheringRequest(
    string? Title,
    string? RecurrencePreset,
    string? ByDay,
    string? Rrule,
    string? FirstDate,
    string? StartTimeLocal,
    string? Timezone,
    int DurationMinutes,
    string? LocationType,
    string? Room,
    string? MeetingUrl);
