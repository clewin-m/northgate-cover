import { expect, test } from '@playwright/test';
import { mkdir } from 'node:fs/promises';
import { resolve } from 'node:path';

async function issue(page: import('@playwright/test').Page) {
  await page.goto('/');
  await page.getByLabel('Business name', { exact: true }).fill('Synthetic Cancellation Browser Office');
  await expect(page.getByRole('button', { name: 'Calculate quote' })).toBeEnabled();
  await page.getByRole('button', { name: 'Calculate quote' }).click();
  await page.getByRole('button', { name: 'Issue policy', exact: true }).click();
  await expect(page.getByRole('heading', { name: 'Policy issued', exact: true })).toBeVisible();
  await page.getByText('Cancel this policy', { exact: true }).click();
}

test('agent cancels immediately and sees a refund, zero premium and closed changes after reload', async ({ page }, info) => {
  await issue(page);
  await page.getByRole('button', { name: 'Record cancellation and close changes' }).click();
  await expect(page.getByText('Record why the policy is being cancelled.', { exact: true })).toBeVisible();
  const directory = resolve('../../../.cache/review'); await mkdir(directory, { recursive: true });
  await page.locator('app-cancellation-form').screenshot({ path: `${directory}/${info.project.name}-cancellation-form.png` });
  await page.getByLabel('Reason for cancellation').fill('Synthetic business closure.');
  await page.getByRole('button', { name: 'Record cancellation and close changes' }).click();
  await expect(page.getByRole('status')).toContainText('Cancellation recorded');
  await expect(page.getByRole('heading', { name: 'Policy cancelled', exact: true })).toBeVisible();
  await expect(page.getByText('-€150.00', { exact: true })).toBeVisible();
  await expect(page.getByText('€0.00', { exact: true })).toHaveCount(2);
  await expect(page.getByLabel('New insured value (EUR)')).toHaveCount(0);
  await expect(page.getByText('Cancel this policy', { exact: true })).toHaveCount(0);
  await page.reload();
  await expect(page.getByRole('heading', { name: 'Policy cancelled', exact: true })).toBeVisible();
  await expect(page.getByRole('row').filter({ hasText: 'cancellation' })).toHaveCount(2);
  expect(await page.evaluate(() => document.documentElement.scrollWidth <= innerWidth)).toBe(true);
  await page.screenshot({ path: `${directory}/${info.project.name}-cancellation.png`, fullPage: true });
});

test('scheduled cancellation retains current premium and isolates validation errors to its own form', async ({ page }, info) => {
  await issue(page);
  const today = await page.getByLabel('Cancellation effective date').inputValue();
  await page.getByLabel('Reason for cancellation').fill('Synthetic scheduled closure.');
  await page.getByLabel('Cancellation effective date').fill('2000-01-01');
  await page.getByRole('button', { name: 'Record cancellation and close changes' }).click();
  await expect(page.getByRole('alert')).toContainText('Correct the highlighted fields');
  await expect(page.getByLabel('Reason for cancellation')).toHaveValue('Synthetic scheduled closure.');
  await expect(page.getByLabel('Cancellation effective date')).toHaveAttribute('aria-invalid', 'true');
  await expect(page.getByLabel('Change effective date')).not.toHaveAttribute('aria-invalid', 'true');
  const next = new Date(`${today}T12:00:00Z`); next.setUTCDate(next.getUTCDate() + 1);
  await page.getByLabel('Cancellation effective date').fill(next.toISOString().slice(0,10));
  await page.getByRole('button', { name: 'Record cancellation and close changes' }).click();
  await expect(page.getByRole('heading', { name: 'Cancellation scheduled', exact: true })).toBeVisible();
  await expect(page.getByText('€150.00', { exact: true })).toHaveCount(3);
  await expect(page.getByText('Scheduled', { exact: true })).toBeVisible();
  await expect(page.getByLabel('New insured value (EUR)')).toHaveCount(0);
  await page.reload();
  await expect(page.getByRole('heading', { name: 'Cancellation scheduled', exact: true })).toBeVisible();
  expect(await page.evaluate(() => document.documentElement.scrollWidth <= innerWidth)).toBe(true);
  const directory = resolve('../../../.cache/review'); await mkdir(directory, { recursive: true });
  await page.screenshot({ path: `${directory}/${info.project.name}-scheduled-cancellation.png`, fullPage: true });
});
