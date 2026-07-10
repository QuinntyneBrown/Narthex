import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { catchError, throwError } from 'rxjs';
import { AuthStateService } from './auth-state.service';

/**
 * URL fragments of the OTP request/confirm endpoints (sign-in and workspace
 * verification). A 4xx from these is a wrong/expired code or a rate limit — it
 * must surface to the calling page as an error, not trigger a re-authentication
 * redirect. Matches both `/workspaces/verify` and `/workspaces/verify/confirm`.
 */
const OTP_ENDPOINTS = ['/auth/otp', '/workspaces/verify'];

/**
 * Functional HTTP interceptor.
 *
 * - Attaches the bearer token from {@link AuthStateService} to every API request
 *   (state-changing endpoints accept bearer auth only — no cookies, no CSRF
 *   surface, L2-036 c2).
 * - On a 401 for an authenticated route, clears the session and redirects to
 *   sign-in preserving the attempted URL as `returnUrl`, so the user is returned
 *   after re-authenticating (L2-002 c1/c2).
 */
export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const authState = inject(AuthStateService);
  const router = inject(Router);

  const token = authState.token();
  const authorized = token
    ? req.clone({ setHeaders: { Authorization: `Bearer ${token}` } })
    : req;

  return next(authorized).pipe(
    catchError((error: unknown) => {
      const isOtpEndpoint = OTP_ENDPOINTS.some((path) => req.url.includes(path));
      if (error instanceof HttpErrorResponse && error.status === 401 && !isOtpEndpoint) {
        authState.clear();
        void router.navigate(['/sign-in'], {
          queryParams: { returnUrl: router.url },
        });
      }
      return throwError(() => error);
    }),
  );
};
