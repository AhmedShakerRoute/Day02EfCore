using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Demo01EfCore.Migrations
{
    /// <inheritdoc />
    public partial class RelationShipOneToOneOptionalToMandatory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                          name: "ManagerId",
                schema: "Sales",
                table: "Department",
                type: "int",
                nullable: false,
                defaultValue: 0);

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

            migrationBuilder.DropColumn(
                name: "ManagerId",
                schema: "Sales",
                table: "Department");
        }
    }
}
