import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthStateService } from '../auth/auth-state.service';

/**
 * Keeps a newly authenticated user in onboarding until their profile is complete
 * (L2-003 c1). Runs after the workspace-verified guard, so by the time this
 * redirects the workspace step is already done and the profile step is next.
 */
export const onboardingGuard: CanActivateFn = () => {
  const authState = inject(AuthStateService);
  const router = inject(Router);

  if (authState.profileComplete()) {
    return true;
  }

  return router.createUrlTree(['/onboarding/profile']);
};
