# Angular-API contract

Status: baseline approved on 2026-12-07 and committed before implementation. `openapi.json` is the machine-readable authority for shapes; `../spec.md` defines business semantics. All ten operations are implemented. Both files must change together when semantics or schemas change. D07's ordering restrictions and final delivery verification limits remain explicit.

## Conventions

- API base path `/api`, camelCase JSON properties, English messages, no authentication, synthetic server-owned actor `agent-demo`.
- UUID identifiers; unique policy numbers formatted `NC-` plus eight digits, allocated atomically and never reused. No promise of gap-free numbering.
- Business types: `office`, `retailShop`, `restaurant`, `workshop`. Currency is always `EUR`.
- Amounts are canonical decimal strings with exactly two decimals, such as `"500000.01"` or `"-120.99"`; negative amounts occur only in signed movements. Input insured value must be EUR 10,000.00-2,000,000.00. Backend decimal arithmetic is authoritative; the browser must not calculate premiums.
- Coverage/effective dates use `YYYY-MM-DD` with no time-zone conversion. Audit/expiry instants use ISO 8601 UTC with `Z`, displayed in the browser-detected zone with a visible label. Never send localized date strings to the API.
- `/api/context` supplies UTC business date, permitted start-date range, currency, and current review-rule metadata. Business-date validation/status use UTC; local display does not alter those rules. Quote expiry is an absolute instant.
- Business-name wire length: 1-200 characters; reason wire length: 1-500 characters. Reject whitespace-only values and trim accepted values for storage. Clients should submit trimmed values. Unknown enum values, malformed dates/UUIDs/JSON, missing fields, and invalid query values fail with the same error schema.
- Optional response properties are omitted when absent, not serialized as null. Timestamps and amounts always retain their documented wire representation.
- Unknown JSON members are rejected as validation failures. All request examples are synthetic.

## Operations

| Method and path | Input | Success | Principal failures |
|---|---|---|---|
| GET `/api/health` | None | 200 `Health`, or 503 if persistence is unavailable | `SERVICE_UNAVAILABLE` |
| GET `/api/context` | None | 200 `ApplicationContext` | Generic safe infrastructure failure |
| POST `/api/quotes` | `CreateQuoteRequest` | 201 `Quote`; Location points to its GET path | 400 `VALIDATION_FAILED` |
| GET `/api/quotes/{quoteId}` | UUID | 200 `Quote` | 404 `QUOTE_NOT_FOUND` |
| POST `/api/quotes/{quoteId}/review` | `ReviewQuoteRequest` | 200 updated `Quote` | 404; 409 `QUOTE_EXPIRED`, `QUOTE_ALREADY_ISSUED`, `QUOTE_REVIEW_NOT_PENDING` |
| POST `/api/quotes/{quoteId}/issue` | No body | 201 `PolicyDetail`; Location points to policy GET | 404; 409 `QUOTE_EXPIRED`, `QUOTE_REVIEW_REQUIRED`, `QUOTE_REJECTED`, `QUOTE_ALREADY_ISSUED` |
| GET `/api/policies` | Optional `search`, `status`, `page`, `pageSize` | 200 `PolicyPage` | 400 invalid filter/pagination |
| GET `/api/policies/{policyId}` | UUID | 200 `PolicyDetail` with full versions/movements | 404 `POLICY_NOT_FOUND` |
| POST `/api/policies/{policyId}/endorsements` | `EndorsePolicyRequest` | 200 updated `PolicyDetail` | 400; 404; 409 `POLICY_NOT_ACTIVE`, `POLICY_CHANGE_CLOSED`, `CHANGE_ORDER_CONFLICT`, `VERSION_CONFLICT` |
| POST `/api/policies/{policyId}/cancellations` | `CancelPolicyRequest` | 200 updated `PolicyDetail` | 400; 404; same policy state/concurrency failures |

Operations document applicable 400 binding failures, 500 safe unexpected failures, and 503 temporary persistence/service failure. Other HTTP failures use the documented default Problem response. A bounded persistence-contention failure is 503 `PERSISTENCE_BUSY`, not a raw SQL exception. The selected provider must still satisfy the normal concurrent issuance acceptance check.

## Quote flow and snapshots

Create example, evaluated with a frozen `2026-12-07T15:00:00Z` clock:

```json
{"businessName":"Synthetic River Office","businessType":"office","insuredValue":"500000.01","startDate":"2026-12-07"}
```

Its annual premium is `"660.00"`, with pending `high-value-v1` review, term through `2027-12-06`, and expiry `2027-01-06T15:00:00Z`. `review` returns the snapshotted rule ID/threshold/explanation and optional decision trace. `ratingRuleId` identifies the snapshotted `standard-v1` rates/loading/minimum.

Quote states are `ready`, `pendingReview`, `approved`, `rejected`, `issued`, and `expired`. `issued` takes precedence after issuance; otherwise expiry takes precedence over review state for eligibility. The review trace is retained even when the quote expires. Ready quotes require no review. Pending quotes accept `{"decision":"approved","reason":"Synthetic exposure reviewed."}` or a rejection; decisions are final for this exercise. Re-review requires a new quote, not editing history.

Issue takes no client premium or actor. It copies the quote, atomically creates the policy, initial version, and positive annual-premium movement, and records a generated issue reason referencing the quote. A replay/conflicting issue response includes `existingPolicyId` for navigation; it does not create another movement. Status conflicts take precedence over request mutation: nothing is partially saved.

## Policy projection and change requests

`PolicyDetail.version` is the latest accepted sequence, including future changes, and is the `expectedVersion` for the next mutation. This is separate from the sequence currently effective. A stale request returns `VERSION_CONFLICT` with no change.

