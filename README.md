# Technical Assessment — Submission

This repository is your submission. Fill in this README, the questionnaire answers, and the technical exercise, then send us the repository URL.

## Before you start

- **The repository will be public.** Do not include any confidential information, in particular nothing that belongs to your current or previous employers.
- **Do not include your CV** or personal data (phone, address, national ID). Your CV is sent to us separately.
- **AI use.** The questionnaire is solved individually and without AI tools. The technical exercise requires AI tools, working from a specification. Declare what you used in the sections below.
- You are responsible for everything you deliver. In the interview you will be asked to explain it.

## What to deliver and where

| Part | Where | Indicative time |
|------|-------|-----------------|
| Questionnaire (16 scenarios) | Answers go in `cuestionario/respuestas.md`; the scenarios are in `cuestionario/PREGUNTAS.md` | 2-3 hours |
| Technical exercise | Statement in `prueba/ENUNCIADO.md`; your specification in `prueba/especificacion/`, backend code in `prueba/src/backend/`, frontend code in `prueba/src/frontend/`, tests in `prueba/tests/` | about 4 hours |
| This README | Complete every section below | included above |
| **Total** | | **about 6-7 hours** |

Use your own pace: commit as you work. Your commit history is part of what we read.

---

## AI tools used

List every AI tool you used (name, model or version if known) and for what: specification, code, tests, questionnaire, review.

OpenAI Codex desktop assisted with the technical exercise: specification, architecture, implementation, tests, and review. The session identifies the GPT-6 family; the exact serving model identifier is not exposed. Spec Kit CLI `0.8.11.dev0` supplied the constitution/specification/plan/tasks workflow without repository initialization. Impeccable `4.5.2` informed readable operational forms, states, and errors. Neither is a separate model.

Codex used shell/patch tools and official public documentation research. Angular CLI `22.3.0` initially scaffolded the frontend; the implemented application pins supported Angular `21.2.27`, CLI/build `21.2.32`, TypeScript `5.9.3`, and Node `24.20.0` for compatibility with OpenAPI type generation. Detailed tools, corrections, and observed evidence are in [the AI log](prueba/especificacion/ai-log.md). AI assistance is restricted to the technical exercise.

## Specification summary

Summarize your specification for the technical exercise: scope, the main requirements, and the assumptions you made.

The [specification](prueba/especificacion/spec.md) defines R01-R07 and NFR1-NFR2 with measurable criteria, assumptions, and examples. The approved baseline was committed as `b5a7131` before application implementation.

Angular calls the .NET API to create a quote, approve/reject required review, issue a policy once, and retrieve its version and premium movement history. Endorsements add insured-value changes and signed prorated movements. Cancellation adds a prorated refund based on the premium effective at cancellation, a zero-premium version, scheduled/effective status, and closed-change enforcement. Both mutations check the concurrency version and preserve immutable history. Policy search supports literal case-insensitive names/numbers, status filtering, stable pagination, empty/error states, and navigation to full history. File-backed SQLite persists data across restarts. Clean-checkout technical verification passed at `039d8a4`; R03/R04 retain the chronological-entry restriction described below.

The [OpenAPI 3.1 contract](prueba/especificacion/contracts/openapi.json) contains the complete target API and marks implemented versus planned operations. Angular transport types are generated from it. Tests compare runtime API operation/parameter/required-field/type/format/enum shapes and validate actual responses against the committed JSON schemas. Financial calculations use decimal arithmetic in Domain and integer-cent financial columns in Infrastructure; amounts travel as exact two-decimal strings.

The backend structure was revised after the user's architecture review. It is one deployable application with four separately compiled projects, organized internally by business module:

| Project | Owns |
|---|---|
| `Northgate.Domain` | Quote/Policy aggregates, rating, insured-value/money/term value objects, review/issuance rules, immutable history. No HTTP, JSON, configuration, or database-provider dependency. |
| `Northgate.Application` | Focused create/get/review/issue/endorse/cancel/search use cases, module repository/read ports, clock/actor coordination, and the atomic unit-of-work interface. References Domain. |
| `Northgate.Infrastructure` | The only data-access implementation: SQLite connections, migrations, transactions, numbering, module repositories/readers, independent persistence records, and provider-error translation. References Application/Domain. |
| `Northgate.Api` | Thin module controllers, separate request/response DTO files, mapping, JSON/OpenAPI metadata, HTTP errors, and dependency composition. Infrastructure is selected only at composition/startup. |

