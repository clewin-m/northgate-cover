import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import type { components, paths } from './api-schema';
export type Quote = components['schemas']['Quote'];
export type Policy = components['schemas']['PolicyDetail'];
export type Context = components['schemas']['ApplicationContext'];
export type Problem = components['schemas']['Problem'];
export type QuoteInput = components['schemas']['CreateQuoteRequest'];
export type EndorseInput = components['schemas']['EndorsePolicyRequest'];
export type CancelInput = components['schemas']['CancelPolicyRequest'];
export type PolicyPage = components['schemas']['PolicyPage'];
export type PolicySummary = components['schemas']['PolicySummary'];
export type PolicySearchInput = NonNullable<paths['/api/policies']['get']['parameters']['query']>;
@Injectable({ providedIn: 'root' })
export class Api {
  private readonly http = inject(HttpClient);
  context() { return this.http.get<Context>('/api/context'); }
  create(input: QuoteInput) { return this.http.post<Quote>('/api/quotes', input); }
  quote(id: string) { return this.http.get<Quote>(`/api/quotes/${encodeURIComponent(id)}`); }
  review(id: string, input: components['schemas']['ReviewQuoteRequest']) { return this.http.post<Quote>(`/api/quotes/${encodeURIComponent(id)}/review`, input); }
  issue(id: string) { return this.http.post<Policy>(`/api/quotes/${encodeURIComponent(id)}/issue`, null); }
  policy(id: string) { return this.http.get<Policy>(`/api/policies/${encodeURIComponent(id)}`); }
  endorse(id: string, input: EndorseInput) { return this.http.post<Policy>(`/api/policies/${encodeURIComponent(id)}/endorsements`, input); }
  cancel(id: string, input: CancelInput) { return this.http.post<Policy>(`/api/policies/${encodeURIComponent(id)}/cancellations`, input); }
  search(input: PolicySearchInput) {
    const params: Record<string, string> = {};
    for (const [key, value] of Object.entries(input)) if (value !== undefined) params[key] = String(value);
    return this.http.get<PolicyPage>('/api/policies', { params });
  }
}
