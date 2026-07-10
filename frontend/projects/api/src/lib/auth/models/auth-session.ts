/**
 * The client-side session snapshot persisted to localStorage and mirrored into
 * the signals on {@link AuthStateService}. Holds only the short-lived bearer
 * token and the two onboarding flags — no personal data.
 */
export interface AuthSession {
  readonly token: string | null;
  readonly profileComplete: boolean;
  readonly workspaceVerified: boolean;
}
