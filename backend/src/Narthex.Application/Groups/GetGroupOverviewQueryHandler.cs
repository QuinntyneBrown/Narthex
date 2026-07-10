using MediatR;
using Microsoft.EntityFrameworkCore;
using Narthex.Application.Abstractions;
using Narthex.Domain;

namespace Narthex.Application.Groups;

/// <summary>
/// Builds the overview for a caller who is an active member of the group. Membership is the access gate: a
/// non-member (or a cross-workspace / nonexistent id, both invisible under the tenant filter) is reported as
/// NotFound, indistinguishable from a bad id (L2-035). Attending count and recent cancellation come from the
/// gatherings/RSVP data and are legitimately empty until those verticals produce it.
/// </summary>
public sealed class GetGroupOverviewQueryHandler
    : IRequestHandler<GetGroupOverviewQuery, OperationResult<GroupOverview>>
{
    private readonly IAppDbContext _db;
    private readonly ICurrentUser _currentUser;
    private readonly IClock _clock;

    public GetGroupOverviewQueryHandler(IAppDbContext db, ICurrentUser currentUser, IClock clock)
    {
        _db = db;
        _currentUser = currentUser;
        _clock = clock;
    }

    public async Task<OperationResult<GroupOverview>> Handle(
        GetGroupOverviewQuery request,
        CancellationToken cancellationToken)
    {
        var userId = _currentUser.UserId;
        if (userId is null)
        {
            return OperationResult<GroupOverview>.NotFound();
        }

        var membership = await _db.GroupMemberships.FirstOrDefaultAsync(
            m => m.GroupId == request.GroupId && m.UserId == userId.Value && m.Status == MembershipStatus.Active,
            cancellationToken);
        if (membership is null)
        {
            return OperationResult<GroupOverview>.NotFound();
        }

        var group = await _db.Groups.FirstOrDefaultAsync(g => g.Id == request.GroupId, cancellationToken);
        if (group is null)
        {
            return OperationResult<GroupOverview>.NotFound();
        }

        var nextByGroup = await GroupProjections.NextOccurrencesAsync(
            _db, new[] { group.Id }, _clock.UtcNow, cancellationToken);
        nextByGroup.TryGetValue(group.Id, out var next);

        var attendingCount = await GroupProjections.AttendingCountAsync(_db, next?.OccurrenceId, cancellationToken);
        var recentCancellation = await GroupProjections.RecentCancellationAsync(_db, group.Id, cancellationToken);

        var overview = new GroupOverview(
            group.Id,
            group.Name,
            group.Timezone,
            membership.Role.ToString(),
            next,
            attendingCount,
            recentCancellation);

        return OperationResult<GroupOverview>.Success(overview);
    }
}
