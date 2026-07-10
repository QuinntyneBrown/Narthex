/**
 * Result of accepting an invite — POST /api/invitations/{token}/accept (contract
 * route 14, L2-009). Returns the joined group's id; the call is idempotent for
 * existing active members (no duplicate membership is created).
 */
export interface JoinedGroup {
  readonly groupId: string;
}
