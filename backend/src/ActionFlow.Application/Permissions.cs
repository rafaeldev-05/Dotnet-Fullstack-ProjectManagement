namespace ActionFlow.Application;

public static class Permissions
{
    public const string OrganizationsView="Organizations.View";
    public const string OrganizationsManageMembers="Organizations.ManageMembers";
    public const string UsersView="Users.View";
    public const string UsersManage="Users.Manage";
    public const string TeamsView="Teams.View";
    public const string TeamsManage="Teams.Manage";
    public const string ProjectsCreate="Projects.Create";
    public const string ProjectsView="Projects.View";
    public const string ProjectsUpdate="Projects.Update";
    public const string ProjectsDelete="Projects.Delete";
    public const string ProjectsManageMembers="Projects.ManageMembers";
    public const string ProjectsChangeStatus="Projects.ChangeStatus";
    public const string ProjectsReopen="Projects.Reopen";
    public const string ProjectsViewReports="Projects.ViewReports";
    public const string WorkItemsCreate="WorkItems.Create";
    public const string WorkItemsView="WorkItems.View";
    public const string WorkItemsUpdate="WorkItems.Update";
    public const string WorkItemsAssign="WorkItems.Assign";
    public const string WorkItemsChangeStatus="WorkItems.ChangeStatus";
    public const string WorkItemsDelete="WorkItems.Delete";
    public const string ActionPlansCreate="ActionPlans.Create";
    public const string ActionPlansUpdate="ActionPlans.Update";
    public const string ActionPlansApprove="ActionPlans.Approve";
    public const string ActionPlansDelete="ActionPlans.Delete";
    public const string ReportsGenerate="Reports.Generate";
    public const string AuditView="Audit.View";
    public static readonly string[] All = typeof(Permissions).GetFields()
        .Where(x=>x.IsLiteral&&x.FieldType==typeof(string)).Select(x=>(string)x.GetRawConstantValue()!).ToArray();
}

public interface IPermissionEvaluator
{
    Task<bool> HasPermissionAsync(Guid userId, Guid organizationId, string permission, CancellationToken ct);
}
