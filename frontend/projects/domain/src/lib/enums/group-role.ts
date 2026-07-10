/**
 * The only two roles in the system (L2-010). Roles are group-scoped; a user may
 * be a Steward in one group and a Member in another. There is no workspace-level
 * administrative role (L2-026 c3).
 */
export enum GroupRole {
  Steward = 'Steward',
  Member = 'Member',
}
