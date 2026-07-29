using ActionFlow.Application;
using Microsoft.EntityFrameworkCore;

namespace ActionFlow.Infrastructure;

public sealed class PermissionEvaluator(ActionFlowDbContext db) : IPermissionEvaluator
{
    public async Task<bool> HasPermissionAsync(Guid userId,Guid organizationId,string permission,CancellationToken ct)
    {
        var role=await db.OrganizationMembers.IgnoreQueryFilters()
            .Where(x=>x.UserId==userId&&x.OrganizationId==organizationId&&x.IsActive&&x.DeletedAt==null)
            .Select(x=>x.Role).SingleOrDefaultAsync(ct);
        if(role is null)return false;
        if(role=="Administrator")return true;
        return role switch {
            "PMO"=>permission.StartsWith("Projects.")||permission.StartsWith("WorkItems.")
                ||permission.StartsWith("ActionPlans.")||permission==Permissions.ReportsGenerate||permission==Permissions.TeamsView,
            "Auditor"=>permission is Permissions.OrganizationsView or Permissions.UsersView or Permissions.TeamsView
                or Permissions.ProjectsView or Permissions.ProjectsViewReports or Permissions.WorkItemsView or Permissions.AuditView,
            _=>permission is Permissions.OrganizationsView or Permissions.UsersView or Permissions.TeamsView
                or Permissions.ProjectsView or Permissions.WorkItemsView or Permissions.WorkItemsCreate or Permissions.WorkItemsUpdate
        };
    }
}
