using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ActionFlow.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class NormalizePostgreSqlTableNames : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ActionPlanItems_ActionPlanSet_ActionPlanId",
                table: "ActionPlanItems");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                table: "AspNetRoleClaims");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                table: "AspNetUserClaims");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                table: "AspNetUserLogins");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                table: "AspNetUserRoles");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                table: "AspNetUserRoles");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                table: "AspNetUserTokens");

            migrationBuilder.DropForeignKey(
                name: "FK_ChecklistItems_WorkItemSet_WorkItemId",
                table: "ChecklistItems");

            migrationBuilder.DropForeignKey(
                name: "FK_KanbanColumns_KanbanBoards_KanbanBoardId",
                table: "KanbanColumns");

            migrationBuilder.DropForeignKey(
                name: "FK_ProjectMembers_ProjectSet_ProjectId",
                table: "ProjectMembers");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkItemDependencies_WorkItemSet_DependsOnId",
                table: "WorkItemDependencies");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkItemSet_ProjectSet_ProjectId",
                table: "WorkItemSet");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Teams",
                table: "Teams");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Tags",
                table: "Tags");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Permissions",
                table: "Permissions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Organizations",
                table: "Organizations");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Attachments",
                table: "Attachments");

            migrationBuilder.DropPrimaryKey(
                name: "PK_WorkItemTags",
                table: "WorkItemTags");

            migrationBuilder.DropPrimaryKey(
                name: "PK_WorkItemSet",
                table: "WorkItemSet");

            migrationBuilder.DropPrimaryKey(
                name: "PK_WorkItemDependencies",
                table: "WorkItemDependencies");

            migrationBuilder.DropPrimaryKey(
                name: "PK_WorkItemAssignees",
                table: "WorkItemAssignees");

            migrationBuilder.DropPrimaryKey(
                name: "PK_UserRoles",
                table: "UserRoles");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TimeEntries",
                table: "TimeEntries");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TeamMembers",
                table: "TeamMembers");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Roles",
                table: "Roles");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RolePermissions",
                table: "RolePermissions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RefreshTokens",
                table: "RefreshTokens");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ProjectSet",
                table: "ProjectSet");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ProjectMilestones",
                table: "ProjectMilestones");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ProjectMembers",
                table: "ProjectMembers");

            migrationBuilder.DropPrimaryKey(
                name: "PK_OrganizationMembers",
                table: "OrganizationMembers");

            migrationBuilder.DropPrimaryKey(
                name: "PK_NotificationSet",
                table: "NotificationSet");

            migrationBuilder.DropPrimaryKey(
                name: "PK_NotificationPreferences",
                table: "NotificationPreferences");

            migrationBuilder.DropPrimaryKey(
                name: "PK_KanbanMovements",
                table: "KanbanMovements");

            migrationBuilder.DropPrimaryKey(
                name: "PK_KanbanColumns",
                table: "KanbanColumns");

            migrationBuilder.DropPrimaryKey(
                name: "PK_KanbanBoards",
                table: "KanbanBoards");

            migrationBuilder.DropPrimaryKey(
                name: "PK_GeneratedReports",
                table: "GeneratedReports");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CommentSet",
                table: "CommentSet");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ChecklistItems",
                table: "ChecklistItems");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AuditLogs",
                table: "AuditLogs");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AspNetUserTokens",
                table: "AspNetUserTokens");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AspNetUsers",
                table: "AspNetUsers");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AspNetUserRoles",
                table: "AspNetUserRoles");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AspNetUserLogins",
                table: "AspNetUserLogins");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AspNetUserClaims",
                table: "AspNetUserClaims");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AspNetRoles",
                table: "AspNetRoles");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AspNetRoleClaims",
                table: "AspNetRoleClaims");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ActionPlanSet",
                table: "ActionPlanSet");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ActionPlanItems",
                table: "ActionPlanItems");

            migrationBuilder.RenameTable(
                name: "Teams",
                newName: "teams");

            migrationBuilder.RenameTable(
                name: "Tags",
                newName: "tags");

            migrationBuilder.RenameTable(
                name: "Permissions",
                newName: "permissions");

            migrationBuilder.RenameTable(
                name: "Organizations",
                newName: "organizations");

            migrationBuilder.RenameTable(
                name: "Attachments",
                newName: "attachments");

            migrationBuilder.RenameTable(
                name: "WorkItemTags",
                newName: "work_item_tags");

            migrationBuilder.RenameTable(
                name: "WorkItemSet",
                newName: "work_items");

            migrationBuilder.RenameTable(
                name: "WorkItemDependencies",
                newName: "work_item_dependencies");

            migrationBuilder.RenameTable(
                name: "WorkItemAssignees",
                newName: "work_item_assignees");

            migrationBuilder.RenameTable(
                name: "UserRoles",
                newName: "organization_user_roles");

            migrationBuilder.RenameTable(
                name: "TimeEntries",
                newName: "time_entries");

            migrationBuilder.RenameTable(
                name: "TeamMembers",
                newName: "team_members");

            migrationBuilder.RenameTable(
                name: "Roles",
                newName: "organization_roles");

            migrationBuilder.RenameTable(
                name: "RolePermissions",
                newName: "role_permissions");

            migrationBuilder.RenameTable(
                name: "RefreshTokens",
                newName: "refresh_tokens");

            migrationBuilder.RenameTable(
                name: "ProjectSet",
                newName: "projects");

            migrationBuilder.RenameTable(
                name: "ProjectMilestones",
                newName: "project_milestones");

            migrationBuilder.RenameTable(
                name: "ProjectMembers",
                newName: "project_members");

            migrationBuilder.RenameTable(
                name: "OrganizationMembers",
                newName: "organization_members");

            migrationBuilder.RenameTable(
                name: "NotificationSet",
                newName: "notifications");

            migrationBuilder.RenameTable(
                name: "NotificationPreferences",
                newName: "notification_preferences");

            migrationBuilder.RenameTable(
                name: "KanbanMovements",
                newName: "kanban_movements");

            migrationBuilder.RenameTable(
                name: "KanbanColumns",
                newName: "kanban_columns");

            migrationBuilder.RenameTable(
                name: "KanbanBoards",
                newName: "kanban_boards");

            migrationBuilder.RenameTable(
                name: "GeneratedReports",
                newName: "generated_reports");

            migrationBuilder.RenameTable(
                name: "CommentSet",
                newName: "comments");

            migrationBuilder.RenameTable(
                name: "ChecklistItems",
                newName: "checklist_items");

            migrationBuilder.RenameTable(
                name: "AuditLogs",
                newName: "audit_logs");

            migrationBuilder.RenameTable(
                name: "AspNetUserTokens",
                newName: "user_tokens");

            migrationBuilder.RenameTable(
                name: "AspNetUsers",
                newName: "users");

            migrationBuilder.RenameTable(
                name: "AspNetUserRoles",
                newName: "identity_user_roles");

            migrationBuilder.RenameTable(
                name: "AspNetUserLogins",
                newName: "user_logins");

            migrationBuilder.RenameTable(
                name: "AspNetUserClaims",
                newName: "user_claims");

            migrationBuilder.RenameTable(
                name: "AspNetRoles",
                newName: "identity_roles");

            migrationBuilder.RenameTable(
                name: "AspNetRoleClaims",
                newName: "role_claims");

            migrationBuilder.RenameTable(
                name: "ActionPlanSet",
                newName: "action_plans");

            migrationBuilder.RenameTable(
                name: "ActionPlanItems",
                newName: "action_plan_items");

            migrationBuilder.RenameIndex(
                name: "IX_Organizations_Slug",
                table: "organizations",
                newName: "IX_organizations_Slug");

            migrationBuilder.RenameIndex(
                name: "IX_WorkItemSet_ProjectId",
                table: "work_items",
                newName: "IX_work_items_ProjectId");

            migrationBuilder.RenameIndex(
                name: "IX_WorkItemDependencies_DependsOnId",
                table: "work_item_dependencies",
                newName: "IX_work_item_dependencies_DependsOnId");

            migrationBuilder.RenameIndex(
                name: "IX_ProjectSet_OrganizationId_Code",
                table: "projects",
                newName: "IX_projects_OrganizationId_Code");

            migrationBuilder.RenameIndex(
                name: "IX_ProjectMembers_ProjectId_UserId",
                table: "project_members",
                newName: "IX_project_members_ProjectId_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_OrganizationMembers_OrganizationId_UserId",
                table: "organization_members",
                newName: "IX_organization_members_OrganizationId_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_KanbanColumns_KanbanBoardId",
                table: "kanban_columns",
                newName: "IX_kanban_columns_KanbanBoardId");

            migrationBuilder.RenameIndex(
                name: "IX_KanbanBoards_ProjectId",
                table: "kanban_boards",
                newName: "IX_kanban_boards_ProjectId");

            migrationBuilder.RenameIndex(
                name: "IX_ChecklistItems_WorkItemId",
                table: "checklist_items",
                newName: "IX_checklist_items_WorkItemId");

            migrationBuilder.RenameIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "identity_user_roles",
                newName: "IX_identity_user_roles_RoleId");

            migrationBuilder.RenameIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "user_logins",
                newName: "IX_user_logins_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "user_claims",
                newName: "IX_user_claims_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "role_claims",
                newName: "IX_role_claims_RoleId");

            migrationBuilder.RenameIndex(
                name: "IX_ActionPlanItems_ActionPlanId",
                table: "action_plan_items",
                newName: "IX_action_plan_items_ActionPlanId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_teams",
                table: "teams",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_tags",
                table: "tags",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_permissions",
                table: "permissions",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_organizations",
                table: "organizations",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_attachments",
                table: "attachments",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_work_item_tags",
                table: "work_item_tags",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_work_items",
                table: "work_items",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_work_item_dependencies",
                table: "work_item_dependencies",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_work_item_assignees",
                table: "work_item_assignees",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_organization_user_roles",
                table: "organization_user_roles",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_time_entries",
                table: "time_entries",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_team_members",
                table: "team_members",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_organization_roles",
                table: "organization_roles",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_role_permissions",
                table: "role_permissions",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_refresh_tokens",
                table: "refresh_tokens",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_projects",
                table: "projects",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_project_milestones",
                table: "project_milestones",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_project_members",
                table: "project_members",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_organization_members",
                table: "organization_members",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_notifications",
                table: "notifications",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_notification_preferences",
                table: "notification_preferences",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_kanban_movements",
                table: "kanban_movements",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_kanban_columns",
                table: "kanban_columns",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_kanban_boards",
                table: "kanban_boards",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_generated_reports",
                table: "generated_reports",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_comments",
                table: "comments",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_checklist_items",
                table: "checklist_items",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_audit_logs",
                table: "audit_logs",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_user_tokens",
                table: "user_tokens",
                columns: new[] { "UserId", "LoginProvider", "Name" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_users",
                table: "users",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_identity_user_roles",
                table: "identity_user_roles",
                columns: new[] { "UserId", "RoleId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_user_logins",
                table: "user_logins",
                columns: new[] { "LoginProvider", "ProviderKey" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_user_claims",
                table: "user_claims",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_identity_roles",
                table: "identity_roles",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_role_claims",
                table: "role_claims",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_action_plans",
                table: "action_plans",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_action_plan_items",
                table: "action_plan_items",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_action_plan_items_action_plans_ActionPlanId",
                table: "action_plan_items",
                column: "ActionPlanId",
                principalTable: "action_plans",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_checklist_items_work_items_WorkItemId",
                table: "checklist_items",
                column: "WorkItemId",
                principalTable: "work_items",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_identity_user_roles_identity_roles_RoleId",
                table: "identity_user_roles",
                column: "RoleId",
                principalTable: "identity_roles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_identity_user_roles_users_UserId",
                table: "identity_user_roles",
                column: "UserId",
                principalTable: "users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_kanban_columns_kanban_boards_KanbanBoardId",
                table: "kanban_columns",
                column: "KanbanBoardId",
                principalTable: "kanban_boards",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_project_members_projects_ProjectId",
                table: "project_members",
                column: "ProjectId",
                principalTable: "projects",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_role_claims_identity_roles_RoleId",
                table: "role_claims",
                column: "RoleId",
                principalTable: "identity_roles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_user_claims_users_UserId",
                table: "user_claims",
                column: "UserId",
                principalTable: "users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_user_logins_users_UserId",
                table: "user_logins",
                column: "UserId",
                principalTable: "users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_user_tokens_users_UserId",
                table: "user_tokens",
                column: "UserId",
                principalTable: "users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_work_item_dependencies_work_items_DependsOnId",
                table: "work_item_dependencies",
                column: "DependsOnId",
                principalTable: "work_items",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_work_items_projects_ProjectId",
                table: "work_items",
                column: "ProjectId",
                principalTable: "projects",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_action_plan_items_action_plans_ActionPlanId",
                table: "action_plan_items");

            migrationBuilder.DropForeignKey(
                name: "FK_checklist_items_work_items_WorkItemId",
                table: "checklist_items");

            migrationBuilder.DropForeignKey(
                name: "FK_identity_user_roles_identity_roles_RoleId",
                table: "identity_user_roles");

            migrationBuilder.DropForeignKey(
                name: "FK_identity_user_roles_users_UserId",
                table: "identity_user_roles");

            migrationBuilder.DropForeignKey(
                name: "FK_kanban_columns_kanban_boards_KanbanBoardId",
                table: "kanban_columns");

            migrationBuilder.DropForeignKey(
                name: "FK_project_members_projects_ProjectId",
                table: "project_members");

            migrationBuilder.DropForeignKey(
                name: "FK_role_claims_identity_roles_RoleId",
                table: "role_claims");

            migrationBuilder.DropForeignKey(
                name: "FK_user_claims_users_UserId",
                table: "user_claims");

            migrationBuilder.DropForeignKey(
                name: "FK_user_logins_users_UserId",
                table: "user_logins");

            migrationBuilder.DropForeignKey(
                name: "FK_user_tokens_users_UserId",
                table: "user_tokens");

            migrationBuilder.DropForeignKey(
                name: "FK_work_item_dependencies_work_items_DependsOnId",
                table: "work_item_dependencies");

            migrationBuilder.DropForeignKey(
                name: "FK_work_items_projects_ProjectId",
                table: "work_items");

            migrationBuilder.DropPrimaryKey(
                name: "PK_teams",
                table: "teams");

            migrationBuilder.DropPrimaryKey(
                name: "PK_tags",
                table: "tags");

            migrationBuilder.DropPrimaryKey(
                name: "PK_permissions",
                table: "permissions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_organizations",
                table: "organizations");

            migrationBuilder.DropPrimaryKey(
                name: "PK_attachments",
                table: "attachments");

            migrationBuilder.DropPrimaryKey(
                name: "PK_work_items",
                table: "work_items");

            migrationBuilder.DropPrimaryKey(
                name: "PK_work_item_tags",
                table: "work_item_tags");

            migrationBuilder.DropPrimaryKey(
                name: "PK_work_item_dependencies",
                table: "work_item_dependencies");

            migrationBuilder.DropPrimaryKey(
                name: "PK_work_item_assignees",
                table: "work_item_assignees");

            migrationBuilder.DropPrimaryKey(
                name: "PK_users",
                table: "users");

            migrationBuilder.DropPrimaryKey(
                name: "PK_user_tokens",
                table: "user_tokens");

            migrationBuilder.DropPrimaryKey(
                name: "PK_user_logins",
                table: "user_logins");

            migrationBuilder.DropPrimaryKey(
                name: "PK_user_claims",
                table: "user_claims");

            migrationBuilder.DropPrimaryKey(
                name: "PK_time_entries",
                table: "time_entries");

            migrationBuilder.DropPrimaryKey(
                name: "PK_team_members",
                table: "team_members");

            migrationBuilder.DropPrimaryKey(
                name: "PK_role_permissions",
                table: "role_permissions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_role_claims",
                table: "role_claims");

            migrationBuilder.DropPrimaryKey(
                name: "PK_refresh_tokens",
                table: "refresh_tokens");

            migrationBuilder.DropPrimaryKey(
                name: "PK_projects",
                table: "projects");

            migrationBuilder.DropPrimaryKey(
                name: "PK_project_milestones",
                table: "project_milestones");

            migrationBuilder.DropPrimaryKey(
                name: "PK_project_members",
                table: "project_members");

            migrationBuilder.DropPrimaryKey(
                name: "PK_organization_user_roles",
                table: "organization_user_roles");

            migrationBuilder.DropPrimaryKey(
                name: "PK_organization_roles",
                table: "organization_roles");

            migrationBuilder.DropPrimaryKey(
                name: "PK_organization_members",
                table: "organization_members");

            migrationBuilder.DropPrimaryKey(
                name: "PK_notifications",
                table: "notifications");

            migrationBuilder.DropPrimaryKey(
                name: "PK_notification_preferences",
                table: "notification_preferences");

            migrationBuilder.DropPrimaryKey(
                name: "PK_kanban_movements",
                table: "kanban_movements");

            migrationBuilder.DropPrimaryKey(
                name: "PK_kanban_columns",
                table: "kanban_columns");

            migrationBuilder.DropPrimaryKey(
                name: "PK_kanban_boards",
                table: "kanban_boards");

            migrationBuilder.DropPrimaryKey(
                name: "PK_identity_user_roles",
                table: "identity_user_roles");

            migrationBuilder.DropPrimaryKey(
                name: "PK_identity_roles",
                table: "identity_roles");

            migrationBuilder.DropPrimaryKey(
                name: "PK_generated_reports",
                table: "generated_reports");

            migrationBuilder.DropPrimaryKey(
                name: "PK_comments",
                table: "comments");

            migrationBuilder.DropPrimaryKey(
                name: "PK_checklist_items",
                table: "checklist_items");

            migrationBuilder.DropPrimaryKey(
                name: "PK_audit_logs",
                table: "audit_logs");

            migrationBuilder.DropPrimaryKey(
                name: "PK_action_plans",
                table: "action_plans");

            migrationBuilder.DropPrimaryKey(
                name: "PK_action_plan_items",
                table: "action_plan_items");

            migrationBuilder.RenameTable(
                name: "teams",
                newName: "Teams");

            migrationBuilder.RenameTable(
                name: "tags",
                newName: "Tags");

            migrationBuilder.RenameTable(
                name: "permissions",
                newName: "Permissions");

            migrationBuilder.RenameTable(
                name: "organizations",
                newName: "Organizations");

            migrationBuilder.RenameTable(
                name: "attachments",
                newName: "Attachments");

            migrationBuilder.RenameTable(
                name: "work_items",
                newName: "WorkItemSet");

            migrationBuilder.RenameTable(
                name: "work_item_tags",
                newName: "WorkItemTags");

            migrationBuilder.RenameTable(
                name: "work_item_dependencies",
                newName: "WorkItemDependencies");

            migrationBuilder.RenameTable(
                name: "work_item_assignees",
                newName: "WorkItemAssignees");

            migrationBuilder.RenameTable(
                name: "users",
                newName: "AspNetUsers");

            migrationBuilder.RenameTable(
                name: "user_tokens",
                newName: "AspNetUserTokens");

            migrationBuilder.RenameTable(
                name: "user_logins",
                newName: "AspNetUserLogins");

            migrationBuilder.RenameTable(
                name: "user_claims",
                newName: "AspNetUserClaims");

            migrationBuilder.RenameTable(
                name: "time_entries",
                newName: "TimeEntries");

            migrationBuilder.RenameTable(
                name: "team_members",
                newName: "TeamMembers");

            migrationBuilder.RenameTable(
                name: "role_permissions",
                newName: "RolePermissions");

            migrationBuilder.RenameTable(
                name: "role_claims",
                newName: "AspNetRoleClaims");

            migrationBuilder.RenameTable(
                name: "refresh_tokens",
                newName: "RefreshTokens");

            migrationBuilder.RenameTable(
                name: "projects",
                newName: "ProjectSet");

            migrationBuilder.RenameTable(
                name: "project_milestones",
                newName: "ProjectMilestones");

            migrationBuilder.RenameTable(
                name: "project_members",
                newName: "ProjectMembers");

            migrationBuilder.RenameTable(
                name: "organization_user_roles",
                newName: "UserRoles");

            migrationBuilder.RenameTable(
                name: "organization_roles",
                newName: "Roles");

            migrationBuilder.RenameTable(
                name: "organization_members",
                newName: "OrganizationMembers");

            migrationBuilder.RenameTable(
                name: "notifications",
                newName: "NotificationSet");

            migrationBuilder.RenameTable(
                name: "notification_preferences",
                newName: "NotificationPreferences");

            migrationBuilder.RenameTable(
                name: "kanban_movements",
                newName: "KanbanMovements");

            migrationBuilder.RenameTable(
                name: "kanban_columns",
                newName: "KanbanColumns");

            migrationBuilder.RenameTable(
                name: "kanban_boards",
                newName: "KanbanBoards");

            migrationBuilder.RenameTable(
                name: "identity_user_roles",
                newName: "AspNetUserRoles");

            migrationBuilder.RenameTable(
                name: "identity_roles",
                newName: "AspNetRoles");

            migrationBuilder.RenameTable(
                name: "generated_reports",
                newName: "GeneratedReports");

            migrationBuilder.RenameTable(
                name: "comments",
                newName: "CommentSet");

            migrationBuilder.RenameTable(
                name: "checklist_items",
                newName: "ChecklistItems");

            migrationBuilder.RenameTable(
                name: "audit_logs",
                newName: "AuditLogs");

            migrationBuilder.RenameTable(
                name: "action_plans",
                newName: "ActionPlanSet");

            migrationBuilder.RenameTable(
                name: "action_plan_items",
                newName: "ActionPlanItems");

            migrationBuilder.RenameIndex(
                name: "IX_organizations_Slug",
                table: "Organizations",
                newName: "IX_Organizations_Slug");

            migrationBuilder.RenameIndex(
                name: "IX_work_items_ProjectId",
                table: "WorkItemSet",
                newName: "IX_WorkItemSet_ProjectId");

            migrationBuilder.RenameIndex(
                name: "IX_work_item_dependencies_DependsOnId",
                table: "WorkItemDependencies",
                newName: "IX_WorkItemDependencies_DependsOnId");

            migrationBuilder.RenameIndex(
                name: "IX_user_logins_UserId",
                table: "AspNetUserLogins",
                newName: "IX_AspNetUserLogins_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_user_claims_UserId",
                table: "AspNetUserClaims",
                newName: "IX_AspNetUserClaims_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_role_claims_RoleId",
                table: "AspNetRoleClaims",
                newName: "IX_AspNetRoleClaims_RoleId");

            migrationBuilder.RenameIndex(
                name: "IX_projects_OrganizationId_Code",
                table: "ProjectSet",
                newName: "IX_ProjectSet_OrganizationId_Code");

            migrationBuilder.RenameIndex(
                name: "IX_project_members_ProjectId_UserId",
                table: "ProjectMembers",
                newName: "IX_ProjectMembers_ProjectId_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_organization_members_OrganizationId_UserId",
                table: "OrganizationMembers",
                newName: "IX_OrganizationMembers_OrganizationId_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_kanban_columns_KanbanBoardId",
                table: "KanbanColumns",
                newName: "IX_KanbanColumns_KanbanBoardId");

            migrationBuilder.RenameIndex(
                name: "IX_kanban_boards_ProjectId",
                table: "KanbanBoards",
                newName: "IX_KanbanBoards_ProjectId");

            migrationBuilder.RenameIndex(
                name: "IX_identity_user_roles_RoleId",
                table: "AspNetUserRoles",
                newName: "IX_AspNetUserRoles_RoleId");

            migrationBuilder.RenameIndex(
                name: "IX_checklist_items_WorkItemId",
                table: "ChecklistItems",
                newName: "IX_ChecklistItems_WorkItemId");

            migrationBuilder.RenameIndex(
                name: "IX_action_plan_items_ActionPlanId",
                table: "ActionPlanItems",
                newName: "IX_ActionPlanItems_ActionPlanId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Teams",
                table: "Teams",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Tags",
                table: "Tags",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Permissions",
                table: "Permissions",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Organizations",
                table: "Organizations",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Attachments",
                table: "Attachments",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_WorkItemSet",
                table: "WorkItemSet",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_WorkItemTags",
                table: "WorkItemTags",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_WorkItemDependencies",
                table: "WorkItemDependencies",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_WorkItemAssignees",
                table: "WorkItemAssignees",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AspNetUsers",
                table: "AspNetUsers",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AspNetUserTokens",
                table: "AspNetUserTokens",
                columns: new[] { "UserId", "LoginProvider", "Name" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_AspNetUserLogins",
                table: "AspNetUserLogins",
                columns: new[] { "LoginProvider", "ProviderKey" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_AspNetUserClaims",
                table: "AspNetUserClaims",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TimeEntries",
                table: "TimeEntries",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TeamMembers",
                table: "TeamMembers",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_RolePermissions",
                table: "RolePermissions",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AspNetRoleClaims",
                table: "AspNetRoleClaims",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_RefreshTokens",
                table: "RefreshTokens",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ProjectSet",
                table: "ProjectSet",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ProjectMilestones",
                table: "ProjectMilestones",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ProjectMembers",
                table: "ProjectMembers",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_UserRoles",
                table: "UserRoles",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Roles",
                table: "Roles",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_OrganizationMembers",
                table: "OrganizationMembers",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_NotificationSet",
                table: "NotificationSet",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_NotificationPreferences",
                table: "NotificationPreferences",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_KanbanMovements",
                table: "KanbanMovements",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_KanbanColumns",
                table: "KanbanColumns",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_KanbanBoards",
                table: "KanbanBoards",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AspNetUserRoles",
                table: "AspNetUserRoles",
                columns: new[] { "UserId", "RoleId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_AspNetRoles",
                table: "AspNetRoles",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_GeneratedReports",
                table: "GeneratedReports",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CommentSet",
                table: "CommentSet",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ChecklistItems",
                table: "ChecklistItems",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AuditLogs",
                table: "AuditLogs",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ActionPlanSet",
                table: "ActionPlanSet",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ActionPlanItems",
                table: "ActionPlanItems",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ActionPlanItems_ActionPlanSet_ActionPlanId",
                table: "ActionPlanItems",
                column: "ActionPlanId",
                principalTable: "ActionPlanSet",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId",
                principalTable: "AspNetRoles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                table: "AspNetUserClaims",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                table: "AspNetUserLogins",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId",
                principalTable: "AspNetRoles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                table: "AspNetUserRoles",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                table: "AspNetUserTokens",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ChecklistItems_WorkItemSet_WorkItemId",
                table: "ChecklistItems",
                column: "WorkItemId",
                principalTable: "WorkItemSet",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_KanbanColumns_KanbanBoards_KanbanBoardId",
                table: "KanbanColumns",
                column: "KanbanBoardId",
                principalTable: "KanbanBoards",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ProjectMembers_ProjectSet_ProjectId",
                table: "ProjectMembers",
                column: "ProjectId",
                principalTable: "ProjectSet",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_WorkItemDependencies_WorkItemSet_DependsOnId",
                table: "WorkItemDependencies",
                column: "DependsOnId",
                principalTable: "WorkItemSet",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_WorkItemSet_ProjectSet_ProjectId",
                table: "WorkItemSet",
                column: "ProjectId",
                principalTable: "ProjectSet",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
