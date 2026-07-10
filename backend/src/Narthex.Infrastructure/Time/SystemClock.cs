using NodaTime;
using IAppClock = Narthex.Application.Abstractions.IClock;

namespace Narthex.Infrastructure.Time;

/// <summary>
/// Production <see cref="IAppClock"/> backed by the machine clock via NodaTime.
/// </summary>
public sealed class SystemClock : IAppClock
{
    public Instant UtcNow => NodaTime.SystemClock.Instance.GetCurrentInstant();
}
