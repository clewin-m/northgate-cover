import { TestBed } from '@angular/core/testing';
import { By } from '@angular/platform-browser';
import { HttpErrorResponse } from '@angular/common/http';
import { of, Subject, throwError } from 'rxjs';
import { afterEach, beforeEach, expect, it, vi } from 'vitest';
import { App } from './app';
import { Api, Context, Policy, PolicyPage, Problem, Quote, QuoteInput } from './api';
import { BusinessDateRefresh } from './business-date-refresh';
import { EndorsementForm } from './policies/endorsement-form';
import { CancellationForm } from './policies/cancellation-form';
import { PolicySearch } from './policies/search/policy-search';

const before: Context = { serverTime:'2026-12-07T23:59:00Z', businessDate:'2026-12-07', businessTimeZone:'UTC', minimumStartDate:'2026-12-07', maximumStartDate:'2027-02-05', currency:'EUR', reviewRule:{ruleId:'high-value-v1',threshold:'500000.00',comparison:'greaterThan'} };
const after: Context = { ...before, serverTime:'2026-12-08T00:01:00Z', businessDate:'2026-12-08', minimumStartDate:'2026-12-08', maximumStartDate:'2027-02-06' };
const initial: Policy = {
  id:'10000000-0000-4000-8000-000000000001', quoteId:'20000000-0000-4000-8000-000000000001', policyNumber:'NC-00000001', businessName:'Synthetic Rollover Office', businessType:'office',
  startDate:'2026-12-07',endDate:'2027-12-06',endDateExclusive:'2027-12-07',currency:'EUR',status:'active',coverageHasStarted:true,insuredValue:'100000.00',annualPremiumInForce:'150.00',version:2,issuedAt:'2026-12-07T15:00:00Z',
  versions:[
    {id:'30000000-0000-4000-8000-000000000001',sequence:1,type:'issue',effectiveDate:'2026-12-07',insuredValue:'100000.00',annualPremium:'150.00',recordedAt:'2026-12-07T15:00:00Z',actor:'agent-demo',reason:'Synthetic issue.'},
    {id:'30000000-0000-4000-8000-000000000002',sequence:2,type:'endorsement',effectiveDate:'2026-12-08',insuredValue:'200000.00',annualPremium:'240.00',recordedAt:'2026-12-07T20:00:00Z',actor:'agent-demo',reason:'Synthetic future contents.'}
  ],
  movements:[
    {id:'40000000-0000-4000-8000-000000000001',versionSequence:1,type:'issue',amount:'150.00',effectiveDate:'2026-12-07',recordedAt:'2026-12-07T15:00:00Z',actor:'agent-demo',reason:'Synthetic issue.'},
    {id:'40000000-0000-4000-8000-000000000002',versionSequence:2,type:'endorsement',amount:'89.75',effectiveDate:'2026-12-08',recordedAt:'2026-12-07T20:00:00Z',actor:'agent-demo',reason:'Synthetic future contents.'}
  ]
};
const effective: Policy = {...initial,insuredValue:'200000.00',annualPremiumInForce:'240.00'};
const ready: Quote = { id:initial.quoteId,businessName:initial.businessName,businessType:'office',insuredValue:'100000.00',startDate:'2026-12-07',endDate:'2027-12-06',endDateExclusive:'2027-12-07',annualPremium:'150.00',currency:'EUR',createdAt:'2026-11-08T00:00:00Z',expiresAt:'2026-12-08T00:00:00Z',ratingRuleId:'standard-v1',status:'ready',review:{ruleId:'high-value-v1',threshold:'500000.00',required:false,explanation:'Human review is not required for this insured value.',state:'notRequired'} };

beforeEach(() => {
  vi.useFakeTimers({toFake:['Date']}); vi.setSystemTime(new Date(before.serverTime));
  vi.spyOn(document,'hidden','get').mockReturnValue(false);
});
afterEach(() => { TestBed.resetTestingModule(); vi.restoreAllMocks(); vi.useRealTimers(); history.replaceState(null,'','/'); });

