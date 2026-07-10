using MediatR;
using Microsoft.EntityFrameworkCore;
using Narthex.Application.Abstractions;
using Narthex.Application.Groups;
using Narthex.Domain;

namespace Narthex.Application.Invitations;

/// <summary>
/// Rotates the group's single active invite link, enforcing the Steward role server-side (L2-008 c4). The new
/// high-entropy token's hash replaces the active link's hash in place, so the previous token stops matching the
/// instant this saves — immediate, permanent invalidation (L2-008 c2) with no stale hash left behind — while
/// the group still has exactly one active link (no unique-index race, no explicit transaction). The rotation is
/// recorded as an authority audit event (L2-029). Only the hash is stored; the raw token leaves via the URL.
/// </summary>
public sealed class RotateInviteCommandHandler
    : IRequestHandler<RotateInviteCommand, OperationResult<InviteUrl>>
{
    private readonly IAppDbContext _db;
    private readonly ICurrentUser _currentUser;
    private readonly IClock _clock;
    private readonly IInviteTokenGenerator _tokenGenerator;
    private readonly IInviteUrlFactory _urlFactory;

    public RotateInviteCommandHandler(
        IAppDbContext db,
        ICurrentUser currentUser,
        IClock clock,
        IInviteTokenGenerator tokenGenerator,
        IInviteUrlFactory urlFactory)
    {
        _db = db;
        _currentUser = currentUser;
        _clock = clock;
        _tokenGenerator = tokenGenerator;
        _urlFactory = urlFactory;
    }

    public async Task<OperationResult<InviteUrl>> Handle(
        RotateInviteCommand request,
        CancellationToken cancellationToken)
    {
        var userId = _currentUser.UserId;
        if (userId is null)
        {
            return OperationResult<InviteUrl>.NotFound();
        }

        var membership = await _db.GroupMemberships.FirstOrDefaultAsync(
            m => m.GroupId == request.GroupId && m.UserId == userId.Value && m.Status == MembershipStatus.Active,
            cancellationToken);
        if (membership is null)
        {
            return OperationResult<InviteUrl>.NotFound();
        }

        if (membership.Role != GroupRole.Steward)
        {
            return OperationResult<InviteUrl>.Forbidden();
        }

        var now = _clock.UtcNow;
        var token = _tokenGenerator.Generate();
        var tokenHash = _tokenGenerator.Hash(token);

        var activeLink = await _db.InviteLinks.FirstOrDefaultAsync(
            l => l.GroupId == request.GroupId && l.IsActive, cancellationToken);
        if (activeLink is null)
        {
            _db.InviteLinks.Add(new InviteLink
            {
                Id = Guid.NewGuid(),
                GroupId = request.GroupId,
                TokenHash = tokenHash,
                IsActive = true,
                CreatedByUserId = userId.Value,
                CreatedOnUtc = now,
            });
        }
        else
        {
            activeLink.TokenHash = tokenHash;
            activeLink.CreatedByUserId = userId.Value;
            activeLink.CreatedOnUtc = now;
        }

        _db.AuditEvents.Add(new AuditEvent
        {
            Id = Guid.NewGuid(),
            ActorUserId = userId.Value,
            GroupId = request.GroupId,
            EventType = AuditEventType.InviteRotated,
            OccurredOnUtc = now,
        });

        await _db.SaveChangesAsync(cancellationToken);

        return OperationResult<InviteUrl>.Success(new InviteUrl(_urlFactory.Create(token)));
    }
}
