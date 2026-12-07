# ADR 002: modular backend with enforced layer boundaries

Status: implemented following the user's first-increment architecture review; the revised implementation remains uncommitted pending approval. This supersedes the initial single-project backend structure, not the approved business rules or SQLite selection.

## Diagnosis

The uncommitted first implementation grouped transport contracts in one file, persisted those API DTOs directly, and placed migrations, SQL, review eligibility, issuance, history construction, and transactions in one Store. QuoteService depended on that concrete Store, while HTTP error handling knew SQLite exception codes. These dependencies made provider replacement affect application and API code and made future policy changes difficult to isolate.

## Decision

Use one deployable modular application with four separately compiled projects. Organize each layer by Quotes, Policies, and supporting modules, with a separate file for each public contract or significant class.

```text
Northgate.Api -> Northgate.Application -> Northgate.Domain
      |                    ^                    ^
      +----> Northgate.Infrastructure ---------+
```

The API references Infrastructure only at the composition/startup boundary. Module controllers depend on application use cases. Domain has no HTTP, JSON, configuration, SQL, or provider dependency. Application references Domain and owns the persistence/transaction ports; Infrastructure implements them.

| Layer | Responsibilities |
|---|---|
| Domain | Quote and Policy aggregates, review/issue eligibility, rating, insured-value/money/term rules, immutable premium versions/movements. Methods protect invariants even when HTTP validation is bypassed. |
| Application | Focused create/get/review/issue use cases, clock/actor coordination, query results, module-specific repository ports, explicit atomic unit-of-work boundary. No SQL or provider exceptions. |
| Infrastructure | SQLite connections, migrations, module repositories/readers, persistence records and mappings, history writes, policy numbering, transaction/lock handling, provider error translation. No API DTO references or business eligibility decisions. |
| API | Thin module controllers, module-owned request/response DTOs and mapping, JSON/OpenAPI metadata, consistent HTTP errors, dependency composition and startup. No SQL or direct SQLite use. |

Keep these modules within one application; do not add microservices, a mediator framework, generic CRUD repositories, or event infrastructure without a concrete requirement. Use real aggregate behavior and compile-time dependency boundaries rather than a folder-only reorganization.

## Transactions, data compatibility, and provider replacement

Review and issuance must load the quote under a write transaction, evaluate domain rules with a clock reading taken after lock acquisition, append required records, and commit atomically. The repository port requires locking the quote for the mutation. SQLite implements this through its immediate transaction; a PostgreSQL adapter would need appropriate row locking or concurrency checks. Repository interfaces alone do not make those guarantees portable.

Separate persistence records from HTTP DTOs while preserving existing stored JSON payloads and historical rows. Retain migration 001 unchanged. If a dedicated number allocator is needed, add a forward migration seeded from the existing issued-number sequence; do not reset the database or rewrite history. Verify an approved quote/policy created before the refactor through the same API afterward.

The implementation adds SQLite migration 002 for a transactional policy-number counter seeded from the existing Policies sequence. This supports the number-generator port while preserving existing numbers and rolling allocation back with a failed issue. Existing version-1 quote/policy JSON is mapped through Infrastructure-owned records; it is not deserialized into API DTOs.

SQLite remains approved and is the only implemented provider. A future PostgreSQL change should replace/register its connection, transaction, repository, health, numbering, and migration adapters; migrate/reconcile existing data; verify constraints, immutable history, rollback, duplicate issuance, and concurrent mutations against real PostgreSQL. Domain rules, application use cases, and public API contracts should remain unchanged unless an intentional business requirement changes. Deployment, backup/restore, and multiple-instance tests are still required before claiming scalability.

## Acceptance and review

- Domain/Application compile without provider or ASP.NET dependencies; architecture tests guard reference direction.
- Domain tests exercise validation/review/issuance directly without a web host or database.
- Existing API/SQLite integration, OpenAPI, and real Angular/browser checks retain their behavior.
- Existing SQLite volume, policy numbers, quote/review snapshots, and immutable movement history survive the refactor and forward migration.
- Update solution, lockfiles, Docker builds/tests, README, plan/tasks, and the factual AI correction record.
- No commit or push without the user's approval. The prior implementation commit request was declined for architecture review.

## Observed verification

The later search increment follows the same boundaries: a module controller maps query inputs to `SearchPoliciesHandler`, which uses `IPolicySearchReader`. The SQLite adapter owns SQL, Unicode-aware ordinal case matching, stable ordering, and the coherent read transaction. Status filtering necessarily expresses the date predicates in SQL; frozen-clock integration tests compare every returned summary field with policy detail to guard parity with Domain. Only selected-page policies have protected history loaded. The JSON scan is a deliberate small-exercise tradeoff, not a performance claim; an indexed read projection is deferred.

- Docker backend suite: 33 passed, including the original API/SQLite regressions, direct domain tests, application tests through in-memory test ports, dependency-boundary tests, version-1 number migration, and transactional counter rollback.
- OpenAPI/type freshness and all seven implemented runtime operation/parameter/required-field/type/format/enum shapes passed, together with selected real response-schema checks. No public contract or frontend transport changes were needed.
- All six desktop/mobile Angular browser cases passed against the refactored Compose API.
- A complete synthetic approved/issued quote and policy saved from the prior running implementation matched the refactored application's response data exactly, including identity, number, premium, review trace, versions, and movements. The existing Docker volume was retained.
- These checks establish the exercised SQLite behavior and dependency boundaries. No PostgreSQL adapter, PostgreSQL test, throughput benchmark, or final Git clean-checkout acceptance is claimed.

## Reference

[Microsoft architecture guidance](https://learn.microsoft.com/en-us/dotnet/architecture/modern-web-apps-azure/common-web-application-architectures) supports inward dependencies and Infrastructure implementations composed at the application boundary. This implementation is authored for the exercise; no sample-project code is copied.
