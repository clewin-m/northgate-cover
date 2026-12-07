# AI assistance and evidence record

Scope: technical exercise only. No questionnaire content was read or authored. Entries describe observed work, not inferred outcomes. This is the source for the final README's AI sections.

## Tools and models

| Tool | Known model/version | Actual use so far |
|---|---|---|
| OpenAI Codex desktop coding agent | GPT-6 family according to session instructions; exact serving model identifier is not exposed | Assessment analysis, specification/architecture, first-slice API/Angular/SQLite implementation, tests, documentation, and screenshot review. |
| GitHub Spec Kit CLI | `specify 0.8.11.dev0` | Availability/help/version check. Its constitution/specification/plan/tasks sequence guides these Markdown files; no initialization command was run. This is workflow tooling, not a separate AI model. |
| Impeccable skill | 4.5.2 | Read SKILL.md, operational UI guidance, and craft floor; applied their functional guidance to Angular forms, states, errors, and bounded screenshot inspection. No launcher/setup, generated raster artwork, or delegated agent work. This is guidance, not a separate AI model. |
| Codex shell, patch, image viewing, and public web tools | No separate model exposed | Scoped repository inspection, code/document authoring, dependency setup, builds/tests, container/browser verification, screenshot viewing, and official documentation research. |

## Observed corrections to AI output

| ID | Problem in AI output | How it was detected | Correction and resulting specification change |
|---|---|---|---|
| C01 | The proposed API contract did not explicitly include OpenAPI maintenance or generated Angular transport types. | User review of the initial proposal. | Add a tracked OpenAPI contract, generated frontend types, API conformance checks, and mandatory updates whenever schemas/endpoints change. |
| C02 | SQLite was recommended without a recorded comparison against PostgreSQL. | User review of the initial proposal. | Evaluate both in ADR 001 before selecting an engine; SQLite remains a recommendation pending approval, not an implemented choice. |
| C03 | UTC storage/clock rules did not explicitly specify local time-zone display for the user. | User review of the initial proposal. | Convert UTC instants to the browser's detected time zone for display; preserve date-only policy values and test date-boundary/daylight-saving behavior. |
| C04 | The generated OpenAPI draft reused quote-specific conflict examples for policy-change operations. | AI cross-check of shared response definitions against the operation table before commit review. | Move review-required/duplicate-issuance examples to the issuance response; leave the shared conflict schema operation-neutral. |
| C05 | Trim-before-length wording could allow requests longer than the OpenAPI wire-length bounds. | AI comparison of prose validation rules with the generated schemas before commit review. | Specify wire-length validation explicitly, reject whitespace-only input, and trim accepted values for storage consistently. |
| C06 | Initially selected .NET packages restored vulnerable transitive OpenAPI/SQLite packages. | Actual NuGet restore/build advisory warnings. | Move direct packages to 10.0.15; restore/build then reported zero warnings. |
| C07 | Angular 22/TypeScript 6 conflicted with the selected OpenAPI generator's TypeScript 5 peer requirement. | npm rejected the dependency tree with ERESOLVE. | Use supported Angular 21/TypeScript 5.9; do not force an incompatible install. Record the original scaffolder separately from installed runtime/tool versions. |
| C08 | Contract script paths went up one directory too far; the type generator also interpreted a Windows path string as inline schema content. | Actual MODULE_NOT_FOUND and unsupported-schema errors during generation. | Correct relative paths and pass the parsed contract object to the generator. Generation and freshness checks subsequently passed. |
| C09 | The first schema comparator handled anyOf but not the generated nullable review decision's oneOf representation. | Runtime contract comparison failed at createQuote's response shape. | Normalize nullable oneOf/anyOf wrappers and compare the underlying structure; real payloads are separately checked against the full committed schemas. |
| C10 | Early string error-code metadata did not express the contract's enum; financial mutation checks also took their clock reading before acquiring the write transaction. | Agent comparison of API metadata and transaction boundaries with the specification. | Use a server error-code enum and read the clock after transaction acquisition for review/issue. The integration and contract checks passed afterward. |
| C11 | First screenshots showed vertically stretched action/status controls and a very tall mobile movement row caused by narrow table cells. | Desktop/mobile screenshot inspection after successful functional browser flows. | Align controls to the start and present mobile history as labelled rows. Repeat the same six browser flows once and inspect confirmation captures. |
| C12 | The first implementation concentrated contracts, application rules, SQL, migrations, and transactions; application services depended on a concrete SQLite Store and API DTOs were persisted directly. | User architecture review before approving the implementation commit. | Refactor into separately compiled Domain/Application/Infrastructure/API projects with module controllers/DTOs, domain aggregates/value objects, use cases, repository ports, and a unit of work. SQLite is the sole implementation; PostgreSQL remains a future option as explicitly clarified by the user. |
| C13 | The initial refactor captured the configured database path during registration, before the API test host applied its database override. | Two existing integration tests failed when their independent database probe could not open the expected temporary database. | Resolve the configured path lazily through the completed service provider. The original 22 API/SQLite regressions and new architecture/domain/application tests then passed in the native run. |
| C14 | Policy reads used history copies inside the mutable policy projection rather than the guarded history records. | Agent review of endorsement persistence and the append-only requirement. | Read canonical versions/movements from their guarded tables inside the same read/write transaction; add an integration case proving projection-copy tampering does not alter returned history. |
| C15 | The shared Angular template acquired garbled punctuation during editing. | Desktop/mobile endorsement screenshot inspection after functional browser tests. | Use HTML entities for static separators/currency and plain punctuation in interpolation/loading text; rebuild and repeat the browser checks and screenshot inspection. |
| C16 | The approved first implementation commit omitted the root README from its explicit staging list. | Agent working-tree check immediately after commit `e06d16f`. | Preserve the commit/history and carry README updates into the next reviewed increment; disclose the omission to the user. No unapproved corrective commit. |

