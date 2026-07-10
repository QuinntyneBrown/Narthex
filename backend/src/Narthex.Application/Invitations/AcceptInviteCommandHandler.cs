using MediatR;
using Microsoft.EntityFrameworkCore;
using Narthex.Application.Abstractions;
using Narthex.Application.Groups;
using Narthex.Domain;

namespace Narthex.Application.Invitations;

/// <summary>
/// Admits the caller to the invited group. The invite lookup runs over the tenant-scoped runtime connection, so
/// a token whose group is in another workspace simply is not found — accept is workspace-gated by construction,
/// and a cross-workspace token is indistinguishable from an invalid one (L2-009 c4, L2-025). Joining is
/// idempotent: an existing active member gets the group id with no new row and no audit event; a brand-new or
/// previously-inactive membership becomes an active Member and is audited (L2-009 c2/c5, L2-029).
/// </summary>
public sealed class AcceptInviteCommandHandler
    : IRequestHandler<AcceptInviteCommand, OperationResult<AcceptInviteResult>>
{
    private readonly IAppDbContext _db;
    private readonly ICurrentUser _currentUser;
    private readonly IClock _clock;
    private readonly IInviteTokenGenerator _tokenGenerator;

    public AcceptInviteCommandHandler(
        IAppDbContext db,
        ICurrentUser currentUser,
        IClock clock,
        IInviteTokenGenerator tokenGenerator)
    {
        _db = db;
        _currentUser = currentUser;
        _clock = clock;
        _tokenGenerator = tokenGenerator;
    }

    public async Task<OperationResult<AcceptInviteResult>> Handle(
        AcceptInviteCommand request,
        CancellationToken cancellationToken)
    {
        var userId = _currentUser.UserId;
        if (userId is null)
        {
            return OperationResult<AcceptInviteResult>.NotFound();
        }

        if (string.IsNullOrWhiteSpace(request.Token))
        {
            return OperationResult<AcceptInviteResult>.NotFound();
        }

        var tokenHash = _tokenGenerator.Hash(request.Token);
        var link = await _db.InviteLinks.FirstOrDefaultAsync(
            l => l.IsActive && l.TokenHash == tokenHash, cancellationToken);
        if (link is null)
        {
            return OperationResult<AcceptInviteResult>.NotFound();
        }

        var now = _clock.UtcNow;
        var membership = await _db.GroupMemberships.FirstOrDefaultAsync(
            m => m.GroupId == link.GroupId && m.UserId == userId.Value, cancellationToken);

        if (membership is null)
        {
            _db.GroupMemberships.Add(new GroupMembership
            {
                Id = Guid.NewGuid(),
                GroupId = link.GroupId,
                UserId = userId.Value,
                Role = GroupRole.Member,
                Status = MembershipStatus.Active,
                JoinedOnUtc = now,
            });
            AuditJoin(userId.Value, link.GroupId, now);
            await _db.SaveChangesAsync(cancellationToken);
        }
        else if (membership.Status != MembershipStatus.Active)
        {
            // A previously removed/departed member re-joins via the invite as a Member (L2-009 c2).
            membership.Status = MembershipStatus.Active;
            membership.Role = GroupRole.Member;
            membership.JoinedOnUtc = now;
            AuditJoin(userId.Value, link.GroupId, now);
            await _db.SaveChangesAsync(cancellationToken);
        }

        // Already an active member: idempotent, no write, no duplicate row, no audit (L2-009 c5).
        return OperationResult<AcceptInviteResult>.Success(new AcceptInviteResult(link.GroupId));
    }

    private void AuditJoin(Guid actorAndSubject, Guid groupId, NodaTime.Instant occurredOnUtc) =>
        _db.AuditEvents.Add(new AuditEvent
        {
            Id = Guid.NewGuid(),
            ActorUserId = actorAndSubject,
            SubjectUserId = actorAndSubject,
            GroupId = groupId,
            EventType = AuditEventType.MemberJoined,
            OccurredOnUtc = occurredOnUtc,
        });
}
