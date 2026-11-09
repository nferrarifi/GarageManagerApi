# Argentina model seed catalog: batch 1

Reviewed: 2026-11-09. Source status: prepared for `SeedArgentinaCarModels`.
Database application has not been verified.

Scope: the first twenty agreed brands, plus BYD, BAIC, and Alfa Romeo (23 brands).
This is a curated starter catalog including current and discontinued locally
relevant models, not an exhaustive historical inventory or a live sales catalog.
No years, trim levels, engines, or generation numbers are seeded.

Model names follow local usage. BMW uses Serie and Mercedes-Benz uses Clase.
Distinct marketed families such as Onix Plus, GR Corolla, and Mustang Mach-E are
kept separately. BAIC X55 generations/versions share X55; BJ30 drivetrain variants
share BJ30. Chery Pro/Pro Max variants share the base Tiggo family. BYD DM-i suffixes
are omitted; Dolphin Mini remains distinct from Dolphin. BAIC seeds reference
CarBrandId 10, not the Beijing alias. Changes to these choices must preserve IDs
or explicitly migrate references.

## Inventory

| Brand | Brand ID | Models | Seeded model names |
|---|---|---|---|
| Chevrolet | 20 | 26 | 400, Chevy, Corsa, Classic, Celta, Agile, Astra, Vectra, Meriva, Zafira, Cruze, Aveo, Spark, Sonic, Prisma, Onix, Onix Plus, Spin, Tracker, Captiva, Trailblazer, Montana, S10, Silverado, Camaro, Spark EUV |
| Fiat | 37 | 31 | 600, 128, 147, Uno, Duna, Regatta, Spazio, Tipo, Tempra, Palio, Siena, Grand Siena, Punto, Linea, Idea, Stilo, Bravo, Marea, 500, 500X, 500L, Argo, Cronos, Mobi, Pulse, Fastback, Strada, Toro, Fiorino, Doblò, Ducato |
| Ford | 39 | 26 | Falcon, Fairlane, Taunus, Sierra, Escort, Orion, Galaxy, Ka, Fiesta, Focus, Mondeo, EcoSport, Kuga, Territory, Bronco, Bronco Sport, Maverick, Ranger, F-100, F-150, Courier, Transit, Transit Custom, S-Max, Mustang, Mustang Mach-E |
| Peugeot | 96 | 25 | 404, 504, 505, 405, 106, 205, 206, 207, 208, 306, 307, 308, 406, 407, 408, 508, 2008, 3008, 4008, 5008, Partner, Expert, Boxer, Hoggar, RCZ |
| Renault | 103 | 34 | 4, 6, 9, 11, 12, 18, 19, 21, Fuego, Clio, Symbol, Mégane, Scénic, Grand Scénic, Laguna, Fluence, Safrane, Twingo, Modus, Sandero, Logan, Duster, Oroch, Kwid, Captur, Koleos, Kangoo, Express, Trafic, Master, Alaskan, Arkana, Kardian, Mégane E-Tech |
| Volkswagen | 126 | 29 | 1500, Senda, Gacel, Gol, Gol Trend, Voyage, Fox, Suran, Polo, Virtus, Golf, Bora, Vento, Passat, Up!, The Beetle, New Beetle, Scirocco, Sharan, Tiguan, Touareg, T-Cross, Nivus, Taos, Tera, Saveiro, Amarok, Transporter, Caravelle |
| Toyota | 122 | 20 | Corolla, Corolla Cross, Yaris, Etios, Camry, Corona, Avensis, Prius, 86, GR86, GR Yaris, GR Corolla, C-HR, RAV4, Hilux, SW4, Land Cruiser, Land Cruiser Prado, Hiace, Supra |
| Citroën | 22 | 28 | 2CV, 3CV, Ami 8, AX, BX, ZX, Saxo, Xsara, Xsara Picasso, Xantia, C3, C3 Picasso, C3 Aircross, C4, C4 Lounge, C4 Cactus, C4 Picasso, Grand C4 Picasso, C4 SpaceTourer, Grand C4 SpaceTourer, C5, C5 Aircross, C6, Basalt, Berlingo, Jumpy, Jumper, SpaceTourer |
| Nissan | 90 | 17 | Sentra, Tiida, March, Versa, Note, Kicks, X-Trail, Murano, Pathfinder, Terrano, Patrol, Frontier, NP300, Pick Up, Leaf, 350Z, 370Z |
| Honda | 49 | 11 | Civic, Accord, City, Fit, WR-V, HR-V, ZR-V, CR-V, Prelude, Legend, Pilot |
| Hyundai | 52 | 23 | Accent, Atos, Excel, Elantra, Sonata, Genesis, Coupe, Veloster, i10, Grand i10, i20, i30, HB20, HB20S, Creta, Kona, Tucson, Santa Fe, Galloper, Terracan, H-1, H-100, Staria |
| Kia | 63 | 23 | Pride, Avella, Sephia, Clarus, Rio, Picanto, Cerato, Soul, Seltos, Sportage, Sorento, Carnival, Carens, Rondo, Mohave, Magentis, Opirus, K2500, K2700, K3, K3 Cross, K4, Tasman |
| Jeep | 60 | 8 | Cherokee, Grand Cherokee, Compass, Patriot, Renegade, Commander, Wrangler, Gladiator |
| Mercedes-Benz | 82 | 31 | Clase A, Clase B, Clase C, Clase E, Clase S, Clase G, CLA, CLS, GLA, GLB, GLC, GLE, GLK, GL, GLS, ML, SL, SLK, SLC, CLK, CLC, Clase V, Vito, Sprinter, MB 180, 190, EQA, EQB, EQC, EQE, EQS |
| BMW | 13 | 33 | Serie 1, Serie 2, Serie 3, Serie 4, Serie 5, Serie 6, Serie 7, Serie 8, X1, X2, X3, X4, X5, X6, X7, Z3, Z4, i3, i4, i5, i7, i8, iX, iX1, iX2, iX3, M2, M3, M4, M5, M6, M8, XM |
| Audi | 8 | 21 | 80, 90, 100, A1, A3, A4, A5, A6, A7, A8, Q2, Q3, Q5, Q7, Q8, TT, R8, e-tron, Q4 e-tron, Q6 e-tron, e-tron GT |
| Chery | 19 | 13 | QQ, QQ6, Face, Fulwin, Skin, Arrizo 5, Tiggo, Tiggo 2, Tiggo 3, Tiggo 4, Tiggo 5, Tiggo 7, Tiggo 8 |
| Suzuki | 118 | 14 | Swift, Fun, Baleno, Vitara, Grand Vitara, Jimny, Samurai, Sidekick, Alto, Maruti, Wagon R, Ignis, SX4, Across |
| Mitsubishi | 86 | 11 | Lancer, Colt, Galant, Eclipse, L200, L300, Montero, Montero Sport, Outlander, ASX, Space Wagon |
| Ram | 102 | 4 | 1500, 2500, Rampage, Dakota |
| BYD | 16 | 7 | Dolphin Mini, Yuan Pro, Song Pro, Atto 2, Shark, Seal U, Seal 5 |
| BAIC | 10 | 10 | X25, X35, X55, X65, BJ20, BJ30, BJ40, BJ60, U5 Plus, EU5 |
| Alfa Romeo | 5 | 18 | 33, 145, 146, 147, 155, 156, 159, 164, 166, MiTo, Giulietta, GT, GTV, Spider, Brera, Giulia, Stelvio, Tonale |

