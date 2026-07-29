# Architecture

Domain contains entities and invariants; Application publishes DTOs, ports, and
validation; Infrastructure integrates PostgreSQL, Entity Framework Core, and
Identity; API exposes controllers and hubs; Worker hosts Hangfire processing.

Multi-tenancy is row-based: the JWT contains the `org` claim,
`CurrentOrganization` reads that claim, and Entity Framework filters
`IOrganizationOwned` entities.

PostgreSQL optimistic concurrency uses each table's `xmin` system column through
the domain `Version` property. Persisted `DateTime` values use PostgreSQL
`timestamp with time zone` and must be UTC. Monetary values have explicit
precision.

Hangfire uses PostgreSQL storage in the dedicated ActionFlow database.
