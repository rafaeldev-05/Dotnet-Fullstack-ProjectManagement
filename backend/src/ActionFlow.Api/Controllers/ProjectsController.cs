using ActionFlow.Application;
using ActionFlow.Domain;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace ActionFlow.Api.Controllers;
[Authorize,ApiController,Route("api/v1/projects")]
public sealed class ProjectsController(IActionFlowDb db,ICurrentOrganization org,IValidator<CreateProjectRequest> validator):ControllerBase {
 [Authorize(Policy=Permissions.ProjectsView),HttpGet] public async Task<IActionResult> List([FromQuery]string? search,CancellationToken ct){var q=db.Projects;if(!string.IsNullOrWhiteSpace(search))q=q.Where(x=>x.Name.Contains(search)||x.Code.Contains(search));return Ok(await q.OrderByDescending(x=>x.CreatedAt).Select(x=>new ProjectDto(x.Id,x.Code,x.Name,x.Description,x.Status,x.StartDate,x.DueDate,x.WorkItems.Where(w=>w.Status!=WorkItemStatus.Cancelled).Sum(w=>w.Weight)==0?0:x.WorkItems.Where(w=>w.Status==WorkItemStatus.Done).Sum(w=>w.Weight)/x.WorkItems.Where(w=>w.Status!=WorkItemStatus.Cancelled).Sum(w=>w.Weight)*100)).ToListAsync(ct));}
 [Authorize(Policy=Permissions.ProjectsCreate),HttpPost] public async Task<IActionResult> Create(CreateProjectRequest r,CancellationToken ct){var v=await validator.ValidateAsync(r,ct);if(!v.IsValid)return BadRequest(v.ToDictionary());var p=new Project{OrganizationId=org.Id,Code=r.Code,Name=r.Name,Description=r.Description,StartDate=r.StartDate,DueDate=r.DueDate,Budget=r.Budget};db.Add(p);await db.SaveChangesAsync(ct);return CreatedAtAction(nameof(Get),new{id=p.Id},new ProjectDto(p.Id,p.Code,p.Name,p.Description,p.Status,p.StartDate,p.DueDate,0));}
 [Authorize(Policy=Permissions.ProjectsView),HttpGet("{id:guid}")] public async Task<IActionResult> Get(Guid id,CancellationToken ct){var p=await db.Projects.Include(x=>x.WorkItems).FirstOrDefaultAsync(x=>x.Id==id,ct);return p is null?NotFound():Ok(new ProjectDto(p.Id,p.Code,p.Name,p.Description,p.Status,p.StartDate,p.DueDate,p.Progress()));}
 [Authorize(Policy=Permissions.ProjectsChangeStatus),HttpPost("{id:guid}/status")] public async Task<IActionResult> Status(Guid id,[FromBody]StatusRequest r,CancellationToken ct){var p=await db.Projects.Include(x=>x.WorkItems).Include(x=>x.Members).FirstOrDefaultAsync(x=>x.Id==id,ct);if(p is null)return NotFound();p.ChangeStatus(r.Status,r.Reason);await db.SaveChangesAsync(ct);return NoContent();}
 public record StatusRequest(ProjectStatus Status,string? Reason);
}
