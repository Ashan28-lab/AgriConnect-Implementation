using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AgriConnect.FarmerService.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddFarmerIsActive : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "Farmers",
                type: "bit",
                nullable: false,
                defaultValue: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "Farmers");
        }
    }
}
