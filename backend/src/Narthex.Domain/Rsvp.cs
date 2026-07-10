using NodaTime;

namespace Narthex.Domain;

/// <summary>
/// A member's response to one occurrence. Exactly one row per member per occurrence (L2-018 c2); the
/// absence of a row is <see cref="RsvpResponse.NoResponse"/>. Responses never propagate across occurrences.
/// </summary>
public sealed class Rsvp : ITenantScoped
{
    public Guid Id { get; set; }

    public Guid WorkspaceId { get; set; }

    public Guid OccurrenceId { get; set; }

    public Guid UserId { get; set; }

    /// <summary>Persisted responses are only <see cref="RsvpResponse.Attending"/> or <see cref="RsvpResponse.NotAttending"/> (decision D4).</summary>
    public RsvpResponse Response { get; set; }

    public Instant RespondedOnUtc { get; set; }
}
