/**
 * The three RSVP states (L2-018). There is no `Maybe`, and members cannot clear
 * back to `NoResponse` once they have responded (decision D4).
 */
export enum RsvpResponse {
  Attending = 'Attending',
  NotAttending = 'NotAttending',
  NoResponse = 'NoResponse',
}
