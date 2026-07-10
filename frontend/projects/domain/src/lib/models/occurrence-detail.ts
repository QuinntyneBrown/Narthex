import { Member } from './member';
import { Occurrence } from './occurrence';

/**
 * Full occurrence detail returned by GET /api/occurrences/{occurrenceId}
 * (contract `OccurrenceDetail`): an {@link Occurrence} plus its duration, the
 * meeting URL (members only, L2-017 c2), and the list of attending members.
 * The detail screen and RSVP are built in Week 3.
 */
export interface OccurrenceDetail extends Occurrence {
  readonly durationMinutes: number;
  readonly meetingUrl?: string;
  readonly attending: Member[];
}
