namespace Narthex.Application.Common.Exceptions;

/// <summary>
/// Signals an OTP resend cooldown or per-address request-rate limit was hit (L2-033 c4, L2-001 c4). Maps to
/// HTTP 429 with a <c>Retry-After</c> header derived from <see cref="RetryAfterSeconds"/>.
/// </summary>
public sealed class TooManyRequestsException : AppException
{
    public TooManyRequestsException(int retryAfterSeconds, string message = "Too many requests. Please wait and try again.")
        : base(429, message)
    {
        RetryAfterSeconds = retryAfterSeconds;
    }

    public int RetryAfterSeconds { get; }
}
