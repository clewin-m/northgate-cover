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

The [OpenAPI 3.1 contract](prueba/especificacion/contracts/openapi.json) describes all ten implemented operations; none remain marked planned. Angular transport types are generated from it. Tests compare runtime API operation/parameter/required-field/type/format/enum shapes and validate actual responses against the committed JSON schemas. Financial calculations use decimal arithmetic in Domain and integer-cent financial columns in Infrastructure; amounts travel as exact two-decimal strings.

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

### Start a ready-to-use environment with Docker Compose

Prerequisites: Git, Docker Desktop with its Linux engine running, and Docker Compose (verified with engine `29.8.2` and Compose `5.5.1`). Port 8080 must be free. Internet access is needed for initial image/package downloads. This path supplies .NET, Node, nginx, and SQLite through pinned images; no native SDK, separate database server, credentials, or `.env` file is required.

From a terminal, clone the repository, then run all remaining Compose commands from its root:

```sh
git clone https://github.com/clewin-m/northgate-cover.git
cd northgate-cover
docker compose up --build -d --wait
docker compose ps
```

If the checkout already exists, start at its root with `docker compose up --build -d --wait`. The API creates/migrates its SQLite database automatically in the named `policy-data` volume. A fresh volume has no policies; create synthetic records through the UI or the browser suite below. No login or manual seed/migration step is needed; the exercise assumes synthetic actor `agent-demo`.

When startup succeeds, the API should be healthy and the web service running. Open:

