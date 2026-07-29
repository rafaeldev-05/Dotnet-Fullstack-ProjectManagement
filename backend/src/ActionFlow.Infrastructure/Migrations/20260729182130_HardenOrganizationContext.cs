using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ActionFlow.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class HardenOrganizationContext : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "teams",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<Guid>(
                name: "LeaderId",
                table: "teams",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "organizations",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "organization_members",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "teams");

            migrationBuilder.DropColumn(
                name: "LeaderId",
                table: "teams");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "organizations");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "organization_members");
        }
    }
}
