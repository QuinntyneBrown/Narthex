namespace Narthex.Application.Common.Exceptions;

/// <summary>
/// A generic authentication failure (e.g. an incorrect, expired, or used OTP). The message is deliberately
/// non-specific and never reveals whether an account exists for the address (L2-001 c3, L2-033 c5). Maps to 401.
/// </summary>
public sealed class UnauthorizedRequestException : AppException
{
    public UnauthorizedRequestException(string message = "That code didn't work. Request a new one and try again.")
        : base(401, message)
    {
    }
}
