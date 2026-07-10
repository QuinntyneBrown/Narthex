using NodaTime;

namespace Narthex.Domain;

/// <summary>
/// The idempotency ledger for reminder delivery. A unique <c>(OccurrenceId, UserId, Kind)</c> row is written
/// in the same transaction as the send, so a re-run after a restart delivers at most one email per member per
/// occurrence per kind (L2-021 c3). Not tenant-scoped: the dispatch job operates across workspaces.
/// </summary>
public sealed class ReminderDispatch
{
    public Guid Id { get; set; }

    public Guid OccurrenceId { get; set; }

    public Guid UserId { get; set; }

    public ReminderKind Kind { get; set; }

    public Instant DispatchedOnUtc { get; set; }
}
