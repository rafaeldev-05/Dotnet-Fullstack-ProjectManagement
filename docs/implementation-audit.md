# Implementation audit

Audit date: July 29, 2026.

ActionFlow is a learning and portfolio project. The backend uses .NET 10,
EF Core 10, PostgreSQL 16, Identity, JWT authentication, Hangfire, SignalR,
Serilog, and Swagger.

Backend Phase 2 adds application contracts and services for organizations,
members, organization-scoped users, teams, projects, project members,
milestones, lifecycle transitions, and audit queries. Controllers consume DTOs
and application services rather than `ActionFlowDbContext`.

Tenant isolation combines the active organization claim, active organization
membership validation, EF Core query filters, permission policies, and
organization ownership. PostgreSQL `xmin` supplies optimistic concurrency.
Conflicts are translated to Problem Details with HTTP 409.

The audit trail records the organization, actor, entity, operation, UTC
timestamp, old/new JSON values, justification, correlation identifier, IP
address, and user agent where available. Authentication secrets and token hashes
are not included.

The current test suite contains domain, architecture, and PostgreSQL persistence
tests. A real API smoke validator covers login, refresh, organization switching,
organization/team/project/milestone creation, audit querying, and stale project
updates. Comprehensive repeatable HTTP integration coverage remains a backend
gap and must be completed before treating Phase 2 as production-ready.

Phase 3 should focus on WorkItems, Kanban rules, dependencies, checklists,
time tracking, notifications, attachments, reports, and background jobs. The
frontend is outside this backend phase.
