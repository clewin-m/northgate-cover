import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { HttpErrorResponse } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Api, Context, Policy, Problem, Quote, QuoteInput, EndorseInput, CancelInput } from './api';
import { EndorsementForm } from './policies/endorsement-form';
import { CancellationForm } from './policies/cancellation-form';
import { PolicySearch } from './policies/search/policy-search';
import { calendarDate, displayZone, euros, instant } from './display';

@Component({ selector: 'app-root', imports: [ReactiveFormsModule, EndorsementForm, CancellationForm, PolicySearch], templateUrl: './app.html', styleUrl: './app.css' })
export class App {
  private readonly api = inject(Api);
  private readonly fb = inject(FormBuilder);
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
    this.run(this.api.context(), context => {
      this.context.set(context); this.form.controls.startDate.setValue(context.minimumStartDate);
      const query = new URLSearchParams(location.search);
      if (query.has('policy')) this.run(this.api.policy(query.get('policy')!), value => this.policy.set(value));
      else if (query.has('quote')) this.run(this.api.quote(query.get('quote')!), value => this.quote.set(value));
      else if (query.get('view') === 'policies') this.searchView.set(true);
    });
  }
  create() {
    this.form.markAllAsTouched(); if (this.form.invalid || this.busy()) return;
    const value = this.form.getRawValue(); value.businessName = value.businessName.trim();
    this.run(this.api.create(value), quote => { this.quote.set(quote); this.policy.set(null); this.reason.reset(); this.location('quote', quote.id); });
  }
  review(decision: 'approved' | 'rejected') {
    this.reason.markAsTouched(); if (this.reason.invalid || !this.reason.value.trim() || this.busy()) return;
    this.run(this.api.review(this.quote()!.id, { decision, reason: this.reason.value.trim() }), quote => this.quote.set(quote));
  }
  issue() { if (!this.busy()) this.run(this.api.issue(this.quote()!.id), policy => { this.justIssued.set(true); this.policy.set(policy); this.quote.set(null); this.location('policy', policy.id); }); }
  openExisting() { const id = this.problem()?.existingPolicyId; if (id) this.openPolicy(id); }
  openPolicy(id: string) {
    if (this.searchView()) this.searchLocation = location.search;
    this.confirmation.set('');
    this.justIssued.set(false);
    this.run(this.api.policy(id), policy => { this.policy.set(policy); this.quote.set(null); this.searchView.set(false); this.location('policy', policy.id); });
  }
  showSearch() {
    if (this.busy()) return;
    this.quote.set(null); this.policy.set(null); this.problem.set(null); this.confirmation.set('');
    history.replaceState(null, '', this.searchLocation); this.searchView.set(true);
  }
  endorse(input: EndorseInput) {
    this.mutationForm.set('endorsement');
    this.confirmation.set('');
    this.run(this.api.endorse(this.policy()!.id, input), policy => {
      this.policy.set(policy);
      const movement = policy.movements.at(-1)!;
      this.confirmation.set(`Endorsement recorded: ${this.money(movement.amount)} premium movement, effective ${this.date(movement.effectiveDate)}.`);
    });
  }
  cancel(input: CancelInput) {
    if (this.busy()) return;
    this.mutationForm.set('cancellation'); this.confirmation.set('');
    this.run(this.api.cancel(this.policy()!.id, input), policy => {
      this.policy.set(policy);
      const movement = policy.movements.at(-1)!;
      this.confirmation.set(`Cancellation recorded: ${this.money(movement.amount)} refund movement, effective ${this.date(movement.effectiveDate)}. Further changes are closed.`);
    });
  }
  reset() { this.quote.set(null); this.policy.set(null); this.searchView.set(false); this.problem.set(null); this.confirmation.set(''); history.replaceState(null, '', location.pathname); }
  fieldErrors(field: string) { return this.problem()?.errors[field] ?? []; }
  private location(key: string, id: string) { history.replaceState(null, '', `?${key}=${encodeURIComponent(id)}`); }
  private run<T>(request: Observable<T>, accept: (value: T) => void) {
    this.busy.set(true); this.problem.set(null);
    request.subscribe({ next: value => { this.busy.set(false); accept(value); }, error: (response: HttpErrorResponse) => {
      this.busy.set(false); this.problem.set(response.error?.code ? response.error : { type: 'urn:northgate-cover:problem:service-unavailable', title: 'Connection unavailable', status: response.status || 503, detail: 'The API could not be reached. Check that both applications are running, then try again.', code: 'SERVICE_UNAVAILABLE', traceId: 'unavailable', errors: {} });
      setTimeout(() => document.querySelector<HTMLElement>('[aria-invalid="true"]')?.focus());
    } });
  }
}
