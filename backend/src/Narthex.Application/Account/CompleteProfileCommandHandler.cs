using MediatR;
using Microsoft.EntityFrameworkCore;
using Narthex.Application.Abstractions;
using Narthex.Application.Auth;
using Narthex.Application.Common.Exceptions;
using Narthex.Domain;

namespace Narthex.Application.Account;

/// <summary>
/// Persists the onboarding profile, records the consent event with its text version and timestamp (L2-027 c3),
/// seeds default notification preferences (T-15m on, T-12h off; L2-020 c1), and re-issues the access token
/// with profile_complete = true. Consent is enforced by the validator, so nothing here runs without it.
/// </summary>
public sealed class CompleteProfileCommandHandler : IRequestHandler<CompleteProfileCommand, AuthResult>
{
    private readonly IAppDbContext _dbContext;
    private readonly IJwtTokenIssuer _tokenIssuer;
    private readonly IClock _clock;
    private readonly ICurrentUser _currentUser;
    private readonly ITenantContext _tenantContext;

    public CompleteProfileCommandHandler(
        IAppDbContext dbContext,
        IJwtTokenIssuer tokenIssuer,
        IClock clock,
        ICurrentUser currentUser,
        ITenantContext tenantContext)
    {
        _dbContext = dbContext;
        _tokenIssuer = tokenIssuer;
        _clock = clock;
        _currentUser = currentUser;
        _tenantContext = tenantContext;
    }

    public async Task<AuthResult> Handle(CompleteProfileCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUser.UserId ?? throw new UnauthorizedRequestException();
        var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Id == userId, cancellationToken)
            ?? throw new UnauthorizedRequestException();

        var now = _clock.UtcNow;
        user.DisplayName = request.DisplayName.Trim();
        user.NotificationEmail = request.NotificationEmail.Trim().ToLowerInvariant();
        user.Timezone = request.Timezone;
        user.OnboardingCompletedOnUtc ??= now;

        _dbContext.UserConsents.Add(new UserConsent
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            ConsentTextVersion = request.ConsentVersion,
            GrantedOnUtc = now,
        });

        var hasPreferences = await _dbContext.NotificationPreferences
            .AnyAsync(p => p.UserId == userId, cancellationToken);
        if (!hasPreferences)
        {
            _dbContext.NotificationPreferences.Add(new NotificationPreference
            {
                Id = Guid.NewGuid(),
                UserId = userId,
            });
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        var token = _tokenIssuer.IssueAccessToken(user, _tenantContext.WorkspaceId);
        return new AuthResult(token, ProfileComplete: true, WorkspaceVerified: _tenantContext.WorkspaceId.HasValue);
    }
}