For example: `QuotesController` -> `CreateQuoteHandler` -> `IQuoteRepository` -> `SqliteQuoteRepository`. Review and issuance coordinate repositories through `IInsuranceUnitOfWork`; their rules remain in the aggregates. API DTOs are not persistence records. See [ADR 002](prueba/especificacion/decisions/002-backend-architecture.md) for the diagnosis, dependency direction, and verification criteria.

Only SQLite is implemented. Replacing it would require another Infrastructure adapter and its own migrations, constraints, locking/transaction behavior, deployment configuration, and real-provider tests. The interfaces protect business/application code from that implementation change; they do not make a database migration automatic.

## Decisions taken

The significant decisions you made, and why.

- SQLite was explicitly approved after [comparison with PostgreSQL](prueba/especificacion/decisions/001-persistence.md). A single API instance and embedded storage reduce reviewer setup. Transactions, a unique quote-to-policy constraint, foreign keys, and append-only history triggers protect the first flow.
- Quotes above EUR 500,000.00 require human review. Quote pricing and review-rule snapshots remain stable if configuration changes. Authentication is outside the assessment; the server records synthetic actor `agent-demo`.
- Store/return audit and expiry instants in UTC; display them in the browser's detected time zone with English formatting. Coverage/effective dates remain calendar dates. Validation uses the UTC business date, visibly identified in the UI. Terms use the clipped calendar anniversary; leap-day behavior is explicit in the specification.
- Prefer two application containers: Angular static assets served by nginx, and the .NET API with a persistent SQLite volume. The web server proxies `/api` and `/openapi` to the API.
- Change the OpenAPI contract, generated transport types, implementation, and relevant checks together whenever a schema changes. The original assessment remains unchanged.
- Endorsements use the annual-premium difference times remaining days divided by actual term days (365 or 366), rounded once away from zero to cents. Positive, negative, and zero movements are retained. Future versions do not change today's displayed values. Policy history is read from guarded append-only records, independently of mutable projection copies.
- Cancellation refunds the premium effective on its date, including accepted endorsements. It appends a negative movement and a zero-premium version in the same transaction. A scheduled cancellation keeps current status/premium until its effective UTC business date but closes further changes immediately. Cancelled status remains cancelled after the original term ends.
- Search uses a provider-independent Application query port. The SQLite adapter owns literal ordinal case-insensitive matching, date-derived filtering, and the coherent count/page read transaction. Policy-number order is stable, and out-of-range pages retain the true total count. Expired uncancelled policies retain their last annual premium as a labelled historical reference; cover remains ended and changes are prohibited.

The API's `Review__Threshold` and `Review__RuleId` environment settings change the threshold/rule ID for newly created quotes; defaults are `500000.00` and `high-value-v1`. Previously saved quotes retain their original rule, premium, and review requirement. Configuration snapshot behavior is covered by integration tests.

## Options discarded

What you considered and rejected, and the reason.

PostgreSQL was evaluated and deferred for this exercise, rather than implemented as a second provider. For more complex workloads, the ADR outlines measuring contention, adding PostgreSQL-specific migrations/guards, reconciling migrated financial data, testing real concurrency, and verifying multiple instances and backup/restore.

An isolated frontend mock, runtime process-memory persistence, handwritten duplicate transport DTOs, and decorative UI work were rejected. The architecture uses module-specific repository/transaction ports for actual use cases and avoids a universal CRUD repository or an added mediator framework. An in-memory adapter exists only inside application tests to prove that use cases can run through their interfaces without HTTP or SQLite. Angular 22 with the selected OpenAPI generator was also discarded after npm detected incompatible TypeScript peer requirements; dependency installation was not forced.

## Corrections made to AI output

Concrete cases where AI-generated output was wrong, incomplete, or contradicted your specification, what you did about it, and how you detected it.

User review found three omissions in the initial proposal: explicit OpenAPI maintenance, a documented PostgreSQL comparison before database selection, and local time-zone display despite UTC storage. The specification and implementation plan were corrected before their commit. Before approving the implementation commit, the user also rejected its concentrated contracts/Store structure and concrete SQLite coupling. The backend was refactored into module-oriented Domain/Application/Infrastructure/API projects with repositories and an atomic unit of work. The user clarified that PostgreSQL was a future option, not an implementation request; SQLite remains the only provider.

Specification review also caught quote-specific error examples attached to generic policy errors and inconsistent trim/length wording. Execution then detected older vulnerable transitive .NET dependencies, the TypeScript peer conflict, incorrect generator path handling on Windows, and nullable-schema representation differences in the drift checker. These were corrected using actual restore/build/contract failures as evidence. The AI log distinguishes user corrections from agent review findings and test results.

