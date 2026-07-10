namespace Narthex.Domain;

/// <summary>
/// The three RSVP states (L2-018). There is deliberately no <c>Maybe</c>. <see cref="NoResponse"/> is the
/// absence of a stored response and is never persisted as a row; members may switch only between
/// <see cref="Attending"/> and <see cref="NotAttending"/> and cannot reset back to <see cref="NoResponse"/> (decision D4).
/// </summary>
public enum RsvpResponse
{
    NoResponse = 0,
    Attending = 1,
    NotAttending = 2,
}
