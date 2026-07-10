/**
 * The minimal, non-leaky preview of an invite returned by
 * GET /api/invitations/{token} (contract `InvitePreview`, L2-009 c1). It shows at
 * most the group name and gathering schedule — never members, membership count,
 * room, meeting URL, or content. Invalid/rotated/expired/cross-tenant tokens
 * return a generic 404 instead and reveal nothing (L2-008 c3, L2-035).
 */
export interface InvitePreview {
  readonly groupName: string;
  readonly scheduleLabel: string;
}
