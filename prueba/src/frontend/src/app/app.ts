import { Component, DestroyRef, inject, signal, viewChild } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { HttpErrorResponse } from '@angular/common/http';
import { Observable, defer, of, switchMap, tap } from 'rxjs';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { BusinessDateRefresh } from './business-date-refresh';
import { Api, Context, Policy, Problem, Quote, QuoteInput, EndorseInput, CancelInput } from './api';
import { EndorsementForm } from './policies/endorsement-form';
import { CancellationForm } from './policies/cancellation-form';
import { PolicySearch } from './policies/search/policy-search';
import { calendarDate, displayZone, euros, instant } from './display';

@Component({ selector: 'app-root', imports: [ReactiveFormsModule, EndorsementForm, CancellationForm, PolicySearch], templateUrl: './app.html', styleUrl: './app.css' })
export class App {
  private readonly api = inject(Api);
  private readonly fb = inject(FormBuilder);
  private readonly destroyRef = inject(DestroyRef);
  private readonly dateRefresh = inject(BusinessDateRefresh);
  private readonly searchComponent = viewChild(PolicySearch);
  private refreshPending = false;
  readonly context = signal<Context | null>(null);
  readonly quote = signal<Quote | null>(null);
  readonly policy = signal<Policy | null>(null);
  readonly justIssued = signal(false);
  readonly searchView = signal(false);
  private searchLocation = '?view=policies';
  readonly problem = signal<Problem | null>(null);
  readonly busy = signal(false);
  readonly confirmation = signal('');
  readonly mutationForm = signal<'endorsement' | 'cancellation' | null>(null);
  readonly zone = displayZone();
  readonly money = euros;
  readonly date = calendarDate;
  readonly time = (value: string) => instant(value, this.zone);
  readonly form = this.fb.nonNullable.group({ businessName: ['', [Validators.required, Validators.maxLength(200)]], businessType: this.fb.nonNullable.control<QuoteInput['businessType']>('office'), insuredValue: ['100000.00', [Validators.required, Validators.pattern(/^(?:[1-9][0-9]*)\.[0-9]{2}$/)]], startDate: ['', Validators.required] });
  readonly reason = this.fb.nonNullable.control('', [Validators.required, Validators.pattern(/\S/), Validators.maxLength(500)]);
  constructor() {
    this.dateRefresh.requested.pipe(takeUntilDestroyed(this.destroyRef)).subscribe(() => this.refreshCurrentView());
    this.run(() => this.api.context(), context => {
      this.applyContext(context);
      const query = new URLSearchParams(location.search);
      if (query.has('policy')) this.run(() => this.api.policy(query.get('policy')!), value => this.policy.set(value), false);
      else if (query.has('quote')) this.run(() => this.api.quote(query.get('quote')!), value => this.quote.set(value), false);
      else if (query.get('view') === 'policies') this.searchView.set(true);
    }, false);
  }
  create() {
    this.form.markAllAsTouched(); if (this.form.invalid || this.busy()) return;
    this.run(() => { const value = this.form.getRawValue(); value.businessName = value.businessName.trim(); return this.api.create(value); }, quote => { this.quote.set(quote); this.policy.set(null); this.reason.reset(); this.location('quote', quote.id); });
  }
  review(decision: 'approved' | 'rejected') {
    this.reason.markAsTouched(); if (this.reason.invalid || !this.reason.value.trim() || this.busy()) return;
    this.run(() => this.api.review(this.quote()!.id, { decision, reason: this.reason.value.trim() }), quote => this.quote.set(quote));
  }
  issue() { if (!this.busy()) this.run(() => this.api.issue(this.quote()!.id), policy => { this.justIssued.set(true); this.policy.set(policy); this.quote.set(null); this.location('policy', policy.id); }); }
  openExisting() { const id = this.problem()?.existingPolicyId; if (id) this.openPolicy(id); }
  openPolicy(id: string) {
    if (this.busy()) return;
    if (this.searchView()) this.searchLocation = location.search;
    this.confirmation.set('');
    this.justIssued.set(false);
    this.run(() => this.api.policy(id), policy => { this.policy.set(policy); this.quote.set(null); this.searchView.set(false); this.location('policy', policy.id); });
  }
  showSearch() {
    if (this.busy()) return;
    this.quote.set(null); this.policy.set(null); this.problem.set(null); this.confirmation.set('');
    history.replaceState(null, '', this.searchLocation); this.searchView.set(true);
    this.refreshCurrentView();
  }
  endorse(input: EndorseInput) {
    this.mutationForm.set('endorsement');
    this.confirmation.set('');
    this.run(() => this.api.endorse(this.policy()!.id, input), policy => {
      this.policy.set(policy);
      const movement = policy.movements.at(-1)!;
      this.confirmation.set(`Endorsement recorded: ${this.money(movement.amount)} premium movement, effective ${this.date(movement.effectiveDate)}.`);
    });
  }
  cancel(input: CancelInput) {
    if (this.busy()) return;
    this.mutationForm.set('cancellation'); this.confirmation.set('');
    this.run(() => this.api.cancel(this.policy()!.id, input), policy => {
      this.policy.set(policy);
      const movement = policy.movements.at(-1)!;
      this.confirmation.set(`Cancellation recorded: ${this.money(movement.amount)} refund movement, effective ${this.date(movement.effectiveDate)}. Further changes are closed.`);
    });
  }
  reset() { if (this.busy()) return; this.quote.set(null); this.policy.set(null); this.searchView.set(false); this.problem.set(null); this.confirmation.set(''); history.replaceState(null, '', location.pathname); this.refreshCurrentView(); }
  fieldErrors(field: string) { return this.problem()?.errors[field] ?? []; }
  private location(key: string, id: string) { history.replaceState(null, '', `?${key}=${encodeURIComponent(id)}`); }
  private applyContext(context: Context) {
    this.context.set(context);
    if (this.form.controls.startDate.pristine) this.form.controls.startDate.setValue(context.minimumStartDate);
    this.dateRefresh.arm(context);
  }
  private refreshCurrentView() {
    if (this.busy()) { this.refreshPending = true; return; }
    const policyId = this.policy()?.id, quoteId = this.quote()?.id;
    if (policyId) this.run(() => this.api.policy(policyId), policy => this.policy.set(policy), true, true);
    else if (quoteId) this.run(() => this.api.quote(quoteId), quote => this.quote.set(quote), true, true);
    else this.run(() => of(null), () => this.searchComponent()?.refresh(), true, true);
  }
  private drainRefresh() {
    if (!this.busy() && this.refreshPending) { this.refreshPending = false; this.refreshCurrentView(); }
  }
  private run<T>(request: () => Observable<T>, accept: (value: T) => void, refreshContext = true, background = false) {
    if (this.busy()) return;
    const previousProblem = this.problem();
    this.busy.set(true); if (!background) this.problem.set(null);
    const source = refreshContext
      ? this.api.context().pipe(tap(context => this.applyContext(context)), switchMap(request))
      : defer(request);
    source.pipe(takeUntilDestroyed(this.destroyRef)).subscribe({ next: value => { this.busy.set(false); accept(value); this.drainRefresh(); }, error: (response: HttpErrorResponse) => {
      this.busy.set(false); this.problem.set(background && previousProblem ? previousProblem : response.error?.code ? response.error : { type: 'urn:northgate-cover:problem:service-unavailable', title: 'Connection unavailable', status: response.status || 503, detail: 'The API could not be reached. Check that both applications are running, then try again.', code: 'SERVICE_UNAVAILABLE', traceId: 'unavailable', errors: {} });
      setTimeout(() => document.querySelector<HTMLElement>('[aria-invalid="true"]')?.focus());
      this.drainRefresh();
    } });
  }
}
