using Hangfire.Dashboard;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
namespace ActionFlow.Api;
[Authorize] public sealed class UpdatesHub : Hub { public Task JoinProject(Guid id)=>Groups.AddToGroupAsync(Context.ConnectionId,$"project:{id}"); }
public sealed class LocalDashboardAuthorization : IDashboardAuthorizationFilter { public bool Authorize(DashboardContext context)=>context.GetHttpContext().Connection.RemoteIpAddress?.ToString() is "::1" or "127.0.0.1"; }
