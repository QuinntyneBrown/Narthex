import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthStateService } from '../auth/auth-state.service';

/**
 * Requires a verified workspace before entering group features. An authenticated
 * user who has not completed work-email verification is routed to it (L2-007 c3).
 * Runs after the auth guard, so the session is already established here.
 */
export const workspaceVerifiedGuard: CanActivateFn = () => {
  const authState = inject(AuthStateService);
  const router = inject(Router);

  if (authState.workspaceVerified()) {
    return true;
  }

  return router.createUrlTree(['/onboarding/work-email']);
};
