using NodaTime;

namespace Narthex.Domain;

/// <summary>
/// A single materialized instance of a gathering with stable identity, so RSVPs, cancellations, and notes
/// attach to a specific morning. Uniqueness is <c>(GatheringId, OccursOnUtc)</c>, making materialization
/// idempotent (L2-015).
/// </summary>
public sealed class GatheringOccurrence : ITenantScoped
{
    public Guid Id { get; set; }

    public Guid WorkspaceId { get; set; }

    public Guid GatheringId { get; set; }

    /// <summary>The exact UTC instant of this occurrence's start, resolved from local time + zone at materialization (L2-016).</summary>
    public Instant OccursOnUtc { get; set; }

    /// <summary>The local calendar date this occurrence falls on, in the gathering's zone.</summary>
    public LocalDate LocalDate { get; set; }

    public OccurrenceStatus Status { get; set; }

    /// <summary>Required note captured when a Steward cancels this occurrence; null while <see cref="OccurrenceStatus.Scheduled"/> (L2-019).</summary>
    public string? CancellationNote { get; set; }
}
