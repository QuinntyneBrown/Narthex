namespace Narthex.Application.Groups;

/// <summary>
/// The soonest upcoming scheduled occurrence for a group, or null when none are materialized yet (the
/// gatherings vertical materializes these). <see cref="StartsAtUtc"/> is the UTC instant; <see cref="LocalLabel"/>
/// is a human label rendered in the gathering's local time.
/// </summary>
public sealed record NextOccurrence(Guid OccurrenceId, DateTimeOffset StartsAtUtc, string LocalLabel);
