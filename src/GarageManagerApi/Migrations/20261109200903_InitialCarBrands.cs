using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace GarageManagerApi.Migrations
{
    /// <inheritdoc />
    public partial class InitialCarBrands : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "dbo");

            migrationBuilder.CreateTable(
                name: "CarBrands",
                schema: "dbo",
                columns: table => new
                {
                    CarBrandId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CarBrandName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CarBrands", x => x.CarBrandId);
                    table.CheckConstraint("CK_CarBrands_NameNotBlank", "LEN(LTRIM(RTRIM([CarBrandName]))) > 0");
                });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "CarBrands",
                columns: new[] { "CarBrandId", "CarBrandName" },
                values: new object[,]
                {
                    { 1, "Abarth" },
                    { 2, "Acura" },
                    { 3, "Aion" },
                    { 4, "Aito" },
                    { 5, "Alfa Romeo" },
                    { 6, "Alpine" },
                    { 7, "Aston Martin" },
                    { 8, "Audi" },
                    { 9, "Avatr" },
                    { 10, "BAIC" },
                    { 11, "Baojun" },
                    { 12, "Bentley" },
                    { 13, "BMW" },
                    { 14, "Bugatti" },
                    { 15, "Buick" },
                    { 16, "BYD" },
                    { 17, "Cadillac" },
                    { 18, "Changan" },
                    { 19, "Chery" },
                    { 20, "Chevrolet" },
                    { 21, "Chrysler" },
                    { 22, "Citroën" },
                    { 23, "Cupra" },
                    { 24, "Dacia" },
                    { 25, "Daewoo" },
                    { 26, "Daihatsu" },
                    { 27, "Datsun" },
                    { 28, "Deepal" },
                    { 29, "Denza" },
                    { 30, "DFSK" },
                    { 31, "Dodge" },
                    { 32, "Dongfeng" },
                    { 33, "DS Automobiles" },
                    { 34, "Exeed" },
                    { 35, "FAW" },
                    { 36, "Ferrari" },
                    { 37, "Fiat" },
                    { 38, "Fisker" },
                    { 39, "Ford" },
                    { 40, "Forthing" },
                    { 41, "Foton" },
                    { 42, "GAC" },
                    { 43, "Geely" },
                    { 44, "Genesis" },
                    { 45, "GMC" },
                    { 46, "Great Wall" },
                    { 47, "Haval" },
                    { 48, "Holden" },
                    { 49, "Honda" },
                    { 50, "Hongqi" },
                    { 51, "Hummer" },
                    { 52, "Hyundai" },
                    { 53, "IM Motors" },
                    { 54, "Ineos" },
                    { 55, "Infiniti" },
                    { 56, "Isuzu" },
                    { 57, "JAC" },
                    { 58, "Jaecoo" },
                    { 59, "Jaguar" },
                    { 60, "Jeep" },
                    { 61, "Jetour" },
                    { 62, "KGM" },
                    { 63, "Kia" },
                    { 64, "Koenigsegg" },
                    { 65, "Lada" },
                    { 66, "Lamborghini" },
                    { 67, "Lancia" },
                    { 68, "Land Rover" },
                    { 69, "Leapmotor" },
                    { 70, "Lexus" },
                    { 71, "Li Auto" },
                    { 72, "Lifan" },
                    { 73, "Lincoln" },
                    { 74, "Lotus" },
                    { 75, "Lucid" },
                    { 76, "Lynk & Co" },
                    { 77, "Mahindra" },
                    { 78, "Maserati" },
                    { 79, "Maxus" },
                    { 80, "Mazda" },
                    { 81, "McLaren" },
                    { 82, "Mercedes-Benz" },
                    { 83, "Mercury" },
                    { 84, "MG" },
                    { 85, "MINI" },
                    { 86, "Mitsubishi" },
                    { 87, "Morgan" },
                    { 88, "Neta" },
                    { 89, "NIO" },
                    { 90, "Nissan" },
                    { 91, "Oldsmobile" },
                    { 92, "Omoda" },
                    { 93, "Opel" },
                    { 94, "Ora" },
                    { 95, "Pagani" },
                    { 96, "Peugeot" },
                    { 97, "Plymouth" },
                    { 98, "Polestar" },
                    { 99, "Pontiac" },
                    { 100, "Porsche" },
                    { 101, "Proton" },
                    { 102, "Ram" },
                    { 103, "Renault" },
                    { 104, "Rimac" },
                    { 105, "Rivian" },
                    { 106, "Roewe" },
                    { 107, "Rolls-Royce" },
                    { 108, "Rover" },
                    { 109, "Saab" },
                    { 110, "Saturn" },
                    { 111, "Scion" },
                    { 112, "SEAT" },
                    { 113, "Seres" },
                    { 114, "Škoda" },
                    { 115, "Smart" },
                    { 116, "SsangYong" },
                    { 117, "Subaru" },
                    { 118, "Suzuki" },
                    { 119, "Tank" },
                    { 120, "Tata" },
                    { 121, "Tesla" },
                    { 122, "Toyota" },
                    { 123, "Trumpchi" },
                    { 124, "Vauxhall" },
                    { 125, "VinFast" },
                    { 126, "Volkswagen" },
                    { 127, "Volvo" },
                    { 128, "Voyah" },
                    { 129, "Wey" },
                    { 130, "Wuling" },
                    { 131, "Xiaomi" },
                    { 132, "XPeng" },
                    { 133, "Yangwang" },
                    { 134, "Zeekr" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_CarBrands_CarBrandName",
                schema: "dbo",
                table: "CarBrands",
                column: "CarBrandName",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CarBrands",
                schema: "dbo");
        }
    }
}
