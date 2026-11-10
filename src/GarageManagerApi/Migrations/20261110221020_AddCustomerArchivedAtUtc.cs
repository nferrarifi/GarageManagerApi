using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GarageManagerApi.Migrations
{
    /// <inheritdoc />
    public partial class AddCustomerArchivedAtUtc : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "ArchivedAtUtc",
                schema: "dbo",
                table: "Customers",
                type: "datetimeoffset",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ArchivedAtUtc",
                schema: "dbo",
                table: "Customers");
        }
    }
}
