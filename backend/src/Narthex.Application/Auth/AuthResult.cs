namespace Narthex.Application.Auth;

/// <summary>
/// The result of a successful sign-in, profile completion, or workspace verification: a freshly issued access
/// token plus the two flags the client routes on (per docs/api-contract.md).
/// </summary>
public sealed record AuthResult(string AccessToken, bool ProfileComplete, bool WorkspaceVerified);
