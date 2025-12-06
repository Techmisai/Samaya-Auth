using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace iucs.authentication.domain.Migrations
{
    /// <inheritdoc />
    public partial class MenuRefine : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ApplicationId",
                table: "Menus",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "SubHeading",
                table: "Menus",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ApplicationId",
                table: "Menus");

            migrationBuilder.DropColumn(
                name: "SubHeading",
                table: "Menus");
        }
    }
}
