# ADR 001: persistence for the exercise

Status: SQLite approved by the user on 2026-12-07 and implemented for the first slice. No throughput benchmark has been performed.

## Context and criteria

The assessment requires persistence but does not prescribe an engine. The exercise has one agent role, a roughly four-hour implementation timebox, public repository constraints, and a clean-checkout review. Financial correctness, duplicate issuance prevention, append-only history, restart survival, and reviewer effort matter more here than hypothetical production scale.

Evaluate both engines against the same domain contract. Do not build two providers during this timebox.

| Criterion | SQLite | PostgreSQL |
|---|---|---|
| Setup and review | Embedded file; API and frontend are the only application services. Native fallback does not require a database server. | Add a database service, readiness check, connection configuration, and persistent volume. Compose makes this manageable but adds a service to verify. |
| Money | Store signed integer cents; perform rating/proration using .NET decimal and convert only after rounding. Avoid floating-point storage. SQLite has no native decimal type. | Native exact `numeric` is available; integer cents are also viable. More convenient for database-side monetary analysis. |
| Dates and instants | Store ISO date-only strings and normalized UTC instants consistently; verify ordering/conversion in provider tests. | Native `date` and `timestamp with time zone` support. The latter represents an instant; it does not retain the user's original IANA zone. |
| Correctness | Transactions, foreign keys, unique quote ID, concurrency version checks, and append-only triggers can enforce this exercise's invariants. Enable and verify foreign-key enforcement on connections. | Transactions, constraints, concurrency checks, and triggers can enforce the same invariants. More options for role/permission separation if later needed. |
| Concurrent writes | Writes are serialized. Keep transactions short; handle bounded contention without exposing raw database errors. Suitable as a scoped single-instance recommendation, not a measured throughput claim. | Client/server model is better suited to independently operating writers and multiple application instances. Requires PostgreSQL-specific concurrency verification. |
| Persistence and testing | Mount the entire database directory, including any journal/WAL files, in a named volume. Integration tests use isolated temporary file databases and separate connections. | Mount server data in a named volume. Integration tests must run against an isolated real PostgreSQL database, including migrations and triggers. |
| Timebox cost | Fewer moving parts; still requires migrations, guards, transaction/race tests, and restart verification. | Additional image/configuration/readiness/provider work; feasible but takes time away from required user flows. No local timing measurements have been made. |

## Approved decision and consequences

Use SQLite because the review is a single-instance exercise and a serverless file reduces setup and operational work. The user explicitly approved this selection after reviewing the alternatives. PostgreSQL remains a credible alternative for more complex workloads, particularly multiple API instances or sustained concurrent writers; it is not rejected on capability or correctness grounds.

This recommendation is contingent on passing real file-backed persistence, concurrency, rollback, foreign-key, append-only, and restart checks. If it fails those checks for the required workload, revisit the choice and report the timebox impact rather than substituting an in-memory store.

Use explicit migrations and database-level history guards. Keep all rating/proration arithmetic in .NET decimal and stored monetary values in integer cents. Keep the public API provider-independent. Do not introduce a generic repository abstraction solely to suggest effortless switching: changing to PostgreSQL would require provider/migration/configuration changes and re-running integration tests against PostgreSQL.

Following the user's architecture review, ADR 002 introduces module-specific repository/read ports and an atomic unit of work. Business/application code depends on those interfaces; Infrastructure contains the sole SQLite implementation and independent storage records. The user explicitly clarified that decoupling does not authorize a PostgreSQL implementation. Migration 002 separates transactional policy-number allocation and seeds it from the existing sequence; migration 001 and historical rows are preserved.

## Future scaling discussion

For an interview discussion about a more complex deployment: first measure contention and workload needs; then add PostgreSQL-specific migrations, history guards, configuration, and readiness checks; migrate and reconcile existing records and monetary totals; run concurrency/rollback/contract tests against real PostgreSQL; finally verify multiple API instances and operational backup/restore behavior. Keep the public API unchanged where its semantics remain valid. This is a future option, not an implemented migration or a claim that replacing the connection string makes the solution scalable.

## Required decision evidence

The user approved the specification-only commit and SQLite over PostgreSQL on 2026-12-07. The first slice uses file-backed SQLite, embedded versioned SQL migrations, foreign keys, unique quote issuance, short transactions, integer-cent financial columns, and immutable history triggers. Actual verification outcomes are recorded in `../ai-log.md`; no throughput benchmark is claimed. Document the selected engine and alternative in the final README.

## Sources consulted

- [SQLite appropriate uses](https://www.sqlite.org/whentouse.html): embedded use versus client/server workloads.
- [SQLite isolation](https://www.sqlite.org/isolation.html): serialized writes and isolation behavior.
- [EF Core SQLite limitations](https://learn.microsoft.com/en-us/ef/core/providers/sqlite/limitations): native type/provider constraints.
- [PostgreSQL numeric types](https://www.postgresql.org/docs/current/datatype-numeric.html): exact numeric support.
- [PostgreSQL date/time types](https://www.postgresql.org/docs/current/datatype-datetime.html): date values, UTC instants, and time-zone conversion.
