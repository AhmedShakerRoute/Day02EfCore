using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Demo01EfCore.Migrations
{
    /// <inheritdoc />
    public partial class NullDefaultValuesV2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Department_Employees_ManagerId",
                schema: "Sales",
                table: "Department");

            migrationBuilder.DropIndex(
                name: "IX_Department_ManagerId",
                schema: "Sales",
                table: "Department");

            migrationBuilder.AlterColumn<int>(
                name: "ManagerId",
                schema: "Sales",
                table: "Department",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.CreateIndex(
                name: "IX_Department_ManagerId",
                schema: "Sales",
                table: "Department",
                column: "ManagerId",
                unique: true,
                filter: "[ManagerId] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_Department_Employees_ManagerId",
                schema: "Sales",
                table: "Department",
                column: "ManagerId",
                principalSchema: "Sales",
                principalTable: "Employees",
                principalColumn: "EmpId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Department_Employees_ManagerId",
                schema: "Sales",
                table: "Department");

            migrationBuilder.DropIndex(
                name: "IX_Department_ManagerId",
                schema: "Sales",
                table: "Department");

            migrationBuilder.AlterColumn<int>(
                name: "ManagerId",
                schema: "Sales",
                table: "Department",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Department_ManagerId",
                schema: "Sales",
                table: "Department",
                column: "ManagerId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Department_Employees_ManagerId",
                schema: "Sales",
                table: "Department",
                column: "ManagerId",
                principalSchema: "Sales",
                principalTable: "Employees",
                principalColumn: "EmpId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
