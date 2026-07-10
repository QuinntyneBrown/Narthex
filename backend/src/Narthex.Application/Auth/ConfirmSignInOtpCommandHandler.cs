using MediatR;
using Microsoft.EntityFrameworkCore;
using Narthex.Application.Abstractions;
using Narthex.Application.Common.Exceptions;
using Narthex.Domain;

namespace Narthex.Application.Auth;

/// <summary>
/// Validates a sign-in OTP, then finds or creates the account for that email (new accounts start in
/// onboarding). A returning user's already-verified workspace is looked up through the cross-tenant system
/// context — there is no tenant context at sign-in — so their token carries workspace_id and they skip
/// re-verification (L2-001 c2, L2-005).
/// </summary>
public sealed class ConfirmSignInOtpCommandHandler : IRequestHandler<ConfirmSignInOtpCommand, AuthResult>
{
    private readonly IAppDbContext _dbContext;
    private readonly IOtpService _otpService;
    private readonly IJwtTokenIssuer _tokenIssuer;
    private readonly IClock _clock;
    private readonly ISystemDbContextFactory _systemDbContextFactory;

    public ConfirmSignInOtpCommandHandler(
        IAppDbContext dbContext,
        IOtpService otpService,
        IJwtTokenIssuer tokenIssuer,
        IClock clock,
        ISystemDbContextFactory systemDbContextFactory)
    {
        _dbContext = dbContext;
        _otpService = otpService;
        _tokenIssuer = tokenIssuer;
        _clock = clock;
        _systemDbContextFactory = systemDbContextFactory;
    }

    public async Task<AuthResult> Handle(ConfirmSignInOtpCommand request, CancellationToken cancellationToken)
    {
        var isValid = await _otpService.ValidateAsync(OtpPurpose.SignIn, request.Email, request.Code, cancellationToken);
        if (!isValid)
        {
            throw new UnauthorizedRequestException();
        }

        var email = Normalize(request.Email);
        var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Email == email, cancellationToken);
        if (user is null)
        {
            user = new User { Id = Guid.NewGuid(), Email = email, CreatedOnUtc = _clock.UtcNow };
            _dbContext.Users.Add(user);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        var workspaceId = await FindVerifiedWorkspaceIdAsync(user.Id, cancellationToken);

        var token = _tokenIssuer.IssueAccessToken(user, workspaceId);
        return new AuthResult(token, user.OnboardingCompletedOnUtc.HasValue, workspaceId.HasValue);
    }

    private async Task<Guid?> FindVerifiedWorkspaceIdAsync(Guid userId, CancellationToken cancellationToken)
    {
        await using var systemContext = _systemDbContextFactory.CreateDbContext();
        var membership = await systemContext.WorkspaceMemberships
            .IgnoreQueryFilters()
            .Where(m => m.UserId == userId)
            .OrderBy(m => m.VerifiedOnUtc)
            .FirstOrDefaultAsync(cancellationToken);

        return membership?.WorkspaceId;
    }

    private static string Normalize(string email) => email.Trim().ToLowerInvariant();
}
