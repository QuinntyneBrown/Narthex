namespace Narthex.Application.Abstractions;

/// <summary>
/// Claim type names carried in the application's own access tokens. Centralized so the token issuer and the
/// tenant/current-user resolvers agree. <see cref="WorkspaceId"/> is the sole source of tenant identity (L2-022).
/// </summary>
public static class NarthexClaims
{
    public const string Subject = "sub";

    public const string Email = "email";

    public const string ProfileComplete = "profile_complete";

    public const string WorkspaceId = "workspace_id";
}
