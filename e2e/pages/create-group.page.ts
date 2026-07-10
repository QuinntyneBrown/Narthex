import { Locator, Page } from '@playwright/test';
import { BasePage } from './base.page';

/**
 * Page Object for the create-group screen (`/groups/new`, L2-007).
 */
export class CreateGroupPage extends BasePage {
  static readonly path = '/groups/new';

  constructor(page: Page) {
    super(page);
  }

  async open(): Promise<void> {
    await this.goto(CreateGroupPage.path);
  }

  get name(): Locator {
    return this.byTestId('group-name');
  }

  get timezone(): Locator {
    return this.byTestId('group-timezone');
  }

  get includeGathering(): Locator {
    return this.byTestId('include-gathering');
  }

  get gatheringLocation(): Locator {
    return this.byTestId('gathering-location');
  }

  get gatheringUrl(): Locator {
    return this.byTestId('gathering-url');
  }

  get gatheringUrlError(): Locator {
    return this.byTestId('gathering-url-error');
  }

  get submit(): Locator {
    return this.byTestId('submit');
  }

  async createGroupNamed(name: string): Promise<void> {
    await this.name.fill(name);
    await this.submit.click();
  }
}
