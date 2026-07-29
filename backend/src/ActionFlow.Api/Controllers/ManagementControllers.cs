using ActionFlow.Application;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ActionFlow.Api.Controllers;

[Authorize,ApiController,Route("api/v1/organizations")]
public sealed class OrganizationsController(IManagementService service):ControllerBase
{
 [HttpGet]public async Task<IActionResult> List([FromQuery]PageRequest page,CancellationToken ct)=>Ok(await service.ListOrganizationsAsync(page,ct));
 [HttpGet("{id:guid}")]public async Task<IActionResult> Get(Guid id,CancellationToken ct){var value=await service.GetOrganizationAsync(id,ct);return value is null?NotFound():Ok(value);}
 [HttpPost]public async Task<IActionResult> Create(SaveOrganizationRequest request,CancellationToken ct){var value=await service.CreateOrganizationAsync(request,ct);return CreatedAtAction(nameof(Get),new{id=value.Id},value);}
 [Authorize(Policy=Permissions.OrganizationsManageMembers),HttpPut("{id:guid}")]public async Task<IActionResult> Update(Guid id,SaveOrganizationRequest request,CancellationToken ct)=>Ok(await service.UpdateOrganizationAsync(id,request,ct));
 [Authorize(Policy=Permissions.OrganizationsManageMembers),HttpPost("{id:guid}/activate")]public async Task<IActionResult> Activate(Guid id,[FromQuery]uint version,CancellationToken ct){await service.SetOrganizationActiveAsync(id,true,version,ct);return NoContent();}
 [Authorize(Policy=Permissions.OrganizationsManageMembers),HttpPost("{id:guid}/deactivate")]public async Task<IActionResult> Deactivate(Guid id,[FromQuery]uint version,CancellationToken ct){await service.SetOrganizationActiveAsync(id,false,version,ct);return NoContent();}
}

[Authorize(Policy=Permissions.OrganizationsManageMembers),ApiController,Route("api/v1/organizations/{organizationId:guid}/members")]
public sealed class OrganizationMembersController(IManagementService service):ControllerBase
{
 [HttpGet]public async Task<IActionResult> List(Guid organizationId,[FromQuery]PageRequest page,CancellationToken ct)=>Ok(await service.ListMembersAsync(organizationId,page,ct));
 [HttpPost]public async Task<IActionResult> Add(Guid organizationId,AddMemberRequest request,CancellationToken ct)=>Ok(await service.AddMemberAsync(organizationId,request,ct));
 [HttpPut("{id:guid}")]public async Task<IActionResult> Update(Guid organizationId,Guid id,ChangeMemberRequest request,CancellationToken ct){await service.UpdateMemberAsync(organizationId,id,request,ct);return NoContent();}
 [HttpDelete("{id:guid}")]public async Task<IActionResult> Remove(Guid organizationId,Guid id,[FromQuery]uint version,CancellationToken ct){await service.RemoveMemberAsync(organizationId,id,version,ct);return NoContent();}
}

[Authorize(Policy=Permissions.UsersView),ApiController,Route("api/v1/users")]
public sealed class UsersController(IManagementService service):ControllerBase
{
 [HttpGet]public async Task<IActionResult> List([FromQuery]PageRequest page,CancellationToken ct)=>Ok(await service.ListUsersAsync(page,ct));
 [HttpGet("{id:guid}")]public async Task<IActionResult> Get(Guid id,CancellationToken ct){var value=await service.GetUserAsync(id,ct);return value is null?NotFound():Ok(value);}
}

[Authorize,ApiController,Route("api/v1/teams")]
public sealed class TeamsController(IManagementService service):ControllerBase
{
 [Authorize(Policy=Permissions.TeamsView),HttpGet]public async Task<IActionResult> List([FromQuery]PageRequest page,CancellationToken ct)=>Ok(await service.ListTeamsAsync(page,ct));
 [Authorize(Policy=Permissions.TeamsView),HttpGet("{id:guid}")]public async Task<IActionResult> Get(Guid id,CancellationToken ct){var value=await service.GetTeamAsync(id,ct);return value is null?NotFound():Ok(value);}
 [Authorize(Policy=Permissions.TeamsManage),HttpPost]public async Task<IActionResult> Create(SaveTeamRequest request,CancellationToken ct){var value=await service.CreateTeamAsync(request,ct);return CreatedAtAction(nameof(Get),new{id=value.Id},value);}
 [Authorize(Policy=Permissions.TeamsManage),HttpPut("{id:guid}")]public async Task<IActionResult> Update(Guid id,SaveTeamRequest request,CancellationToken ct)=>Ok(await service.UpdateTeamAsync(id,request,ct));
 [Authorize(Policy=Permissions.TeamsManage),HttpPost("{id:guid}/activate")]public async Task<IActionResult> Activate(Guid id,[FromQuery]uint version,CancellationToken ct){await service.SetTeamActiveAsync(id,true,version,ct);return NoContent();}
 [Authorize(Policy=Permissions.TeamsManage),HttpPost("{id:guid}/deactivate")]public async Task<IActionResult> Deactivate(Guid id,[FromQuery]uint version,CancellationToken ct){await service.SetTeamActiveAsync(id,false,version,ct);return NoContent();}
 [Authorize(Policy=Permissions.TeamsView),HttpGet("{id:guid}/workload")]public async Task<IActionResult> Workload(Guid id,CancellationToken ct)=>Ok(await service.GetTeamWorkloadAsync(id,ct));
}

[Authorize(Policy=Permissions.TeamsManage),ApiController,Route("api/v1/teams/{teamId:guid}/members")]
public sealed class TeamMembersController(IManagementService service):ControllerBase
{
 [HttpGet]public async Task<IActionResult> List(Guid teamId,CancellationToken ct)=>Ok(await service.ListTeamMembersAsync(teamId,ct));
 [HttpPost]public async Task<IActionResult> Add(Guid teamId,TeamMemberRequest request,CancellationToken ct){await service.AddTeamMemberAsync(teamId,request,ct);return NoContent();}
 [HttpDelete("{userId:guid}")]public async Task<IActionResult> Remove(Guid teamId,Guid userId,CancellationToken ct){await service.RemoveTeamMemberAsync(teamId,userId,ct);return NoContent();}
}

[Authorize(Policy=Permissions.AuditView),ApiController,Route("api/v1/audit")]
public sealed class AuditController(IManagementService service):ControllerBase
{
 [HttpGet]public async Task<IActionResult> List([FromQuery]PageRequest page,[FromQuery]string? entity,[FromQuery]Guid? entityId,CancellationToken ct)=>Ok(await service.ListAuditAsync(page,entity,entityId,ct));
}
