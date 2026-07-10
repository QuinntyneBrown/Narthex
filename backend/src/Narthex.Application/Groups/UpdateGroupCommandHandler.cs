using MediatR;
using Microsoft.EntityFrameworkCore;
using Narthex.Application.Abstractions;
using Narthex.Domain;

namespace Narthex.Application.Groups;

/// <summary>
/// Applies a name/timezone change, enforcing the Steward role server-side (L2-010 c3): a non-member is NotFound
/// (leaks nothing about the group), an active Member is Forbidden, only a Steward proceeds. WorkspaceId is never
/// touched — the interceptor freezes it on update.
/// </summary>
public sealed class UpdateGroupCommandHandler
    : IRequestHandler<UpdateGroupCommand, OperationResult<GroupSummary>>
{
    private readonly IAppDbContext _db;
    private readonly ICurrentUser _currentUser;
    private readonly IClock _clock;

    public UpdateGroupCommandHandler(IAppDbContext db, ICurrentUser currentUser, IClock clock)
    {
        _db = db;
        _currentUser = currentUser;
        _clock = clock;
    }

    public async Task<OperationResult<GroupSummary>> Handle(
        UpdateGroupCommand request,
        CancellationToken cancellationToken)
    {
        var userId = _currentUser.UserId;
        if (userId is null)
        {
            return OperationResult<GroupSummary>.NotFound();
        }

        var membership = await _db.GroupMemberships.FirstOrDefaultAsync(
            m => m.GroupId == request.GroupId && m.UserId == userId.Value && m.Status == MembershipStatus.Active,
            cancellationToken);
        if (membership is null)
        {
            return OperationResult<GroupSummary>.NotFound();
        }

        if (membership.Role != GroupRole.Steward)
        {
            return OperationResult<GroupSummary>.Forbidden();
        }

        var group = await _db.Groups.FirstOrDefaultAsync(g => g.Id == request.GroupId, cancellationToken);
        if (group is null)
        {
            return OperationResult<GroupSummary>.NotFound();
        }

        group.Name = request.Name.Trim();
        group.Timezone = request.Timezone;
        await _db.SaveChangesAsync(cancellationToken);

        var nextByGroup = await GroupProjections.NextOccurrencesAsync(
            _db, new[] { group.Id }, _clock.UtcNow, cancellationToken);
        nextByGroup.TryGetValue(group.Id, out var next);

        var summary = new GroupSummary(group.Id, group.Name, group.Timezone, membership.Role.ToString(), next);
        return OperationResult<GroupSummary>.Success(summary);
    }
}
