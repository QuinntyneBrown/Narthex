import { Injectable, computed, effect, signal } from '@angular/core';
import { AuthSession } from './models/auth-session';
import { AuthResult } from './models/auth-result';

const STORAGE_KEY = 'narthex.session';

/**
 * Holds the authenticated session as signals and mirrors it to localStorage so a
 * reload keeps the user signed in. The token is short-lived (L2-002); this
 * service stores only the token and the two onboarding flags — never personal
 * data. It is the single source of truth read by the interceptor and the guards.
 */
@Injectable({ providedIn: 'root' })
export class AuthStateService {
  readonly token = signal<string | null>(null);
  readonly profileComplete = signal(false);
  readonly workspaceVerified = signal(false);

  readonly isAuthenticated = computed(() => this.token() !== null);

  constructor() {
    this.restore();
    // Persist any change back to storage. Runs in the injection context so it is
    // cleaned up with the root injector.
    effect(() => {
      this.persist({
        token: this.token(),
        profileComplete: this.profileComplete(),
        workspaceVerified: this.workspaceVerified(),
      });
    });
  }

  /**
   * Apply an {@link AuthResult} from any session-establishing endpoint (sign-in
   * confirm, workspace verification confirm, profile completion): store the
   * re-issued token and the returned onboarding flags.
   */
  applyAuthResult(result: AuthResult): void {
    this.token.set(result.accessToken);
    this.profileComplete.set(result.profileComplete);
    this.workspaceVerified.set(result.workspaceVerified);
  }

  /** Swap in a token reissued without changing the onboarding flags. */
  setToken(token: string): void {
    this.token.set(token);
  }

  /** Clear the session on sign-out or on a 401 (L2-002 c1). */
  clear(): void {
    this.token.set(null);
    this.profileComplete.set(false);
    this.workspaceVerified.set(false);
  }

  private restore(): void {
    const raw = this.storage?.getItem(STORAGE_KEY);
    if (!raw) {
      return;
    }
    try {
      const session = JSON.parse(raw) as AuthSession;
      this.token.set(session.token ?? null);
      this.profileComplete.set(session.profileComplete ?? false);
      this.workspaceVerified.set(session.workspaceVerified ?? false);
    } catch {
      this.storage?.removeItem(STORAGE_KEY);
    }
  }

  private persist(session: AuthSession): void {
    if (!this.storage) {
      return;
    }
    if (session.token === null) {
      this.storage.removeItem(STORAGE_KEY);
    } else {
      this.storage.setItem(STORAGE_KEY, JSON.stringify(session));
    }
  }

  private get storage(): Storage | null {
    return typeof localStorage === 'undefined' ? null : localStorage;
  }
}
