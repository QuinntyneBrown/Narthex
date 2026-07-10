/**
 * Body for requesting a personal-email sign-in OTP (L2-001 c1).
 * POST /api/auth/otp
 */
export interface RequestCodeRequest {
  readonly email: string;
}
