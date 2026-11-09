using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace GarageManagerApi.Migrations
{
    /// <inheritdoc />
    public partial class SeedArgentinaCarModels : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "dbo",
                table: "CarModels",
                columns: new[] { "CarModelId", "CarBrandId", "CarModelName" },
                values: new object[,]
                {
                    { 1, 20, "400" },
                    { 2, 20, "Chevy" },
                    { 3, 20, "Corsa" },
                    { 4, 20, "Classic" },
                    { 5, 20, "Celta" },
                    { 6, 20, "Agile" },
                    { 7, 20, "Astra" },
                    { 8, 20, "Vectra" },
                    { 9, 20, "Meriva" },
                    { 10, 20, "Zafira" },
                    { 11, 20, "Cruze" },
                    { 12, 20, "Aveo" },
                    { 13, 20, "Spark" },
                    { 14, 20, "Sonic" },
                    { 15, 20, "Prisma" },
                    { 16, 20, "Onix" },
                    { 17, 20, "Onix Plus" },
                    { 18, 20, "Spin" },
                    { 19, 20, "Tracker" },
                    { 20, 20, "Captiva" },
                    { 21, 20, "Trailblazer" },
                    { 22, 20, "Montana" },
                    { 23, 20, "S10" },
                    { 24, 20, "Silverado" },
                    { 25, 20, "Camaro" },
                    { 26, 20, "Spark EUV" },
                    { 27, 37, "600" },
                    { 28, 37, "128" },
                    { 29, 37, "147" },
                    { 30, 37, "Uno" },
                    { 31, 37, "Duna" },
                    { 32, 37, "Regatta" },
                    { 33, 37, "Spazio" },
                    { 34, 37, "Tipo" },
                    { 35, 37, "Tempra" },
                    { 36, 37, "Palio" },
                    { 37, 37, "Siena" },
                    { 38, 37, "Grand Siena" },
                    { 39, 37, "Punto" },
                    { 40, 37, "Linea" },
                    { 41, 37, "Idea" },
                    { 42, 37, "Stilo" },
                    { 43, 37, "Bravo" },
                    { 44, 37, "Marea" },
                    { 45, 37, "500" },
                    { 46, 37, "500X" },
                    { 47, 37, "500L" },
                    { 48, 37, "Argo" },
                    { 49, 37, "Cronos" },
                    { 50, 37, "Mobi" },
                    { 51, 37, "Pulse" },
                    { 52, 37, "Fastback" },
                    { 53, 37, "Strada" },
                    { 54, 37, "Toro" },
                    { 55, 37, "Fiorino" },
                    { 56, 37, "Doblò" },
                    { 57, 37, "Ducato" },
                    { 58, 39, "Falcon" },
                    { 59, 39, "Fairlane" },
                    { 60, 39, "Taunus" },
                    { 61, 39, "Sierra" },
                    { 62, 39, "Escort" },
                    { 63, 39, "Orion" },
                    { 64, 39, "Galaxy" },
                    { 65, 39, "Ka" },
                    { 66, 39, "Fiesta" },
                    { 67, 39, "Focus" },
                    { 68, 39, "Mondeo" },
                    { 69, 39, "EcoSport" },
                    { 70, 39, "Kuga" },
                    { 71, 39, "Territory" },
                    { 72, 39, "Bronco" },
                    { 73, 39, "Bronco Sport" },
                    { 74, 39, "Maverick" },
                    { 75, 39, "Ranger" },
                    { 76, 39, "F-100" },
                    { 77, 39, "F-150" },
                    { 78, 39, "Courier" },
                    { 79, 39, "Transit" },
                    { 80, 39, "Transit Custom" },
                    { 81, 39, "S-Max" },
                    { 82, 39, "Mustang" },
                    { 83, 39, "Mustang Mach-E" },
                    { 84, 96, "404" },
                    { 85, 96, "504" },
                    { 86, 96, "505" },
                    { 87, 96, "405" },
                    { 88, 96, "106" },
                    { 89, 96, "205" },
                    { 90, 96, "206" },
                    { 91, 96, "207" },
                    { 92, 96, "208" },
                    { 93, 96, "306" },
                    { 94, 96, "307" },
                    { 95, 96, "308" },
                    { 96, 96, "406" },
                    { 97, 96, "407" },
                    { 98, 96, "408" },
                    { 99, 96, "508" },
                    { 100, 96, "2008" },
                    { 101, 96, "3008" },
                    { 102, 96, "4008" },
                    { 103, 96, "5008" },
                    { 104, 96, "Partner" },
                    { 105, 96, "Expert" },
                    { 106, 96, "Boxer" },
                    { 107, 96, "Hoggar" },
                    { 108, 96, "RCZ" },
                    { 109, 103, "4" },
                    { 110, 103, "6" },
                    { 111, 103, "9" },
                    { 112, 103, "11" },
                    { 113, 103, "12" },
                    { 114, 103, "18" },
                    { 115, 103, "19" },
                    { 116, 103, "21" },
                    { 117, 103, "Fuego" },
                    { 118, 103, "Clio" },
                    { 119, 103, "Symbol" },
                    { 120, 103, "Mégane" },
                    { 121, 103, "Scénic" },
                    { 122, 103, "Grand Scénic" },
                    { 123, 103, "Laguna" },
                    { 124, 103, "Fluence" },
                    { 125, 103, "Safrane" },
                    { 126, 103, "Twingo" },
                    { 127, 103, "Modus" },
                    { 128, 103, "Sandero" },
                    { 129, 103, "Logan" },
                    { 130, 103, "Duster" },
                    { 131, 103, "Oroch" },
                    { 132, 103, "Kwid" },
                    { 133, 103, "Captur" },
                    { 134, 103, "Koleos" },
                    { 135, 103, "Kangoo" },
                    { 136, 103, "Express" },
                    { 137, 103, "Trafic" },
                    { 138, 103, "Master" },
                    { 139, 103, "Alaskan" },
                    { 140, 103, "Arkana" },
                    { 141, 103, "Kardian" },
                    { 142, 103, "Mégane E-Tech" },
                    { 143, 126, "1500" },
                    { 144, 126, "Senda" },
                    { 145, 126, "Gacel" },
                    { 146, 126, "Gol" },
                    { 147, 126, "Gol Trend" },
                    { 148, 126, "Voyage" },
                    { 149, 126, "Fox" },
                    { 150, 126, "Suran" },
                    { 151, 126, "Polo" },
                    { 152, 126, "Virtus" },
                    { 153, 126, "Golf" },
                    { 154, 126, "Bora" },
                    { 155, 126, "Vento" },
                    { 156, 126, "Passat" },
                    { 157, 126, "Up!" },
                    { 158, 126, "The Beetle" },
                    { 159, 126, "New Beetle" },
                    { 160, 126, "Scirocco" },
                    { 161, 126, "Sharan" },
                    { 162, 126, "Tiguan" },
                    { 163, 126, "Touareg" },
                    { 164, 126, "T-Cross" },
                    { 165, 126, "Nivus" },
                    { 166, 126, "Taos" },
                    { 167, 126, "Tera" },
                    { 168, 126, "Saveiro" },
                    { 169, 126, "Amarok" },
                    { 170, 126, "Transporter" },
                    { 171, 126, "Caravelle" },
                    { 172, 122, "Corolla" },
                    { 173, 122, "Corolla Cross" },
                    { 174, 122, "Yaris" },
                    { 175, 122, "Etios" },
                    { 176, 122, "Camry" },
                    { 177, 122, "Corona" },
                    { 178, 122, "Avensis" },
                    { 179, 122, "Prius" },
                    { 180, 122, "86" },
                    { 181, 122, "GR86" },
                    { 182, 122, "GR Yaris" },
                    { 183, 122, "GR Corolla" },
                    { 184, 122, "C-HR" },
                    { 185, 122, "RAV4" },
                    { 186, 122, "Hilux" },
                    { 187, 122, "SW4" },
                    { 188, 122, "Land Cruiser" },
                    { 189, 122, "Land Cruiser Prado" },
                    { 190, 122, "Hiace" },
                    { 191, 122, "Supra" },
                    { 192, 22, "2CV" },
                    { 193, 22, "3CV" },
                    { 194, 22, "Ami 8" },
                    { 195, 22, "AX" },
                    { 196, 22, "BX" },
                    { 197, 22, "ZX" },
                    { 198, 22, "Saxo" },
                    { 199, 22, "Xsara" },
                    { 200, 22, "Xsara Picasso" },
                    { 201, 22, "Xantia" },
                    { 202, 22, "C3" },
                    { 203, 22, "C3 Picasso" },
                    { 204, 22, "C3 Aircross" },
                    { 205, 22, "C4" },
                    { 206, 22, "C4 Lounge" },
                    { 207, 22, "C4 Cactus" },
                    { 208, 22, "C4 Picasso" },
                    { 209, 22, "Grand C4 Picasso" },
                    { 210, 22, "C4 SpaceTourer" },
                    { 211, 22, "Grand C4 SpaceTourer" },
                    { 212, 22, "C5" },
                    { 213, 22, "C5 Aircross" },
                    { 214, 22, "C6" },
                    { 215, 22, "Basalt" },
                    { 216, 22, "Berlingo" },
                    { 217, 22, "Jumpy" },
                    { 218, 22, "Jumper" },
                    { 219, 22, "SpaceTourer" },
                    { 220, 90, "Sentra" },
                    { 221, 90, "Tiida" },
                    { 222, 90, "March" },
                    { 223, 90, "Versa" },
                    { 224, 90, "Note" },
                    { 225, 90, "Kicks" },
                    { 226, 90, "X-Trail" },
                    { 227, 90, "Murano" },
                    { 228, 90, "Pathfinder" },
                    { 229, 90, "Terrano" },
                    { 230, 90, "Patrol" },
                    { 231, 90, "Frontier" },
                    { 232, 90, "NP300" },
                    { 233, 90, "Pick Up" },
                    { 234, 90, "Leaf" },
                    { 235, 90, "350Z" },
                    { 236, 90, "370Z" },
                    { 237, 49, "Civic" },
                    { 238, 49, "Accord" },
                    { 239, 49, "City" },
                    { 240, 49, "Fit" },
                    { 241, 49, "WR-V" },
                    { 242, 49, "HR-V" },
                    { 243, 49, "ZR-V" },
                    { 244, 49, "CR-V" },
                    { 245, 49, "Prelude" },
                    { 246, 49, "Legend" },
                    { 247, 49, "Pilot" },
                    { 248, 52, "Accent" },
                    { 249, 52, "Atos" },
                    { 250, 52, "Excel" },
                    { 251, 52, "Elantra" },
                    { 252, 52, "Sonata" },
                    { 253, 52, "Genesis" },
                    { 254, 52, "Coupe" },
                    { 255, 52, "Veloster" },
                    { 256, 52, "i10" },
                    { 257, 52, "Grand i10" },
                    { 258, 52, "i20" },
                    { 259, 52, "i30" },
                    { 260, 52, "HB20" },
                    { 261, 52, "HB20S" },
                    { 262, 52, "Creta" },
                    { 263, 52, "Kona" },
                    { 264, 52, "Tucson" },
                    { 265, 52, "Santa Fe" },
                    { 266, 52, "Galloper" },
                    { 267, 52, "Terracan" },
                    { 268, 52, "H-1" },
                    { 269, 52, "H-100" },
                    { 270, 52, "Staria" },
                    { 271, 63, "Pride" },
                    { 272, 63, "Avella" },
                    { 273, 63, "Sephia" },
                    { 274, 63, "Clarus" },
                    { 275, 63, "Rio" },
                    { 276, 63, "Picanto" },
                    { 277, 63, "Cerato" },
                    { 278, 63, "Soul" },
                    { 279, 63, "Seltos" },
                    { 280, 63, "Sportage" },
                    { 281, 63, "Sorento" },
                    { 282, 63, "Carnival" },
                    { 283, 63, "Carens" },
                    { 284, 63, "Rondo" },
                    { 285, 63, "Mohave" },
                    { 286, 63, "Magentis" },
                    { 287, 63, "Opirus" },
                    { 288, 63, "K2500" },
                    { 289, 63, "K2700" },
                    { 290, 63, "K3" },
                    { 291, 63, "K3 Cross" },
                    { 292, 63, "K4" },
                    { 293, 63, "Tasman" },
                    { 294, 60, "Cherokee" },
                    { 295, 60, "Grand Cherokee" },
                    { 296, 60, "Compass" },
                    { 297, 60, "Patriot" },
                    { 298, 60, "Renegade" },
                    { 299, 60, "Commander" },
                    { 300, 60, "Wrangler" },
                    { 301, 60, "Gladiator" },
                    { 302, 82, "Clase A" },
                    { 303, 82, "Clase B" },
                    { 304, 82, "Clase C" },
                    { 305, 82, "Clase E" },
                    { 306, 82, "Clase S" },
                    { 307, 82, "Clase G" },
                    { 308, 82, "CLA" },
                    { 309, 82, "CLS" },
                    { 310, 82, "GLA" },
                    { 311, 82, "GLB" },
                    { 312, 82, "GLC" },
                    { 313, 82, "GLE" },
                    { 314, 82, "GLK" },
                    { 315, 82, "GL" },
                    { 316, 82, "GLS" },
                    { 317, 82, "ML" },
                    { 318, 82, "SL" },
                    { 319, 82, "SLK" },
                    { 320, 82, "SLC" },
                    { 321, 82, "CLK" },
                    { 322, 82, "CLC" },
                    { 323, 82, "Clase V" },
                    { 324, 82, "Vito" },
                    { 325, 82, "Sprinter" },
                    { 326, 82, "MB 180" },
                    { 327, 82, "190" },
                    { 328, 82, "EQA" },
                    { 329, 82, "EQB" },
                    { 330, 82, "EQC" },
                    { 331, 82, "EQE" },
                    { 332, 82, "EQS" },
                    { 333, 13, "Serie 1" },
                    { 334, 13, "Serie 2" },
                    { 335, 13, "Serie 3" },
                    { 336, 13, "Serie 4" },
                    { 337, 13, "Serie 5" },
                    { 338, 13, "Serie 6" },
                    { 339, 13, "Serie 7" },
                    { 340, 13, "Serie 8" },
                    { 341, 13, "X1" },
                    { 342, 13, "X2" },
                    { 343, 13, "X3" },
                    { 344, 13, "X4" },
                    { 345, 13, "X5" },
                    { 346, 13, "X6" },
                    { 347, 13, "X7" },
                    { 348, 13, "Z3" },
                    { 349, 13, "Z4" },
                    { 350, 13, "i3" },
                    { 351, 13, "i4" },
                    { 352, 13, "i5" },
                    { 353, 13, "i7" },
                    { 354, 13, "i8" },
                    { 355, 13, "iX" },
                    { 356, 13, "iX1" },
                    { 357, 13, "iX2" },
                    { 358, 13, "iX3" },
                    { 359, 13, "M2" },
                    { 360, 13, "M3" },
                    { 361, 13, "M4" },
                    { 362, 13, "M5" },
                    { 363, 13, "M6" },
                    { 364, 13, "M8" },
                    { 365, 13, "XM" },
                    { 366, 8, "80" },
                    { 367, 8, "90" },
                    { 368, 8, "100" },
                    { 369, 8, "A1" },
                    { 370, 8, "A3" },
                    { 371, 8, "A4" },
                    { 372, 8, "A5" },
                    { 373, 8, "A6" },
                    { 374, 8, "A7" },
                    { 375, 8, "A8" },
                    { 376, 8, "Q2" },
                    { 377, 8, "Q3" },
                    { 378, 8, "Q5" },
                    { 379, 8, "Q7" },
                    { 380, 8, "Q8" },
                    { 381, 8, "TT" },
                    { 382, 8, "R8" },
                    { 383, 8, "e-tron" },
                    { 384, 8, "Q4 e-tron" },
                    { 385, 8, "Q6 e-tron" },
                    { 386, 8, "e-tron GT" },
                    { 387, 19, "QQ" },
                    { 388, 19, "QQ6" },
                    { 389, 19, "Face" },
                    { 390, 19, "Fulwin" },
                    { 391, 19, "Skin" },
                    { 392, 19, "Arrizo 5" },
                    { 393, 19, "Tiggo" },
                    { 394, 19, "Tiggo 2" },
                    { 395, 19, "Tiggo 3" },
                    { 396, 19, "Tiggo 4" },
                    { 397, 19, "Tiggo 5" },
                    { 398, 19, "Tiggo 7" },
                    { 399, 19, "Tiggo 8" },
                    { 400, 118, "Swift" },
                    { 401, 118, "Fun" },
                    { 402, 118, "Baleno" },
                    { 403, 118, "Vitara" },
                    { 404, 118, "Grand Vitara" },
                    { 405, 118, "Jimny" },
                    { 406, 118, "Samurai" },
                    { 407, 118, "Sidekick" },
                    { 408, 118, "Alto" },
                    { 409, 118, "Maruti" },
                    { 410, 118, "Wagon R" },
                    { 411, 118, "Ignis" },
                    { 412, 118, "SX4" },
                    { 413, 118, "Across" },
                    { 414, 86, "Lancer" },
                    { 415, 86, "Colt" },
                    { 416, 86, "Galant" },
                    { 417, 86, "Eclipse" },
                    { 418, 86, "L200" },
                    { 419, 86, "L300" },
                    { 420, 86, "Montero" },
                    { 421, 86, "Montero Sport" },
                    { 422, 86, "Outlander" },
                    { 423, 86, "ASX" },
                    { 424, 86, "Space Wagon" },
                    { 425, 102, "1500" },
                    { 426, 102, "2500" },
                    { 427, 102, "Rampage" },
                    { 428, 102, "Dakota" },
                    { 429, 16, "Dolphin Mini" },
                    { 430, 16, "Yuan Pro" },
                    { 431, 16, "Song Pro" },
                    { 432, 16, "Atto 2" },
                    { 433, 16, "Shark" },
                    { 434, 16, "Seal U" },
                    { 435, 16, "Seal 5" },
                    { 436, 10, "X25" },
                    { 437, 10, "X35" },
                    { 438, 10, "X55" },
                    { 439, 10, "X65" },
                    { 440, 10, "BJ20" },
                    { 441, 10, "BJ30" },
                    { 442, 10, "BJ40" },
                    { 443, 10, "BJ60" },
                    { 444, 10, "U5 Plus" },
                    { 445, 10, "EU5" },
                    { 446, 5, "33" },
                    { 447, 5, "145" },
                    { 448, 5, "146" },
                    { 449, 5, "147" },
                    { 450, 5, "155" },
                    { 451, 5, "156" },
                    { 452, 5, "159" },
                    { 453, 5, "164" },
                    { 454, 5, "166" },
                    { 455, 5, "MiTo" },
                    { 456, 5, "Giulietta" },
                    { 457, 5, "GT" },
                    { 458, 5, "GTV" },
                    { 459, 5, "Spider" },
                    { 460, 5, "Brera" },
                    { 461, 5, "Giulia" },
                    { 462, 5, "Stelvio" },
                    { 463, 5, "Tonale" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 16);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 17);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 18);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 19);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 20);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 21);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 22);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 23);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 24);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 25);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 26);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 27);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 28);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 29);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 30);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 31);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 32);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 33);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 34);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 35);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 36);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 37);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 38);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 39);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 40);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 41);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 42);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 43);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 44);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 45);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 46);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 47);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 48);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 49);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 50);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 51);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 52);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 53);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 54);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 55);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 56);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 57);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 58);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 59);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 60);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 61);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 62);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 63);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 64);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 65);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 66);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 67);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 68);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 69);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 70);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 71);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 72);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 73);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 74);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 75);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 76);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 77);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 78);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 79);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 80);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 81);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 82);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 83);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 84);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 85);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 86);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 87);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 88);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 89);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 90);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 91);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 92);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 93);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 94);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 95);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 96);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 97);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 98);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 99);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 100);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 101);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 102);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 103);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 104);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 105);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 106);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 107);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 108);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 109);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 110);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 111);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 112);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 113);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 114);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 115);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 116);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 117);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 118);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 119);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 120);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 121);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 122);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 123);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 124);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 125);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 126);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 127);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 128);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 129);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 130);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 131);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 132);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 133);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 134);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 135);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 136);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 137);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 138);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 139);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 140);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 141);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 142);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 143);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 144);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 145);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 146);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 147);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 148);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 149);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 150);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 151);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 152);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 153);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 154);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 155);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 156);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 157);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 158);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 159);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 160);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 161);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 162);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 163);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 164);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 165);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 166);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 167);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 168);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 169);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 170);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 171);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 172);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 173);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 174);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 175);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 176);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 177);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 178);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 179);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 180);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 181);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 182);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 183);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 184);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 185);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 186);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 187);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 188);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 189);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 190);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 191);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 192);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 193);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 194);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 195);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 196);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 197);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 198);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 199);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 200);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 201);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 202);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 203);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 204);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 205);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 206);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 207);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 208);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 209);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 210);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 211);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 212);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 213);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 214);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 215);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 216);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 217);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 218);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 219);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 220);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 221);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 222);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 223);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 224);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 225);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 226);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 227);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 228);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 229);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 230);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 231);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 232);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 233);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 234);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 235);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 236);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 237);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 238);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 239);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 240);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 241);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 242);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 243);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 244);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 245);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 246);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 247);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 248);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 249);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 250);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 251);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 252);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 253);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 254);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 255);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 256);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 257);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 258);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 259);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 260);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 261);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 262);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 263);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 264);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 265);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 266);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 267);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 268);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 269);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 270);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 271);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 272);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 273);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 274);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 275);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 276);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 277);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 278);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 279);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 280);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 281);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 282);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 283);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 284);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 285);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 286);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 287);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 288);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 289);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 290);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 291);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 292);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 293);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 294);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 295);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 296);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 297);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 298);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 299);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 300);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 301);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 302);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 303);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 304);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 305);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 306);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 307);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 308);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 309);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 310);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 311);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 312);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 313);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 314);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 315);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 316);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 317);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 318);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 319);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 320);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 321);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 322);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 323);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 324);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 325);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 326);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 327);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 328);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 329);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 330);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 331);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 332);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 333);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 334);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 335);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 336);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 337);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 338);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 339);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 340);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 341);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 342);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 343);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 344);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 345);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 346);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 347);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 348);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 349);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 350);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 351);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 352);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 353);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 354);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 355);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 356);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 357);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 358);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 359);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 360);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 361);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 362);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 363);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 364);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 365);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 366);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 367);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 368);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 369);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 370);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 371);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 372);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 373);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 374);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 375);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 376);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 377);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 378);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 379);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 380);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 381);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 382);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 383);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 384);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 385);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 386);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 387);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 388);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 389);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 390);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 391);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 392);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 393);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 394);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 395);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 396);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 397);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 398);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 399);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 400);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 401);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 402);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 403);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 404);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 405);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 406);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 407);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 408);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 409);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 410);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 411);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 412);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 413);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 414);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 415);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 416);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 417);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 418);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 419);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 420);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 421);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 422);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 423);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 424);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 425);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 426);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 427);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 428);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 429);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 430);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 431);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 432);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 433);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 434);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 435);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 436);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 437);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 438);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 439);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 440);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 441);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 442);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 443);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 444);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 445);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 446);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 447);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 448);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 449);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 450);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 451);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 452);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 453);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 454);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 455);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 456);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 457);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 458);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 459);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 460);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 461);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 462);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "CarModels",
                keyColumn: "CarModelId",
                keyValue: 463);
        }
    }
}

