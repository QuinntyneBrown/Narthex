using MediatR;
using Microsoft.EntityFrameworkCore;
using Narthex.Application.Abstractions;
using Narthex.Application.Auth;
using Narthex.Application.Common.Exceptions;
using Narthex.Domain;

namespace Narthex.Application.WorkspaceVerification;

/// <summary>
/// Confirms a work-email OTP and provisions/joins the workspace keyed to the address's domain (L2-005). The
/// workspace is created on first verification of a domain; later verifiers join the existing one, with no
/// duplicate. Only a salted hash of the work address is stored on the membership; the plaintext is never
/// persisted (L2-006). Re-verifying an address already held by a different account is rejected as a duplicate
/// without revealing the holder (L2-006 c2). On success the token is re-issued with workspace_id.
/// </summary>
public sealed class ConfirmWorkspaceOtpCommandHandler : IRequestHandler<ConfirmWorkspaceOtpCommand, AuthResult>
{
    private const string FallbackTimezone = "America/Toronto";

    private readonly IAppDbContext _dbContext;
    private readonly IOtpService _otpService;
    private readonly IJwtTokenIssuer _tokenIssuer;
    private readonly ISecretHasher _hasher;
    private readonly IClock _clock;
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUser _currentUser;

    public ConfirmWorkspaceOtpCommandHandler(
        IAppDbContext dbContext,
        IOtpService otpService,
        IJwtTokenIssuer tokenIssuer,
        ISecretHasher hasher,
        IClock clock,
        ITenantContext tenantContext,
        ICurrentUser currentUser)
    {
        _dbContext = dbContext;
        _otpService = otpService;
        _tokenIssuer = tokenIssuer;
        _hasher = hasher;
        _clock = clock;
        _tenantContext = tenantContext;
        _currentUser = currentUser;
    }

    public async Task<AuthResult> Handle(ConfirmWorkspaceOtpCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUser.UserId ?? throw new UnauthorizedRequestException();

        var isValid = await _otpService.ValidateAsync(
            OtpPurpose.WorkspaceVerification, request.WorkEmail, request.Code, cancellationToken);
        if (!isValid)
        {
            throw new UnauthorizedRequestException();
        }

        var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Id == userId, cancellationToken)
            ?? throw new UnauthorizedRequestException();

        var normalized = request.WorkEmail.Trim().ToLowerInvariant();
        var domain = normalized[(normalized.IndexOf('@') + 1)..];
        var workAddressHash = _hasher.Hash(normalized);

        // Implicit provisioning: workspaces are keyed by domain (a non-tenant table, queryable without context).
        var workspace = await _dbContext.Workspaces.FirstOrDefaultAsync(w => w.EmailDomain == domain, cancellationToken);
        var isNewWorkspace = workspace is null;
        workspace ??= new Workspace
        {
            Id = Guid.NewGuid(),
            EmailDomain = domain,
            DefaultTimezone = user.Timezone ?? FallbackTimezone,
            CreatedOnUtc = _clock.UtcNow,
        };

        // Scope all subsequent tenant-table access to this workspace: the interceptor stamps WorkspaceId on the
        // new membership and RLS confines the duplicate check to this workspace.
        _tenantContext.SetWorkspace(workspace.Id);

        if (!isNewWorkspace)
        {
            var existing = await _dbContext.WorkspaceMemberships
                .FirstOrDefaultAsync(m => m.WorkAddressHash == workAddressHash, cancellationToken);
            if (existing is not null)
            {
                if (existing.UserId != userId)
                {
                    throw new ConflictException("This work address can't be verified.");
                }

                // Already verified by this user — idempotent.
                return BuildResult(user, workspace.Id);
            }
        }

        if (isNewWorkspace)
        {
            _dbContext.Workspaces.Add(workspace);
        }

        _dbContext.WorkspaceMemberships.Add(new WorkspaceMembership
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            WorkAddressHash = workAddressHash,
            VerifiedOnUtc = _clock.UtcNow,
        });

        await _dbContext.SaveChangesAsync(cancellationToken);

        return BuildResult(user, workspace.Id);
    }

    private AuthResult BuildResult(User user, Guid workspaceId) =>
        new(_tokenIssuer.IssueAccessToken(user, workspaceId), user.OnboardingCompletedOnUtc.HasValue, true);
}
