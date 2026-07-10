using MediatR;
using Microsoft.EntityFrameworkCore;
using Narthex.Application.Abstractions;
using Narthex.Application.Common.Exceptions;

namespace Narthex.Application.Account;

public sealed class GetUserProfileQueryHandler : IRequestHandler<GetUserProfileQuery, UserProfileDto>
{
    private readonly IAppDbContext _dbContext;
    private readonly ICurrentUser _currentUser;

    public GetUserProfileQueryHandler(IAppDbContext dbContext, ICurrentUser currentUser)
    {
        _dbContext = dbContext;
        _currentUser = currentUser;
    }

    public async Task<UserProfileDto> Handle(GetUserProfileQuery request, CancellationToken cancellationToken)
    {
        var userId = _currentUser.UserId ?? throw new UnauthorizedRequestException();
        var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Id == userId, cancellationToken)
            ?? throw new UnauthorizedRequestException();

        string? workspaceDomain = null;
        DateTimeOffset? verifiedOnUtc = null;

        // WorkspaceMembership is tenant-scoped; it resolves only when the token carries workspace_id (verified).
        var membership = await _dbContext.WorkspaceMemberships
            .FirstOrDefaultAsync(m => m.UserId == userId, cancellationToken);
        if (membership is not null)
        {
            var workspace = await _dbContext.Workspaces
                .FirstOrDefaultAsync(w => w.Id == membership.WorkspaceId, cancellationToken);
            workspaceDomain = workspace?.EmailDomain;
            verifiedOnUtc = membership.VerifiedOnUtc.ToDateTimeOffset();
        }

        return new UserProfileDto(user.DisplayName, user.NotificationEmail, user.Timezone, workspaceDomain, verifiedOnUtc);
    }
}
