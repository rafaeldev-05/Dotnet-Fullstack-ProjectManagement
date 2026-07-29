# API endpoints

All application endpoints use the `/api/v1` prefix.

- `/auth`: login, refresh, current user, organization switching, logout, and
  revoke-all.
- `/organizations`: organization lifecycle.
- `/organizations/{organizationId}/members`: membership management.
- `/users`: organization-scoped user queries.
- `/teams` and `/teams/{teamId}/members`: teams, membership, and workload.
- `/projects`: CRUD, lifecycle transitions, reopening, and soft deletion.
- `/projects/{projectId}/members`: project membership and roles.
- `/projects/{projectId}/milestones`: milestone management.
- `/audit`: authorized, organization-scoped audit queries.

Collection responses contain `items`, `page`, `pageSize`, and `total`. Update
requests carry the last observed `version`. A stale version returns HTTP 409 as
`application/problem+json` with `code: CONCURRENCY_CONFLICT`.

Swagger is available at `/swagger` in Development. Health is available at
`/health`.
