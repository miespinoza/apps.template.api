using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Apps.Template.Api.Migrations
{
    /// <inheritdoc />
    public partial class SecuritySeedInitial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "RH",
                table: "Employees",
                columns: new[] { "Id", "CreatedAt", "CreatedBy", "Email", "EmployeeCode", "Fullname", "IsDeleted", "UpdatedAt", "UpdatedBy" },
                values: new object[] { 1, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, "admin@timeoff.local", "ADMIN001", "Administrador General", false, null, null });

            migrationBuilder.InsertData(
                schema: "Security",
                table: "Modules",
                columns: new[] { "Id", "Code", "CreatedAt", "CreatedBy", "Description", "Icon", "IsActive", "IsDeleted", "Name", "Subtitle", "Title", "Type", "UpdatedAt", "UpdatedBy", "Url" },
                values: new object[] { 1, "ADMIN", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, "Módulo principal de administración", "shield", true, false, "Administrador", "Acceso total", "Administrador", "MENU", null, null, "/admin" });

            migrationBuilder.InsertData(
                schema: "Security",
                table: "Operations",
                columns: new[] { "Id", "Code", "CreatedAt", "CreatedBy", "IsActive", "IsDeleted", "Name", "UpdatedAt", "UpdatedBy" },
                values: new object[] { 1, "FULL_ACCESS", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, false, "Acceso total", null, null });

            migrationBuilder.InsertData(
                schema: "Security",
                table: "ModuleOperations",
                columns: new[] { "Id", "CreatedAt", "CreatedBy", "IsActive", "IsDeleted", "ModuleCode", "OperationCode", "UpdatedAt", "UpdatedBy" },
                values: new object[] { 1, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, false, "ADMIN", "FULL_ACCESS", null, null });

            migrationBuilder.InsertData(
                schema: "Security",
                table: "Users",
                columns: new[] { "Id", "CreatedAt", "CreatedBy", "Credential", "EmployeeId", "IsActive", "IsDeleted", "IsDeveloper", "UpdatedAt", "UpdatedBy", "Username" },
                values: new object[] { 1, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, "$2a$11$9x4Yqfs2QBuAlMv5Ko023em.9mcNXuGyKSvus7Lm2A/de6zt8zAKC", 1, true, false, false, null, null, "admin" });

            migrationBuilder.InsertData(
                schema: "Security",
                table: "UserModules",
                columns: new[] { "Id", "CreatedAt", "CreatedBy", "IsActive", "IsDeleted", "ModuleCode", "UpdatedAt", "UpdatedBy", "UserId" },
                values: new object[] { 1, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, false, "ADMIN", null, null, 1 });

            migrationBuilder.InsertData(
                schema: "Security",
                table: "UserModuleOperations",
                columns: new[] { "Id", "CreatedAt", "CreatedBy", "IsActive", "IsDeleted", "ModuleCode", "OperationCode", "UpdatedAt", "UpdatedBy", "UserId" },
                values: new object[] { 1, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, false, "ADMIN", "FULL_ACCESS", null, null, 1 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "Security",
                table: "UserModuleOperations",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                schema: "Security",
                table: "ModuleOperations",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                schema: "Security",
                table: "UserModules",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                schema: "Security",
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                schema: "Security",
                table: "Operations",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                schema: "Security",
                table: "Users",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                schema: "RH",
                table: "Employees",
                keyColumn: "Id",
                keyValue: 1);
        }
    }
}
