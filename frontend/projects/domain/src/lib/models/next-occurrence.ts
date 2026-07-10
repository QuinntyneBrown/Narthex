/**
 * The next upcoming occurrence of a group, summarised for the groups list, per
 * the frozen contract's `GroupSummary.nextOccurrence`.
 */
export interface NextOccurrence {
  readonly occurrenceId: string;
  readonly startsAtUtc: string;
  /** Pre-formatted local label, e.g. "Friday, July 10 · 7:40 AM EDT". */
  readonly localLabel: string;
}
