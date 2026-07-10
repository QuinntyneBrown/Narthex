namespace Narthex.Application.Gatherings;

/// <summary>
/// Thrown when an active group member who is not a Steward calls a Steward-only gathering operation. The API
/// maps it to an authorization error (403) — distinct from the not-found treatment, because the caller is a
/// member and already knows the group exists (L2-014 c6, L2-032 c3).
/// </summary>
public sealed class StewardRoleRequiredException : Exception
{
    public StewardRoleRequiredException()
        : base("Steward role is required to perform this action.")
    {
    }

    public StewardRoleRequiredException(string message)
        : base(message)
    {
    }

    public StewardRoleRequiredException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
