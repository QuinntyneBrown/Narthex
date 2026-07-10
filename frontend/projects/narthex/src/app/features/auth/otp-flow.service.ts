import { Injectable, signal } from '@angular/core';

/**
 * Carries the in-flight email address between the two steps of each OTP flow
 * (request → confirm), so the code-entry screen can show the masked address it
 * was sent to. Deliberately in-memory only: the plaintext address is never
 * written to storage or the URL. On a hard reload this state is empty, and the
 * code pages redirect back to their request step.
 */
@Injectable({ providedIn: 'root' })
export class OtpFlowService {
  /** Personal address awaiting a sign-in code (L2-001). */
  readonly signInEmail = signal<string | null>(null);
  /** Work address awaiting a workspace-verification code (L2-004). */
  readonly workEmail = signal<string | null>(null);
}
