import { Component, DestroyRef, inject, output, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule } from '@angular/forms';
import { HttpErrorResponse } from '@angular/common/http';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { Api, PolicyPage, PolicySearchInput, PolicySummary, Problem } from '../../api';
import { calendarDate, euros } from '../../display';

@Component({ selector: 'app-policy-search', imports: [ReactiveFormsModule], templateUrl: './policy-search.html', styleUrl: './policy-search.css' })
export class PolicySearch {
  private readonly api = inject(Api);
  private readonly fb = inject(FormBuilder);
  private readonly destroyRef = inject(DestroyRef);
  readonly opened = output<string>();
  readonly result = signal<PolicyPage | null>(null);
  readonly problem = signal<Problem | null>(null);
  readonly busy = signal(false);
  readonly money = euros;
  readonly date = calendarDate;
  readonly form = this.fb.nonNullable.group({ search: [''], status: this.fb.nonNullable.control<PolicySummary['status'] | ''>(''), pageSize: [20] });
  private applied: PolicySearchInput = {};
  private refreshPending = false;

  constructor() {
    const query = new URLSearchParams(location.search);
    this.form.setValue({ search: query.get('search') ?? '', status: (query.get('status') ?? '') as PolicySummary['status'] | '', pageSize: Number(query.get('pageSize') ?? 20) });
    this.load(this.input(Number(query.get('page') ?? 1)));
  }
  private input(page: number): PolicySearchInput {
    const value = this.form.getRawValue();
    return { search: value.search.trim(), ...(value.status ? { status: value.status } : {}), page, pageSize: value.pageSize };
  }
  search() { this.load(this.input(1)); }
  clear() { this.form.setValue({ search: '', status: '', pageSize: 20 }); this.search(); }
  goToPage(page: number) { this.load({ ...this.applied, page }); }
  refresh() { if (this.problem()) return; if (this.busy()) this.refreshPending = true; else this.load(this.applied); }
  firstRow(page: PolicyPage) { return page.items.length ? (page.page - 1) * page.pageSize + 1 : 0; }
  lastRow(page: PolicyPage) { return page.items.length ? this.firstRow(page) + page.items.length - 1 : 0; }
  errors(field: string) { return this.problem()?.errors[field] ?? []; }
  private load(input: PolicySearchInput) {
    if (this.busy()) return;
    this.busy.set(true); this.problem.set(null); this.result.set(null);
    this.api.search(input).pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: result => {
        this.applied = input; this.result.set(result); this.busy.set(false);
        const query = new URLSearchParams({ view: 'policies' });
        for (const [key,value] of Object.entries(input)) if (value !== undefined && value !== '') query.set(key,String(value));
        history.replaceState(null, '', `?${query}`);
        this.drainRefresh();
      },
      error: (response: HttpErrorResponse) => {
        this.busy.set(false); this.result.set(null);
        this.problem.set(response.error?.code ? response.error : { type: 'urn:northgate-cover:problem:service-unavailable', title: 'Search unavailable', status: response.status || 503, detail: 'The policy service could not be reached. Try the search again.', code: 'SERVICE_UNAVAILABLE', traceId: 'unavailable', errors: {} });
        setTimeout(() => document.querySelector<HTMLElement>('app-policy-search [aria-invalid="true"]')?.focus());
        this.refreshPending = false;
      }
    });
  }
  private drainRefresh() { if (this.refreshPending) { this.refreshPending = false; this.refresh(); } }
}
