import { CreateGatheringRequest } from './create-gathering-request';

/**
 * Body for POST /api/groups (contract `CreateGroupRequest`, L2-007). The name is
 * 1–100 chars; the timezone is an IANA identifier. Passing `firstGathering`
 * schedules the first gathering in the same flow so setup completes in ≤2 screens
 * (L2-007 c2). Visibility is always Unlisted and never sent (D6).
 */
export interface CreateGroupRequest {
  readonly name: string;
  readonly timezone: string;
  readonly firstGathering?: CreateGatheringRequest;
}
