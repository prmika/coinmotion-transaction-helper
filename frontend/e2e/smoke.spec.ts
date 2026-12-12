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

for (const width of [375, 1280]) {
  test(`FAQ is readable and keyboard accessible at ${width}px`, async ({ page }) => {
    await page.setViewportSize({ width, height: 800 })
    await page.goto('/')
    await page.getByRole('button', { name: 'UKK', exact: true }).click()

    await page.getByRole('button', { name: 'Takaisin päänäkymään' }).click()
    await expect(page.locator('.app__main--welcome')).toBeVisible()
    await expect(page.getByRole('button', { name: 'UKK', exact: true })).toBeFocused()
    await page.getByRole('button', { name: 'UKK', exact: true }).click()

    const faq = page.locator('.faq')
    const items = faq.locator('details')
    const first = items.nth(0)
    const summary = first.locator('summary')
    await expect(items).toHaveCount(5)
    await expect(summary).toHaveCSS('display', 'flex')
    await expect(first.locator('p')).toBeHidden()

    await summary.focus()
    await page.keyboard.press('Enter')
    await expect(first).toHaveAttribute('open', '')
    await expect(first.locator('p')).toBeVisible()
    await expect(first.locator('p')).toHaveCSS('color', 'rgb(189, 189, 189)')

    const box = await faq.boundingBox()
    expect(box).not.toBeNull()
    expect(box!.x).toBeGreaterThanOrEqual(0)
    expect(box!.x + box!.width).toBeLessThanOrEqual(width)

    await page.getByRole('button', { name: 'EN', exact: true }).click()
    await expect(faq.getByRole('heading', { name: 'Frequently asked questions' })).toBeVisible()
    await expect(first.locator('p')).toBeVisible()
    await summary.press('Enter')
    await expect(first.locator('p')).toBeHidden()
    await page.getByRole('button', { name: 'Back to main page' }).focus()
    await page.keyboard.press('Enter')
    await expect(page.locator('.app__main--welcome')).toBeVisible()
    await expect(page.getByRole('button', { name: 'FAQ', exact: true })).toBeFocused()
  })

  test(`feedback form is styled and usable at ${width}px`, async ({ page }) => {
    await page.setViewportSize({ width, height: 800 })
    await page.route('**/feedback', (route) => route.fulfill({ status: 200 }))
    await page.goto('/')
    await page.getByRole('button', { name: 'EN', exact: true }).click()

    const form = page.locator('.feedback__form')
    const category = form.getByLabel('Type')
    const message = form.getByLabel('Message')
    const email = form.getByLabel(/Email/)
    await expect(form).toHaveCSS('display', 'grid')
    await expect(message).toHaveCSS('background-color', 'rgb(17, 17, 17)')

    const boxes = await Promise.all([category, message, email].map((field) => field.boundingBox()))
    expect(boxes.every((box) => box !== null && box.x >= 0 && box.x + box.width <= width)).toBe(true)
    expect(boxes[1]!.y).toBeGreaterThan(boxes[0]!.y + boxes[0]!.height)
    expect(boxes[2]!.y).toBeGreaterThan(boxes[1]!.y + boxes[1]!.height)

    await message.fill('Test feedback')
    await form.getByRole('button', { name: 'Send feedback' }).click()
    await expect(form.getByRole('status')).toBeVisible()
  })
}

test.fixme('favicon no longer points at the Vite starter asset', async ({ page }) => {
  await page.goto('/')
  const icon = page.locator('link[rel="icon"]')
  await expect(icon).toHaveCount(1)
  // Blocked by open issue #6 (Vite branding). Remove fixme once the approved logo ships.
  await expect(icon).not.toHaveAttribute('href', '/vite.svg')
})
