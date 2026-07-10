import { InjectionToken } from '@angular/core';
import { Observable } from 'rxjs';
import { RequestCodeRequest } from './models/request-code-request';
import { VerifyCodeRequest } from './models/verify-code-request';
import { RequestWorkCodeRequest } from './models/request-work-code-request';
import { VerifyWorkCodeRequest } from './models/verify-work-code-request';
import { CompleteProfileRequest } from './models/complete-profile-request';
import { AuthResult } from './models/auth-result';

/**
 * Contract for the authentication and onboarding API surface, matching the frozen
 * API contract (docs/api-contract.md #1, #2, #4, #6, #7). Components depend on
 * this abstraction (via {@link AUTH_SERVICE}) rather than the concrete HTTP
 * client, so tests can substitute a fake and the transport can evolve without
 * touching pages. The two OTP request calls resolve to no body (`202` empty); the
 * three confirm/complete calls resolve to an {@link AuthResult} carrying a
 * re-issued token and the onboarding flags.
 */
export interface IAuthService {
  /** Request a personal-email sign-in code — POST /api/auth/otp (L2-001 c1). */
  requestCode(request: RequestCodeRequest): Observable<void>;

  /** Confirm a sign-in code — POST /api/auth/otp/confirm (L2-001 c2). */
  verifyCode(request: VerifyCodeRequest): Observable<AuthResult>;

  /** Request a work-email verification code — POST /api/workspaces/verify (L2-004 c1). */
  requestWorkCode(request: RequestWorkCodeRequest): Observable<void>;

  /**
   * Confirm a work-email code — POST /api/workspaces/verify/confirm. Provisions or
   * joins the workspace and re-issues the token with a `workspace_id` claim
   * (L2-004 c2, L2-005).
   */
  verifyWorkCode(request: VerifyWorkCodeRequest): Observable<AuthResult>;

  /**
   * Persist the onboarding profile — POST /api/users/me/profile. Re-issues the
   * token with `profile_complete=true` (L2-003, L2-027).
   */
  completeProfile(request: CompleteProfileRequest): Observable<AuthResult>;
}

/**
 * DI token for {@link IAuthService}. Provided in the app config bound to the
 * concrete `AuthService`.
 */
export const AUTH_SERVICE = new InjectionToken<IAuthService>('AUTH_SERVICE');
