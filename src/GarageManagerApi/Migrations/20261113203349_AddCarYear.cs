using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GarageManagerApi.Migrations
{
    /// <inheritdoc />
    public partial class AddCarYear : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Year",
                schema: "dbo",
                table: "Cars",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Year",
                schema: "dbo",
                table: "Cars");
        }
    }
}