Only C01-C03 and C12 are user corrections. The remaining rows are specification, implementation, tooling, or agent review findings with their actual detection methods. Do not attribute agent findings to the user or invent test evidence.

## Verification ledger

| Phase | Observed evidence | Limits |
|---|---|---|
| Initial discovery | Read root README and `prueba/ENUNCIADO.md`; scoped files were placeholders. Git reported clean in-scope `main`, ahead of `origin/main` by one commit. History showed `61aacf1` and `e7a4f34`. | Questionnaire paths were excluded. No fetch/push or Git mutation. Facts are a local snapshot. |
| Tool availability | Spec Kit help/version succeeded after setting process-local UTF-8 output; the first help attempt failed with a console `UnicodeEncodeError`. Impeccable 4.5.2 files were readable. .NET SDK 10.0.404 and a 10.0 preview, Node v24.20.0, npm 11.19.0, and Compose v5.5.1 were present. | Availability is not application compatibility or a passed build. No installation or scaffolding. |
| Docker availability | `docker info` failed because the Docker Desktop Linux-engine pipe was unavailable. | Compose startup and container tests are unverified; no engine settings were changed. |
| Specification research | Consulted official SQLite/PostgreSQL/Microsoft/OpenAPI TypeScript documentation and MDN, linked in the ADR and plan. | No database benchmarks, application tests, or provider experiments were performed. |
| Specification draft | Authored only files under `prueba/especificacion/` incorporating C01-C03. | Application, generated Angular types, runtime OpenAPI, test scripts, README completion, and specification commit remain pending. |
| Contract structure | Inline Python standard-library checks parsed the JSON, resolved all 157 local references, checked 10 unique operation IDs/path parameters, required-property declarations, uniform error media/schema references, and insured-value boundary patterns. All passed. | A full OpenAPI validator is not installed. These are targeted structure checks, not full OpenAPI validation or API conformance. No dependency was installed. |
| Contract examples | Inline Python checked 21 embedded media examples against the schema keywords used here (references, types, required/additional properties, enums, constants, patterns, lengths, array/item bounds, and date/instant/UUID/URI formats). All five named examples were covered; invalid-value/date/time-zone/blank-reason fixtures were rejected. | This targeted checker is not a general-purpose JSON Schema implementation. No actual API responses exist yet. |
| Financial/date examples | Inline Python Decimal/calendar calculations confirmed the four EUR 100,000 rate examples, EUR 500,000 loading boundary, EUR 45.37 endorsement, EUR -120.99 cancellation, positive/negative midpoint rounding, 60-day/30-day boundaries, clipped leap anniversary, and 365/366-day term counts. All passed. | These validate specification examples, not unimplemented domain code. |
| Time-zone examples | Inline Node `Intl.DateTimeFormat` checks confirmed the UTC-to-Bogota previous-day example and Madrid's spring daylight-saving hour/offset change. Both passed. | Browser detection, Angular rendering, and date-only UI behavior remain unimplemented and unverified. |
| Draft hygiene | Scoped working-tree inspection showed only the eight new specification files; root README and assessment had no diff, and the index was unchanged. Local Markdown links, final newlines, and trailing-whitespace checks passed. | No staging, commit, source scaffolding, or application testing was performed. |
| Baseline approval | On 2026-12-07 the user explicitly approved the specification-only commit and SQLite over PostgreSQL for this exercise. Updated baseline statuses and ADR 001 accordingly, retaining future PostgreSQL scaling considerations for the interview. | Approval is not implementation, benchmark, or test evidence. Subsequent increment commits still require user approval. |

