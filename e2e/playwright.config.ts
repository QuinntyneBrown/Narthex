import { defineConfig, devices } from '@playwright/test';

/**
 * Playwright configuration for the Narthex E2E suite.
 *
 * Tests drive the SPA at http://localhost:4200 through the Page Object Model in
 * `pages/`. The dev server is started automatically; in a full run it proxies
 * `/api` to the backend (see frontend/proxy.conf.json). Specs that require the
 * backend are currently `test.fixme` until the OTP/JWT vertical exists.
 */
export default defineConfig({
  testDir: './tests',
  fullyParallel: true,
  forbidOnly: !!process.env['CI'],
  retries: process.env['CI'] ? 2 : 0,
  workers: process.env['CI'] ? 1 : undefined,
  reporter: 'html',
  use: {
    baseURL: 'http://localhost:4200',
    trace: 'on-first-retry',
  },
  projects: [
    {
      name: 'chromium',
      use: { ...devices['Desktop Chrome'] },
    },
  ],
  webServer: {
    command: 'npm --prefix ../frontend run start',
    url: 'http://localhost:4200',
    reuseExistingServer: !process.env['CI'],
    timeout: 120_000,
  },
});
