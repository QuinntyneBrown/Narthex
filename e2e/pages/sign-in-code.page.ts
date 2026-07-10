import { Locator, Page } from '@playwright/test';
import { BasePage } from './base.page';

/**
 * Page Object for the sign-in code-entry screen (`/sign-in/code`, L2-001 c2–c4).
 * The six OTP boxes carry `data-testid="sign-in-code-{n}"` (1-based).
 */
export class SignInCodePage extends BasePage {
  static readonly path = '/sign-in/code';

  constructor(page: Page) {
    super(page);
  }

  digit(index: number): Locator {
    return this.byTestId(`sign-in-code-${index}`);
  }

  get submitButton(): Locator {
    return this.byTestId('submit');
  }

  get resendButton(): Locator {
    return this.byTestId('resend');
  }

  /** Fill each box with the corresponding digit of a six-character code. */
  async enterCode(code: string): Promise<void> {
    for (let i = 0; i < code.length; i++) {
      await this.digit(i + 1).fill(code[i]);
    }
  }

  async submitCode(code: string): Promise<void> {
    await this.enterCode(code);
    await this.submitButton.click();
  }
}
