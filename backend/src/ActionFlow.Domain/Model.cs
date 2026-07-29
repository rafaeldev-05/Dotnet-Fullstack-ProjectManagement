namespace ActionFlow.Domain;

public interface IOrganizationOwned { Guid OrganizationId { get; } }
public abstract class Entity {
    public Guid Id { get; protected set; } = Guid.NewGuid();
    public DateTime CreatedAt { get; protected set; } = DateTime.UtcNow;
    public Guid? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public Guid? UpdatedBy { get; set; }
    public DateTime? DeletedAt { get; set; }
    public Guid? DeletedBy { get; set; }
    public uint Version { get; private set; }
}
public enum ProjectStatus { Draft, Planned, Active, Suspended, Completed, Cancelled, Archived }
public enum WorkItemStatus { Backlog, ToDo, InProgress, InReview, Done, Blocked, Cancelled }
public enum Priority { Low, Medium, High, Critical }
public enum ActionPlanStatus { Draft, UnderReview, Approved, InProgress, Completed, Cancelled }
public enum ProjectHealth { Green, Yellow, Red }

public sealed class DomainException(string message) : Exception(message);
public sealed class Organization : Entity { public required string Name { get; set; } public string Slug { get; set; } = ""; public bool IsActive { get; set; } = true; }
public sealed class OrganizationMember : Entity, IOrganizationOwned { public Guid OrganizationId { get; set; } public Guid UserId { get; set; } public string Role { get; set; } = "User"; public bool IsActive { get; set; } = true; }
public sealed class Role : Entity, IOrganizationOwned { public Guid OrganizationId { get; set; } public string Name { get; set; } = ""; }
public sealed class Permission : Entity { public string Name { get; set; } = ""; }
public sealed class RolePermission : Entity, IOrganizationOwned { public Guid OrganizationId { get; set; } public Guid RoleId { get; set; } public Guid PermissionId { get; set; } }
public sealed class UserRole : Entity, IOrganizationOwned { public Guid OrganizationId { get; set; } public Guid UserId { get; set; } public Guid RoleId { get; set; } }
public sealed class Team : Entity, IOrganizationOwned { public Guid OrganizationId { get; set; } public string Name { get; set; } = ""; public bool IsActive { get; set; } = true; public Guid? LeaderId { get; set; } }
public sealed class TeamMember : Entity, IOrganizationOwned { public Guid OrganizationId { get; set; } public Guid TeamId { get; set; } public Guid UserId { get; set; } }

