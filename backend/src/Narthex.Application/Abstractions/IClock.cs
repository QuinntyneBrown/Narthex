using NodaTime;

namespace Narthex.Application.Abstractions;

/// <summary>
/// Abstracts "now" as a NodaTime <see cref="Instant"/> so time-dependent logic (OTP expiry, reminder
/// windows, materialization) is deterministically testable.
/// </summary>
public interface IClock
{
    Instant UtcNow { get; }
}