## First implementation increment: observed evidence

All work below followed approved specification commit `b5a7131`. This increment is uncommitted pending user approval; no push occurred. Only technical exercise paths and necessary root setup/README files were changed.

| Command or action | Actual result | Scope and limits |
|---|---|---|
| `dotnet build prueba/src/backend/Northgate.Api --nologo` after package updates | Passed, zero warnings/errors. | Native Windows build; not a production release. |
| `dotnet test prueba/tests/Northgate.Api.Tests --nologo` during implementation | 21 tests passed before adding the extra approved-review restart case. | Uses the real API test host and isolated file-backed SQLite. The final container run below includes the extra case. |
| `docker compose --profile test run --build --rm backend-tests` | 22 passed, zero failed/skipped. | Covers rating/value/date boundaries, review/rejection/repeat review, exact expiry, issuance after start, concurrent issuance, rollback, foreign keys, immutable history, restart, and review-rule snapshots. |
| `npm run build` and `npm test` from the frontend directory | Build passed; all 3 date/time display tests passed. The same 3 tests also passed in the frontend test container. | Final responsive styles were additionally compiled in the Compose web build; it emitted a nonfatal 4 KB component-style budget warning (4.16 KB actual). |
| `docker compose --profile test run --build --rm frontend-tests` | 3 unit tests and contract checks passed. | Full OpenAPI validation, generated-type freshness, 7 runtime operation/parameter/required-field/type/format/enum shapes, and selected real success/error payload schema validation. Search/endorsement/cancellation explicitly remain pending. |
| `npm run contract:check` with API_URL pointing at the final Compose application | Passed after API restart. | Checks structural runtime metadata plus actual response constraints, not exhaustive formal API compatibility. |
| `docker compose up --build -d --wait` | Passed; API healthy, Angular served at `http://localhost:8080`, runtime OpenAPI reachable through the proxy. | Real scoped source/image builds with lockfiles and no dependence on host node_modules/bin outputs. Final Git clean-checkout verification is still pending the approved implementation commits. |
| Create/issue a synthetic policy, `docker compose restart api`, then `docker compose up -d --wait` and retrieve it | Passed: same policy number/premium and one initial movement retained. | Exercises the persistent Docker volume; no volume deletion. |
| `npm run test:e2e` against Compose | Same 6 cases passed before and after the bounded UI fixes, at 1440px desktop and 390px mobile. Final run: 6 passed. | Real installed Chrome and API; ordinary/reviewed issuance, reload persistence, visible time zone, error/input retention, keyboard-focus order, and page-width checks. Screenshots under ignored `.cache/review/` were opened for inspection; no third polishing round. |
| `dotnet restore Northgate.sln --locked-mode`, native API run, `npm start`, HTTP smoke | Passed: API health 200, frontend 200, proxied `/api/context` returned application/json. | Native startup pair verified. Only the agent-started native processes were stopped afterward; Compose remains available for review. |
| npm audit and dependency fixes | Initial critical Vitest and high tar findings were addressed with Vitest 4.1.12 and a tar 8.1.4 development override; builds/tests passed. Production dependency audit reported zero findings; 10 moderate Angular CLI development-tree advisories remain. | No claim of a clean complete audit. No forced major dependency fix or production deployment. |

At this first-slice checkpoint, R03/R04/R06 and complete later-change history were unimplemented. Later entries give subsequent results. Final clean-checkout verification and the delivery reserve remain pending. Subsequent increment commits require explicit user approval.

## Architecture correction after implementation review

The user declined approval of the initial implementation commit and requested modular Domain/Application/Infrastructure/API boundaries with repository interfaces. They explicitly clarified that PostgreSQL was only a future-provider example: SQLite remains the sole implemented adapter. ADR 002 and the constitution/plan were updated before the refactor; neither the approved specification commit nor its timestamps were rewritten.

