# Increment tasks and evidence

Unchecked means pending. Checked tasks record completed work; actual test evidence and its scope appear in `ai-log.md`. Update this file in each increment.

## Increment 0: specification baseline

- [x] Read root README and the assessment; inspect scoped structure, working tree, and history without accessing `cuestionario/`.
- [x] Check installed Spec Kit/Impeccable and runtime tooling; record actual findings in `ai-log.md`.
- [x] Draft constitution, R01-R07/NFR1-NFR2 criteria, and explicit assumptions/limitations.
- [x] Incorporate the user's OpenAPI, database-alternatives, and local-time-display corrections.
- [x] Compare SQLite/PostgreSQL; record the user's explicit SQLite approval and future PostgreSQL scaling considerations.
- [x] Draft the machine-readable OpenAPI contract and explanatory API document.
- [x] Run targeted specification structure/reference/example, numeric/date, time-zone, link/whitespace, and scoped-diff checks; record results and their limits in `ai-log.md` (not full OpenAPI validation or application tests).
- [x] Present specification-only diff and obtain approval, including persistence recommendation (2026-12-07).
- [x] Create the approved descriptive specification-only commit before implementation (`b5a7131`).

## Increment 1: first real end-to-end slice

- [x] Pin compatible runtimes/dependencies; scaffold only in assessment-authorized directories after the specification commit.
- [x] Implement `/api/context`, `/api/health`, quote create/get/review/issue, and policy detail (R01, R02, R07; initial R05).
- [x] Add selected-provider migrations, unique quote ID, history guards, transactions, and isolated file-backed persistence tests (NFR1).
- [x] Add uniform error handling for binding, validation, not-found, and domain failures (NFR2).
- [x] Add full OpenAPI validation, runtime OpenAPI, generated Angular types/HttpClient integration, and contract conformance/freshness commands.
- [x] Build quote/review/issue/detail UI with meaningful states/errors and local timestamp display; preserve date-only values.
- [x] Establish startup and one-shot test commands, preferring Compose when verified.
- [x] Verify all four rates, minimum/loading/insured-value boundaries, start-date boundaries, expiry instant, and valid issuance after start date.
- [x] Verify pending/rejected review blocks issuance, approval permits it, and rule snapshots do not change with configuration.
- [x] Verify duplicate/concurrent issuance produces one policy, initial version, and movement; failures roll back.
- [x] Verify restart survival and rejected historical update/delete.
- [x] Verify actual success/error schemas, generated-type freshness, meaningful UI errors, date-only stability, and Bogota/Madrid timestamp display including daylight-saving behavior.
- [x] Complete real-browser ordinary/reviewed flows and bounded desktop/narrow-viewport inspection.
- [x] Present diff, checks and live browser demonstration; obtain approval for the first increment and architecture correction (2026-12-07).

## Architecture correction: first-increment review

Before adding endorsement behavior, finish the architecture correction requested during first-increment review:

- [x] Separate Domain/Application/Infrastructure/API projects with enforced inward dependencies and module folders.
- [x] Move business invariants into aggregates and rating/value objects; use provider-free application ports/use cases.
- [x] Replace the all-purpose Store/API contract file with module repositories, persistence records, controllers, and DTOs.
- [x] Preserve existing JSON/SQLite data, numbering, transaction/concurrency guarantees, HTTP payloads, and OpenAPI operation IDs.
- [x] Complete and record final architecture/domain/regression/contract/browser, solution/Docker/lockfile/doc, and existing-volume compatibility checks (33 backend tests, 6 browser cases, contract checks, and saved-record comparison passed).
- [x] Record the user's architecture correction and clarification that SQLite is the sole provider.
- [x] Present the revised increment and live walkthrough; obtain user approval (2026-12-07).
- [x] Create the approved first-increment commit (`e06d16f`); retain the omitted README changes for the next reviewed diff without rewriting history.

## Increment 2: endorsement

- [x] Implement value/effective-date/reason validation, concurrency version, rating/proration, and atomic version/movement append (R03 subject to D07, NFR1/NFR2).
- [x] Add current/scheduled premium display; cover increase/decrease/zero movement, first/last day, leap term, half-cent rounding, stale version, and D07 conflicts.
- [x] Read canonical history from guarded tables in a coherent transaction; verify rollback, restart survival, and projection-copy tampering.
- [x] Update OpenAPI delivery status, regenerate unchanged transport shapes, and verify runtime/response conformance.
- [x] Present final diff/check results and live browser walkthrough; obtain separate endorsement commit approval (2026-12-07).
- [x] Create the approved endorsement commit, including the carried README (`d0b3876`).

