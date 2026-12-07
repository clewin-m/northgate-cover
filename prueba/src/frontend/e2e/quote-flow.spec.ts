import { expect, test } from '@playwright/test';
import { mkdir } from 'node:fs/promises';
import { resolve } from 'node:path';
const evidence = resolve('../../../.cache/review');
test.beforeEach(async ({ page }) => {
  await page.goto('/'); await expect(page.getByRole('button', { name: 'Calculate quote' })).toBeEnabled();
});
test('ordinary quote issues a persisted policy through the real API', async ({ page }, info) => {
  const errors: string[] = []; page.on('pageerror', error => errors.push(error.message));
  await mkdir(evidence, { recursive: true });
  await page.screenshot({ path: `${evidence}/${info.project.name}-form.png`, fullPage: true });
  await page.getByLabel('Business name').focus(); await page.keyboard.press('Tab');
  await expect(page.getByLabel('Business type')).toBeFocused();
  await page.getByLabel('Business name').fill('Synthetic Browser Office');
  await page.getByRole('button', { name: 'Calculate quote' }).click();
  await expect(page.getByRole('heading', { name: 'Ready to issue' })).toBeVisible();
  await page.getByRole('button', { name: 'Issue policy', exact: true }).click();
  await expect(page.getByRole('heading', { name: 'Policy issued', exact: true })).toBeVisible();
  await expect(page.getByRole('heading', { name: 'Premium movements' })).toBeVisible();
  const number = await page.getByRole('heading', { name: /^NC-/ }).innerText();
  await page.reload(); await expect(page.getByRole('heading', { name: number })).toBeVisible();
  await expect(page.getByText('America/Bogota', { exact: true })).toBeVisible();
  await page.screenshot({ path: `${evidence}/${info.project.name}-policy.png`, fullPage: true });
  expect(await page.evaluate(() => document.documentElement.scrollWidth <= innerWidth)).toBe(true);
  expect(errors).toEqual([]);
});
test('high-value quote requires a recorded human review before issue', async ({ page }, info) => {
  await page.getByLabel('Business name').fill('Synthetic Browser Workshop');
  await page.getByLabel('Insured value (EUR)').fill('500000.01');
  await page.getByRole('button', { name: 'Calculate quote' }).click();
  await expect(page.getByRole('heading', { name: 'Human review required' })).toBeVisible();
  await expect(page.getByRole('button', { name: 'Issue policy', exact: true })).toHaveCount(0);
  await page.screenshot({ path: `${evidence}/${info.project.name}-review.png`, fullPage: true });
  await page.getByLabel('Review reason').fill('Synthetic browser review completed.');
  await page.getByRole('button', { name: 'Approve quote' }).click();
  await expect(page.getByRole('heading', { name: 'Review approved' })).toBeVisible();
  await page.getByRole('button', { name: 'Issue policy', exact: true }).click();
  await expect(page.getByRole('heading', { name: 'Policy issued', exact: true })).toBeVisible();
});
test('server validation explains the field error and retains the form input', async ({ page }) => {
  await page.getByLabel('Business name').fill('Synthetic Invalid Office');
  await page.getByLabel('Insured value (EUR)').fill('9999.99');
  await page.getByRole('button', { name: 'Calculate quote' }).click();
  await expect(page.getByRole('alert')).toContainText('Correct the highlighted fields');
  await expect(page.locator('#value-error')).toContainText('10,000.00');
  await expect(page.getByLabel('Business name')).toHaveValue('Synthetic Invalid Office');
  await expect(page.getByRole('button', { name: 'Calculate quote' })).toBeEnabled();
});
