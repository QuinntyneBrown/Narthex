/**
 * Result of rotating a group's invite link — POST /api/groups/{groupId}/invitations
 * (contract route 12, L2-008). Rotation issues this new URL and immediately and
 * permanently invalidates the previous one.
 */
export interface InviteLink {
  readonly url: string;
}
