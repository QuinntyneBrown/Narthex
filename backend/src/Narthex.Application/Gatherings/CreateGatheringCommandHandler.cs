using MediatR;
using Microsoft.EntityFrameworkCore;
using Narthex.Application.Abstractions;
using Narthex.Application.Occurrences;
using Narthex.Domain;

namespace Narthex.Application.Gatherings;

/// <summary>
/// Handles gathering creation (route 19). Enforces Steward-only access server-side (L2-014 c6, L2-032): a
/// caller who is not an active member of the group is treated as if the group does not exist (non-leaky 404,
/// L2-035); an active member who is not a Steward gets an authorization error (403). On success it stores the
/// gathering with its RRULE, local start time and IANA zone (never a UTC time-of-day, L2-014 c2) and inline-
/// materializes its occurrences so the schedule is visible immediately (L2-015 c3).
/// </summary>
public sealed class CreateGatheringCommandHandler : IRequestHandler<CreateGatheringCommand, GatheringDto>
{
    private const string DefaultTitle = "Morning Prayer";

    private readonly IAppDbContext _db;
    private readonly ICurrentUser _currentUser;
    private readonly OccurrenceMaterializer _materializer;

    public CreateGatheringCommandHandler(
        IAppDbContext db,
        ICurrentUser currentUser,
        OccurrenceMaterializer materializer)
    {
        _db = db;
        _currentUser = currentUser;
        _materializer = materializer;
    }

    public async Task<GatheringDto> Handle(CreateGatheringCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUser.UserId ?? throw new GatheringGroupNotFoundException();

        var membership = await _db.GroupMemberships.FirstOrDefaultAsync(
            m => m.GroupId == request.GroupId && m.UserId == userId && m.Status == MembershipStatus.Active,
            cancellationToken);

        if (membership is null)
        {
            throw new GatheringGroupNotFoundException();
        }

        if (membership.Role != GroupRole.Steward)
        {
            throw new StewardRoleRequiredException();
        }

        var group = await _db.Groups.FirstOrDefaultAsync(g => g.Id == request.GroupId, cancellationToken)
            ?? throw new GatheringGroupNotFoundException();

        // Validation has already run in the pipeline, so these parses succeed.
        _ = GatheringInputParser.TryParsePreset(request.RecurrencePreset, out var preset);
        _ = GatheringInputParser.TryParseLocationType(request.LocationType, out var locationType);
        _ = GatheringInputParser.TryParseDate(request.FirstDate, out var firstDate);
        _ = GatheringInputParser.TryParseTime(request.StartTimeLocal, out var startTime);

        var timezone = string.IsNullOrWhiteSpace(request.Timezone) ? group.Timezone : request.Timezone.Trim();
        var title = string.IsNullOrWhiteSpace(request.Title) ? DefaultTitle : request.Title.Trim();
        var pattern = GatheringRecurrenceFactory.BuildPattern(preset, request.ByDay, request.Rrule);
        var recurrence = GatheringRecurrenceFactory.ComposeRecurrence(pattern, firstDate);

        // WorkspaceId is left for the tenant interceptor to stamp — never set in a handler.
        var gathering = new Gathering
        {
            Id = Guid.NewGuid(),
            GroupId = request.GroupId,
            Title = title,
            Rrule = recurrence,
            StartTimeLocal = startTime,
            DurationMinutes = request.DurationMinutes,
            Timezone = timezone,
            LocationType = locationType,
            Room = NullIfBlank(request.Room),
            MeetingUrl = NullIfBlank(request.MeetingUrl),
            IsActive = true,
        };

        _db.Gatherings.Add(gathering);
        await _db.SaveChangesAsync(cancellationToken);

        var result = await _materializer.MaterializeAsync(_db, gathering, cancellationToken);

        return new GatheringDto(
            gathering.Id,
            gathering.GroupId,
            title,
            $"{startTime.Hour:D2}:{startTime.Minute:D2}",
            timezone,
            gathering.DurationMinutes,
            locationType.ToString(),
            gathering.Room,
            gathering.MeetingUrl,
            result.Added);
    }

    private static string? NullIfBlank(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
