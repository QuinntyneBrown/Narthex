/**
 * Whether a group membership grants access. Removal and leaving flip an active
 * membership to inactive rather than deleting it (L2-012, L2-013).
 */
export enum MembershipStatus {
  Active = 'Active',
  Inactive = 'Inactive',
}
