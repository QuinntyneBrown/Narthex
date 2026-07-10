import { Locator, Page } from '@playwright/test';

/**
 * Base Page Object. Every screen POM extends this and locates elements through
 * {@link byTestId}, which resolves the `data-testid` attributes added to the
 * interactive elements in the app. Keeping element lookup in one place means the
 * specs never touch raw selectors.
 */
export abstract class BasePage {
  constructor(protected readonly page: Page) {}

  /** Resolve an element by its `data-testid`. */
  protected byTestId(testId: string): Locator {
    return this.page.getByTestId(testId);
  }

  /** Navigate to a path relative to the configured baseURL. */
  async goto(path: string): Promise<void> {
    await this.page.goto(path);
  }

  /** The current URL path (without origin), for redirect assertions. */
  pathname(): string {
    return new URL(this.page.url()).pathname;
  }
}
