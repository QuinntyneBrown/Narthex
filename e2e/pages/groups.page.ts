import { Locator, Page } from '@playwright/test';
import { BasePage } from './base.page';

/**
 * Page Object for the groups list (`/groups`, L2-007).
 */
export class GroupsPage extends BasePage {
  static readonly path = '/groups';

  constructor(page: Page) {
    super(page);
  }

  async open(): Promise<void> {
    await this.goto(GroupsPage.path);
  }

  get createGroupButton(): Locator {
    return this.byTestId('create-group');
  }

  get groupsList(): Locator {
    return this.byTestId('groups-list');
  }
}
