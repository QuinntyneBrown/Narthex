import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { IAuthService } from './auth.service.contract';
import { RequestCodeRequest } from './models/request-code-request';
import { VerifyCodeRequest } from './models/verify-code-request';
import { RequestWorkCodeRequest } from './models/request-work-code-request';
import { VerifyWorkCodeRequest } from './models/verify-work-code-request';
import { CompleteProfileRequest } from './models/complete-profile-request';
import { AuthResult } from './models/auth-result';

/**
 * HTTP implementation of {@link IAuthService}. Talks to the backend over the
 * `/api` prefix, which the dev proxy (frontend/proxy.conf.json) forwards to the
 * API on https://localhost:5001. Routes and shapes follow the frozen API
 * contract (docs/api-contract.md) exactly.
 */
@Injectable({ providedIn: 'root' })
export class AuthService implements IAuthService {
  private readonly http = inject(HttpClient);
  private readonly base = '/api';

  requestCode(request: RequestCodeRequest): Observable<void> {
    return this.http.post<void>(`${this.base}/auth/otp`, request);
  }

  verifyCode(request: VerifyCodeRequest): Observable<AuthResult> {
    return this.http.post<AuthResult>(`${this.base}/auth/otp/confirm`, request);
  }

  requestWorkCode(request: RequestWorkCodeRequest): Observable<void> {
    return this.http.post<void>(`${this.base}/workspaces/verify`, request);
  }

  verifyWorkCode(request: VerifyWorkCodeRequest): Observable<AuthResult> {
    return this.http.post<AuthResult>(
      `${this.base}/workspaces/verify/confirm`,
      request,
    );
  }

  completeProfile(request: CompleteProfileRequest): Observable<AuthResult> {
    return this.http.post<AuthResult>(`${this.base}/users/me/profile`, request);
  }
}
