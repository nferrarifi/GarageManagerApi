# Argentina vehicle catalog coverage

Last reviewed: 2026-11-09.

## Status and scope

The first batch seeds 463 models for 23 selected brands through
`SeedArgentinaCarModels`. Seeded below means present in source and migration,
not confirmed applied to a live database. See the [batch inventory](argentina-model-seed-batch-1.md).
The remaining 30 brands are pending; live database contents have not been inspected.

The initial selection contains 30 brands. The expansion adds 23 entries, including
Tesla: **53 brands in planned coverage**. Existing brands outside this selection
remain in the global brand catalog; they are not deleted or disabled.

Include locally relevant passenger cars, SUVs, pickups, and light vans, including
discontinued models. Seed model families only; omit years, generations, engines,
and trim levels. Verify actual Argentina model availability before seeding each
brand; an announced arrival does not establish that every global model is sold here.

## Coverage tracker

`Brand ID` refers to the current source seed configuration, not confirmation that
the corresponding migration has been applied. `Missing` means the brand must first
be added with a new permanent ID in a migration. No IDs are reserved by this file.
`Model migration` stays empty until a migration containing model seeds exists.

| Brand | Brand ID | Selection | Model seed status | Model migration |
|---|---|---|---|---|
| Chevrolet | 20 | Original 30 | Seeded (26) | SeedArgentinaCarModels |
| Fiat | 37 | Original 30 | Seeded (31) | SeedArgentinaCarModels |
| Ford | 39 | Original 30 | Seeded (26) | SeedArgentinaCarModels |
| Peugeot | 96 | Original 30 | Seeded (25) | SeedArgentinaCarModels |
| Renault | 103 | Original 30 | Seeded (34) | SeedArgentinaCarModels |
| Volkswagen | 126 | Original 30 | Seeded (29) | SeedArgentinaCarModels |
| Toyota | 122 | Original 30 | Seeded (20) | SeedArgentinaCarModels |
| Citroën | 22 | Original 30 | Seeded (28) | SeedArgentinaCarModels |
| Nissan | 90 | Original 30 | Seeded (17) | SeedArgentinaCarModels |
| Honda | 49 | Original 30 | Seeded (11) | SeedArgentinaCarModels |
| Hyundai | 52 | Original 30 | Seeded (23) | SeedArgentinaCarModels |
| Kia | 63 | Original 30 | Seeded (23) | SeedArgentinaCarModels |
| Jeep | 60 | Original 30 | Seeded (8) | SeedArgentinaCarModels |
| Mercedes-Benz | 82 | Original 30 | Seeded (31) | SeedArgentinaCarModels |
| BMW | 13 | Original 30 | Seeded (33) | SeedArgentinaCarModels |
| Audi | 8 | Original 30 | Seeded (21) | SeedArgentinaCarModels |
| Chery | 19 | Original 30 | Seeded (13) | SeedArgentinaCarModels |
| Suzuki | 118 | Original 30 | Seeded (14) | SeedArgentinaCarModels |
| Mitsubishi | 86 | Original 30 | Seeded (11) | SeedArgentinaCarModels |
| Ram | 102 | Original 30 | Seeded (4) | SeedArgentinaCarModels |
| Dodge | 31 | Original 30 | Pending | — |
| Chrysler | 21 | Original 30 | Pending | — |
| Volvo | 127 | Original 30 | Pending | — |
| Subaru | 117 | Original 30 | Pending | — |
| Alfa Romeo | 5 | Original 30 | Seeded (18) | SeedArgentinaCarModels |
| Land Rover | 68 | Original 30 | Pending | — |
| DS Automobiles | 33 | Original 30 | Pending | — |
| Haval | 47 | Original 30 | Pending | — |
| Geely | 43 | Original 30 | Pending | — |
| JAC | 57 | Original 30 | Pending | — |
| BAIC | 10 | Expansion | Seeded (10) | SeedArgentinaCarModels |
| BYD | 16 | Expansion | Seeded (7) | SeedArgentinaCarModels |
| Changan | 18 | Expansion | Pending | — |
| DFSK | 30 | Expansion | Pending | — |
| Dongfeng | 32 | Expansion | Pending | — |
| Forthing | 40 | Expansion | Pending | — |
| Foton | 41 | Expansion | Pending | — |
| GAC | 42 | Expansion | Pending | — |
| Great Wall | 46 | Expansion | Pending | — |
| Jetour | 61 | Expansion | Pending | — |
| Leapmotor | 69 | Expansion | Pending | — |
| MG | 84 | Expansion | Pending | — |
| Maxus | 79 | Expansion | Pending | — |
| JMEV | Missing | Expansion | Pending | — |
| Kaiyi | Missing | Expansion | Pending | — |
| Shineray | Missing | Expansion | Pending | — |
| Skywell | Missing | Expansion | Pending | — |
| JMC | Missing | Expansion | Pending | — |
| KYC | Missing | Expansion | Pending | — |
| Arcfox | Missing | Expansion | Pending | — |
| Omoda | 92 | Expansion | Pending | — |
| Jaecoo | 58 | Expansion | Pending | — |
| Tesla | 121 | Expansion | Pending | — |

