namespace Narthex.Application.Abstractions;

/// <summary>
/// The authenticated user for the current request, resolved from validated token claims.
/// </summary>
public interface ICurrentUser
{
    /// <summary>The authenticated user's id, or null when the request is unauthenticated.</summary>
    Guid? UserId { get; }

    /// <summary>True when the request carries a valid authenticated identity.</summary>
    bool IsAuthenticated { get; }
}
