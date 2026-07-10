namespace Narthex.Domain;

/// <summary>
/// State of a single materialized <see cref="GatheringOccurrence"/>. Cancellation is per-occurrence
/// and never affects the rest of the series (L2-019).
/// </summary>
public enum OccurrenceStatus
{
    Scheduled = 0,
    Cancelled = 1,
}
