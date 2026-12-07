import { expect, test, APIRequestContext } from '@playwright/test';
import { randomUUID } from 'node:crypto';
import { mkdir } from 'node:fs/promises';
import { resolve } from 'node:path';

async function seed(request: APIRequestContext, count: number) {
  const group = `Synthetic Search ${randomUUID().slice(0,8)}`;
  const context = await (await request.get('/api/context')).json();
  const policies: Array<{id:string;policyNumber:string}> = [];
  for (let index=0;index<count;index++) {
    const quoteResponse = await request.post('/api/quotes', { data: {businessName:`${group} Business ${index+1}`,businessType:'office',insuredValue:'100000.00',startDate:context.minimumStartDate} });
    expect(quoteResponse.status()).toBe(201);
    const quote = await quoteResponse.json();
    const issued = await request.post(`/api/quotes/${quote.id}/issue`); expect(issued.status()).toBe(201);
    policies.push(await issued.json());
  }
  return { group, policies, businessDate: context.businessDate };
}

test('agent searches, paginates, opens history and returns to preserved filters', async ({page,request}, info) => {
  const {group,policies,businessDate} = await seed(request,6);
  expect((await request.post(`/api/policies/${policies[4].id}/cancellations`,{data:{effectiveDate:businessDate,reason:'Synthetic search filter fixture.',expectedVersion:1}})).status()).toBe(200);
  await page.goto('/'); await page.getByRole('button',{name:'Policies',exact:true}).click();
  await page.getByLabel('Policy number or business name').fill(group.toUpperCase());
  await page.getByLabel('Policies per page').selectOption({label:'5'});
  await expect(page.getByRole('button',{name:'Search policies',exact:true})).toBeEnabled();
  await page.getByRole('button',{name:'Search policies',exact:true}).click();
  await expect(page.getByRole('status')).toContainText('Showing 1 to 5 of 6 policies. Page 1.');
  await expect(page.getByRole('button',{name:'Previous page',exact:true})).toBeDisabled();
  const directory = resolve('../../../.cache/review'); await mkdir(directory,{recursive:true});
  await page.screenshot({path:`${directory}/${info.project.name}-search.png`,fullPage:true});
  await page.getByRole('button',{name:'Next page',exact:true}).click();
  await expect(page.getByRole('status')).toContainText('Showing 6 to 6 of 6 policies. Page 2.');
  await expect(page.getByRole('button',{name:'Next page',exact:true})).toBeDisabled();
  await page.getByRole('button',{name:policies[5].policyNumber,exact:true}).click();
  await expect(page.getByRole('heading',{name:'Policy details',exact:true})).toBeVisible();
  await expect(page.getByRole('heading',{name:'Premium movements',exact:true})).toBeVisible();
  await expect(page.getByRole('columnheader',{name:'Insured value',exact:true})).toBeVisible();
  await page.getByRole('button',{name:'Policies',exact:true}).click();
  await expect(page.getByRole('status')).toContainText('Showing 6 to 6 of 6 policies. Page 2.');
  await expect(page.getByLabel('Policy number or business name')).toHaveValue(group.toUpperCase());
  await page.getByLabel('Policy status').selectOption('cancelled');
  await page.getByRole('button',{name:'Search policies',exact:true}).click();
  await expect(page.getByRole('status')).toContainText('Showing 1 to 1 of 1 policies. Page 1.');
  await expect(page.getByRole('button',{name:policies[4].policyNumber,exact:true})).toBeVisible();
  await expect(page.getByText('€0.00',{exact:true})).toBeVisible();
  await page.reload();
  await expect(page.getByRole('status')).toContainText('Showing 1 to 1 of 1 policies. Page 1.');
  await expect(page.getByLabel('Policy status')).toHaveValue('cancelled');
  expect(await page.evaluate(()=>document.documentElement.scrollWidth <= innerWidth)).toBe(true);
});

test('empty results, an out-of-range page and invalid query all offer recovery', async ({page,request},info) => {
  const {policies} = await seed(request,1);
  const query = `view=policies&search=${policies[0].policyNumber}&pageSize=5`;
  await page.goto(`/?${query}&page=999`);
  await expect(page.getByRole('heading',{name:'No policies on this page',exact:true})).toBeVisible();
  await page.getByRole('button',{name:'Return to first page',exact:true}).click();
  await expect(page.getByRole('button',{name:policies[0].policyNumber,exact:true})).toBeVisible();
  await page.goto(`/?${query}&page=0`);
  await expect(page.getByRole('alert')).toContainText('Correct the highlighted fields');
  await expect(page.getByLabel('Policy number or business name')).toHaveValue(policies[0].policyNumber);
  await page.getByRole('button',{name:'Return to first page',exact:true}).click();
  await expect(page.getByRole('button',{name:policies[0].policyNumber,exact:true})).toBeVisible();
  await page.getByLabel('Policy number or business name').fill(`Synthetic Missing ${randomUUID()}`);
  await page.getByRole('button',{name:'Search policies',exact:true}).click();
  await expect(page.getByRole('heading',{name:'No matching policies',exact:true})).toBeVisible();
  await expect(page.getByRole('button',{name:'Next page',exact:true})).toBeDisabled();
  const directory=resolve('../../../.cache/review'); await mkdir(directory,{recursive:true});
  await page.screenshot({path:`${directory}/${info.project.name}-search-empty.png`,fullPage:true});
  await page.getByRole('button',{name:'Clear filters',exact:true}).click();
  await expect(page.getByRole('heading',{name:'No matching policies',exact:true})).toHaveCount(0);
  await expect(page.getByLabel('Policy number or business name')).toHaveValue('');
});
