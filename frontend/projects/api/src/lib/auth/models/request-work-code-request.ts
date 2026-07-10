/**
 * Body for requesting a work-email verification OTP (L2-004 c1), per the frozen
 * contract: POST /api/workspaces/verify → 202 empty. The body is the work address
 * only; it is used transiently to send the code and never persisted (L2-006). The
 * express consent to hash-only retention is enforced as a UI gate on the request
 * screen (L2-027) and is not part of this request.
 */
export interface RequestWorkCodeRequest {
  readonly workEmail: string;
}
