# Tectonics batch: warmIt40_20k

- Date: 2026-12-10 15:02
- Seeds: 1, 2, 3
- Settings: scene PlanetTectonicsMesh; ~20000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 0.891 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 22.7 ± 4.6 (18.0..27.3) | 27.5 ± 2.2 (25.5..29.9) | 28.0 ± 3.0 (25.4..31.2) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.1 (0.0..0.1) | 0.1 ± 0.1 (0.0..0.3) |
| continents | 2.0 ± 1.0 (1.0..3.0) | 2.7 ± 0.6 (2.0..3.0) | 2.3 ± 1.2 (1.0..3.0) |
| fragments | 28.7 ± 21.1 (11.0..52.0) | 47.3 ± 39.5 (17.0..92.0) | 9.0 ± 6.6 (2.0..15.0) |
| largest region % of surface | 17.6 ± 8.5 (7.8..22.6) | 17.2 ± 7.7 (10.3..25.5) | 23.3 ± 3.8 (19.8..27.2) |
| largest share of continental % | 75 ± 28 (43..98) | 62 ± 24 (38..85) | 84 ± 14 (74..100) |
| aggregation | 0.52 ± 0.10 (0.42..0.60) | 0.36 ± 0.12 (0.28..0.50) | 0.53 ± 0.10 (0.47..0.65) |
| continental thickness km | 41.9 ± 2.0 (39.7..43.2) | 39.4 ± 2.7 (36.6..42.0) | 42.2 ± 4.2 (38.7..46.9) |
| oceanic thickness km | 9.9 ± 1.4 (8.4..11.2) | 7.5 ± 0.9 (6.8..8.6) | 5.6 ± 0.1 (5.6..5.7) |
| elevation contrast km | 6.12 ± 0.42 (5.64..6.41) | 6.26 ± 0.45 (5.96..6.78) | 7.07 ± 0.53 (6.58..7.63) |
| continental age Myr | 490 ± 3 (487..492) | 946 ± 25 (918..967) | 1332 ± 40 (1287..1363) |
| oceanic age Myr | 416 ± 50 (359..448) | 473 ± 30 (446..506) | 377 ± 125 (234..468) |
| continental speed / velRef | 0.70 ± 0.42 (0.35..1.16) | 0.71 ± 0.23 (0.52..0.96) | 0.63 ± 0.34 (0.29..0.98) |
| |ledger residual| | 1.6E-009 ± 6.3E-010 (9.5E-010..2.2E-009) | 3.9E-009 ± 6.1E-009 (3.4E-010..1.1E-008) | 5.9E-009 ± 5.0E-009 (8.0E-010..1.1E-008) |
| live convection cells | 11.3 ± 1.2 (10.0..12.0) | 10.7 ± 0.6 (10.0..11.0) | 11.7 ± 0.6 (11.0..12.0) |
| cell temp jitter / step | 0.003 ± 0.000 (0.003..0.003) | 0.003 ± 0.000 (0.003..0.004) | 0.004 ± 0.001 (0.004..0.005) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | corr@1000 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.60 | 0.06 | 0.79 | 0.42 | -0.04 | NaN | 0.48 | 0.60 | 2.8 | 19.0 | ok | 195 | 8 |
| 2 | 3.16 | 0.07 | 0.74 | 0.36 | 0.01 | NaN | 0.39 | 0.48 | 3.0 | 35.4 | ok | 192 | 8 |
| 3 | 3.18 | -0.19 | 0.74 | 0.22 | -0.26 | NaN | 0.51 | 0.65 | 1.9 | 31.6 | ok | 186 | 8 |
| **mean** | 2.98 | -0.02 | 0.76 | 0.33 | -0.10 | NaN | 0.46 | 0.58 | 2.6 | 28.7 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.07 (450 Myr) | – |
| 2 | -0.07 (450 Myr) | – |
| 3 | -0.03 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.91 | 0.77 |
| 100 | 0.76 | 0.55 |
| 150 | 0.61 | 0.37 |
| 200 | 0.46 | 0.24 |
| 250 | 0.33 | 0.15 |
| 300 | 0.22 | 0.08 |
| 350 | 0.12 | 0.04 |
| 400 | 0.04 | -0.02 |
| 450 | -0.04 | -0.06 |

## Final region sizes (% of surface, largest first)

- seed 1: 23.0, 4.3, 2.8, 0.4, 0.2, 0.1, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, … (13 regions)
- seed 2: 19.8, 3.3, 1.3, 0.4, 0.1, 0.1, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, … (18 regions)
- seed 3: 27.2, 0.0, 0.0