public sealed class Project : Entity, IOrganizationOwned {
    public Guid OrganizationId { get; set; }
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public ProjectStatus Status { get; private set; } = ProjectStatus.Draft;
    public Guid? ManagerId { get; set; }
    public Guid? TeamId { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? DueDate { get; set; }
    public decimal Budget { get; set; }
    public string? StatusReason { get; private set; }
    public List<ProjectMember> Members { get; set; } = [];
    public List<WorkItem> WorkItems { get; set; } = [];
    public void ChangeStatus(ProjectStatus next, string? reason = null) {
        if (Status == ProjectStatus.Archived) throw new DomainException("Projetos arquivados são somente leitura.");
        if (next == ProjectStatus.Active && (ManagerId is null || Members.Count == 0 || StartDate is null || DueDate is null))
            throw new DomainException("O projeto requer gerente, participantes e período antes da ativação.");
        if (next == ProjectStatus.Completed && WorkItems.Any(x => x.Required && x.Status is not WorkItemStatus.Done and not WorkItemStatus.Cancelled))
            throw new DomainException("Todas as tarefas obrigatórias devem estar concluídas ou canceladas.");
        if (next == ProjectStatus.Cancelled && string.IsNullOrWhiteSpace(reason)) throw new DomainException("Informe a justificativa do cancelamento.");
        var allowed = (Status, next) switch {
            (ProjectStatus.Draft, ProjectStatus.Planned) or (ProjectStatus.Planned, ProjectStatus.Active) or
            (ProjectStatus.Active, ProjectStatus.Suspended) or (ProjectStatus.Suspended, ProjectStatus.Active) or
            (ProjectStatus.Active, ProjectStatus.Completed) or
            (ProjectStatus.Draft or ProjectStatus.Planned or ProjectStatus.Active or ProjectStatus.Suspended, ProjectStatus.Cancelled) or
            (ProjectStatus.Completed or ProjectStatus.Cancelled, ProjectStatus.Archived) => true, _ => false };
        if (!allowed) throw new DomainException($"Transição de {Status} para {next} não permitida.");
        Status = next; StatusReason = reason; UpdatedAt = DateTime.UtcNow;
    }
    public void Reopen(string reason) {
        if(string.IsNullOrWhiteSpace(reason))throw new DomainException("A justification is required.");
        Status=Status switch { ProjectStatus.Completed=>ProjectStatus.Active,ProjectStatus.Cancelled=>ProjectStatus.Draft,_=>throw new DomainException("Only completed or cancelled projects can be reopened.") };
        StatusReason=reason;UpdatedAt=DateTime.UtcNow;
    }
    public decimal Progress() { var considered = WorkItems.Where(x => x.Status != WorkItemStatus.Cancelled).ToList(); var total = considered.Sum(x => x.Weight); return total == 0 ? 0 : Math.Round(considered.Where(x => x.Status == WorkItemStatus.Done).Sum(x => x.Weight) / total * 100, 2); }
}
public sealed class ProjectMember : Entity, IOrganizationOwned { public Guid OrganizationId { get; set; } public Guid ProjectId { get; set; } public Guid UserId { get; set; } public string Role { get; set; } = "Member"; }
public sealed class ProjectMilestone : Entity, IOrganizationOwned { public Guid OrganizationId { get; set; } public Guid ProjectId { get; set; } public string Name { get; set; } = ""; public DateTime DueDate { get; set; } public int Position { get; set; } }
public sealed class ProjectStatusHistory : Entity, IOrganizationOwned { public Guid OrganizationId { get; set; } public Guid ProjectId { get; set; } public ProjectStatus FromStatus { get; set; } public ProjectStatus ToStatus { get; set; } public string? Reason { get; set; } public Guid UserId { get; set; } }
public sealed class WorkItem : Entity, IOrganizationOwned {
    public Guid OrganizationId { get; set; } public Guid ProjectId { get; set; } public Project? Project { get; set; }
    public string Title { get; set; } = ""; public string Description { get; set; } = "";
    public Guid? AssigneeId { get; set; } public Priority Priority { get; set; } = Priority.Medium;
    public WorkItemStatus Status { get; private set; } = WorkItemStatus.Backlog;
    public DateTime? StartDate { get; set; } public DateTime? DueDate { get; set; }
    public decimal EstimatedHours { get; set; } public decimal ActualHours { get; set; } public decimal Weight { get; set; } = 1;
    public bool Required { get; set; } = true; public bool Critical { get; set; } public string? Reason { get; private set; }
    public int Position { get; set; } public List<ChecklistItem> Checklist { get; set; } = []; public List<WorkItemDependency> Dependencies { get; set; } = [];
    public void ChangeStatus(WorkItemStatus next, string? reason = null) {
        if (next != WorkItemStatus.Backlog && AssigneeId is null) throw new DomainException("Defina um responsável.");
        if (next == WorkItemStatus.InProgress && Project?.Status == ProjectStatus.Suspended) throw new DomainException("O projeto está suspenso.");
        if (next == WorkItemStatus.InProgress && Dependencies.Any(x => x.DependsOn?.Status != WorkItemStatus.Done)) throw new DomainException("Existem dependências pendentes.");
        if (next == WorkItemStatus.Done && Checklist.Any(x => x.Required && !x.Completed)) throw new DomainException("Conclua o checklist obrigatório.");
        if (next is WorkItemStatus.Blocked or WorkItemStatus.Cancelled && string.IsNullOrWhiteSpace(reason)) throw new DomainException("Informe uma justificativa.");
        Status = next; Reason = reason; UpdatedAt = DateTime.UtcNow;
    }
}
public sealed class WorkItemAssignee : Entity, IOrganizationOwned { public Guid OrganizationId { get; set; } public Guid WorkItemId { get; set; } public Guid UserId { get; set; } }
public sealed class WorkItemDependency : Entity, IOrganizationOwned { public Guid OrganizationId { get; set; } public Guid WorkItemId { get; set; } public Guid DependsOnId { get; set; } public WorkItem? DependsOn { get; set; } }
public sealed class ChecklistItem : Entity, IOrganizationOwned { public Guid OrganizationId { get; set; } public Guid WorkItemId { get; set; } public string Title { get; set; } = ""; public bool Required { get; set; } public bool Completed { get; set; } public int Position { get; set; } }
public sealed class TimeEntry : Entity, IOrganizationOwned { public Guid OrganizationId { get; set; } public Guid WorkItemId { get; set; } public Guid UserId { get; set; } public DateTime Start { get; set; } public DateTime End { get; set; } public string Description { get; set; } = ""; public decimal Hours => (decimal)(End - Start).TotalHours; }
public sealed class Tag : Entity, IOrganizationOwned { public Guid OrganizationId { get; set; } public string Name { get; set; } = ""; public string Color { get; set; } = "#6366f1"; }
public sealed class WorkItemTag : Entity, IOrganizationOwned { public Guid OrganizationId { get; set; } public Guid WorkItemId { get; set; } public Guid TagId { get; set; } }
public sealed class KanbanBoard : Entity, IOrganizationOwned { public Guid OrganizationId { get; set; } public Guid ProjectId { get; set; } public List<KanbanColumn> Columns { get; set; } = []; }
public sealed class KanbanColumn : Entity, IOrganizationOwned { public Guid OrganizationId { get; set; } public Guid KanbanBoardId { get; set; } public string Name { get; set; } = ""; public WorkItemStatus Status { get; set; } public int Position { get; set; } public int? WipLimit { get; set; } }
public sealed class KanbanMovement : Entity, IOrganizationOwned { public Guid OrganizationId { get; set; } public Guid WorkItemId { get; set; } public WorkItemStatus FromStatus { get; set; } public WorkItemStatus ToStatus { get; set; } public int FromPosition { get; set; } public int ToPosition { get; set; } public Guid UserId { get; set; } public string? Reason { get; set; } }
public sealed class ActionPlan : Entity, IOrganizationOwned { public Guid OrganizationId { get; set; } public Guid ProjectId { get; set; } public string Title { get; set; } = ""; public ActionPlanStatus Status { get; set; } public List<ActionPlanItem> Items { get; set; } = []; }
public sealed class ActionPlanItem : Entity, IOrganizationOwned { public Guid OrganizationId { get; set; } public Guid ActionPlanId { get; set; } public string What { get; set; } = ""; public string Why { get; set; } = ""; public string Where { get; set; } = ""; public DateTime WhenStart { get; set; } public DateTime WhenEnd { get; set; } public string Who { get; set; } = ""; public string How { get; set; } = ""; public decimal HowMuch { get; set; } public decimal ActualCost { get; set; } public Guid? WorkItemId { get; set; } }
public sealed class Comment : Entity, IOrganizationOwned { public Guid OrganizationId { get; set; } public string EntityType { get; set; } = ""; public Guid EntityId { get; set; } public Guid AuthorId { get; set; } public string Content { get; set; } = ""; public Guid? ParentId { get; set; } }
public sealed class Attachment : Entity, IOrganizationOwned { public Guid OrganizationId { get; set; } public string EntityType { get; set; } = ""; public Guid EntityId { get; set; } public string OriginalName { get; set; } = ""; public string StoredName { get; set; } = ""; public string MimeType { get; set; } = ""; public long Size { get; set; } public string Hash { get; set; } = ""; }
public sealed class Notification : Entity, IOrganizationOwned { public Guid OrganizationId { get; set; } public Guid UserId { get; set; } public string Type { get; set; } = ""; public string Title { get; set; } = ""; public string Message { get; set; } = ""; public bool Read { get; set; } }
public sealed class NotificationPreference : Entity, IOrganizationOwned { public Guid OrganizationId { get; set; } public Guid UserId { get; set; } public bool InApp { get; set; } = true; public bool Email { get; set; } public string Frequency { get; set; } = "Immediate"; }
public sealed class RefreshToken : Entity { public Guid UserId { get; set; } public string TokenHash { get; set; } = ""; public DateTime ExpiresAt { get; set; } public DateTime? RevokedAt { get; set; } public Guid? ReplacedById { get; set; } }
public sealed class AuditLog : Entity, IOrganizationOwned { public Guid OrganizationId { get; set; } public Guid? UserId { get; set; } public string Entity { get; set; } = ""; public string EntityId { get; set; } = ""; public string Operation { get; set; } = ""; public string? OldValues { get; set; } public string? NewValues { get; set; } public string? Justification { get; set; } public string? CorrelationId { get; set; } public string? IpAddress { get; set; } public string? UserAgent { get; set; } }
public sealed class GeneratedReport : Entity, IOrganizationOwned { public Guid OrganizationId { get; set; } public Guid UserId { get; set; } public string Type { get; set; } = ""; public string Format { get; set; } = ""; public string Status { get; set; } = "Pending"; public string? FilePath { get; set; } }
