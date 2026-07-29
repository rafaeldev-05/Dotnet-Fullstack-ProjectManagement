# Architecture

Domain contains entities and invariants; Application publishes DTOs, ports, and
validation; Infrastructure integrates PostgreSQL, Entity Framework Core, and
Identity; API exposes controllers and hubs; Worker hosts Hangfire processing.

Multi-tenancy is row-based: the JWT contains the `org` claim,
`CurrentOrganization` reads that claim, and Entity Framework filters
`IOrganizationOwned` entities.

Authentication issues organization claims only for active memberships. A
request middleware revalidates the active organization and membership on every
authenticated request, so deactivation takes effect without waiting for token
expiration. Background processing must continue to receive an explicit
organization ID rather than relying on HTTP context.

The database uses explicit plural snake_case table names. The
`NormalizePostgreSqlTableNames` migration performs rename operations and
preserves existing seed data.

PostgreSQL optimistic concurrency uses each table's `xmin` system column through
the domain `Version` property. Persisted `DateTime` values use PostgreSQL
`timestamp with time zone` and must be UTC. Monetary values have explicit
precision.

Hangfire uses PostgreSQL storage in the dedicated ActionFlow database.

Authorization policies use the permission constants in
`ActionFlow.Application.Permissions`. Administrator receives all permissions;
PMO, User, and Auditor are evaluated through explicit allowlists.
