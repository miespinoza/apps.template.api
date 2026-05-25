using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Apps.Template.Api.Migrations
{
    /// <inheritdoc />
    public partial class SecurityPermissionsSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserModuleOperations_Modules_ModuleCode",
                schema: "Security",
                table: "UserModuleOperations");

            migrationBuilder.DropForeignKey(
                name: "FK_UserModuleOperations_Operations_OperationCode",
                schema: "Security",
                table: "UserModuleOperations");

            migrationBuilder.DropIndex(
                name: "IX_Users_EmployeeId",
                schema: "Security",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_UserModuleOperations_ModuleCode",
                schema: "Security",
                table: "UserModuleOperations");

            migrationBuilder.DropIndex(
                name: "IX_UserModuleOperations_OperationCode",
                schema: "Security",
                table: "UserModuleOperations");

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                schema: "Security",
                table: "UserModules",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                schema: "Security",
                table: "UserModuleOperations",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                schema: "Security",
                table: "Operations",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Description",
                schema: "Security",
                table: "Modules",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Icon",
                schema: "Security",
                table: "Modules",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                schema: "Security",
                table: "Modules",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Subtitle",
                schema: "Security",
                table: "Modules",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Title",
                schema: "Security",
                table: "Modules",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Type",
                schema: "Security",
                table: "Modules",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Url",
                schema: "Security",
                table: "Modules",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                schema: "Security",
                table: "ModuleOperations",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddUniqueConstraint(
                name: "AK_UserModules_UserId_ModuleCode",
                schema: "Security",
                table: "UserModules",
                columns: new[] { "UserId", "ModuleCode" });

            migrationBuilder.AddUniqueConstraint(
                name: "AK_ModuleOperations_ModuleCode_OperationCode",
                schema: "Security",
                table: "ModuleOperations",
                columns: new[] { "ModuleCode", "OperationCode" });

            migrationBuilder.CreateIndex(
                name: "IX_Users_EmployeeId",
                schema: "Security",
                table: "Users",
                column: "EmployeeId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserModuleOperations_ModuleCode_OperationCode",
                schema: "Security",
                table: "UserModuleOperations",
                columns: new[] { "ModuleCode", "OperationCode" });

            migrationBuilder.AddForeignKey(
                name: "FK_UserModuleOperations_ModuleOperations_ModuleCode_OperationCode",
                schema: "Security",
                table: "UserModuleOperations",
                columns: new[] { "ModuleCode", "OperationCode" },
                principalSchema: "Security",
                principalTable: "ModuleOperations",
                principalColumns: new[] { "ModuleCode", "OperationCode" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_UserModuleOperations_UserModules_UserId_ModuleCode",
                schema: "Security",
                table: "UserModuleOperations",
                columns: new[] { "UserId", "ModuleCode" },
                principalSchema: "Security",
                principalTable: "UserModules",
                principalColumns: new[] { "UserId", "ModuleCode" },
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserModuleOperations_ModuleOperations_ModuleCode_OperationCode",
                schema: "Security",
                table: "UserModuleOperations");

            migrationBuilder.DropForeignKey(
                name: "FK_UserModuleOperations_UserModules_UserId_ModuleCode",
                schema: "Security",
                table: "UserModuleOperations");

            migrationBuilder.DropIndex(
                name: "IX_Users_EmployeeId",
                schema: "Security",
                table: "Users");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_UserModules_UserId_ModuleCode",
                schema: "Security",
                table: "UserModules");

            migrationBuilder.DropIndex(
                name: "IX_UserModuleOperations_ModuleCode_OperationCode",
                schema: "Security",
                table: "UserModuleOperations");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_ModuleOperations_ModuleCode_OperationCode",
                schema: "Security",
                table: "ModuleOperations");

            migrationBuilder.DropColumn(
                name: "IsActive",
                schema: "Security",
                table: "UserModules");

            migrationBuilder.DropColumn(
                name: "IsActive",
                schema: "Security",
                table: "UserModuleOperations");

            migrationBuilder.DropColumn(
                name: "IsActive",
                schema: "Security",
                table: "Operations");

            migrationBuilder.DropColumn(
                name: "Description",
                schema: "Security",
                table: "Modules");

            migrationBuilder.DropColumn(
                name: "Icon",
                schema: "Security",
                table: "Modules");

            migrationBuilder.DropColumn(
                name: "IsActive",
                schema: "Security",
                table: "Modules");

            migrationBuilder.DropColumn(
                name: "Subtitle",
                schema: "Security",
                table: "Modules");

            migrationBuilder.DropColumn(
                name: "Title",
                schema: "Security",
                table: "Modules");

            migrationBuilder.DropColumn(
                name: "Type",
                schema: "Security",
                table: "Modules");

            migrationBuilder.DropColumn(
                name: "Url",
                schema: "Security",
                table: "Modules");

            migrationBuilder.DropColumn(
                name: "IsActive",
                schema: "Security",
                table: "ModuleOperations");

            migrationBuilder.CreateIndex(
                name: "IX_Users_EmployeeId",
                schema: "Security",
                table: "Users",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_UserModuleOperations_ModuleCode",
                schema: "Security",
                table: "UserModuleOperations",
                column: "ModuleCode");

            migrationBuilder.CreateIndex(
                name: "IX_UserModuleOperations_OperationCode",
                schema: "Security",
                table: "UserModuleOperations",
                column: "OperationCode");

            migrationBuilder.AddForeignKey(
                name: "FK_UserModuleOperations_Modules_ModuleCode",
                schema: "Security",
                table: "UserModuleOperations",
                column: "ModuleCode",
                principalSchema: "Security",
                principalTable: "Modules",
                principalColumn: "Code",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_UserModuleOperations_Operations_OperationCode",
                schema: "Security",
                table: "UserModuleOperations",
                column: "OperationCode",
                principalSchema: "Security",
                principalTable: "Operations",
                principalColumn: "Code",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
