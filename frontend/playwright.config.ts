import { defineConfig, devices } from '@playwright/test'

// Optional: point at an already-installed Chromium (e.g. a locally cached build).
// CI uses the browser installed by `npx playwright install --with-deps chromium`.
const executablePath = process.env.PLAYWRIGHT_CHROMIUM_EXECUTABLE_PATH

export default defineConfig({
  testDir: './e2e',
  fullyParallel: true,
  forbidOnly: !!process.env.CI,
  retries: process.env.CI ? 1 : 0,
  reporter: [['list'], ['html', { open: 'never' }]],
  use: {
    baseURL: 'http://localhost:5173',
    trace: 'retain-on-failure',
    screenshot: 'only-on-failure',
  },
  projects: [
    {
      name: 'chromium',
      use: {
        ...devices['Desktop Chrome'],
        launchOptions: executablePath ? { executablePath } : {},
      },
    },
  ],
  webServer: {
    command: 'npm run dev -- --port 5173 --strictPort',
    url: 'http://localhost:5173',
    // Fake OIDC authority so e2e can reach the signed-in dashboard (requests are mocked).
    env: { VITE_OIDC_AUTHORITY: 'http://idp.test', VITE_OIDC_CLIENT_ID: 'e2e' },
    reuseExistingServer: !process.env.CI,
    timeout: 120_000,
  },
})
