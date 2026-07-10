import { Gathering } from './gathering';

/**
 * Result of POST /api/groups (contract `GroupCreated`). Carries the new group's
 * id, its rotating invite URL (L2-008), and the first gathering if one was
 * scheduled in the same flow (L2-007 c2). The creator holds the Steward role.
 */
export interface GroupCreated {
  readonly groupId: string;
  readonly name: string;
  readonly timezone: string;
  readonly inviteUrl: string;
  readonly firstGathering?: Gathering;
}
