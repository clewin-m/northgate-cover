# Northgate Cover constitution

Status: specification baseline and its specification-only commit approved by the user on 2026-12-07. Implementation follows only after this baseline is committed.

## 1. Assessment and boundaries

- The original `prueba/ENUNCIADO.md` is the authority for the technical exercise. Preserve it and all other original assessment materials.
- Do not inspect or modify `cuestionario/`. Do not contribute AI assistance to the questionnaire.
- Keep specifications in `prueba/especificacion/`, backend code in `prueba/src/backend/`, frontend code in `prueba/src/frontend/`, and shared acceptance tests in `prueba/tests/`.
- Label assessment requirements, design decisions, and delivery limitations separately. An approved limitation does not turn a partial requirement into a completed requirement.

## 2. English throughout

Use English for responses and all newly authored or revised specifications, plans, decision records, README text, identifiers, comments, test names, UI copy, API messages, and commit messages. Preserve original assessment files and required paths as supplied.

## 3. Reproducible setup

A reviewer must be able to start Angular and the real .NET API together and run relevant tests from a clean checkout. Pin compatible runtime and dependency versions during implementation; commit lockfiles and schema migrations. Prefer Docker Compose when it reduces reviewer effort. Document only startup commands, URLs, prerequisites, and test commands actually verified, identifying any unverified alternative explicitly.

## 4. Public repository hygiene

Do not include secrets, personal data, confidential material, database files, or machine-specific configuration. Do not copy code, documents, data, or configuration from other projects. Use synthetic business names, examples, and actor identifiers. Declare every AI tool and known model/version used for the technical exercise; never invent corrections or verification evidence.

## 5. Specification and contract before implementation

Follow constitution -> specification -> implementation plan -> tasks. Commit the approved specification before writing implementation code. `contracts/openapi.json` is the machine-readable Angular-API contract. Update it with every endpoint, payload, error, or schema change in the same increment. Generate frontend transport types from it; do not maintain duplicate handwritten transport interfaces. Check API conformance and generated-type freshness before a relevant commit.

## 6. Financial and temporal integrity

The backend is authoritative for rating, state transitions, validation, and financial calculations. Domain code owns the business rules; HTTP validation complements those invariants. Use decimal arithmetic and explicit rounding. Commit each policy change and its version/movement records atomically. Historical versions and movements are append-only. Store audit instants in UTC and display them in the user's detected time zone. Keep coverage and effective dates as date-only values; never shift them through time-zone conversion.

The backend must enforce Domain, Application, Infrastructure, and API boundaries in separate projects, organized by business module. Domain owns business invariants; Application coordinates use cases through persistence ports; Infrastructure owns database details; API owns HTTP contracts/controllers. Do not persist API DTOs or move business decisions into repositories. Keep one deployable application and avoid abstractions without a concrete responsibility. See ADR 002.

## 7. Delivery discipline

Work on one increment at a time. Before each descriptive commit, show the diff summary, checks and actual results, limitations, and pending work; wait for the user's approval. Do not rewrite commits or timestamps and do not push. Keep the approximately four-hour estimate as a prioritization timebox, reserving the final 30 minutes for clean-checkout verification and the README. Approval waits are not permission to continue dependent work.

Use Spec Kit's lightweight document sequence without spending the exercise on setup. Use Impeccable as guidance for readable operational forms, consistent states, accessible controls, and useful errors; functionality takes priority over visual polish.
