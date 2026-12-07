# Implementation and delivery plan

Status: baseline and SQLite approved on 2026-12-07; specification-only commit `b5a7131` preceded implementation. Approved feature commits are `e06d16f` (first slice/architecture), `d0b3876` (endorsement), `9e998c9` (cancellation), and `039d8a4` (history/search). Clean-checkout technical verification of `039d8a4` passed; the user approved the final documentation commit on 2026-12-07. Evidence and limits are recorded in `ai-log.md`.

## Architecture

- Angular operational SPA: quote form/result, review decision, issue confirmation, policy detail/history, endorsement/cancellation forms, and policy search. Use labelled controls, readable monetary/date values, clear pending/scheduled states, and actionable inline errors. Avoid decorative work that competes with required flows.
- .NET 10 backend: separate Domain, Application, Infrastructure, and API projects, organized by business module, as requested during review and detailed in ADR 002. Thin controllers map module-owned transport DTOs to focused use cases. Domain aggregates own rating/state invariants; Application uses transaction/repository ports; Infrastructure owns SQLite and independent persistence records. Use an injected clock; backend-derived dates and financial values are authoritative.
- Persistence: SQLite is approved in ADR 001. Use explicit schema migrations, transactions, unique policy quote ID, integer-cent storage, concurrency version checks, foreign keys, and append-only history triggers. PostgreSQL is evaluated in the ADR, including future scaling considerations; do not implement both engines.
- Records: Quote (immutable rating/review-rule snapshot plus review/issuance state), ReviewDecision, Policy (identity/concurrency projection), PolicyVersion (immutable ordered state), PremiumMovement (immutable signed amount and trace). Keep recording time separate from effective date. No delete/edit-history endpoints.
- Each policy mutation validates current state/concurrency and writes its projection, version, and movement atomically. Issue validates quote expiry/review inside that transaction. Treat the database uniqueness constraint as the final duplicate-issuance protection.

## OpenAPI and Angular integration

`contracts/openapi.json` is the approved contract-first baseline, OpenAPI 3.1.0. `contracts/api.md` explains its semantics. The JSON file is specification material, not generated implementation code.

During implementation, use .NET's built-in OpenAPI generation for implemented endpoints, exposing `/openapi/v1.json`. Keep the committed baseline authoritative: endpoint metadata, serializers, and schema transforms must match it. Do not silently overwrite approved schemas from code. If a change is intended, review the contract change in the same increment as backend and frontend changes.

Generate Angular request/response types from the committed contract using a pinned `openapi-typescript` development dependency, then use those types in a thin Angular `HttpClient` service. There is no need for a second fetch runtime or handwritten transport DTOs. UI view models may be separate from generated transport types. Convert local date/time display in view code, not in transport serialization.

At each affected increment:

1. Update requirement/contract semantics first when necessary; keep operation IDs stable unless an intentional change is reviewed.
2. Implement API DTOs, validation, metadata, and error mapping against that contract.
3. Regenerate frontend transport types and build Angular; no manual generated-file edits.
4. Compare the generated API document with the committed contract for implemented operation IDs, methods/paths, parameters, required fields, schemas, formats/enums, content types, and response statuses. Normalize representational differences such as ordering and schema reference names; report substantive differences.
5. Exercise implemented success/error responses against the committed schemas. Type generation alone does not prove server conformance.
6. Run the regeneration freshness check and relevant tests. List unimplemented operations explicitly; they cannot be treated as conforming by omission. Require full operation coverage if all requirements are claimed complete.

The first increment adds `prueba/tests/contract.mjs` and the frontend's `contract:generate`/`contract:check` scripts. They validate OpenAPI and generated-type freshness, compare operation/parameter/required-field/type/format/enum shapes, and validate selected real success/error payloads against all applicable contract constraints. This combines focused structural comparison with response tests; it is not a general compatibility prover or exhaustive verification of every possible payload. OpenAPI maintenance and first-slice conformance are part of the first slice, not optional polish.

## UTC storage and user time zones

