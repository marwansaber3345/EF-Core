using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EFCore_start.Migrations
{
    /// <inheritdoc />
    public partial class FixSpelling : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Students_Departments_departmentid",
                table: "Students");

            migrationBuilder.DropColumn(
                name: "DepartmantID",
                table: "Students");

            migrationBuilder.RenameColumn(
                name: "departmentid",
                table: "Students",
                newName: "DepartmentID");

            migrationBuilder.RenameIndex(
                name: "IX_Students_departmentid",
                table: "Students",
                newName: "IX_Students_DepartmentID");

            migrationBuilder.AddForeignKey(
                name: "FK_Students_Departments_DepartmentID",
                table: "Students",
                column: "DepartmentID",
                principalTable: "Departments",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Students_Departments_DepartmentID",
                table: "Students");

            migrationBuilder.RenameColumn(
                name: "DepartmentID",
                table: "Students",
                newName: "departmentid");

            migrationBuilder.RenameIndex(
                name: "IX_Students_DepartmentID",
                table: "Students",
                newName: "IX_Students_departmentid");

            migrationBuilder.AddColumn<int>(
                name: "DepartmantID",
                table: "Students",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddForeignKey(
                name: "FK_Students_Departments_departmentid",
                table: "Students",
                column: "departmentid",
                principalTable: "Departments",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
