import { Locator, Page } from '@playwright/test';
import { BasePage } from './base.page';

/**
 * Page Object for the group-created confirmation (`/groups/created`, L2-007/008).
 */
export class GroupCreatedPage extends BasePage {
  constructor(page: Page) {
    super(page);
  }

  get inviteValue(): Locator {
    return this.byTestId('copy-value');
  }

  get copyButton(): Locator {
    return this.byTestId('copy-button');
  }

  get goToOverview(): Locator {
    return this.byTestId('go-to-overview');
  }
}
