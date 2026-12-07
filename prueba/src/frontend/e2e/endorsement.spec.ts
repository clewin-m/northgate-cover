import { expect, test } from '@playwright/test';
import { mkdir } from 'node:fs/promises';
import { resolve } from 'node:path';

test('agent endorses a policy and sees current values and immutable history after reload', async ({ page }, info) => {
  await page.goto('/');
  await page.getByLabel('Business name', { exact: true }).fill('Synthetic Endorsement Browser Office');
  await expect(page.getByRole('button', { name: 'Calculate quote' })).toBeEnabled();
  await page.getByRole('button', { name: 'Calculate quote' }).click();
  await page.getByRole('button', { name: 'Issue policy', exact: true }).click();
  await expect(page.getByRole('heading', { name: 'Policy issued', exact: true })).toBeVisible();
  await page.getByLabel('New insured value (EUR)').fill('200000.00');
  await page.getByLabel('Reason for the change').fill('Synthetic additional contents.');
  await page.getByRole('button', { name: 'Record endorsement' }).click();
  await expect(page.getByRole('status')).toContainText('Endorsement recorded');
  await expect(page.getByRole('heading', { name: 'Policy details', exact: true })).toBeVisible();
  await expect(page.getByRole('row').filter({ hasText: 'endorsement' })).toHaveCount(2);
  await page.reload();
  await expect(page.getByRole('row').filter({ hasText: 'endorsement' })).toHaveCount(2);
  await expect(page.getByText('€240.00', { exact: true })).toHaveCount(2);
  expect(await page.evaluate(() => document.documentElement.scrollWidth <= innerWidth)).toBe(true);
  const directory = resolve('../../../.cache/review'); await mkdir(directory, { recursive: true });
  await page.screenshot({ path: `${directory}/${info.project.name}-endorsement.png`, fullPage: true });
});

test('future endorsement stays scheduled and API validation retains the agent input', async ({ page }) => {
  await page.goto('/'); await page.getByLabel('Business name', { exact: true }).fill('Synthetic Scheduled Office');
  await expect(page.getByRole('button', { name: 'Calculate quote' })).toBeEnabled();
  await page.getByRole('button', { name: 'Calculate quote' }).click(); await page.getByRole('button', { name: 'Issue policy', exact: true }).click();
  const current = await page.getByLabel('Change effective date').inputValue();
  const date = new Date(`${current}T12:00:00Z`); date.setUTCDate(date.getUTCDate() + 1);
  await page.getByLabel('Change effective date').fill(date.toISOString().slice(0,10));
  await page.getByLabel('New insured value (EUR)').fill('9999.99');
  await page.getByLabel('Reason for the change').fill('Synthetic scheduled increase.');
  await page.getByRole('button', { name: 'Record endorsement' }).click();
  await expect(page.getByRole('alert')).toContainText('Correct the highlighted fields');
  await expect(page.getByLabel('Reason for the change')).toHaveValue('Synthetic scheduled increase.');
  await page.getByLabel('New insured value (EUR)').fill('200000.00'); await page.getByRole('button', { name: 'Record endorsement' }).click();
  await expect(page.getByText('Scheduled', { exact: true })).toBeVisible();
  await expect(page.getByText('€150.00', { exact: true })).toHaveCount(3);
  await expect(page.getByText('€240.00', { exact: true })).toHaveCount(1);
});