function harness(url = `/?policy=${initial.id}`) {
  let context = before, policy = initial, quote = ready;
  const {versions,movements,...summary} = initial;
  const page: PolicyPage = {items:[summary],totalCount:6,page:2,pageSize:5};
  const api = {
    context:vi.fn(()=>of(context)), policy:vi.fn(()=>of(policy)), quote:vi.fn(()=>of(quote)), search:vi.fn(()=>of(page)),
    create:vi.fn((input:QuoteInput)=>of({...ready,...input})), endorse:vi.fn(()=>of(effective))
  };
  history.replaceState(null,'',url);
  TestBed.configureTestingModule({imports:[App],providers:[{provide:Api,useValue:api}]});
  const fixture = TestBed.createComponent(App); fixture.detectChanges();
  return {fixture,api,app:fixture.componentInstance,nextDay:()=>{context=after;policy=effective;quote={...ready,status:'expired'};vi.setSystemTime(new Date(after.serverTime));}};
}
function scheduledVersion(fixture:ReturnType<typeof harness>['fixture']) {
  return fixture.nativeElement.querySelectorAll('table')[0].querySelectorAll('tbody tr')[1].textContent as string;
}

it('reloads context and effective policy together when the agent reloads after UTC midnight', () => {
  const {fixture,app,api,nextDay}=harness(); expect(scheduledVersion(fixture)).toContain('Scheduled');
  nextDay(); app.openPolicy(initial.id); fixture.detectChanges();
  expect(app.context()?.businessDate).toBe(after.businessDate);
  expect(app.policy()?.annualPremiumInForce).toBe('240.00');
  expect(scheduledVersion(fixture)).not.toContain('Scheduled'); expect(api.context).toHaveBeenCalledTimes(2);
});

it('automatically refreshes at the server-derived midnight even with a different browser clock', () => {
  vi.useFakeTimers({toFake:['Date','setTimeout','clearTimeout']});
  vi.setSystemTime(new Date('2030-01-01T12:00:00Z'));
  const {fixture,app,api,nextDay}=harness();
  nextDay(); vi.setSystemTime(new Date('2030-01-01T12:00:00Z'));
  vi.advanceTimersByTime(1_000); expect(api.context).toHaveBeenCalledTimes(1);
  vi.advanceTimersByTime(59_251); fixture.detectChanges();
  expect(api.context).toHaveBeenCalledTimes(2);
  expect(app.context()?.businessDate).toBe(after.businessDate);
  expect(app.policy()?.annualPremiumInForce).toBe('240.00'); expect(scheduledVersion(fixture)).not.toContain('Scheduled');
});

it('refreshes on browser resume without discarding edited endorsement or cancellation fields', () => {
  const {fixture,app,nextDay}=harness();
  const endorsement = fixture.debugElement.query(By.directive(EndorsementForm)).componentInstance as EndorsementForm;
  const cancellation = fixture.debugElement.query(By.directive(CancellationForm)).componentInstance as CancellationForm;
  endorsement.form.setValue({insuredValue:'260000.00',effectiveDate:'2026-12-10',reason:'Synthetic draft increase.'});
  for(const control of Object.values(endorsement.form.controls)) control.markAsDirty();
  cancellation.form.setValue({effectiveDate:'2026-12-11',reason:'Synthetic draft closure.'});
  for(const control of Object.values(cancellation.form.controls)) control.markAsDirty();
  nextDay(); window.dispatchEvent(new Event('focus')); fixture.detectChanges();
  expect(app.policy()?.annualPremiumInForce).toBe('240.00');
  expect(endorsement.form.getRawValue()).toEqual({insuredValue:'260000.00',effectiveDate:'2026-12-10',reason:'Synthetic draft increase.'});
  expect(cancellation.form.getRawValue()).toEqual({effectiveDate:'2026-12-11',reason:'Synthetic draft closure.'});
});

it.each([false,true])('updates quote date bounds and preserves edited fields (explicit date: %s)', editedDate => {
  const {fixture,app,nextDay}=harness('/');
  app.form.controls.businessName.setValue('Synthetic saved draft'); app.form.controls.businessName.markAsDirty();
  app.form.controls.insuredValue.setValue('200000.00'); app.form.controls.insuredValue.markAsDirty();
  if(editedDate){app.form.controls.startDate.setValue('2026-12-20');app.form.controls.startDate.markAsDirty();}
  nextDay(); window.dispatchEvent(new Event('focus')); fixture.detectChanges();
  expect(app.form.controls.businessName.value).toBe('Synthetic saved draft');
  expect(app.form.controls.insuredValue.value).toBe('200000.00');
  expect(app.form.controls.startDate.value).toBe(editedDate?'2026-12-20':after.minimumStartDate);
  const input=fixture.nativeElement.querySelector('#startDate') as HTMLInputElement;
  expect(input.min).toBe(after.minimumStartDate); expect(input.max).toBe(after.maximumStartDate);
});

