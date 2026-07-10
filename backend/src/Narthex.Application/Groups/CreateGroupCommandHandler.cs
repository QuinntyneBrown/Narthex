using MediatR;
using Narthex.Application.Abstractions;
using Narthex.Application.Invitations;
using Narthex.Domain;

namespace Narthex.Application.Groups;

/// <summary>
/// Creates the group, makes the creator its Steward with an active membership, and issues the group's single
/// active invite link — atomically in one save. WorkspaceId is stamped by the tenancy interceptor, never set
/// here (L2-023). Only the invite token's hash is persisted; the raw token is returned once, inside the URL.
/// </summary>
public sealed class CreateGroupCommandHandler : IRequestHandler<CreateGroupCommand, GroupCreated>
{
    private readonly IAppDbContext _db;
    private readonly ICurrentUser _currentUser;
    private readonly IClock _clock;
    private readonly IInviteTokenGenerator _tokenGenerator;
    private readonly IInviteUrlFactory _urlFactory;

    public CreateGroupCommandHandler(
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

    public async Task<GroupCreated> Handle(CreateGroupCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUser.UserId
            ?? throw new InvalidOperationException("Group creation requires an authenticated user.");
        var now = _clock.UtcNow;

        var group = new Group
        {
            Id = Guid.NewGuid(),
            Name = request.Name.Trim(),
            Timezone = request.Timezone,
            CreatedByUserId = userId,
            CreatedOnUtc = now,
        };
        _db.Groups.Add(group);

        _db.GroupMemberships.Add(new GroupMembership
        {
            Id = Guid.NewGuid(),
            GroupId = group.Id,
            UserId = userId,
            Role = GroupRole.Steward,
            Status = MembershipStatus.Active,
            JoinedOnUtc = now,
        });

        var token = _tokenGenerator.Generate();
        _db.InviteLinks.Add(new InviteLink
        {
            Id = Guid.NewGuid(),
            GroupId = group.Id,
            TokenHash = _tokenGenerator.Hash(token),
            IsActive = true,
            CreatedByUserId = userId,
            CreatedOnUtc = now,
        });

        // TODO(gatherings-vertical): when CreateGatheringCommand exists, compose the optional first gathering here
        // so creation + scheduling complete in one flow (L2-007 c2). This vertical intentionally ignores it.

        await _db.SaveChangesAsync(cancellationToken);

        return new GroupCreated(group.Id, group.Name, group.Timezone, _urlFactory.Create(token), FirstGathering: null);
    }
}