Endorsement is implemented through Domain rules, an Application use case/repository port, and the SQLite transaction adapter. Dates must be today or later within the cover period and on or after the latest accepted effective date (D07). The annual-premium difference is prorated over actual remaining days divided by actual term days (365 or 366), then rounded once to cents away from zero. Zero movements are retained. For a 2027 calendar-year Office policy changing from EUR 100,000.00 to EUR 200,000.00 on July 1, the annual premiums are EUR 150.00 and EUR 240.00; the movement is EUR 45.37. Before July 1 the current insured value/premium remain unchanged, while the new version is visible as scheduled.

The policy projection, new version, and movement commit together. Reads obtain canonical versions/movements from the append-only tables in one database snapshot; mutable projection history copies are not authoritative.

Cancellation uses the same transaction/repository ports and is implemented by a separate module use case and controller. It refunds the annual premium effective on the cancellation date, including accepted future or same-day endorsements, using actual remaining/term days and cent rounding away from zero. For example, a 2027 calendar-year policy initially priced at EUR 150.00, endorsed to EUR 240.00 effective July 1, and cancelled September 1 refunds EUR 80.22 (`240 * 122 / 365`). Its initial and endorsement records remain unchanged; the cancellation adds a version with annual premium `"0.00"` and a negative movement.

Scheduling cancellation immediately closes further endorsements/cancellations under D07. Until its effective UTC business date, status/current premium remain active/in force; on that date status becomes cancelled and premium in force becomes zero. A cancelled policy remains cancelled after its original term ends. Repeating a scheduled cancellation returns `POLICY_CHANGE_CLOSED`; changing an effectively cancelled or expired policy returns `POLICY_NOT_ACTIVE`. Neither appends history. A stale version on an otherwise open policy returns `VERSION_CONFLICT`. Search is still a planned operation.

Example endorsement input: `{"insuredValue":"200000.00","effectiveDate":"2027-07-01","reason":"Synthetic contents increase.","expectedVersion":1}`. Example cancellation input: `{"effectiveDate":"2027-07-01","reason":"Synthetic business closure.","expectedVersion":2}`. Each requires a frozen clock at or before the effective date for acceptance tests.

`versions` includes the initial issue and every subsequent snapshot, with type, sequence, effective date, insured value, annual premium, UTC recording instant, actor, and reason. `movements` includes type, matching version sequence, signed amount, effective date, UTC recording instant, actor, and reason. Cancellation versions have zero annual premium after the effective date; the prior version remains unchanged. Scheduled versions are visible but not presented as today's premium. D07 in `spec.md` restricts ordering and closes changes after a cancellation is accepted.

`status` is calculated using the UTC business date. `coverageHasStarted` distinguishes future-start policies, while `scheduledCancellationDate` is present when a cancellation has been recorded. Use the field with status to distinguish scheduled from effective cancellation. Current annual premium is zero after effective cancellation; otherwise use the version effective today, or the initial agreed version before start.

Search is implemented as case-insensitive literal substring matching on policy number OR business name, combined with an optional exact status filter. Whitespace is trimmed; blank search means no text filter. Matching uses ordinal case-insensitive comparison, including non-ASCII case pairs; `%` and `_` are literal characters, not wildcards. Status accepts exactly `active`, `cancelled`, or `expired`; numeric, unknown, empty, or repeated status values fail validation. Defaults are page 1, pageSize 20; maximum pageSize 100. Order by policy number ascending, then ID. Beyond the final page return an empty `items` array with the actual `totalCount`. Invalid page/pageSize/status returns 400.

Count, selected IDs, and their financial/history-derived projections are read in one database snapshot. The SQLite adapter owns query SQL and its case-matching function; the Application search handler uses a provider-independent port. It applies the same frozen UTC instant to status and current-premium projection. Search/detail parity tests cover future coverage, scheduled endorsements/cancellation, effective cancellation, expiry, and cancelled status after term end.

Under the existing current-version projection rule, an expired uncancelled policy retains its last annual premium as a historical reference. The detail UI labels it Last annual premium and explicitly shows that cover has ended; this does not extend coverage or allow mutations. Cancelled policies return zero premium after their cancellation date.

## Consistent errors

All errors are `application/problem+json` with required `type`, `title`, `status`, `detail`, `code`, `traceId`, and `errors`. `errors` maps field names to English message arrays; use `{}` for non-field failures. Top-level `code` is stable and machine-readable. `existingPolicyId` is optional and appears only for duplicate issuance when known. Use a generic safe `INTERNAL_ERROR` message for unexpected failures.

```json
{
  "type":"urn:northgate-cover:problem:quote-review-required",
  "title":"Quote review required",
  "status":409,
  "detail":"Approve this quote before issuing a policy.",
  "code":"QUOTE_REVIEW_REQUIRED",
  "traceId":"synthetic-request-001",
  "errors":{}
}
```

The frontend displays the summary and relevant field errors, preserves input, focuses the first invalid control when appropriate, and clears its loading state. It offers review/navigation actions for actionable state errors. A disabled Issue button does not replace server-side enforcement. UI copy stays English independently of the user's time zone.

## Maintenance and verification

Use OpenAPI 3.1.0 and stable operation IDs. Generate frontend types from `openapi.json`; do not edit generated files. The .NET runtime document at `/openapi/v1.json` must describe implemented operations consistently. Contract checks compare its operation/schema shape and validate actual response examples; type freshness checks detect unregenerated transport types. During incremental delivery, pending operations are named explicitly and never claimed implemented because they exist in the target contract. See `../plan.md` for the update sequence and `../tasks.md` for approval gates.
