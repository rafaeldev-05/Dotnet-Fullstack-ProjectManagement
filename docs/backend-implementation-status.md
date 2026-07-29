# Backend Implementation Status

Audit date: July 29, 2026.

## Executive summary

The backend is an initial vertical slice, not a completed production backend. The
solution structure broadly follows Clean Architecture references, but application
logic and Entity Framework access remain in API controllers. Authentication,
projects, work items, comments, notifications, Hangfire, SignalR, Docker, and seed
data are partial. Database migrations, resource authorization, complete tenant
validation, background jobs, reports, file storage, and meaningful integration and
architecture tests are missing.

Disk space is a current delivery risk. Drive C has approximately 2.56 GiB free.
Docker Desktop is not running and its WSL data disk occupies approximately
15.72 GiB. No Docker data or volume was deleted during this audit.

## Baseline classification

| Area | Status | Evidence and gaps |
|---|---|---|
| Solution structure | Partial | Project references follow the intended direction. API responsibilities are not separated into application services. |
| Domain model | Partial | Required entity names exist, but many entities are anemic and critical invariants are missing. |
| Application layer | Structured only | Contains DTOs, validators, and a thin database abstraction; no use cases or application services. |
| Infrastructure layer | Partial | PostgreSQL 16, Npgsql, Identity, EF Core, and an initial migration exist. Mapping coverage and operational contexts remain incomplete. |
| API | Partial | Four controller files expose a small vertical slice. Most required controllers and operations are missing. |
| Worker | Structured only | Default timed logging loop; no Hangfire server or application jobs. |
| Migrations | Missing | No migration or model snapshot exists. Seed falls back to `EnsureCreated`. |
| Seed | Partial | Creates one organization, user, project, work items, board, plan, and notification. Roles, permissions, teams, milestones, dependencies, checklist, and comments are missing. |
| Multi-tenancy | Partial | Query filters use the `org` claim. Membership is not validated when selecting an organization, and non-HTTP execution has no safe explicit tenant scope. |
| Authentication | Partial | Login, register, refresh, current user, and logout exist. Refresh rotation linkage, replay handling, secure organization selection, password flows, and session management are incomplete. |
| Authorization | Missing | Authentication is required, but permission policies and resource authorization are absent. |
| Organizations and users | Structured only | Entities and one `me` query exist; management workflows are missing. |
| Teams | Structured only | Entities only. |
| Projects | Partial | List, create, detail, and limited status transition endpoints exist. Update, delete, members, milestones, history, permissions, and full rules are missing. |
| Work items | Partial | List, create, and move exist. CRUD, dependencies, checklist, time entries, tags, concurrency responses, and full transition validation are missing. |
| Kanban | Partial | Board entities and movement persistence exist. Board loading, WIP enforcement, validated columns, ordering, concurrency, and secure SignalR are missing. |
| Action plans | Structured only | Read-only endpoint and seed data. Workflow and rules are missing. |
| Comments | Partial | List and create exist, but resource validation, replies workflow, edits, history, mentions, pagination, and real-time updates are missing. |
| Attachments | Missing | Entity only; no storage abstraction or API. |
| Notifications | Structured only | Read-only query and seed item; generation, preferences, idempotency, and jobs are missing. |
| Hangfire | Structured only | API server registration exists, but jobs are missing and production separation into Worker is absent. |
| SignalR | Structured only | One hub accepts arbitrary project IDs without access validation. |
| Indicators | Partial | A basic in-memory aggregate endpoint exists; health and efficient reporting queries are missing. |
| Reports | Missing | Entity and ClosedXML dependency exist; no PDF/Excel workflow or secure download. |
| Audit trail | Structured only | Entity only; no automatic capture or query endpoint. |
| Security and observability | Partial | JWT validation, CORS, rate limiting, headers, Serilog, and Problem Details are initial. Correlation IDs, database health, safe exception mapping, upload security, and protected production Hangfire access are incomplete. |
| Unit tests | Partial | Four domain tests exist. Required rule coverage is missing. |
| Integration tests | Partial | Two real PostgreSQL tests cover tenant isolation and `xmin` concurrency; broader API coverage is still missing. |
| Architecture tests | Complete for current boundaries | Eight reflection-based tests enforce project references, framework independence, DTO safety, thin controller dependencies, and absence of concrete DbContext in controllers. |
| Table naming | Complete | `NormalizePostgreSqlTableNames` renamed all modeled tables to plural snake_case without recreating tables or losing seed data. |
| Organization context | Partial | Active organization and membership are revalidated per authenticated request; secure token-based switching is implemented. Broader HTTP isolation coverage is pending. |
| Permission authorization | Partial | All required permission constants, policies, handler, role evaluator, seed definitions, and project endpoint policies exist. Project-role resource evaluation remains pending. |
| Authentication hardening | Partial | Authentication is delegated to Infrastructure, rotation links replacement tokens, replay revokes active sessions, and revoke-all/switch endpoints exist. Password change/recovery and full HTTP tests remain pending. |
| Architecture tests | Missing | Only an empty template test exists. |
| Docker backend | Partial | A dedicated PostgreSQL service, API, and Worker are declared. Full runtime validation is pending. |
| GitHub readiness | Partial | Basic ignore rules exist. `.gitattributes`, `.editorconfig`, CI, Dependabot, contribution, and security files are missing. |
| Documentation | Partial | Existing documentation describes the slice but uses mixed languages and contains encoding damage. |

