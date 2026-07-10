// Traces to: L2-008, L2-009
//
// ATDD status (Week 2): real assertions for the invite preview/accept flow and
// the non-leaky invite-error state, marked `test.fixme` until the invitations
// vertical (backend routes 13–14) exists.

import { expect, test } from '@playwright/test';
import { InvitePage } from '../pages/invite.page';

test.describe('Invite preview and join (L2-009)', () => {
  test.fixme(
    'a valid invite shows a minimal preview and joining lands on the group (L2-009 c1, c2)',
    async ({ page }) => {
      const invite = new InvitePage(page);
      await invite.open('valid-token');

      // Preview shows the group name and schedule only — no members/room/URL.
      await expect(page.getByRole('heading', { level: 1 })).toContainText(/you're invited/i);
      await expect(invite.joinButton).toBeVisible();

      await invite.joinButton.click();
      await expect(page).toHaveURL(/\/groups\/[^/]+$/);
    },
  );

  test.fixme(
    'an invalid or rotated invite shows a generic unavailable state naming no group (L2-008 c3, L2-035)',
    async ({ page }) => {
      const invite = new InvitePage(page);
      await invite.open('rotated-or-invalid-token');

      await expect(invite.unavailableHeading).toBeVisible();
      // The neutral state must not disclose the group or workplace.
      await expect(page.getByText(/northwind|morning prayer/i)).toHaveCount(0);
      await expect(invite.joinButton).toHaveCount(0);
    },
  );
});
