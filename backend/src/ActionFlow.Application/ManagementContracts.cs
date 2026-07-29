using ActionFlow.Domain;

namespace ActionFlow.Application;

public record PageRequest(int Page=1,int PageSize=20,string? Search=null,string? Sort=null);
public record PageResult<T>(IReadOnlyList<T> Items,int Page,int PageSize,int Total);
public record OrganizationDto(Guid Id,string Name,string Slug,bool IsActive,uint Version);
public record SaveOrganizationRequest(string Name,string Slug,uint Version=0);
public record MemberDto(Guid Id,Guid UserId,string? Email,string DisplayName,string Role,bool IsActive,uint Version);
public record AddMemberRequest(Guid UserId,string Role);
public record ChangeMemberRequest(string Role,bool IsActive,uint Version);
public record UserDto(Guid Id,string? Email,string DisplayName,string Role,bool IsActive,IReadOnlyList<Guid> TeamIds,IReadOnlyList<Guid> ProjectIds);
public record TeamDto(Guid Id,string Name,bool IsActive,Guid? LeaderId,uint Version,int MemberCount);
public record SaveTeamRequest(string Name,Guid? LeaderId,uint Version=0);
public record TeamMemberRequest(Guid UserId);
public record WorkloadDto(Guid UserId,int ProjectCount,int OpenWorkItemCount,decimal EstimatedHours,decimal ActualHours);
public record ProjectDetailsDto(Guid Id,string Code,string Name,string Description,ProjectStatus Status,Guid? ManagerId,Guid? TeamId,DateTime? StartDate,DateTime? DueDate,decimal Budget,uint Version);
public record SaveProjectRequest(string Code,string Name,string Description,Guid? ManagerId,Guid? TeamId,DateTime? StartDate,DateTime? DueDate,decimal Budget,uint Version=0);
public record ProjectMemberDto(Guid Id,Guid UserId,string Role,uint Version);
public record ProjectMemberRequest(Guid UserId,string Role,uint Version=0);
public record MilestoneDto(Guid Id,string Name,DateTime DueDate,int Position,uint Version);
public record SaveMilestoneRequest(string Name,DateTime DueDate,int Position,uint Version=0);
public record TransitionProjectRequest(ProjectStatus Status,string? Justification,uint Version);
public record ReopenProjectRequest(string Justification,uint Version);
public record AuditDto(Guid Id,Guid? UserId,string Entity,string EntityId,string Operation,DateTime Timestamp,string? Justification,string? CorrelationId);
public sealed class ApplicationConflictException(string code,string message):Exception(message){public string Code{get;}=code;}
public sealed class ApplicationValidationException(string code,string message):Exception(message){public string Code{get;}=code;}

public interface IManagementService
{
 Task<PageResult<OrganizationDto>> ListOrganizationsAsync(PageRequest request,CancellationToken ct);
 Task<OrganizationDto?> GetOrganizationAsync(Guid id,CancellationToken ct);
 Task<OrganizationDto> CreateOrganizationAsync(SaveOrganizationRequest request,CancellationToken ct);
 Task<OrganizationDto> UpdateOrganizationAsync(Guid id,SaveOrganizationRequest request,CancellationToken ct);
 Task SetOrganizationActiveAsync(Guid id,bool active,uint version,CancellationToken ct);
 Task<PageResult<MemberDto>> ListMembersAsync(Guid organizationId,PageRequest request,CancellationToken ct);
 Task<MemberDto> AddMemberAsync(Guid organizationId,AddMemberRequest request,CancellationToken ct);
 Task UpdateMemberAsync(Guid organizationId,Guid memberId,ChangeMemberRequest request,CancellationToken ct);
 Task RemoveMemberAsync(Guid organizationId,Guid memberId,uint version,CancellationToken ct);
 Task<PageResult<UserDto>> ListUsersAsync(PageRequest request,CancellationToken ct);
 Task<UserDto?> GetUserAsync(Guid id,CancellationToken ct);
 Task<PageResult<TeamDto>> ListTeamsAsync(PageRequest request,CancellationToken ct);
 Task<TeamDto?> GetTeamAsync(Guid id,CancellationToken ct);
 Task<TeamDto> CreateTeamAsync(SaveTeamRequest request,CancellationToken ct);
 Task<TeamDto> UpdateTeamAsync(Guid id,SaveTeamRequest request,CancellationToken ct);
 Task SetTeamActiveAsync(Guid id,bool active,uint version,CancellationToken ct);
 Task AddTeamMemberAsync(Guid teamId,TeamMemberRequest request,CancellationToken ct);
 Task RemoveTeamMemberAsync(Guid teamId,Guid userId,CancellationToken ct);
 Task<IReadOnlyList<MemberDto>> ListTeamMembersAsync(Guid teamId,CancellationToken ct);
 Task<IReadOnlyList<WorkloadDto>> GetTeamWorkloadAsync(Guid teamId,CancellationToken ct);
 Task<PageResult<ProjectDetailsDto>> ListProjectsAsync(PageRequest request,ProjectStatus? status,CancellationToken ct);
 Task<ProjectDetailsDto?> GetProjectAsync(Guid id,CancellationToken ct);
 Task<ProjectDetailsDto> CreateProjectAsync(SaveProjectRequest request,CancellationToken ct);
 Task<ProjectDetailsDto> UpdateProjectAsync(Guid id,SaveProjectRequest request,CancellationToken ct);
 Task DeleteProjectAsync(Guid id,uint version,CancellationToken ct);
 Task<IReadOnlyList<ProjectMemberDto>> ListProjectMembersAsync(Guid projectId,CancellationToken ct);
 Task AddProjectMemberAsync(Guid projectId,ProjectMemberRequest request,CancellationToken ct);
 Task UpdateProjectMemberAsync(Guid projectId,Guid memberId,ProjectMemberRequest request,CancellationToken ct);
 Task RemoveProjectMemberAsync(Guid projectId,Guid memberId,uint version,CancellationToken ct);
 Task<IReadOnlyList<MilestoneDto>> ListMilestonesAsync(Guid projectId,CancellationToken ct);
 Task<MilestoneDto> CreateMilestoneAsync(Guid projectId,SaveMilestoneRequest request,CancellationToken ct);
 Task<MilestoneDto> UpdateMilestoneAsync(Guid projectId,Guid id,SaveMilestoneRequest request,CancellationToken ct);
 Task DeleteMilestoneAsync(Guid projectId,Guid id,uint version,CancellationToken ct);
 Task TransitionProjectAsync(Guid id,TransitionProjectRequest request,CancellationToken ct);
 Task ReopenProjectAsync(Guid id,ReopenProjectRequest request,CancellationToken ct);
 Task<PageResult<AuditDto>> ListAuditAsync(PageRequest request,string? entity,Guid? entityId,CancellationToken ct);
}