| URL | Expected result |
|---|---|
| [http://localhost:8080](http://localhost:8080) | Angular's Create a business quote page, with Calculate quote enabled once context loads. |
| [http://localhost:8080/api/health](http://localhost:8080/api/health) | JSON `{"status":"healthy"}`, including a database connectivity check. |
| [http://localhost:8080/openapi/v1.json](http://localhost:8080/openapi/v1.json) | Runtime OpenAPI JSON; this is the contract document, not an interactive Swagger UI. |

The web container proxies `/api` and `/openapi` to the real API. Only port 8080 is exposed on the host. This starts the runnable review environment; use the native path below when editing with Angular's development server.

### Run the automated suites

With the Compose application running, execute from the repository root:

```sh
docker compose --profile test run --build --rm backend-tests
docker compose --profile test run --build --rm frontend-tests
```

Each command runs once, reports failures with a nonzero exit code, and removes its test container. Together they run:

| Suite | Coverage and current passing count | Location and dependencies |
|---|---|---|
| Backend unit tests | 8 Domain cases and 2 Application cases against test ports; no HTTP or SQLite adapter in these cases. | `prueba/tests/Northgate.Api.Tests/Domain/` and `Application/`. Included in `backend-tests`. |
| API/SQLite integration tests | 62 cases covering quote/review/issuance, financial changes, validation/errors, concurrency, rollback, immutable history, persistence, and search. | `QuoteFlowTests.cs` and `Policies/` in the same test project. Test-host API and real temporary SQLite files; included in `backend-tests`. |
| Architecture tests | 3 dependency-boundary cases. | `Architecture/` in the same project; included in `backend-tests`. Backend total: 75. |
| Frontend unit/component tests | 15 cases covering date/time display and UTC-rollover/resume, edited input/error retention, and refresh lifecycle. | `prueba/src/frontend/src/app/*.spec.ts`; mocked API/controlled clocks. Included in `frontend-tests`. |
| Live API contract checks | All ten implemented operations, generated-type freshness, runtime schemas, and actual success/error payloads. | `prueba/tests/contract.mjs`; included in `frontend-tests`, which connects to the running Compose API. |
| Browser end-to-end tests | 18 real-API flows across desktop and mobile viewport sizes. | `prueba/src/frontend/e2e/`; separate host command below. |

Backend tests create isolated temporary databases and do not erase the demo volume. Live contract and browser checks intentionally create synthetic records in the running application's database. Browser tests are not included in either container test command.

For browser acceptance, additionally install Node `24.20.0` with npm `11.19.0` and Google Chrome. Keep the Compose application running. In a new terminal starting at the repository root:

```sh
cd prueba/src/frontend
npm ci
npm run test:e2e
```

Playwright uses installed Chrome headlessly, desktop/mobile viewports, `America/Bogota` for browser time, and `http://127.0.0.1:8080` by default. No separate Playwright browser download is required. The console reports the results; failure traces and diagnostics are under `prueba/src/frontend/test-results/` and walkthrough screenshots under `.cache/review/`. The suite covers issuance/review, immediate/scheduled endorsements and cancellation, history/reload, search/filter/pagination, and validation recovery. It does not move the real API clock: leap dates, expiry, and temporal transitions are exercised by controlled-clock backend/component tests.

### Navigate the functional flows manually

Use the running site at [http://localhost:8080](http://localhost:8080), synthetic names, and two-decimal amounts without thousands separators. Keep the default Office business type and UTC business date shown by the page. No pre-existing policy numbers are required.

| Step | Action | Expected result |
|---|---|---|
| 1. Quote and issue | Enter `Synthetic Review Office`, insured value `100000.00`, and today's displayed business date. Select Calculate quote, then Issue policy. | EUR 150.00 annual premium, Ready to issue, then an assigned `NC-...` policy number with its issue version and movement. Note the generated number. |
| 2. Endorse | On that policy, enter `200000.00` in New insured value (EUR), retain today's effective date, add a synthetic reason, and select Record endorsement. | Annual premium becomes EUR 240.00. An endorsement version and signed prorated movement are appended; existing records remain visible. Reload policy retains them. |
| 3. Cancel | Expand Cancel this policy, retain today's date, enter a reason, and select Record cancellation and close changes. | Policy cancelled, zero premium in force, a negative refund movement, and closed change forms. For a scheduled cancellation variation, use a separate policy and choose tomorrow: current premium remains until that date, while further changes close immediately. |
| 4. Search/history | Select Policies, search the generated number or part of `Synthetic Review Office`, choose Cancelled, and open the result. | Matching policy and full version/movement history, with who/when/why. Returning to Policies restores applied filters/page. An unmatched name shows an empty state; pagination is available after creating enough records (or running the browser suite). |
| 5. Human review | Select New quote. Use another synthetic name, Office, insured value `600000.00`, and today's date. Calculate quote, supply a Review reason, approve, and issue. | EUR 792.00 premium and Human review required. Issue policy is unavailable until approval. On a separate quote, Reject quote prevents issuance. |
| 6. Validation/scheduling | On a new quote enter `9999.99` and calculate. Separately, issue another ordinary policy and schedule a `200000.00` endorsement for tomorrow. | The invalid quote shows a useful API field error and retains input. The scheduled endorsement adds history labelled Scheduled while today's annual premium remains EUR 150.00. |
| 7. Persistence | Note a saved policy number. From the root run `docker compose restart api web`, then `docker compose up -d --wait`. Reopen the site and search that number. | Saved policy, versions, movements, and any cancellation lock remain available. |

Changes must be entered in nondecreasing effective-date order: a cancellation cannot precede an already accepted future endorsement. Use separate policies for independent scenarios. Audit timestamps display in the browser's detected zone; coverage/effective dates use the visibly identified UTC business date. The midnight refresh is automatic; reviewers need not alter the machine clock or wait overnight to run its component regressions.

### Native development and focused tests

Alternatively, install .NET SDK `10.0.404` (see `global.json`), Node `24.20.0`, and npm `11.19.0`. In terminal 1, from the repository root:

```sh
dotnet restore Northgate.sln --locked-mode
dotnet run --project prueba/src/backend/Northgate.Api --no-launch-profile --urls http://127.0.0.1:5080
```

In terminal 2, also starting at the root:

```sh
cd prueba/src/frontend
npm ci
npm start
```

Open [http://localhost:4200](http://localhost:4200). The development server proxies API/OpenAPI requests to port 5080. The API creates its local `data/northgate.db` automatically relative to its process working directory; it is separate from the Compose volume. The two startup terminals stay running. Native code changes use this development path; rebuild Compose images to review changes through port 8080.

In terminal 3, from the root, run all backend tests (no separately running API is required):

```sh
dotnet test prueba/tests/Northgate.Api.Tests --no-restore --nologo
```

After that first build, these optional focused runs select unit, integration, and architecture cases respectively:

```sh
dotnet test prueba/tests/Northgate.Api.Tests --no-restore --no-build --nologo --filter "FullyQualifiedName~Northgate.Api.Tests.Domain|FullyQualifiedName~Northgate.Api.Tests.Application"
dotnet test prueba/tests/Northgate.Api.Tests --no-restore --no-build --nologo --filter "FullyQualifiedName~Northgate.Api.Tests.QuoteFlowTests|FullyQualifiedName~Northgate.Api.Tests.Policies"
dotnet test prueba/tests/Northgate.Api.Tests --no-restore --no-build --nologo --filter "FullyQualifiedName~Northgate.Api.Tests.Architecture"
```

From `prueba/src/frontend/`, after `npm ci`:

```sh
npm test
npm run build
npm run contract:check -- --offline
npm run contract:check
```

The first three commands need no running application. The last command calls the native API at `http://127.0.0.1:5080` by default. For a Compose API instead, set `API_URL` to `http://127.0.0.1:8080` in that terminal; the frontend test container sets its internal API URL automatically. After a contract schema change, run `npm run contract:generate`, include the generated types, and rerun relevant checks. `BASE_URL` similarly overrides the browser suite's application URL; the isolated clean-checkout run used port 8081.

### Stop, troubleshoot, and interpret the evidence

From the repository root:

```sh
docker compose logs --tail=100 api web
docker compose down
```

Logs help diagnose startup/connection failures; `down` stops/removes the application containers and network while preserving the database volume. Start again with `docker compose up --build -d --wait`. Do not add `--volumes` unless intentionally discarding demo data. If startup fails, first check that the Linux Docker engine is running, port 8080 is free, and initial image/package downloads can reach the network. For native startup, ports 5080 and 4200 must be free and the proxy's API must be running. A fresh empty policy list is expected, and the UI identifies API failures with a recovery message/reference.

Clean-checkout verification at `039d8a4` passed all 75 backend cases, the then-current 3 Angular cases, all ten live contract operations, and 18 browser cases. The detached technical checkout excluded questionnaire paths and started without package/build/database artifacts. API/web images were rebuilt without cache and a fresh SQLite volume was used; base images were already local. Locked native restore, fresh `npm ci`, tests/build, and exact saved quote/policy JSON after an actual container restart also passed, including search and cancellation-lock retention.

The UTC correction committed as `bdac035` subsequently passed 15 Angular cases, all ten live contract operations, the native production build/web image build, and all 18 real-API browser cases in the working checkout. Backend source/schemas were unchanged. That follow-up did not repeat the entire clean-checkout/restart exercise. Detailed commands, corrections, and limits remain in [the AI log](prueba/especificacion/ai-log.md); no production or throughput acceptance is claimed.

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
