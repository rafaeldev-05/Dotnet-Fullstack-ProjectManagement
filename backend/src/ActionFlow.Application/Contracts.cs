using ActionFlow.Domain;
using FluentValidation;

namespace ActionFlow.Application;
public interface ICurrentOrganization { Guid Id { get; } }
public interface ICurrentUser { Guid Id { get; } bool IsAuthenticated { get; } }
public enum AuthFailure { None, InvalidCredentials, Forbidden, InvalidToken, Validation }
public record LoginRequest(string Email, string Password, Guid? OrganizationId);
public record RefreshRequest(string RefreshToken);
public record SwitchOrganizationRequest(Guid OrganizationId);
public record TokenResponse(string AccessToken, string RefreshToken, int ExpiresIn);
public record OrganizationSummaryDto(Guid Id, string Name, string Role);
public record CurrentUserDto(Guid Id, string? Email, string DisplayName, IReadOnlyList<OrganizationSummaryDto> Organizations);
public record RegistrationResponse(Guid? UserId, IReadOnlyList<string> Errors);
public record AuthResult<T>(T? Value, AuthFailure Failure = AuthFailure.None);
public interface IAuthService {
    Task<AuthResult<TokenResponse>> LoginAsync(LoginRequest request, CancellationToken ct);
    Task<AuthResult<TokenResponse>> RefreshAsync(RefreshRequest request, CancellationToken ct);
    Task<AuthResult<TokenResponse>> SwitchOrganizationAsync(Guid userId, Guid organizationId, CancellationToken ct);
    Task<CurrentUserDto?> GetCurrentAsync(Guid userId, CancellationToken ct);
    Task<RegistrationResponse> RegisterAsync(LoginRequest request, CancellationToken ct);
    Task RevokeAllAsync(Guid userId, CancellationToken ct);
}
public interface IOrganizationAccessValidator {
    Task<bool> HasActiveMembershipAsync(Guid userId, Guid organizationId, CancellationToken ct);
}
public interface IActionFlowDb {
    IQueryable<Project> Projects { get; } IQueryable<WorkItem> WorkItems { get; } IQueryable<ActionPlan> ActionPlans { get; }
    IQueryable<Comment> Comments { get; } IQueryable<Notification> Notifications { get; }
    void Add<T>(T entity) where T : class; Task<int> SaveChangesAsync(CancellationToken ct = default);
}
public record ProjectDto(Guid Id, string Code, string Name, string Description, ProjectStatus Status, DateTime? StartDate, DateTime? DueDate, decimal Progress);
public record CreateProjectRequest(string Code, string Name, string Description, DateTime? StartDate, DateTime? DueDate, decimal Budget);
public record WorkItemDto(Guid Id, Guid ProjectId, string Title, string Description, WorkItemStatus Status, Priority Priority, Guid? AssigneeId, DateTime? DueDate, decimal Weight, int Position);
public record CreateWorkItemRequest(Guid ProjectId, string Title, string Description, Priority Priority, Guid? AssigneeId, DateTime? StartDate, DateTime? DueDate, decimal EstimatedHours, decimal Weight, bool Required, bool Critical);
public sealed class CreateProjectValidator : AbstractValidator<CreateProjectRequest> { public CreateProjectValidator() { RuleFor(x=>x.Code).NotEmpty().MaximumLength(30); RuleFor(x=>x.Name).NotEmpty().MaximumLength(200); RuleFor(x=>x.Budget).GreaterThanOrEqualTo(0); RuleFor(x=>x).Must(x=>x.DueDate is null || x.StartDate is null || x.DueDate >= x.StartDate).WithMessage("A data final deve ser posterior à inicial."); } }
public sealed class CreateWorkItemValidator : AbstractValidator<CreateWorkItemRequest> { public CreateWorkItemValidator() { RuleFor(x=>x.Title).NotEmpty().MaximumLength(200); RuleFor(x=>x.Weight).GreaterThan(0); RuleFor(x=>x.EstimatedHours).GreaterThanOrEqualTo(0); RuleFor(x=>x).Must(x=>x.DueDate is null || x.StartDate is null || x.DueDate >= x.StartDate).WithMessage("Prazo inválido."); } }
