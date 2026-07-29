using System.Security.Claims;
using ActionFlow.Application;
using ActionFlow.Domain;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.DependencyInjection;

namespace ActionFlow.Infrastructure;
public sealed class AppUser : IdentityUser<Guid> { public string DisplayName { get; set; } = ""; }
public sealed class CurrentOrganization(IHttpContextAccessor accessor) : ICurrentOrganization {
    public Guid Id => Guid.TryParse(accessor.HttpContext?.User.FindFirstValue("org"), out var id) ? id : Guid.Empty;
}
public sealed class CurrentUser(IHttpContextAccessor accessor) : ICurrentUser {
    public Guid Id => Guid.TryParse(accessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier),out var id)?id:Guid.Empty;
    public bool IsAuthenticated => accessor.HttpContext?.User.Identity?.IsAuthenticated==true;
}
public sealed class ActionFlowDbContext(DbContextOptions<ActionFlowDbContext> options, ICurrentOrganization current) : IdentityDbContext<AppUser, IdentityRole<Guid>, Guid>(options), IActionFlowDb {
    public DbSet<Organization> Organizations => Set<Organization>(); public DbSet<OrganizationMember> OrganizationMembers => Set<OrganizationMember>();
    public new DbSet<Role> Roles => Set<Role>(); public DbSet<Permission> Permissions => Set<Permission>(); public DbSet<RolePermission> RolePermissions => Set<RolePermission>(); public new DbSet<UserRole> UserRoles => Set<UserRole>();
    public DbSet<Team> Teams => Set<Team>(); public DbSet<TeamMember> TeamMembers => Set<TeamMember>();
    public DbSet<Project> ProjectSet => Set<Project>(); public IQueryable<Project> Projects => ProjectSet;
    public DbSet<ProjectMember> ProjectMembers => Set<ProjectMember>(); public DbSet<ProjectMilestone> ProjectMilestones => Set<ProjectMilestone>();
    public DbSet<ProjectStatusHistory> ProjectStatusHistories => Set<ProjectStatusHistory>();
    public DbSet<WorkItem> WorkItemSet => Set<WorkItem>(); public IQueryable<WorkItem> WorkItems => WorkItemSet;
    public DbSet<WorkItemAssignee> WorkItemAssignees => Set<WorkItemAssignee>(); public DbSet<WorkItemDependency> WorkItemDependencies => Set<WorkItemDependency>();
    public DbSet<ChecklistItem> ChecklistItems => Set<ChecklistItem>(); public DbSet<TimeEntry> TimeEntries => Set<TimeEntry>();
    public DbSet<Tag> Tags => Set<Tag>(); public DbSet<WorkItemTag> WorkItemTags => Set<WorkItemTag>();
    public DbSet<KanbanBoard> KanbanBoards => Set<KanbanBoard>(); public DbSet<KanbanColumn> KanbanColumns => Set<KanbanColumn>(); public DbSet<KanbanMovement> KanbanMovements => Set<KanbanMovement>();
    public DbSet<ActionPlan> ActionPlanSet => Set<ActionPlan>(); public IQueryable<ActionPlan> ActionPlans => ActionPlanSet;
    public DbSet<ActionPlanItem> ActionPlanItems => Set<ActionPlanItem>();
    public DbSet<Comment> CommentSet => Set<Comment>(); public IQueryable<Comment> Comments => CommentSet;
    public DbSet<Attachment> Attachments => Set<Attachment>();
    public DbSet<Notification> NotificationSet => Set<Notification>(); public IQueryable<Notification> Notifications => NotificationSet;
    public DbSet<NotificationPreference> NotificationPreferences => Set<NotificationPreference>(); public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>(); public DbSet<GeneratedReport> GeneratedReports => Set<GeneratedReport>();
    public new void Add<T>(T entity) where T:class => Set<T>().Add(entity);
    protected override void OnModelCreating(ModelBuilder b) {
        base.OnModelCreating(b);
        b.Entity<AppUser>().ToTable("users");
        b.Entity<IdentityRole<Guid>>().ToTable("identity_roles");
        b.Entity<IdentityUserClaim<Guid>>().ToTable("user_claims");
        b.Entity<IdentityUserLogin<Guid>>().ToTable("user_logins");
        b.Entity<IdentityUserRole<Guid>>().ToTable("identity_user_roles");
        b.Entity<IdentityUserToken<Guid>>().ToTable("user_tokens");
        b.Entity<IdentityRoleClaim<Guid>>().ToTable("role_claims");
        b.Entity<Organization>().ToTable("organizations");
        b.Entity<OrganizationMember>().ToTable("organization_members");
        b.Entity<Role>().ToTable("organization_roles");
        b.Entity<Permission>().ToTable("permissions");
        b.Entity<RolePermission>().ToTable("role_permissions");
        b.Entity<UserRole>().ToTable("organization_user_roles");
        b.Entity<Team>().ToTable("teams");
        b.Entity<TeamMember>().ToTable("team_members");
        b.Entity<Project>().ToTable("projects");
        b.Entity<ProjectMember>().ToTable("project_members");
        b.Entity<ProjectMilestone>().ToTable("project_milestones");
        b.Entity<ProjectStatusHistory>().ToTable("project_status_history");
        b.Entity<WorkItem>().ToTable("work_items");
        b.Entity<WorkItemAssignee>().ToTable("work_item_assignees");
        b.Entity<WorkItemDependency>().ToTable("work_item_dependencies");
        b.Entity<ChecklistItem>().ToTable("checklist_items");
        b.Entity<TimeEntry>().ToTable("time_entries");
        b.Entity<Tag>().ToTable("tags");
        b.Entity<WorkItemTag>().ToTable("work_item_tags");
        b.Entity<KanbanBoard>().ToTable("kanban_boards");
        b.Entity<KanbanColumn>().ToTable("kanban_columns");
        b.Entity<KanbanMovement>().ToTable("kanban_movements");
        b.Entity<ActionPlan>().ToTable("action_plans");
        b.Entity<ActionPlanItem>().ToTable("action_plan_items");
        b.Entity<Comment>().ToTable("comments");
        b.Entity<Attachment>().ToTable("attachments");
        b.Entity<Notification>().ToTable("notifications");
        b.Entity<NotificationPreference>().ToTable("notification_preferences");
        b.Entity<RefreshToken>().ToTable("refresh_tokens");
        b.Entity<AuditLog>().ToTable("audit_logs");
        b.Entity<GeneratedReport>().ToTable("generated_reports");
        var entityTypes = typeof(Entity).Assembly.GetTypes().Where(t => !t.IsAbstract && typeof(Entity).IsAssignableFrom(t)).ToArray();
        var owned = entityTypes.Where(t => typeof(IOrganizationOwned).IsAssignableFrom(t));
        foreach (var type in owned) {
            var method = typeof(ActionFlowDbContext).GetMethod(nameof(ApplyFilter), System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance)!.MakeGenericMethod(type);
            method.Invoke(this, [b]);
        }
        foreach (var type in entityTypes) {
            b.Entity(type).Property(nameof(Entity.Version)).IsRowVersion();
            if (!typeof(IOrganizationOwned).IsAssignableFrom(type)) b.Entity(type).HasQueryFilter(BuildSoftDeleteFilter(type));
        }
        b.Entity<Organization>().HasIndex(x=>x.Slug).IsUnique();
        b.Entity<OrganizationMember>().HasIndex(x=>new{x.OrganizationId,x.UserId}).IsUnique();
        b.Entity<Project>().HasIndex(x=>new{x.OrganizationId,x.Code}).IsUnique();
        b.Entity<Project>().Property(x=>x.Budget).HasPrecision(18,2);
        b.Entity<WorkItem>().Property(x=>x.EstimatedHours).HasPrecision(9,2);
        b.Entity<WorkItem>().Property(x=>x.ActualHours).HasPrecision(9,2);
        b.Entity<WorkItem>().Property(x=>x.Weight).HasPrecision(9,2);
        b.Entity<ActionPlanItem>().Property(x=>x.HowMuch).HasPrecision(18,2);
        b.Entity<ActionPlanItem>().Property(x=>x.ActualCost).HasPrecision(18,2);
        b.Entity<WorkItem>().HasOne(x=>x.Project).WithMany(x=>x.WorkItems).HasForeignKey(x=>x.ProjectId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<ProjectMember>().HasIndex(x=>new{x.ProjectId,x.UserId}).IsUnique();
        b.Entity<KanbanBoard>().HasIndex(x=>x.ProjectId).IsUnique();
    }
    private void ApplyFilter<T>(ModelBuilder b) where T:Entity,IOrganizationOwned => b.Entity<T>().HasQueryFilter(x=>current.Id != Guid.Empty && x.OrganizationId == current.Id && x.DeletedAt == null);
    private static System.Linq.Expressions.LambdaExpression BuildSoftDeleteFilter(Type t) {
        var p=System.Linq.Expressions.Expression.Parameter(t,"x"); var prop=System.Linq.Expressions.Expression.Property(p,nameof(Entity.DeletedAt));
        return System.Linq.Expressions.Expression.Lambda(System.Linq.Expressions.Expression.Equal(prop,System.Linq.Expressions.Expression.Constant(null,typeof(DateTime?))),p);
    }
}
public static class DependencyInjection {
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connection) {
        services.AddHttpContextAccessor(); services.AddScoped<ICurrentOrganization,CurrentOrganization>();
        services.AddScoped<ICurrentUser,CurrentUser>();
        services.AddDbContext<ActionFlowDbContext>(o=>o
            .UseNpgsql(connection, x=>x.MigrationsAssembly(typeof(ActionFlowDbContext).Assembly.FullName)));
        services.AddScoped<IActionFlowDb>(x=>x.GetRequiredService<ActionFlowDbContext>());
        services.AddScoped<IAuthService,AuthService>();
        services.AddScoped<IOrganizationAccessValidator,OrganizationAccessValidator>();
        services.AddScoped<IPermissionEvaluator,PermissionEvaluator>();
        services.AddScoped<IManagementService,ManagementService>();
        services.AddIdentityCore<AppUser>(o=>{o.Password.RequiredLength=8;o.Lockout.MaxFailedAccessAttempts=5;o.User.RequireUniqueEmail=true;})
            .AddRoles<IdentityRole<Guid>>().AddEntityFrameworkStores<ActionFlowDbContext>().AddSignInManager().AddDefaultTokenProviders();
        return services;
    }
}

public sealed class DesignTimeActionFlowDbContextFactory : IDesignTimeDbContextFactory<ActionFlowDbContext> {
    public ActionFlowDbContext CreateDbContext(string[] args) {
        var connection = Environment.GetEnvironmentVariable("ACTIONFLOW_CONNECTION_STRING")
            ?? "Host=localhost;Port=5436;Database=actionflow;Username=actionflow;Password=design-time-only";
        var options = new DbContextOptionsBuilder<ActionFlowDbContext>()
            .UseNpgsql(connection, x=>x.MigrationsAssembly(typeof(ActionFlowDbContext).Assembly.FullName))
            .Options;
        return new ActionFlowDbContext(options, new DesignTimeOrganization());
    }

    private sealed class DesignTimeOrganization : ICurrentOrganization {
        public Guid Id => Guid.Empty;
    }
}
