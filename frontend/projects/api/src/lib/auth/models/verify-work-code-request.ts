/**
 * Body for confirming a work-email verification OTP (L2-004 c2), per the frozen
 * contract: POST /api/workspaces/verify/confirm → 200 AuthResult.
 */
export interface VerifyWorkCodeRequest {
  readonly workEmail: string;
  readonly code: string;
}
