// Traces to: L2-007, L2-008
//
// ATDD status (Week 2): real assertions for group creation and the rotating
// invite link, marked `test.fixme` until the groups vertical (backend routes
// 8–12) exists. They skip honestly rather than fake-pass.

import { expect, test } from '@playwright/test';
import { CreateGroupPage } from '../pages/create-group.page';
import { GroupCreatedPage } from '../pages/group-created.page';

test.describe('Group creation (L2-007) and invite link (L2-008)', () => {
  test.fixme(
    'creating a group presents its rotating invite link on the success screen (L2-007 c1, L2-008 c1)',
    async ({ page }) => {
      const create = new CreateGroupPage(page);
      await create.open();
      await create.createGroupNamed('Morning Prayer at Northwind');

      await expect(page).toHaveURL(/\/groups\/created$/);

      const created = new GroupCreatedPage(page);
      await expect(created.inviteValue).toBeVisible();
      await expect(created.inviteValue).toContainText(/^https:\/\//);
      await expect(created.copyButton).toBeVisible();
    },
  );

  test.fixme(
    'a virtual/hybrid first gathering requires an https meeting URL (L2-014 c3)',
    async ({ page }) => {
      const create = new CreateGroupPage(page);
      await create.open();
      await create.gatheringUrl.fill('');
      await create.submit.click();

      await expect(create.gatheringUrlError).toBeVisible();
      await expect(page).toHaveURL(/\/groups\/new$/);
    },
  );

  test.fixme(
    'the created invite link copies to the clipboard (L2-008)',
    async ({ page, context }) => {
      await context.grantPermissions(['clipboard-read', 'clipboard-write']);
      const create = new CreateGroupPage(page);
      await create.open();
      await create.createGroupNamed('Lunch Bible Study');

      const created = new GroupCreatedPage(page);
      await created.copyButton.click();

      const clipboard = await page.evaluate(() => navigator.clipboard.readText());
      expect(clipboard).toMatch(/^https:\/\//);
    },
  );
});
