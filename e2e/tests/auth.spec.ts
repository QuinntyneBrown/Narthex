// Traces to: L2-001, L2-002
//
// ATDD status (Week 1): these acceptance tests carry the real assertions for the
// personal-email OTP sign-in and session-lifecycle requirements, but are marked
// `test.fixme` because the backend OTP/JWT vertical does not exist yet. They skip
// honestly rather than fake-pass. As the flow lands (Dev B's AuthController +
// Mailpit), remove `.fixme` per test; codes are fetched from Mailpit's REST API
// in the full stack (plan "E2E").

import { expect, test } from '@playwright/test';
import { SignInPage } from '../pages/sign-in.page';
import { SignInCodePage } from '../pages/sign-in-code.page';

test.describe('Personal-email OTP sign-in (L2-001)', () => {
  test.fixme(
    'sign-in screen presents no corporate SSO or work-account option (L2-001 c5)',
    async ({ page }) => {
      const signIn = new SignInPage(page);
      await signIn.open();

      // The only submit path is "email me a sign-in code"; no SSO control exists.
      await expect(signIn.ssoOption).toHaveCount(0);
      await expect(signIn.submitButton).toBeVisible();
    },
  );

  test.fixme(
    'a valid personal email sends a code and shows the code-entry screen (L2-001 c1)',
    async ({ page }) => {
      const signIn = new SignInPage(page);
      await signIn.open();
      await signIn.requestCode('priya.b@example.com');

      await expect(page).toHaveURL(/\/sign-in\/code$/);
    },
  );

  test.fixme(
    'the correct code establishes a session and routes to onboarding (L2-001 c2)',
    async ({ page }) => {
      const signIn = new SignInPage(page);
      await signIn.open();
      await signIn.requestCode('priya.b@example.com');

      const code = new SignInCodePage(page);
      // In the full stack this code is read from the Mailpit inbox.
      await code.submitCode('481269');

      // A brand-new account is routed into workspace verification first.
      await expect(page).toHaveURL(/\/onboarding\/work-email$/);
    },
  );

  test.fixme(
    'an incorrect code shows a non-specific error and no account is revealed (L2-001 c3)',
    async ({ page }) => {
      const signIn = new SignInPage(page);
      await signIn.open();
      await signIn.requestCode('unknown@example.com');

      const code = new SignInCodePage(page);
      await code.submitCode('000000');

      await expect(page.getByRole('alert')).toContainText(/did not work/i);
      await expect(page).toHaveURL(/\/sign-in\/code$/);
    },
  );

  test.fixme(
    'a resend within the cooldown is refused and the remaining time is shown (L2-001 c4)',
    async ({ page }) => {
      const signIn = new SignInPage(page);
      await signIn.open();
      await signIn.requestCode('priya.b@example.com');

      const code = new SignInCodePage(page);
      await expect(code.resendButton).toBeDisabled();
      await expect(code.resendButton).toContainText(/resend in \d+s/i);
    },
  );
});

test.describe('Session lifecycle (L2-002)', () => {
  test.fixme(
    'loading a protected route while signed out redirects to sign-in with a returnUrl (L2-002 c2)',
    async ({ page }) => {
      await page.goto('/groups');

      await expect(page).toHaveURL(/\/sign-in\?returnUrl=%2Fgroups/);
    },
  );
});
