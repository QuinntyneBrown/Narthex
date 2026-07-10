/**
 * Body for completing the onboarding profile (L2-003), per the frozen contract:
 * POST /api/users/me/profile → 200 AuthResult (re-issued token, profile complete).
 * The personal notification email is the sole delivery channel for reminders —
 * never the work address (L2-028). `consentAccepted` must be true and
 * `consentVersion` records the version of the consent text the user agreed to,
 * so the express, purpose-limited consent is auditable (L2-027 c3).
 *
 * The T-15m reminder toggle shown on this screen is a notification preference,
 * not profile data: it is persisted separately via
 * PUT /api/users/me/notification-preferences (contract #25), wired in Week 3.
 */
export interface CompleteProfileRequest {
  readonly displayName: string;
  readonly notificationEmail: string;
  readonly timezone: string;
  readonly consentAccepted: boolean;
  readonly consentVersion: string;
}
