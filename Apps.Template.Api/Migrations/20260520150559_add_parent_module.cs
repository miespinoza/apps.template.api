using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Apps.Template.Api.Migrations
{
    /// <inheritdoc />
    public partial class add_parent_module : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Order",
                schema: "Security",
                table: "Modules",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "ParentCode",
                schema: "Security",
                table: "Modules",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.UpdateData(
                schema: "Security",
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Order", "ParentCode" },
                values: new object[] { 0, null });

            migrationBuilder.CreateIndex(
                name: "IX_Modules_ParentCode",
                schema: "Security",
                table: "Modules",
                column: "ParentCode");

            migrationBuilder.AddForeignKey(
                name: "FK_Modules_Modules_ParentCode",
                schema: "Security",
                table: "Modules",
                column: "ParentCode",
                principalSchema: "Security",
                principalTable: "Modules",
                principalColumn: "Code",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Modules_Modules_ParentCode",
                schema: "Security",
                table: "Modules");

            migrationBuilder.DropIndex(
                name: "IX_Modules_ParentCode",
                schema: "Security",
                table: "Modules");

            migrationBuilder.DropColumn(
                name: "Order",
                schema: "Security",
                table: "Modules");

            migrationBuilder.DropColumn(
                name: "ParentCode",
                schema: "Security",
                table: "Modules");
        }
    }
}
