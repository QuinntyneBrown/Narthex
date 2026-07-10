/**
 * A recently cancelled occurrence surfaced on the group overview, per the frozen
 * contract's `GroupOverview.recentCancellation` (L2-019 c4).
 */
export interface RecentCancellation {
  /** Pre-formatted local label of the cancelled occurrence. */
  readonly localLabel: string;
  /** The Steward's required cancellation note. */
  readonly note: string;
}