## Increment 3: cancellation

- [x] Implement effective-date refund, version/movement append, scheduled/effective status, and post-cancellation change prevention (R04 subject to D07).
- [x] Verify refund uses the premium effective at cancellation, sign/rounding, term boundaries, repeat cancellation, stale version, D07 lock, transaction rollback, and restart survival (59 backend cases passed).
- [x] Update OpenAPI, regenerate unchanged transport shapes, and verify nine runtime operations plus actual cancellation/error response schemas.
- [x] Complete real desktop/mobile browser flows and bounded screenshot review (14 browser cases passed).
- [x] Present the final diff/check results and live walkthrough; obtain cancellation commit approval (2026-12-07).
- [x] Create the approved cancellation commit (`9e998c9`).

## Increment 4: history and search

- [x] Complete version insured-value display and distinguish newly issued, existing, and expired policy detail; retain movement audit/time-zone/date-only behavior (R05).
- [x] Add policy number/name search, status filter, stable pagination, empty states, and invalid-query errors (R06).
- [x] Verify current/future/cancelled/expired projections and search/detail parity with a frozen clock (75 native backend cases passed after C17).
- [x] Update all ten OpenAPI operation delivery statuses and regenerate unchanged transport shapes.
- [x] Complete final container/contract/browser checks: 75 backend tests, 3 Angular tests, all ten runtime operations/response checks, and 18 real desktop/mobile cases passed; inspect search/empty screenshots once.
- [x] Present diff and live walkthrough; obtain history/search commit approval (2026-12-07).
- [x] Create the approved history/search commit (`039d8a4`).

## Increment 5: final reserved verification

- [x] Stop optional feature work for the final reserved verification phase.
- [x] Reproduce the selected setup from a clean detached technical checkout at `039d8a4`, excluding questionnaire paths, without copied build/package/database artifacts.
- [x] Run documented container/native restore/test/build commands and all 18 real-browser cases against the isolated API; all 75 backend, 3 Angular, and ten-operation contract checks pass.
- [x] Restart API/web services and verify exact saved quote/policy JSON, search and mutation lock; preserve both SQLite volumes and the original demo.
- [x] Complete root README sections with tools/models, actual corrections, discarded options, verified commands/URL/prerequisites, and limits. Preserve original assessment wording and leave questionnaire work untouched.
- [x] Report exercised coverage honestly, including partial R03/R04 scope under D07; distinguish clean-checkout technical verification from deployment.
- [x] Present final diff and results and obtain documentation commit approval (2026-12-07). Do not push or rewrite history.

## Post-delivery requirement audit

- [x] Re-read the original statement and cross-check R01-R07/NFR1-NFR2 against Domain, API, persistence, Angular, tests, and delivery evidence at `5b003da`.
- [x] Rerun 75 backend cases, 3 committed Angular cases, all ten live contract operations, and all 18 real-API desktop/mobile cases; all pass.
- [x] Reproduce the UTC-rollover cached-context UI mismatch in an isolated component diagnostic; remove the temporary test from the verification checkout. This diagnostic observes a defect, not a corrected behavior.
- [x] Correct stale contract prose that still called search planned and called the captured runtime instant frozen. No transport or runtime change.
- [x] Refresh the business-date context/date bounds and scheduled labels across a UTC day change, preserving edited form data; add twelve permanent regression checks (fifteen Angular cases total).
- [x] Record the user's decision to retain D07 as disclosed partial R03/R04 scope; document the financial rationale and future extension in ADR 003. Unrestricted timeline insertion remains deferred.

## UTC rollover correction plan

- Refresh server context before actions, at the server-derived UTC midnight, and on browser resume; refresh the visible policy/quote/list too.
- Queue a refresh if an action is in flight, retain existing error feedback, and dispose timers/listeners/subscriptions with their owner.
- Update untouched default dates/values while preserving edited fields when only the effective-day projection changes.
- Add permanent component/timer/resume/input-preservation regression checks, then run Angular build/tests, live contract and real-browser regressions. No backend, money, history, or API-schema change is planned.

- [x] Implement server-derived midnight/resume/action refresh, queued requests, cleanup, and preservation of edited fields/error feedback.
- [x] Pass fifteen Angular cases, native production build, web image build, and all ten live OpenAPI operation/payload checks.
- [x] Complete all eighteen real-API desktop/mobile browser regressions and scoped documentation/diff checks.
- [x] Present the correction and retained D07 rationale; obtain separate commit approval (2026-12-07). Do not push.
