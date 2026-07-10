using MediatR;
using Microsoft.EntityFrameworkCore;
using Narthex.Application.Abstractions;
using Narthex.Application.Groups;
using Narthex.Domain;

namespace Narthex.Application.Memberships;

/// <summary>
/// Lists active members with their role, join date, and a per-caller <c>isSelf</c> flag. Access is gated on the
/// caller's own active membership: a non-member is NotFound (L2-035). Display names come from the global Users
/// table (not tenant-scoped); no email or work address is read. Stewards are listed first, then by join order.
/// </summary>
public sealed class ListMembersQueryHandler
    : IRequestHandler<ListMembersQuery, OperationResult<IReadOnlyList<Member>>>
{
    private readonly IAppDbContext _db;
    private readonly ICurrentUser _currentUser;

    public ListMembersQueryHandler(IAppDbContext db, ICurrentUser currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }

    public async Task<OperationResult<IReadOnlyList<Member>>> Handle(
        ListMembersQuery request,
        CancellationToken cancellationToken)
    {
        var callerId = _currentUser.UserId;
        if (callerId is null)
        {
            return OperationResult<IReadOnlyList<Member>>.NotFound();
        }

        var isMember = await _db.GroupMemberships.AnyAsync(
            m => m.GroupId == request.GroupId && m.UserId == callerId.Value && m.Status == MembershipStatus.Active,
            cancellationToken);
        if (!isMember)
        {
            return OperationResult<IReadOnlyList<Member>>.NotFound();
        }

        var memberships = await _db.GroupMemberships
            .Where(m => m.GroupId == request.GroupId && m.Status == MembershipStatus.Active)
            .Select(m => new { m.UserId, m.Role, m.JoinedOnUtc })
            .ToListAsync(cancellationToken);

        var userIds = memberships.Select(m => m.UserId).ToList();
        var displayNames = await _db.Users
            .Where(u => userIds.Contains(u.Id))
            .Select(u => new { u.Id, u.DisplayName })
            .ToDictionaryAsync(u => u.Id, u => u.DisplayName, cancellationToken);

        var members = memberships
            .OrderByDescending(m => m.Role == GroupRole.Steward)
            .ThenBy(m => m.JoinedOnUtc)
            .Select(m => new Member(
                m.UserId,
                displayNames.TryGetValue(m.UserId, out var name) ? name ?? string.Empty : string.Empty,
                m.Role.ToString(),
                m.JoinedOnUtc.ToDateTimeOffset(),
                m.UserId == callerId.Value))
            .ToList();

        return OperationResult<IReadOnlyList<Member>>.Success(members);
    }
}