The refactor removes the concentrated Contracts/Store/Rating files, introduces module-owned DTOs/controllers and persistence records, places rating/review/issuance invariants in domain objects, and coordinates application use cases through provider-free repository/read/transaction ports. API error mapping no longer imports SQLite exceptions. Dependency composition is the API project's only Infrastructure integration point.

| Verification | Actual outcome | Scope |
|---|---|---|
| Intermediate native `dotnet test prueba/tests/Northgate.Api.Tests --nologo` | 31 passed after fixing the C13 configuration-capture regression. | Original regressions plus the first architecture/domain/application tests; later term/migration checks were included in the final container suite. |
| `docker compose build --quiet api backend-tests`, `docker compose up -d --wait`, backend test service | Application healthy; expanded suite first passed 32 tests. | Four-project restore/publish and retained SQLite volume; no data-volume deletion. |
| Final `docker compose build --quiet backend-tests` and `docker compose --profile test run --rm backend-tests` | 33 passed, zero failed/skipped. | 23 API/SQLite integration cases, 5 domain cases, 2 application-port cases, and 3 dependency-boundary cases. The strengthened rollback case also confirms policy-number allocation rolls back. |
| Source and assembly dependency checks | Passed. | Domain/Application have no HTTP/provider/SQL references; Infrastructure does not reference API contracts; controller constructors use Application types and the API assembly has no direct provider assembly reference. SQLite remains a transitive deployment dependency through Infrastructure. |
| `npm run contract:check` against both the refactored native API and final Compose API | Passed. | Existing OpenAPI, generated Angular types, seven runtime operation shapes and selected real success/error payloads remain compatible. |
| `npm run test:e2e` against refactored Compose API | All 6 cases passed. | Real desktop/mobile browser flows, review gate, reload persistence, keyboard order, and server validation/input retention. No frontend code changes were needed for this refactor. |
| Pre/post-refactor saved-record comparison | Exact parsed-response equality passed. | Synthetic approved/issued quote and policy retain IDs, number, premium, review trace, versions and movements. Forward migration 002 preserves migration 001 and existing records; an additional automated migration test verifies existing number 42 is followed by 43. |

Updated solution references, lockfiles, Docker restore layers, README, architecture/persistence decisions, constitution, specification, and tasks. Runtime persistence is still SQLite only; the in-memory implementation is a test double contained in application tests. No implementation commit, push, PostgreSQL implementation, or PostgreSQL acceptance result is claimed.

## User-requested live browser demonstration

Following the walkthrough, the user approved this first increment, including the architecture refactor, and requested the next block on 2026-12-07. The next block is endorsement; its implementation commit will require separate approval.

Used Computer Use guidance and `cua_repl` in the visible in-app browser to demonstrate the running application with synthetic data. A EUR 600,000.00 Office quote returned EUR 792.00, required a nonblank human review reason, and issued policy NC-00000018 after approval. Reloading retrieved the same policy and initial audited history. A separate form rejected EUR 9,999.99 with a field error while preserving input; correcting it to EUR 100,000.00 returned the EUR 150.00 minimum and Ready to issue without review. Both result tabs were retained for the user's review. This was a live walkthrough, not an additional automated test suite; no implementation commit or push occurred.

## Increment 2: endorsement implementation and review

On 2026-12-07 the user's approval authorized the descriptive first-increment commit `e06d16f` (`feat: implement modular quote review and policy issuance`) and work on the next block. The explicit staging list omitted the already prepared README (C16); its changes remain in this increment's review rather than rewriting the approved commit. Nothing was pushed.

Implemented endorsement through a module-owned controller/request DTO, provider-free Application handler/repository ports, Domain policy rules, and the existing SQLite transaction adapter. This is the only runtime provider. The domain appends a version and a signed movement, including zero, with actual-day proration and one final cent rounding away from zero. `expectedVersion` protects concurrent submissions. Current values derive from the effective version; future changes remain visibly scheduled. The Angular form calls the real API, retains invalid input, and offers policy reload after a stale-state error.

The approved OpenAPI schema already defined endorsement payloads. Updated its operation delivery status to implemented and regenerated transport types; no transport shape changed. Runtime comparison now requires eight operations. Search and cancellation remain explicitly pending. Canonical history reads were strengthened as described in C14 without changing migration 001 or deleting the existing volume.

