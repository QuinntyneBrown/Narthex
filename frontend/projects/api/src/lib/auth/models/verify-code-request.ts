/**
 * Body for confirming a personal-email sign-in OTP (L2-001 c2).
 * POST /api/auth/otp/confirm
 */
export interface VerifyCodeRequest {
  readonly email: string;
  readonly code: string;
}
