using ActionFlow.Application;
using ActionFlow.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ActionFlow.Api.Controllers;

[Authorize,ApiController,Route("api/v1/projects")]
public sealed class ProjectsController(IManagementService service):ControllerBase
{
 [Authorize(Policy=Permissions.ProjectsView),HttpGet] public async Task<IActionResult> List([FromQuery]PageRequest page,[FromQuery]ProjectStatus? status,CancellationToken ct)=>Ok(await service.ListProjectsAsync(page,status,ct));
 [Authorize(Policy=Permissions.ProjectsView),HttpGet("{id:guid}")] public async Task<IActionResult> Get(Guid id,CancellationToken ct){var value=await service.GetProjectAsync(id,ct);return value is null?NotFound():Ok(value);}
 [Authorize(Policy=Permissions.ProjectsCreate),HttpPost] public async Task<IActionResult> Create(SaveProjectRequest request,CancellationToken ct){var value=await service.CreateProjectAsync(request,ct);return CreatedAtAction(nameof(Get),new{id=value.Id},value);}
 [Authorize(Policy=Permissions.ProjectsUpdate),HttpPut("{id:guid}")] public async Task<IActionResult> Update(Guid id,SaveProjectRequest request,CancellationToken ct)=>Ok(await service.UpdateProjectAsync(id,request,ct));
 [Authorize(Policy=Permissions.ProjectsDelete),HttpDelete("{id:guid}")] public async Task<IActionResult> Delete(Guid id,[FromQuery]uint version,CancellationToken ct){await service.DeleteProjectAsync(id,version,ct);return NoContent();}
 [Authorize(Policy=Permissions.ProjectsChangeStatus),HttpPost("{id:guid}/status")] public async Task<IActionResult> Status(Guid id,TransitionProjectRequest request,CancellationToken ct){await service.TransitionProjectAsync(id,request,ct);return NoContent();}
 [Authorize(Policy=Permissions.ProjectsReopen),HttpPost("{id:guid}/reopen")] public async Task<IActionResult> Reopen(Guid id,ReopenProjectRequest request,CancellationToken ct){await service.ReopenProjectAsync(id,request,ct);return NoContent();}
}

[Authorize(Policy=Permissions.ProjectsManageMembers),ApiController,Route("api/v1/projects/{projectId:guid}/members")]
public sealed class ProjectMembersController(IManagementService service):ControllerBase
{
 [HttpGet]public async Task<IActionResult> List(Guid projectId,CancellationToken ct)=>Ok(await service.ListProjectMembersAsync(projectId,ct));
 [HttpPost]public async Task<IActionResult> Add(Guid projectId,ProjectMemberRequest request,CancellationToken ct){await service.AddProjectMemberAsync(projectId,request,ct);return NoContent();}
 [HttpPut("{id:guid}")]public async Task<IActionResult> Update(Guid projectId,Guid id,ProjectMemberRequest request,CancellationToken ct){await service.UpdateProjectMemberAsync(projectId,id,request,ct);return NoContent();}
 [HttpDelete("{id:guid}")]public async Task<IActionResult> Remove(Guid projectId,Guid id,[FromQuery]uint version,CancellationToken ct){await service.RemoveProjectMemberAsync(projectId,id,version,ct);return NoContent();}
}

[Authorize(Policy=Permissions.ProjectsUpdate),ApiController,Route("api/v1/projects/{projectId:guid}/milestones")]
public sealed class MilestonesController(IManagementService service):ControllerBase
{
 [HttpGet]public async Task<IActionResult> List(Guid projectId,CancellationToken ct)=>Ok(await service.ListMilestonesAsync(projectId,ct));
 [HttpPost]public async Task<IActionResult> Create(Guid projectId,SaveMilestoneRequest request,CancellationToken ct){var value=await service.CreateMilestoneAsync(projectId,request,ct);return Created("",value);}
 [HttpPut("{id:guid}")]public async Task<IActionResult> Update(Guid projectId,Guid id,SaveMilestoneRequest request,CancellationToken ct)=>Ok(await service.UpdateMilestoneAsync(projectId,id,request,ct));
 [HttpDelete("{id:guid}")]public async Task<IActionResult> Delete(Guid projectId,Guid id,[FromQuery]uint version,CancellationToken ct){await service.DeleteMilestoneAsync(projectId,id,version,ct);return NoContent();}
}
