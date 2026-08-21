using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HkSzBim.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddProjectEnabledModules : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "EnabledModules",
                table: "Projects",
                type: "text",
                nullable: false,
                defaultValue: "[]");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EnabledModules",
                table: "Projects");
        }
    }
}
