using MediatR;
using Microsoft.EntityFrameworkCore;
using Narthex.Application.Abstractions;
using Narthex.Domain;

namespace Narthex.Application.Groups;

/// <summary>
/// Returns the caller's active memberships as group summaries, each with the caller's per-group role and the
/// group's next occurrence (null until the gatherings vertical materializes them). The tenant filter confines
/// every query to the caller's workspace, and we return only groups the caller belongs to — so this can never
/// become a discovery surface.
/// </summary>
public sealed class ListMyGroupsQueryHandler : IRequestHandler<ListMyGroupsQuery, IReadOnlyList<GroupSummary>>
{
    private readonly IAppDbContext _db;
    private readonly ICurrentUser _currentUser;
    private readonly IClock _clock;

    public ListMyGroupsQueryHandler(IAppDbContext db, ICurrentUser currentUser, IClock clock)
    {
        _db = db;
        _currentUser = currentUser;
        _clock = clock;
    }

    public async Task<IReadOnlyList<GroupSummary>> Handle(ListMyGroupsQuery request, CancellationToken cancellationToken)
    {
        var userId = _currentUser.UserId;
        if (userId is null)
        {
            return Array.Empty<GroupSummary>();
        }

        var memberships = await _db.GroupMemberships
            .Where(m => m.UserId == userId.Value && m.Status == MembershipStatus.Active)
            .Select(m => new { m.GroupId, m.Role })
            .ToListAsync(cancellationToken);

        if (memberships.Count == 0)
        {
            return Array.Empty<GroupSummary>();
        }

        var roleByGroup = memberships.ToDictionary(m => m.GroupId, m => m.Role);
        var groupIds = roleByGroup.Keys.ToList();

        var groups = await _db.Groups
            .Where(g => groupIds.Contains(g.Id))
            .ToListAsync(cancellationToken);

        var nextByGroup = await GroupProjections.NextOccurrencesAsync(_db, groupIds, _clock.UtcNow, cancellationToken);

        return groups
            .Select(g => new GroupSummary(
                g.Id,
                g.Name,
                g.Timezone,
                roleByGroup[g.Id].ToString(),
                nextByGroup.TryGetValue(g.Id, out var next) ? next : null))
            .ToList();
    }
}
