# AI assistance and evidence record

Scope: technical exercise only. No questionnaire content was read or authored. Entries describe observed work, not inferred outcomes. This is the source for the final README's AI sections.

## Tools and models

| Tool | Known model/version | Actual use so far |
|---|---|---|
| OpenAI Codex desktop coding agent | GPT-6 family according to session instructions; exact serving model identifier is not exposed | Read-only assessment analysis, proposed requirements/architecture/acceptance checks, and this specification draft. No application implementation yet. |
| GitHub Spec Kit CLI | `specify 0.8.11.dev0` | Availability/help/version check. Its constitution/specification/plan/tasks sequence guides these Markdown files; no initialization command was run. This is workflow tooling, not a separate AI model. |
| Impeccable skill | 4.5.2 | Read SKILL.md and operational UI guidance for readable forms, familiar controls, clear states, and errors. No launcher/setup, generated visuals, UI implementation, or delegated agent work. This is guidance, not a separate AI model. |
| Codex shell, patch, and public web tools | No separate model exposed | Scoped repository inspection, document authoring, specification checks, and official documentation research for OpenAPI, database alternatives, and time-zone formatting. |

## Observed corrections to AI output

| ID | Problem in AI output | How it was detected | Correction and resulting specification change |
|---|---|---|---|
| C01 | The proposed API contract did not explicitly include OpenAPI maintenance or generated Angular transport types. | User review of the initial proposal. | Add a tracked OpenAPI contract, generated frontend types, API conformance checks, and mandatory updates whenever schemas/endpoints change. |
| C02 | SQLite was recommended without a recorded comparison against PostgreSQL. | User review of the initial proposal. | Evaluate both in ADR 001 before selecting an engine; SQLite remains a recommendation pending approval, not an implemented choice. |
| C03 | UTC storage/clock rules did not explicitly specify local time-zone display for the user. | User review of the initial proposal. | Convert UTC instants to the browser's detected time zone for display; preserve date-only policy values and test date-boundary/daylight-saving behavior. |
| C04 | The generated OpenAPI draft reused quote-specific conflict examples for policy-change operations. | AI cross-check of shared response definitions against the operation table before commit review. | Move review-required/duplicate-issuance examples to the issuance response; leave the shared conflict schema operation-neutral. |
| C05 | Trim-before-length wording could allow requests longer than the OpenAPI wire-length bounds. | AI comparison of prose validation rules with the generated schemas before commit review. | Specify wire-length validation explicitly, reject whitespace-only input, and trim accepted values for storage consistently. |

Only C01-C03 are user corrections; C04-C05 were found during AI review of the specification draft. Do not fill the README with hypothetical mistakes or claim these changes were detected by application tests.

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

Later entries must give the actual command or action, result, and relevant scope. Record implementation cuts and user corrections as they occur, without rewriting prior facts into successes. Full OpenAPI validation, actual API conformance, generated-type freshness, browser tests, persistence checks, and clean-checkout startup remain pending implementation.
