import { GroupRole } from '../enums/group-role';

/**
 * A member of a group as returned by GET /api/groups/{groupId}/members (contract
 * `Member`). Only active members are returned. Exposes no work address — only the
 * display name and role (L2-006 c3). `isSelf` marks the caller's own row so the
 * UI can badge it and hide self-directed steward actions.
 */
export interface Member {
  readonly userId: string;
  readonly displayName: string;
  readonly role: GroupRole;
  readonly joinedOnUtc: string;
  readonly isSelf: boolean;
}
