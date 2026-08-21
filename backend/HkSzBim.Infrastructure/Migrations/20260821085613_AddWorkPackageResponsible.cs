using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HkSzBim.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddWorkPackageResponsible : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CollaboratorIds",
                table: "WorkPackages");

            migrationBuilder.AddColumn<Guid>(
                name: "ResponsibleId",
                table: "WorkPackages",
                type: "uuid",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ResponsibleId",
                table: "WorkPackages");

            migrationBuilder.AddColumn<List<Guid>>(
                name: "CollaboratorIds",
                table: "WorkPackages",
                type: "uuid[]",
                nullable: false);
        }
    }
}
