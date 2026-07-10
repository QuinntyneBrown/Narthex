import { GroupRole } from '../enums/group-role';
import { NextOccurrence } from './next-occurrence';

/**
 * A group the signed-in user belongs to, as returned by
 * GET /api/workspaces/me/groups (contract `GroupSummary`). Only joined groups are
 * ever returned — there is no workplace directory (L2-007, D6). The workspace is
 * implicit in the caller's token (L2-022) and never carried here.
 */
export interface GroupSummary {
  readonly groupId: string;
  readonly name: string;
  readonly timezone: string;
  /** The caller's role in this group; capabilities are evaluated per group (L2-010 c4). */
  readonly role: GroupRole;
  readonly nextOccurrence?: NextOccurrence;
}
