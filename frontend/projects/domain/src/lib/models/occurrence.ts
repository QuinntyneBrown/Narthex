import { LocationType } from '../enums/location-type';
import { OccurrenceStatus } from '../enums/occurrence-status';
import { RsvpResponse } from '../enums/rsvp-response';

/**
 * A single materialized instance of a gathering as returned by the occurrence
 * list (contract route 20 / `Occurrence`, L2-015, L2-017). Rendered in the
 * gathering's local time; `startsAtUtc` is the resolved instant and the
 * `localDate`/`localTimeLabel` are pre-formatted for display.
 */
export interface Occurrence {
  readonly occurrenceId: string;
  readonly gatheringTitle: string;
  readonly startsAtUtc: string;
  readonly localDate: string;
  readonly localTimeLabel: string;
  readonly timezone: string;
  readonly status: OccurrenceStatus;
  /** Present only when the occurrence is cancelled (L2-019 c4). */
  readonly cancellationNote?: string;
  readonly locationType: LocationType;
  readonly room?: string;
  /** The caller's own RSVP for this occurrence; never propagated across the series (L2-018 c5). */
  readonly myResponse: RsvpResponse;
  readonly attendingCount: number;
}
