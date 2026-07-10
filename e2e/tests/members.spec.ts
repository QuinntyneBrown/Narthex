// Traces to: L2-010
//
// ATDD status (Week 2): real assertions for the members roster read path, marked
// `test.fixme` until the groups vertical (backend route 15) exists. Steward
// mutations (promote/remove, routes 16/17) are wired and asserted in Week 3.

import { expect, test } from '@playwright/test';
import { MembersPage } from '../pages/members.page';

const GROUP_ID = 'group-under-test';

test.describe('Members roster and roles (L2-010)', () => {
  test.fixme(
    'the roster lists active members with their roles (L2-010 c1)',
    async ({ page }) => {
      const members = new MembersPage(page);
      await members.open(GROUP_ID);

      await expect(members.list).toBeVisible();
      await expect(members.rows.first()).toBeVisible();
      // Every row shows exactly one of the two roles.
      await expect(page.getByText(/^(Steward|Member)$/).first()).toBeVisible();
    },
  );

  test.fixme(
    'a non-member of the group receives the generic unavailable state (L2-010 c3, L2-035)',
    async ({ page }) => {
      const members = new MembersPage(page);
      await members.open('a-group-the-caller-cannot-see');

      await expect(page.getByText(/this page isn't available/i)).toBeVisible();
      await expect(members.rows).toHaveCount(0);
    },
  );
});
