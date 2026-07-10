import { LocationType, RecurrencePreset } from '@narthex/domain';

/**
 * Body for scheduling a gathering (contract `CreateGatheringRequest`, L2-014).
 * Used both as the standalone create-gathering payload (route 19) and as the
 * optional `firstGathering` of a group create (route 9). The start time is a
 * local wall-clock "HH:mm" in the given IANA zone — never a UTC time-of-day
 * (L2-016). A meeting URL is required (and must be https) for Virtual/Hybrid.
 */
export interface CreateGatheringRequest {
  readonly title: string;
  readonly recurrencePreset: RecurrencePreset;
  /** Required for the `WeeklyOn` preset (e.g. "WE"). */
  readonly byDay?: string;
  /** Required (and validated) for the `Custom` preset. */
  readonly rrule?: string;
  /** ISO date anchoring the recurrence, e.g. "2026-07-10". */
  readonly firstDate: string;
  /** Local wall-clock start, "HH:mm". */
  readonly startTimeLocal: string;
  readonly timezone: string;
  readonly durationMinutes: number;
  readonly locationType: LocationType;
  readonly room?: string;
  readonly meetingUrl?: string;
}
