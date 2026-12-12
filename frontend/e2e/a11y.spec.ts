import { expect, test, type Page } from '@playwright/test'

// Signs in through a mocked OIDC provider, then opens the Coinmotion modal.
async function openModal(page: Page) {
  await page.route('http://idp.test/**', async (route) => {
    const url = route.request().url()
    if (url.endsWith('/.well-known/openid-configuration')) {
      return route.fulfill({
        json: {
          authorization_endpoint: 'http://idp.test/auth',
          token_endpoint: 'http://idp.test/token',
        },
      })
    }
    return route.fulfill({ json: { access_token: 'e2e-token', expires_in: 3600 } })
  })
  await page.addInitScript(() => {
    sessionStorage.setItem('oidc_state', 's')
    sessionStorage.setItem('oidc_pkce_verifier', 'v')
  })
  await page.goto('/?code=c&state=s')
  const opener = page.getByRole('button', { name: /Coinmotion/ })
  await opener.focus()
  await page.keyboard.press('Enter')
  const dialog = page.getByRole('dialog')
  await expect(dialog).toBeVisible()
  return { opener, dialog }
}

test('modal is labelled, traps focus, and closes on Escape returning focus', async ({ page }) => {
  const { opener, dialog } = await openModal(page)
  await expect(dialog).toHaveAccessibleName(/.+/)

  // Focus starts inside the dialog and never leaves it across many Tab / Shift+Tab presses.
  const inside = () =>
    page.evaluate(() => !!document.activeElement?.closest('.modal__content'))
  expect(await inside()).toBe(true)
  for (let i = 0; i < 8; i++) {
    await page.keyboard.press('Tab')
    expect(await inside()).toBe(true)
  }
  for (let i = 0; i < 8; i++) {
    await page.keyboard.press('Shift+Tab')
    expect(await inside()).toBe(true)
  }

  await page.keyboard.press('Escape')
  await expect(dialog).toBeHidden()
  await expect(opener).toBeFocused()
})

test('signed-in users can return from FAQ to the dashboard and log out', async ({ page }) => {
  const { dialog } = await openModal(page)
  await page.keyboard.press('Escape')
  await expect(dialog).toBeHidden()

  const faqToggle = page.getByRole('button', { name: 'UKK', exact: true })
  await faqToggle.click()
  await page.getByRole('button', { name: 'Takaisin päänäkymään' }).click()
  await expect(page.locator('.app__main--dashboard')).toBeVisible()
  await expect(faqToggle).toBeFocused()

  await page.locator('.account-menu summary').click()
  await page.getByRole('button', { name: 'Kirjaudu ulos' }).click()
  await expect(page.locator('.app__main--welcome')).toBeVisible()
})

test('upload flow is completable by keyboard only, file input is focusable', async ({ page }) => {
  const { dialog } = await openModal(page)

  const next = dialog.locator('button.primary')
  await expect(next).toBeDisabled()
  await dialog.getByRole('checkbox').focus()
  await page.keyboard.press('Space')
  await expect(next).toBeEnabled()
  await next.focus()
  await page.keyboard.press('Enter') // instructions
  await dialog.locator('button.primary').focus()
  await page.keyboard.press('Enter') // upload

  await expect(dialog.getByRole('heading', { name: 'Näin hinta muodostuu' })).toBeVisible()

  // The file input must be reachable via Tab (not display:none).
  const file = dialog.locator('input[type=file]')
  await expect(file).toBeVisible()
  await file.focus()
  await expect(file).toBeFocused()
  await expect(dialog.getByRole('button', { name: /^(\+|-)$/ })).toHaveCount(0) // year buttons have aria-labels
  for (const btn of await dialog.getByRole('button').all()) {
    await expect(btn).toHaveAccessibleName(/.+/)
  }
  await page.keyboard.press('Escape')
  await expect(dialog).toBeHidden()
})
