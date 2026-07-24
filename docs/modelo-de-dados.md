# Modelo de dados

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

Entidades operacionais incluem organização, auditoria temporal, soft delete e `RowVersion`.