Persist instants in UTC; return `date-time` strings with `Z`. Detect the user's IANA zone with `Intl.DateTimeFormat().resolvedOptions().timeZone`, display all instants using English `Intl.DateTimeFormat`, and show the zone label. Do not hardcode the developer's location or a fixed UTC offset. Test a date-boundary conversion and daylight-saving transitions.

Coverage/effective dates are `YYYY-MM-DD` calendar dates. Parse/format them without applying a time-zone shift. UTC business-date validation remains the proposed common domain rule; return it and the allowed start-date range through `/api/context` and label that convention in the UI when presenting date constraints. User display zone must not change quote expiry, rating, or the stored contract dates.

## Setup and tests

The verified setup uses two Compose services: `web` (Angular production build, static server, `/api` and `/openapi` reverse proxy) and `api` (.NET runtime, database directory in a named volume). Browser URL `http://localhost:8080`, container tests, and API restart persistence were verified. The database is private to the API. Docker/Compose supplies the application runtimes; optional browser automation additionally uses local Node/npm and Chrome.

Use multi-stage images with pinned compatible versions. During the first slice, add one-shot Compose test services for .NET unit/integration tests and Angular tests plus contract regeneration/freshness. Tests must use temporary data, not the demo volume. Document actual commands after executing them. Do not silently delete persistent volumes as part of normal startup or tests.

At initial inspection the Docker Linux engine was unavailable; a later sandboxed check was denied access. An approved tool invocation subsequently reached Docker, and real Compose builds/startup/test services passed. Native .NET/Angular startup and the development proxy were smoke-tested during the first increment. Final verification then used a detached sparse technical checkout of approved `039d8a4`, fresh package/output directories, no-cache application image builds, an isolated port-8081 Compose project/new volume, all container/native tests, real Chrome flows, and an API/web restart with exact saved-response comparison. Questionnaire paths were excluded. Base images were available locally; no empty-image-store or production acceptance claim is made.

Backend checks cover rating/date boundaries, review/expiry transitions, transactions, concurrency, append-only guards, and the selected real database provider. Frontend checks cover typed request/response handling, validation errors, date/time formatting, and state transitions. Browser acceptance uses the running real API; test HTTP mocks do not count as end-to-end evidence.

## Increment order and budget

| Increment | Active-work budget | Required outcome before commit review |
|---|---:|---|
| 0 - Specification baseline | 25 minutes | Constitution, criteria, contract/OpenAPI, database analysis, plan/tasks, and factual AI log; specification-only commit before implementation. |
| 1 - Quote to issued policy | 95 minutes | Angular/API/storage together; rating, quote retrieval, review, safe issuance, initial immutable history, errors, local time display, OpenAPI/type generation and first-slice checks; basic setup. |
| 2 - Endorsement | 35 minutes | Versioned insured-value change, effective dates, signed prorated movement, concurrency, scheduled display, contract and focused checks. |
| 3 - Cancellation | 25 minutes | Effective cancellation/refund, history, prohibited later changes, contract and focused checks. |
| 4 - Full history/search | 30 minutes | Full versions/movements display, current premium, search/filter/pagination, date-derived states, and checks. |
| 5 - Delivery verification | 30 minutes reserved | Clean-checkout startup, relevant tests, real browser smoke, restart check, verified README and honest requirement completion report. |

These are prioritization allocations, not claims of measured elapsed time. Approval waits are separate gates. If work overruns, reduce scope and retain the final 30-minute reserve.

## Cuts and approval gates

Cut decorative effects, elaborate styling, extra filters/convenience features, and nonessential abstractions first. Next defer search refinements; if larger cuts are necessary, defer R06 explicitly before sacrificing a coherent first slice. Record any other unfinished requirement honestly. Keep D07's chronological-change restriction visible even when its tests pass.

After every increment, present its scoped diff, actual checks/results, and pending requirements. Wait for approval before its descriptive commit. The baseline draft does not authorize implementation before the specification commit. Never rewrite history/timestamps or push.

## References

- [ASP.NET Core OpenAPI generation](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/openapi/aspnetcore-openapi?view=aspnetcore-10.0).
- [openapi-typescript](https://openapi-ts.dev/introduction), supporting OpenAPI 3.0/3.1 and local schema type generation.
- [Intl.DateTimeFormat](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Intl/DateTimeFormat).
