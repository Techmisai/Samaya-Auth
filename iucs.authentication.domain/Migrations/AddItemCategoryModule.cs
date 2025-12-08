using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace iucs.authentication.domain.Migrations
{
    public partial class AddItemCategoryModuleV2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 1️⃣ Insert ItemCategory module
            migrationBuilder.Sql(@"
                INSERT INTO Module (ModuleName, ProjectId, ClientId, CreatedDate, IsActive)
                VALUES ('ItemCategory', 2, 1, GETDATE(), 1);
            ");

            // 2️⃣ Ensure 4 permissions exist
            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT 1 FROM Permission WHERE PermissionName = 'View')
                    INSERT INTO Permission (PermissionName, CreatedDate, IsActive) VALUES ('View', GETDATE(), 1);

                IF NOT EXISTS (SELECT 1 FROM Permission WHERE PermissionName = 'Create')
                    INSERT INTO Permission (PermissionName, CreatedDate, IsActive) VALUES ('Create', GETDATE(), 1);

                IF NOT EXISTS (SELECT 1 FROM Permission WHERE PermissionName = 'Edit')
                    INSERT INTO Permission (PermissionName, CreatedDate, IsActive) VALUES ('Edit', GETDATE(), 1);

                IF NOT EXISTS (SELECT 1 FROM Permission WHERE PermissionName = 'Delete')
                    INSERT INTO Permission (PermissionName, CreatedDate, IsActive) VALUES ('Delete', GETDATE(), 1);
            ");

            // 3️⃣ Link permissions to ItemCategory module for SuperAdmin role
            migrationBuilder.Sql(@"
                DECLARE @ModuleId INT = (SELECT TOP 1 ModuleId FROM Module WHERE ModuleName = 'ItemCategory');
                DECLARE @View INT = (SELECT PermissionId FROM Permission WHERE PermissionName = 'View');
                DECLARE @Create INT = (SELECT PermissionId FROM Permission WHERE PermissionName = 'Create');
                DECLARE @Edit INT = (SELECT PermissionId FROM Permission WHERE PermissionName = 'Edit');
                DECLARE @Delete INT = (SELECT PermissionId FROM Permission WHERE PermissionName = 'Delete');

                INSERT INTO RoleModulePermission (RoleId, ModuleId, PermissionId, ClientId, CreatedDate, IsActive)
                VALUES 
                (1, @ModuleId, @View,   1, GETDATE(), 1),
                (1, @ModuleId, @Create, 1, GETDATE(), 1),
                (1, @ModuleId, @Edit,   1, GETDATE(), 1),
                (1, @ModuleId, @Delete, 1, GETDATE(), 1);
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                DECLARE @ModuleId INT = (SELECT ModuleId FROM Module WHERE ModuleName = 'ItemCategory');

                DELETE FROM RoleModulePermission WHERE ModuleId = @ModuleId;
                DELETE FROM Module WHERE ModuleId = @ModuleId;
            ");
        }
    }
}