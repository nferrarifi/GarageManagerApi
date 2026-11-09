using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GarageManagerApi.Migrations
{
    /// <inheritdoc />
    public partial class AddCarModels : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CarModels",
                schema: "dbo",
                columns: table => new
                {
                    CarModelId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CarModelName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CarBrandId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CarModels", x => x.CarModelId);
                    table.CheckConstraint("CK_CarModels_NameNotBlank", "LEN(LTRIM(RTRIM([CarModelName]))) > 0");
                    table.ForeignKey(
                        name: "FK_CarModels_CarBrands_CarBrandId",
                        column: x => x.CarBrandId,
                        principalSchema: "dbo",
                        principalTable: "CarBrands",
                        principalColumn: "CarBrandId");
                });

            migrationBuilder.CreateIndex(
                name: "IX_CarModels_CarBrandId_CarModelName",
                schema: "dbo",
                table: "CarModels",
                columns: new[] { "CarBrandId", "CarModelName" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CarModels",
                schema: "dbo");
        }
    }
}
