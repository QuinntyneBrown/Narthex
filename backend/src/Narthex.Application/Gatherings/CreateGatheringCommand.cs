using MediatR;

namespace Narthex.Application.Gatherings;

/// <summary>
/// Creates a recurring gathering in a group (route 19, Steward-only). Fields are carried as strings exactly as
/// they arrive so the validator can reject malformed input as a 400 rather than failing model binding; the
/// handler re-parses once validation has passed. <see cref="GroupId"/> comes from the route, not the body.
/// </summary>
public sealed record CreateGatheringCommand : IRequest<GatheringDto>
{
    public Guid GroupId { get; init; }

    public string? Title { get; init; }

    public string RecurrencePreset { get; init; } = string.Empty;

    public string? ByDay { get; init; }

    public string? Rrule { get; init; }

    public string FirstDate { get; init; } = string.Empty;

    public string StartTimeLocal { get; init; } = string.Empty;

    public string? Timezone { get; init; }

    public int DurationMinutes { get; init; }

    public string LocationType { get; init; } = string.Empty;

    public string? Room { get; init; }

    public string? MeetingUrl { get; init; }
}
