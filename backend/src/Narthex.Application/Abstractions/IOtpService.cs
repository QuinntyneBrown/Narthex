using Narthex.Domain;

namespace Narthex.Application.Abstractions;

/// <summary>
/// Generates, delivers, and validates one-time passcodes for both the sign-in and work-verification flows,
/// enforcing expiry, single-use, attempt lockout, resend cooldown, per-address rate limiting, and enumeration
/// resistance (L2-033). The plaintext destination is used transiently to send the code and is never persisted
/// or logged (L2-006).
/// </summary>
public interface IOtpService
{
    /// <summary>
    /// Issues a challenge for the purpose and destination and emails the code to that address. Throws
    /// <see cref="Common.Exceptions.TooManyRequestsException"/> when the 60-second resend cooldown or the
    /// per-address request-rate limit is exceeded (L2-033 c4, L2-001 c4).
    /// </summary>
    Task IssueAsync(OtpPurpose purpose, string destinationAddress, CancellationToken cancellationToken = default);

    /// <summary>
    /// Validates a submitted code against the outstanding challenge for the purpose and destination, consuming
    /// it on success. Returns false for incorrect, expired, consumed, or locked-out attempts, indistinguishably
    /// (L2-001 c3, L2-033).
    /// </summary>
    Task<bool> ValidateAsync(OtpPurpose purpose, string destinationAddress, string code, CancellationToken cancellationToken = default);
}
