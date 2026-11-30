import { expect, test } from '@playwright/test'

test('home page renders with Finnish default and switches to English', async ({ page }) => {
  await page.goto('/')

  const heading = page.getByRole('heading', { level: 1 })
  await expect(heading).toHaveText('Kryptoveroraportit')

  const fi = page.getByRole('button', { name: 'FI', exact: true })
  const en = page.getByRole('button', { name: 'EN', exact: true })
  await expect(fi).toHaveClass(/active/)

  await en.click()
  await expect(heading).toHaveText('Crypto Tax Reports')
  await expect(en).toHaveClass(/active/)
})

test('test-version notice is visible in both languages', async ({ page }) => {
  await page.goto('/')
  const notice = page.getByTestId('test-notice')
  await expect(notice).toBeVisible()
  await expect(notice).toContainText('testiversio')
  await expect(notice).toContainText('ei peri maksua')
  await expect(notice).toContainText('eivät ole veroneuvontaa')
  await expect(notice).toContainText('lähdetietoja vasten')

  await page.getByRole('button', { name: 'EN' }).click()
  await expect(notice).toContainText('test version')
  await expect(notice).toContainText('No payment is collected')
  await expect(notice).toContainText('not tax advice')
  await expect(notice).toContainText('against your source data')
})

test.fixme('favicon no longer points at the Vite starter asset', async ({ page }) => {
  await page.goto('/')
  const icon = page.locator('link[rel="icon"]')
  await expect(icon).toHaveCount(1)
  // Blocked by open issue #6 (Vite branding). Remove fixme once the approved logo ships.
  await expect(icon).not.toHaveAttribute('href', '/vite.svg')
})
