using Narthex.Domain;

namespace Narthex.Application.Abstractions;

/// <summary>
/// Issues the application's own short-lived HS256 JWT bearer access tokens (L2-002). Emits the claims the API
/// reads: <c>sub</c>, <c>email</c>, <c>profile_complete</c> (from the user's onboarding state), and
/// <c>workspace_id</c> — the last present only when <paramref name="workspaceId"/> is supplied, i.e. after the
/// user has verified a workspace (L2-022).
/// </summary>
public interface IJwtTokenIssuer
{
    string IssueAccessToken(User user, Guid? workspaceId);
}