| Command or action | Actual result | Scope and limits |
|---|---|---|
| Final `docker compose build --quiet api backend-tests`, `docker compose up -d --wait`, `docker compose --profile test run --rm backend-tests` | Passed: healthy services; 47 tests, zero failures/skips. | 34 real API/SQLite cases, 8 direct domain cases, 2 application-port cases, 3 architecture cases. Includes signed/zero movements, actual-day first/last/leap terms, positive/negative half-cent rounding, effective-date projection, stale/concurrent requests, same-day sequence, D07 rejection, invalid inputs, atomic rollback, restart survival, and canonical-history tamper resistance. Cancellation-state guards use domain fixtures; this does not implement or accept R04. |
| `docker compose --profile test run --rm frontend-tests` | Passed: 3 Angular unit tests and live contract checks. | UTC/local/date-only display, full OpenAPI validation, generated-type freshness, eight runtime operation shapes, actual success/error schemas including endorsement and stale-version responses. Search/cancellation are reported pending. |
| `npm run build`; final `docker compose build --quiet web frontend-tests` and `docker compose up -d --wait` | Passed; application remains healthy on port 8080. | The pre-existing app.css size-budget warning remains (4.16 kB against 4 kB). No package/dependency changes were needed for endorsements. |
| Final `npm run test:e2e` after the punctuation correction | All 10 cases passed in installed Chrome. | Five real-API cases each at desktop/mobile widths: ordinary issue, reviewed issue, validation/input retention, immediate endorsement with history/reload, and scheduled endorsement with retained input after an invalid value. No API mocks. |
| Bounded screenshot inspection | Opened desktop/mobile endorsement captures, corrected C15, then inspected the final confirmation captures. | Readable forms/history, visible current values, no document-width overflow in browser assertions. Ignored `.cache/review/` screenshots are local evidence, not public submission assets. No additional visual-polish loop. |
| Final scoped whitespace, assessment-diff, index, and local documentation-link checks | Passed. | No assessment changes, no staged endorsement files, and no broken relative documentation links. No questionnaire content was accessed. |

This completes the implemented endorsement block for separate commit review, subject to D07's chronological-entry restriction. R04, R06, their remaining history/state checks, and final clean-checkout acceptance remain pending. No endorsement commit is authorized or created yet. The original assessment and questionnaire remain untouched.

## User-requested endorsement browser walkthrough

On 2026-12-07 the user requested a step-by-step live review before endorsement commit approval. Used `cua_repl` in the visible in-app browser, with synthetic policy NC-00000018 from the first-module demonstration. Reloading loaded the new endorsement controls and preserved its original EUR 600,000.00 insured value, EUR 792.00 annual premium, and initial issue history.

Observed these results through the application UI calling the real API:

1. Blank reason produced an inline required-reason message. EUR 9,999.99 produced the API's insured-value field error, focused that field, and retained the entered reason. Neither added history.
2. An increase to EUR 700,000.00 effective December 7 returned EUR 924.00 current annual premium, version 2, and a positive EUR 132.00 movement with actor/reason trace. The initial issue remained visible.
3. A second tab loaded before that change submitted its stale version. The API returned Version conflict and reload guidance. The Reload policy action cleared the error and showed version 2 with only the accepted movement. The temporary duplicate tab was closed afterward.
4. A same-day decrease to EUR 600,000.00 returned current annual premium EUR 792.00, version 3, and a negative EUR 132.00 movement, retaining prior entries.
5. An increase to EUR 700,000.00 effective December 8 appended version 4 and EUR 131.64 (EUR 132.00 times 364/365, rounded to cents). Current insured value/premium stayed EUR 600,000.00/EUR 792.00; the EUR 924.00 future version was labelled Scheduled.
6. A subsequent December 7 change returned Change order conflict under D07. December 7, 2027, beyond the cover period, returned the effective-date field error. Inputs were retained; no extra version/movement appeared.
7. A full browser reload retrieved four versions and four movements, the unchanged original issue trace, today's EUR 792.00 premium, and the scheduled EUR 924.00 version. The reviewed policy tab was left open for the user.

This was a live browser walkthrough, not a new automated suite, service-restart test, or clean-checkout acceptance. No application code changed and no commit or push occurred. Endorsement commit approval remains pending; no new user correction was reported during this walkthrough.

After this walkthrough, the user explicitly approved the endorsement commit and requested the next task on 2026-12-07. This approval supersedes the pending gate above and authorizes work on cancellation after committing endorsement. Cancellation will have its own review/commit gate.
