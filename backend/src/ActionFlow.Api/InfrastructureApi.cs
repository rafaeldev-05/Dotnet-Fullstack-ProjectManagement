using Hangfire.Dashboard;
using ActionFlow.Application;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
namespace ActionFlow.Api;
[Authorize] public sealed class UpdatesHub : Hub { public Task JoinProject(Guid id)=>Groups.AddToGroupAsync(Context.ConnectionId,$"project:{id}"); }
public sealed class LocalDashboardAuthorization : IDashboardAuthorizationFilter { public bool Authorize(DashboardContext context)=>context.GetHttpContext().Connection.RemoteIpAddress?.ToString() is "::1" or "127.0.0.1"; }
public sealed class PermissionRequirement(string permission) : IAuthorizationRequirement { public string Permission { get; }=permission; }
public sealed class PermissionHandler(IPermissionEvaluator evaluator) : AuthorizationHandler<PermissionRequirement> {
 protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context,PermissionRequirement requirement){
  if(Guid.TryParse(context.User.FindFirstValue(ClaimTypes.NameIdentifier),out var userId)
   &&Guid.TryParse(context.User.FindFirstValue("org"),out var organizationId)
   &&await evaluator.HasPermissionAsync(userId,organizationId,requirement.Permission,CancellationToken.None))
   context.Succeed(requirement);
 }
}
