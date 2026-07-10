/**
 * Result of any endpoint that establishes or re-issues a session, per the frozen
 * API contract (docs/api-contract.md). Returned by sign-in confirm, work-email
 * verification confirm (token gains a `workspace_id` claim), and profile
 * completion (token gains `profile_complete=true`). The two flags let the client
 * route the user onward without a second round trip.
 */
export interface AuthResult {
  readonly accessToken: string;
  readonly profileComplete: boolean;
  readonly workspaceVerified: boolean;
}
