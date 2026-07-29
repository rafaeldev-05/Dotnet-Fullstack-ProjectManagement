# Backend implementation status

Updated: July 29, 2026.

## Current foundation

- .NET 10, EF Core 10, Npgsql, and a dedicated PostgreSQL 16 database.
- JWT login, hashed rotating refresh tokens, replay detection, logout/revoke-all,
  current-user lookup, and secure organization switching.
- Active user, organization, and membership validation on authenticated requests.
- Organization permission policies for Administrator, PMO, User, and Auditor.
- DTO-based controllers and application services for Phase 2 management flows.
- PostgreSQL `xmin` optimistic concurrency and HTTP 409 Problem Details mapping.
- Application-driven audit records with request metadata.
- Explicit plural snake_case database tables and real EF Core migrations.

## Phase 2 management surface

Organizations support creation, listing, retrieval, updates, activation, and
deactivation. The authenticated creator becomes the first Administrator. Slugs
are normalized and unique. Membership operations support addition, reactivation,
role/status changes, and removal, with last-active-Administrator protection.

Organization-scoped users expose only profile, membership role/status, team IDs,
and project IDs. Teams support CRUD-style updates, activation, membership,
leadership, and workload summaries based only on persisted project/work-item
data. Projects support querying, creation, updates, soft deletion, membership,
milestones, lifecycle transitions, reopening, status history, and audit.

## Lifecycle

Supported transitions are Draft -> Planned, Planned -> Active, Active ->
Suspended, Suspended -> Active, Active -> Completed, cancellation from Draft,
Planned, Active, or Suspended, and archiving from Completed or Cancelled.
Completed reopens to Active; Cancelled reopens to Draft; Archived cannot reopen.

## Validation evidence

- Architecture boundary tests remain in place.
- Domain lifecycle tests cover activation, cancellation, completion, suspension,
  archiving, and reopening.
- PostgreSQL integration tests cover tenant query filters and `xmin`.
- `deploy/validate-phase2.ps1` exercises the API outside Docker and validates a
  stale project update returning 409 without losing the first update.

## Known gaps

Backend Phase 2 is not yet fully complete against its acceptance checklist.
Project-role resource authorization needs dedicated handlers and tests.
Repeatable HTTP integration suites are still required for authentication replay,
tenant isolation, management CRUD, audit authorization, and a second
team/milestone concurrency scenario. Query filtering/sorting coverage also needs
expansion. These gaps must be closed before a production-readiness claim.

Phase 3 has not started. WorkItems, Kanban, checklists, dependencies, time
tracking, attachments, reporting, notifications, and production background jobs
remain future work.