Later review found that policy reads used history copies in a mutable projection; they now read the protected append-only records in one transaction, with a tamper-resistance integration check. Search tests also caught an optional cancellation date declared as a required constructor argument; the DTO was corrected to match OpenAPI. Final verification caught UTF-8 byte decoding missing from a local PowerShell smoke helper; the application response was correct, and only the ignored verification helper changed.

The post-delivery audit reproduced stale date bounds and Scheduled labels across UTC midnight. The frontend now refreshes server context and the current view at midnight, on browser resume, and before actions. Permanent regressions cover the transition and preservation of edited inputs. An initial TypeScript build error in the refresh dispatcher was corrected by using separately typed policy/quote branches.

## How to run the tests

How to run the backend tests, the frontend tests, and any integration tests.

How to run the backend and the frontend **together**, step by step, from a clean checkout.

From the repository root, use Docker Desktop with its Linux engine running and Docker Compose available (verified with Compose `5.5.1`). Port 8080 must be free. Internet access is needed for initial image/package downloads. The pinned images provide the application runtimes; native .NET/Node installations are unnecessary for this path.

```sh
docker compose up --build -d --wait
```

Open [http://localhost:8080](http://localhost:8080). Both Angular and the API run through that origin. The runtime OpenAPI document is at [http://localhost:8080/openapi/v1.json](http://localhost:8080/openapi/v1.json). Enter synthetic business details; use `500000.01` insured value to exercise the review gate.

Run the isolated backend tests, then frontend and live contract checks:

```sh
docker compose --profile test run --build --rm backend-tests
docker compose --profile test run --build --rm frontend-tests
```

Backend tests live in `prueba/tests/Northgate.Api.Tests/`; the contract script is `prueba/tests/contract.mjs`; Angular unit tests live next to source. Backend tests create isolated temporary SQLite files and do not erase the demo database. Contract/browser smoke checks intentionally create synthetic demo records.

Final verification of approved commit `039d8a4` passed 75 backend cases: 62 API/SQLite integrations, 8 direct domain tests, 2 application-port tests, and 3 dependency-boundary tests. Three Angular date/time unit tests, live contract checks for all ten operations, and all 18 desktop/mobile browser cases passed from a clean technical checkout. Locked native .NET restore/tests and fresh `npm ci`, Angular tests/build also passed. Browser checks cover issuance, review, immediate/scheduled changes, search/filter/pagination, detail navigation, reload, and error recovery.

After the UTC-refresh correction, the rebuilt frontend test container passed 15 Angular cases and all ten live contract operations/payload checks. Native `npm run build`, the web image build, and all 18 real-API desktop/mobile browser cases passed again. Backend source and API schemas did not change; the earlier 75-case backend audit remains the backend evidence. This follow-up was verified in the working checkout, without repeating the earlier clean-checkout/restart exercise.

The detached verification checkout included only committed technical-delivery paths; the questionnaire was excluded. It started without build output, package directories, or database files. API/web images were rebuilt with `--no-cache`, test images were built from the same checkout, and a new SQLite volume was used. An isolated Compose project and temporary port-8081 override kept the existing port-8080 demo intact. Base images were already available locally; this is not a claim of an empty Docker image store.

After restarting both API and web, an approved/issued quote and its policy with endorsement/scheduled cancellation returned exactly the same JSON. Search and the cancellation lock were retained. The verification services were stopped without deleting volumes; the original demo remains on port 8080. Earlier retained-volume upgrade checks also preserved pre-refactor quote/policy data exactly. Detailed commands, outcomes, and limits are recorded in the AI log.

Normal service stop preserves the named database volume:

```sh
docker compose down
```

Do not add `--volumes` unless intentionally discarding the demo data.

Native development additionally requires .NET SDK `10.0.404` (see `global.json`), Node `24.20.0`, and npm. From the root, run the API in one terminal:

```sh
dotnet restore Northgate.sln --locked-mode
dotnet run --project prueba/src/backend/Northgate.Api --no-launch-profile --urls http://127.0.0.1:5080
```

In a second terminal:

```sh
cd prueba/src/frontend
npm ci
npm start
```

The native frontend uses [http://localhost:4200](http://localhost:4200) and proxies requests to the API. Native verification commands are `dotnet test prueba/tests/Northgate.Api.Tests` from the root and `npm test`, `npm run build`, and `npm run contract:check` from the frontend directory while the API is running. After changing the contract, run `npm run contract:generate` before building. `npm run contract:check -- --offline` validates OpenAPI/type freshness without a running API.

The optional real-browser checks use installed Google Chrome, Node/npm dependencies, and the running Compose application:

```sh
cd prueba/src/frontend
npm ci
npm run test:e2e
```

They cover ordinary issuance, required review, immediate/scheduled endorsements and cancellations, reload persistence, and server-error/input retention at desktop and mobile widths. Cancellation checks verify closed change forms and error isolation. Search checks exercise mixed-case matching, pagination, cancelled filtering, opening history, restored filters/page, empty results, and invalid-query recovery; fixture policies are created through the real API. The final clean-checkout browser run used the isolated application's port 8081 through `BASE_URL`; the normal command above uses port 8080.

## Observations

Known limits of your solution, what you would do with more time, and anything else the reader should know.

The planned technical feature increments and clean-checkout verification are complete; this does not mean unrestricted assessment compliance. This is not a production deployment. R03/R04 support only nondecreasing effective-date entry: after a July 1 endorsement, a subsequently entered June 1 change is rejected, even if June 1 is otherwise valid. Same-day changes are allowed in sequence. Recording cancellation closes further changes immediately, including while cancellation is scheduled for a later date. These are explicit limitations, not unrestricted R03/R04 coverage.

The post-delivery UTC-rollover defect has been corrected. Server context is refreshed before actions, at the next UTC midnight calculated from server time, and when the browser resumes. The visible policy, quote, or applied search page is refreshed too; date bounds and Scheduled labels follow the new business date. Refreshes queue behind in-flight actions, preserve existing errors, and retain edited form fields when only the effective-day projection changes. Audit timestamps still display in the user's detected time zone. Fifteen Angular cases now include twelve permanent rollover/resume/input-preservation checks with mocked responses and controlled clocks; those checks are distinct from real-API browser acceptance.

The chronological-entry restriction is retained to bound this exercise. Accepting an earlier change after a later one was booked requires defined timeline recalculation and traceable compensating entries for affected charges/refunds, with reconciliation and cancellation-interaction tests. Removing validation alone would risk inconsistent financial history. [ADR 003](prueba/especificacion/decisions/003-effective-date-ordering.md) records the rationale and extension plan. This is a deferred financial feature, independent of the SQLite provider choice. The assessment explicitly permits cuts when disclosed in the README; R03/R04 remain partial.

| Requirement | Delivery coverage |
|---|---|
| R01, R02, R07 | Core quote/rating/date/expiry rules, review snapshots/decisions, safe single issuance; exercised through API, SQLite, contract, and real browser checks. Permanent frontend regressions cover refreshed date bounds and quote state. |
| R03 | Endorsement and signed actual-day proration implemented/tested; partial assessment scope because of D07 ordering. |
| R04 | Refund, scheduled/effective cancellation and blocked later changes implemented/tested; partial assessment scope because of D07 ordering/lock. |
| R05 | Versions, insured values, movements, audit trace, current/scheduled premium, date-only/local-time display; frozen-clock and browser checks, including permanent component regressions for UTC-rollover labels/current values. |
| R06 | Literal number/name search, status filtering, stable pagination, empty/error recovery; search/detail parity checked at UTC boundaries. |
| NFR1, NFR2 | Append-only guards, atomic rollback, restart persistence, consistent machine-readable errors, and meaningful UI recovery; exercised checks passed. |

Search scans the SQLite JSON projection fields and loads protected histories for at most the selected page of 100 policies. This keeps the small exercise implementation compatible with existing records; it is not a scalable search benchmark. A larger workload should use an indexed read projection, measured query plans, and provider-specific migration/concurrency tests before changing the approved single-instance storage design.

The final production npm dependency audit reported zero findings. Fresh installation still reported ten moderate development-tool advisories in the Angular CLI dependency tree; no claim of a clean full dependency audit is made. The earlier critical Vitest and high tar findings were addressed, and updated .NET packages build without advisory warnings. The non-failing app.css size warning remains (4.16 kB against a 4 kB budget). No throughput benchmark or production operational acceptance is claimed.

Commits require user approval, history/timestamps are preserved, and nothing is pushed. Final verification followed the approved feature commits and used the reserved delivery phase. Active effort was not timed, so no exact four-hour completion claim is made. With more time, remove D07 through effective-dated recalculation, add an indexed search projection, broaden operational hardening, and resolve the remaining development-tool advisories with a verified toolchain upgrade.
