using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HkSzBim.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddTaskReadinessAtCreation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ReadinessAtCreation",
                table: "Tasks",
                type: "integer",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ReadinessAtCreation",
                table: "Tasks");
        }
    }
}
