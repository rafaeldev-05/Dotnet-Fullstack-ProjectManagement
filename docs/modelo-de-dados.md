# Data model

```mermaid
erDiagram
 Organization ||--o{ OrganizationMember : has
 Organization ||--o{ Project : owns
 Project ||--o{ WorkItem : contains
 Project ||--|| KanbanBoard : has
 KanbanBoard ||--o{ KanbanColumn : contains
 WorkItem ||--o{ ChecklistItem : has
 Project ||--o{ ActionPlan : has
 ActionPlan ||--o{ ActionPlanItem : contains
```

Operational entities include organization ownership, audit timestamps, soft
delete, and a `uint Version` optimistic-concurrency token mapped to PostgreSQL
`xmin`. Monetary values use explicit decimal precision, and timestamps are stored
as UTC `timestamp with time zone`.
