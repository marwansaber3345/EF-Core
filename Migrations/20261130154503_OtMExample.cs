using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EFCore_start.Migrations
{
    /// <inheritdoc />
    public partial class OtMExample : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DepartmantID",
                table: "Students",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "departmentid",
                table: "Students",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Students_departmentid",
                table: "Students",
                column: "departmentid");

            migrationBuilder.AddForeignKey(
                name: "FK_Students_Departments_departmentid",
                table: "Students",
                column: "departmentid",
                principalTable: "Departments",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Students_Departments_departmentid",
                table: "Students");

            migrationBuilder.DropIndex(
                name: "IX_Students_departmentid",
                table: "Students");

            migrationBuilder.DropColumn(
                name: "DepartmantID",
                table: "Students");

            migrationBuilder.DropColumn(
                name: "departmentid",
                table: "Students");
        }
    }
}
