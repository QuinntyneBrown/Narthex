import { GroupSummary } from './group-summary';
import { RecentCancellation } from './recent-cancellation';

/**
 * The group overview returned by GET /api/groups/{groupId} (contract
 * `GroupOverview`): a {@link GroupSummary} plus the count attending its next
 * gathering and the most recent cancellation, if any. The occurrence list and
 * RSVP controls are separate calls added in Week 3.
 */
export interface GroupOverview extends GroupSummary {
  readonly attendingCount: number;
  readonly recentCancellation?: RecentCancellation;
}
