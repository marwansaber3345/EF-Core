using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EFCore_start.Migrations
{
    /// <inheritdoc />
    public partial class addIDtooldSTB : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "id",
                table: "StudentBooks",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "id",
                table: "StudentBooks");
        }
    }
}