Total: 463 models across 23 brands.

## Migration notes

`SeedArgentinaCarModels` inserts only model seeds. BAIC models use brand ID 10;
Beijing is not seeded as a separate brand. Existing brand IDs are unchanged. Applying it is
a separate step using `dotnet ef database update`.

## Research references

Reviewed 2026-11-09. The catalog combines historical model-family coverage and
current Argentina catalogs; it does not imply all entries are currently sold new.
Manufacturer catalogs validate current names; historical coverage is curated and
may be expanded in later migrations. Local commercial suffixes representing
generations, drivetrains, and trims have been normalized as described above.

- [Historical Argentina model overview](https://en.wikipedia.org/wiki/List_of_car_models_commercialized_in_Argentina)
- [Chevrolet current Argentina range](https://www.chevrolet.com.ar/todos-los-vehiculos)
- [Chevrolet Classic and related Argentina models](https://es.wikipedia.org/wiki/Chevrolet_Classic)
- [Fiat Argentina](https://www.fiat.com.ar/) and [Fiat service coverage for older models](https://servicios.fiat.com.ar/content/dam/fiat/mopar/internas/servicios-esenciales/oct-2025/FIAT-SERVICIOS-ESENCIALES_octubre.pdf?u=)
- [Ford Argentina](https://www.ford.com.ar/)
- [Peugeot Argentina range](https://www.peugeot.com.ar/modelos/peugeot-gama.html)
- [Renault Argentina](https://www.renault.com.ar/)
- [Volkswagen Argentina range](https://www.volkswagen.com.ar/es/modelos.html)
- [Toyota Argentina brochure](https://media.toyota.com.ar/aa9a879b-5712-4fd1-975c-ae017363dc4e.pdf)
- [Citroën local dealer range](https://autosurcitroen.com.ar/) and [historical parts catalog](https://serratsrl.com.ar/wp-content/uploads/2024/02/catalogo-2023-2024.pdf)
- [Nissan Argentina range](https://www.nissan.com.ar/vehiculos/nuevos.html)
- [Honda Argentina](https://www.autos.honda.com.ar/)
- [Hyundai Argentina](https://www.hyundai.ar/)
- [Kia Argentina](https://www.kia.com.ar/)
- [Jeep Argentina](https://www.jeep.com.ar/)
- [Mercedes-Benz Argentina](https://www.mercedes-benz.com.ar/)
- [BMW Argentina](https://www.bmw.com.ar/)
- [Audi Argentina](https://www.audi.com.ar/es/)
- [Chery Argentina](https://chery.com.ar/)
- [Suzuki Argentina](https://www.suzuki.com.ar/) and [local used-model guide](https://carmuv.com.ar/guia-de-autos/resultados/?marca=Suzuki)
- [Mitsubishi Argentina](https://www.mitsubishi-motors.com.ar/)
- [Ram Argentina](https://www.ram.com.ar/)
- [BYD Argentina official range](https://www.byd.com/ar)
- [BAIC Argentina official range](https://baic.com.ar/)
- [Alfa Romeo Argentina](https://www.alfaromeo.com.ar/)