it('refreshes the untouched default date before constructing a quote request', () => {
  const {app,api,nextDay}=harness('/'); app.form.controls.businessName.setValue('Synthetic next-day quote');
  nextDay(); app.create();
  expect(api.create).toHaveBeenCalledWith(expect.objectContaining({startDate:after.minimumStartDate}));
});

it('retains existing action errors during a background refresh', () => {
  const {fixture,app,api,nextDay}=harness();
  const error:Problem={type:'urn:northgate-cover:problem:version-conflict',title:'Version conflict',status:409,detail:'Reload this policy.',code:'VERSION_CONFLICT',traceId:'synthetic-audit',errors:{}};
  api.endorse.mockReturnValue(throwError(()=>new HttpErrorResponse({status:409,error})));
  app.endorse({insuredValue:'200000.00',effectiveDate:'2026-12-08',reason:'Synthetic draft.',expectedVersion:2});
  expect(app.problem()?.code).toBe('VERSION_CONFLICT');
  nextDay(); window.dispatchEvent(new Event('focus')); fixture.detectChanges();
  expect(app.context()?.businessDate).toBe(after.businessDate); expect(app.problem()?.code).toBe('VERSION_CONFLICT');
});

it('queues a day refresh while a request is in flight and applies the current projection afterward', () => {
  const {fixture,app,api,nextDay}=harness(); const pending=new Subject<Policy>();
  api.policy.mockReturnValueOnce(pending.asObservable()); app.openPolicy(initial.id);
  nextDay(); window.dispatchEvent(new Event('focus')); expect(app.busy()).toBe(true); expect(api.context).toHaveBeenCalledTimes(2);
  pending.next(initial); pending.complete(); fixture.detectChanges();
  expect(api.context).toHaveBeenCalledTimes(3); expect(app.busy()).toBe(false);
  expect(app.policy()?.annualPremiumInForce).toBe('240.00'); expect(scheduledVersion(fixture)).not.toContain('Scheduled');
});

it('refreshes a visible quote into its expired state on resume', () => {
  const {fixture,app,nextDay}=harness(`/?quote=${ready.id}`); expect(app.quote()?.status).toBe('ready');
  nextDay(); window.dispatchEvent(new Event('focus')); fixture.detectChanges();
  expect(app.quote()?.status).toBe('expired'); expect(fixture.nativeElement.textContent).toContain('Quote expired');
});

it('refreshes the applied search page while preserving an unsent filter draft', () => {
  const {fixture,api,nextDay}=harness('/?view=policies&search=Synthetic&page=2&pageSize=5&status=active');
  const search=fixture.debugElement.query(By.directive(PolicySearch)).componentInstance as PolicySearch;
  search.form.controls.search.setValue('Unsent filter draft'); search.form.controls.search.markAsDirty();
  nextDay(); window.dispatchEvent(new Event('focus')); fixture.detectChanges();
  expect(api.search).toHaveBeenLastCalledWith({search:'Synthetic',status:'active',page:2,pageSize:5});
  expect(api.search).toHaveBeenCalledTimes(2); expect(search.form.controls.search.value).toBe('Unsent filter draft');
});

it('removes midnight and resume callbacks when the owner is destroyed', () => {
  vi.useFakeTimers({toFake:['Date','setTimeout','clearTimeout']});
  const refresh=TestBed.inject(BusinessDateRefresh), requested=vi.fn(); refresh.requested.subscribe(requested); refresh.arm(before);
  TestBed.resetTestingModule(); window.dispatchEvent(new Event('focus')); vi.advanceTimersByTime(70_000);
  expect(requested).not.toHaveBeenCalled();
});

it('preserves search validation feedback during a background refresh', () => {
  const {fixture,api,nextDay}=harness('/?view=policies&search=Synthetic&page=2&pageSize=5');
  const search=fixture.debugElement.query(By.directive(PolicySearch)).componentInstance as PolicySearch;
  const error:Problem={type:'urn:northgate-cover:problem:validation-failed',title:'Validation failed',status:400,detail:'Correct the highlighted fields.',code:'VALIDATION_FAILED',traceId:'synthetic-search-audit',errors:{search:['Synthetic field error.']}};
  api.search.mockReturnValue(throwError(()=>new HttpErrorResponse({status:400,error})));
  search.form.controls.search.setValue('Synthetic retained input'); search.search();
  nextDay(); window.dispatchEvent(new Event('focus')); fixture.detectChanges();
  expect(api.search).toHaveBeenCalledTimes(2); expect(search.problem()?.traceId).toBe('synthetic-search-audit');
  expect(search.form.controls.search.value).toBe('Synthetic retained input');
});
