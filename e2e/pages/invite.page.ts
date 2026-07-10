import { Locator, Page } from '@playwright/test';
import { BasePage } from './base.page';

/**
 * Page Object for the invite preview + accept screen (`/invite/:token`, L2-009).
 */
export class InvitePage extends BasePage {
  constructor(page: Page) {
    super(page);
  }

  async open(token: string): Promise<void> {
    await this.goto(`/invite/${token}`);
  }

  get joinButton(): Locator {
    return this.byTestId('join-group');
  }

  get notNowButton(): Locator {
    return this.byTestId('not-now');
  }

  /** The generic non-leaky heading shown for invalid/rotated/expired/cross-tenant tokens. */
  get unavailableHeading(): Locator {
    return this.page.getByRole('heading', { name: /this invitation isn't available/i });
  }
}
