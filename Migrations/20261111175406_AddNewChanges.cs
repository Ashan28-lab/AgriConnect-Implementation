using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StudentProjectApi.Migrations
{
    /// <inheritdoc />
    public partial class AddNewChanges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "CreateAt",
                table: "ProjectAssignments",
                newName: "AssignedAt");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "AssignedAt",
                table: "ProjectAssignments",
                newName: "CreateAt");
        }
    }
}
