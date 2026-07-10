/**
 * Body for PUT /api/groups/{groupId} (contract route 11, L2-007). Stewards may
 * edit only the group's name and default timezone.
 */
export interface UpdateGroupRequest {
  readonly name: string;
  readonly timezone: string;
}
