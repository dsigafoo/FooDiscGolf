using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FooDiscGolf.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddCourseExternalId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ExternalId",
                table: "Courses",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "Latitude",
                table: "Courses",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "Longitude",
                table: "Courses",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Website",
                table: "Courses",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Courses_ExternalId",
                table: "Courses",
                column: "ExternalId",
                unique: true,
                filter: "[ExternalId] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Courses_ExternalId",
                table: "Courses");

            migrationBuilder.DropColumn(
                name: "ExternalId",
                table: "Courses");

            migrationBuilder.DropColumn(
                name: "Latitude",
                table: "Courses");

            migrationBuilder.DropColumn(
                name: "Longitude",
                table: "Courses");

            migrationBuilder.DropColumn(
                name: "Website",
                table: "Courses");
        }
    }
}
