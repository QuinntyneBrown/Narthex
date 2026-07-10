import { LocationType } from '../enums/location-type';
import { RecurrencePreset } from '../enums/recurrence-preset';

/**
 * A recurring gathering as returned by the API (contract route 19 / the
 * `firstGathering` of a created group). The server stores the local wall-clock
 * start time plus the IANA zone and recurrence — never a UTC time-of-day or a
 * fixed offset — so occurrences resolve correctly across DST (L2-014, L2-016).
 * The full recurrence editor and occurrence RSVP land in Week 3.
 */
export interface Gathering {
  readonly gatheringId: string;
  readonly title: string;
  readonly recurrencePreset: RecurrencePreset;
  /** Present for the `WeeklyOn` preset. */
  readonly byDay?: string;
  /** Present (and validated) for the `Custom` preset. */
  readonly rrule?: string;
  readonly firstDate: string;
  readonly startTimeLocal: string;
  readonly timezone: string;
  readonly durationMinutes: number;
  readonly locationType: LocationType;
  readonly room?: string;
  /** Present only for Virtual/Hybrid, and only for members entitled to see it (L2-017 c2). */
  readonly meetingUrl?: string;
}
