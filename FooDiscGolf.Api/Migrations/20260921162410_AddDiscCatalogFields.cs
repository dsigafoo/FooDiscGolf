using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FooDiscGolf.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddDiscCatalogFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Link",
                table: "DiscCatalog",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Pic",
                table: "DiscCatalog",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Stability",
                table: "DiscCatalog",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Link",
                table: "DiscCatalog");

            migrationBuilder.DropColumn(
                name: "Pic",
                table: "DiscCatalog");

            migrationBuilder.DropColumn(
                name: "Stability",
                table: "DiscCatalog");
        }
    }
}