## Critical findings

1. `AuthController` accepts an organization ID during login without proving active
   membership, enabling cross-organization token issuance.
2. API controllers directly depend on `ActionFlowDbContext` or `IActionFlowDb` and
   contain orchestration/business logic.
3. Tenant filters depend on HTTP claims and cannot safely support Worker, Hangfire,
   migrations, seed, or explicit administrative operations.
4. The current SignalR hub joins any requested project group without resource access
   validation.
5. Refresh token rotation revokes the old token but does not set `ReplacedById` and
   does not implement refresh-family replay revocation.
6. Entity Framework mappings do not comprehensively define lengths, relationships,
   delete behaviors, indexes, and enum storage.
7. API responses expose domain entities in action-plan, comment, and notification
   endpoints.
8. No committed real secret was identified. `.env` is ignored and only example
   values are tracked. The source contains an unsafe development JWT fallback that
   must be removed.
9. No `bin`, `obj`, `node_modules`, `.env`, upload, report, database, or log artifact
   is currently tracked by Git.

## Validation baseline

| Check | Result |
|---|---|
| `dotnet --info` | Complete: SDK 10.0.203 and ASP.NET Core runtime 10.0.7. |
| `dotnet restore backend/ActionFlow.slnx` | Complete. All projects restored. |
| `dotnet build backend/ActionFlow.slnx --no-restore` | Complete with no errors and three warnings caused by EF/Identity member name collisions. |
| Unit tests | Four real tests passed. Coverage remains insufficient. |
| Integration tests | One empty template test passed; this is not meaningful validation. |
| Architecture tests | One empty template test passed; this is not meaningful validation. |
| Package vulnerability audit | No known vulnerable direct or transitive packages were reported by configured NuGet sources. |
| Package outdated audit | Patch/minor updates are available; no indiscriminate upgrade was performed. |
| Entity Framework CLI | Complete: `dotnet-ef` 10.0.10 is pinned as a local repository tool. |
| PostgreSQL migration | Complete: `InitialPostgreSql` created 38 public tables in a new empty ActionFlow database. |
| Docker availability | Docker Engine 28.0.4 responded. |
| PostgreSQL container | Complete: dedicated `actionflow-postgres` is healthy on port 5436 with `actionflow_postgres_data`. |
| API database validation | Complete: API ran outside Docker, applied the idempotent seed, served health and Swagger with HTTP 200, and issued login tokens. |
| PostgreSQL integration tests | Complete: tenant query-filter isolation and `xmin` optimistic concurrency tests passed. |
| API and Worker images | Not built during this migration to minimize disk consumption. |

After the baseline, drive C had approximately 2.34 GiB free. Read-only Docker
inspection reported 3.061 GB of build cache and 3.575 GB of image data as
reclaimable. No prune, image removal, container removal, volume removal, or VHDX
operation was performed. Continuing with tool installation and backend container
builds safely requires disk cleanup authorization first; at least 10 GiB free is
recommended, with 15–20 GiB preferred for repeated multi-stage
builds.
