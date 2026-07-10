import { Locator, Page } from '@playwright/test';
import { BasePage } from './base.page';

/**
 * Page Object for the personal-email sign-in screen (`/sign-in`, L2-001).
 */
export class SignInPage extends BasePage {
  static readonly path = '/sign-in';

  constructor(page: Page) {
    super(page);
  }

  async open(): Promise<void> {
    await this.goto(SignInPage.path);
  }

  get emailInput(): Locator {
    return this.byTestId('email');
  }

  get submitButton(): Locator {
    return this.byTestId('submit');
  }

  get emailError(): Locator {
    return this.byTestId('email-error');
  }

  /** Any control that would offer corporate SSO / a work-account sign-in (must not exist). */
  get ssoOption(): Locator {
    return this.page.getByRole('button', {
      name: /sso|single sign-on|work account|microsoft|google/i,
    });
  }

  async requestCode(email: string): Promise<void> {
    await this.emailInput.fill(email);
    await this.submitButton.click();
  }
}
