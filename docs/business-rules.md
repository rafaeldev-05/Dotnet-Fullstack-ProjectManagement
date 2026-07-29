# Business rules

Projects follow Draft -> Planned -> Active <-> Suspended -> Completed. Draft,
Planned, Active, and Suspended projects may be cancelled. Completed and
cancelled projects may be archived. Activation requires a manager, a project
participant, and valid planned dates. Cancellation requires a justification.
Completion requires mandatory work items to be resolved. Archived projects are
read-only.

Completed projects may be explicitly reopened as Active and cancelled projects
as Draft. Reopening requires a justification, the `Projects.Reopen` permission,
and the expected concurrency version. Archived projects cannot be reopened.

Every organization must retain one active Administrator. The final active
Administrator cannot be demoted, deactivated, or removed. Team leaders and all
team or project members must have active organization memberships.

Updates use PostgreSQL `xmin`, exposed by the API as `Version`. Clients send the
version read previously. Stale writes return HTTP 409 with the stable error code
`CONCURRENCY_CONFLICT` and never overwrite the successful write.

Organization roles provide coarse permissions. Project roles refine access:
Manager manages project configuration and membership, Coordinator manages
operational data and milestones, Member participates in allowed operations, and
Viewer is read-only. Resource ownership and active tenant membership must also
match.