## Naming and availability review

- BAIC / Beijing: use BAIC (ID 10) for this catalog. Beijing is not seeded as a
  separate brand, and models are not duplicated under that badge.
- Great Wall / GWM: use the existing Great Wall seed provisionally. Review local
  badge naming and keep Haval separate; do not create a duplicate GWM brand blindly.
- GAC / GAC Motor: map to the existing GAC entry unless model research establishes
  a reason to distinguish another badge such as Aion.
- Skywell / Skyworth: verify the local badge before seeding; they must not be
  treated as interchangeable solely because of similar names.
- MG is included for local market coverage; its British origin and Chinese
  ownership do not require a different data model.
- Omoda and Jaecoo are included in planned coverage, with launch and actual local
  model availability to be checked before their model seeds are prepared.
- Tesla is included by request as an imported/emerging-market coverage item.
  Local launch/retail availability is not asserted by inclusion in this list.
- BAW, Karry, and Rely are a watchlist outside the 53 planned brands. Reassess
  announced arrivals against actual local offerings before promoting them.
- Other badges such as Tank, Ora, and Arcfox should be researched under their
  actual badge, not automatically populated with a parent group's global range.

## Updating this record

1. Verify each model name and its Argentina availability using local manufacturer
   catalogs and reliable historical references for discontinued vehicles.
2. Add missing brands through EF seed configuration and a migration, preserving all
   existing brand IDs. Never renumber seed IDs.
3. Add curated model seeds with permanent model IDs and their existing brand IDs.
4. Generate and review the migration. Only then change the relevant tracker row
   from Pending to Seeded and enter the migration name. Record the model count.
5. Applying a migration to a specific database is a separate deployment step; do
   not equate a source seed entry with confirmed live population.

## Research references

These sources inform scope, not a comprehensive model inventory. Recheck them when
preparing model seeds; market availability changes.

- [BYD official Argentina entry announcement](https://www.byd.com/cl/news-list/BYD-ARGENTINA)
- [BAIC Argentina official catalog](https://baic.com.ar/)
- [Leapmotor official Argentina launch, July 2026](https://www.media.stellantis.com/ar-es/leapmotor/press/leapmotor-desembarca-en-argentina-con-el-respaldo-de-stellantis-para-impulsar-una-nueva-etapa-de-la-movilidad-electrificada)
- [Argentina brand overview and 2026 arrivals](https://www.autoweb.com.ar/2025/12/22/cuantas-marcas-de-autos-hay-en-argentina-y-cuantas-llegaran-en-2026/)
- [Further announced Chinese arrivals](https://www.autoweb.com.ar/2026/04/10/las-seis-nuevas-marcas-chinas-que-llegan-este-ano-a-la-argentina/)
- [Recent Argentina launches, October 2026](https://www.lanacion.com.ar/autos/ola-de-autos-chinos-estos-son-todos-los-nuevos-lanzamientos-en-la-argentina-nid02102026/)
- [Argentina new and used vehicle listings](https://www.autocosmos.com.ar/auto/listado/)

