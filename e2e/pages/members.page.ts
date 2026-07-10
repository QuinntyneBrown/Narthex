import { Locator, Page } from '@playwright/test';
import { BasePage } from './base.page';

/**
 * Page Object for the members roster (`/groups/:id/members`, L2-010).
 */
export class MembersPage extends BasePage {
  constructor(page: Page) {
    super(page);
  }

  async open(groupId: string): Promise<void> {
    await this.goto(`/groups/${groupId}/members`);
  }

  get list(): Locator {
    return this.byTestId('members-list');
  }

  get rows(): Locator {
    return this.byTestId('member-row');
  }

  get promoteButtons(): Locator {
    return this.byTestId('promote');
  }

  get removeButtons(): Locator {
    return this.byTestId('remove');
  }
}
