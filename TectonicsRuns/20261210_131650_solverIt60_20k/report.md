# Tectonics batch: solverIt60_20k

- Date: 2026-12-10 13:30
- Seeds: 1, 2, 3
- Settings: scene PlanetTectonicsMesh; ~20000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 0.891 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 22.4 ± 4.4 (18.1..26.9) | 26.2 ± 2.1 (24.5..28.6) | 24.2 ± 1.1 (23.0..25.3) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.1 (0.0..0.1) | 0.1 ± 0.1 (0.0..0.1) |
| continents | 2.0 ± 1.0 (1.0..3.0) | 2.7 ± 1.2 (2.0..4.0) | 2.0 ± 1.0 (1.0..3.0) |
| fragments | 27.3 ± 20.0 (12.0..50.0) | 45.7 ± 28.0 (29.0..78.0) | 10.3 ± 8.7 (3.0..20.0) |
| largest region % of surface | 17.3 ± 8.3 (7.8..22.6) | 16.7 ± 7.1 (9.1..23.2) | 20.9 ± 2.4 (19.4..23.7) |
| largest share of continental % | 75 ± 28 (43..97) | 63 ± 24 (36..81) | 86 ± 7 (80..93) |
| aggregation | 0.53 ± 0.09 (0.43..0.59) | 0.40 ± 0.14 (0.24..0.49) | 0.58 ± 0.04 (0.54..0.63) |
| continental thickness km | 41.8 ± 2.1 (39.4..43.2) | 38.8 ± 2.9 (36.0..41.8) | 45.4 ± 5.0 (39.6..48.6) |
| oceanic thickness km | 9.8 ± 1.3 (8.3..11.0) | 7.6 ± 0.9 (6.9..8.6) | 5.4 ± 0.3 (5.1..5.8) |
| elevation contrast km | 6.12 ± 0.41 (5.64..6.37) | 6.15 ± 0.47 (5.81..6.69) | 7.52 ± 0.72 (6.70..8.02) |
| continental age Myr | 490 ± 3 (487..492) | 943 ± 18 (923..957) | 1338 ± 26 (1308..1356) |
| oceanic age Myr | 416 ± 43 (367..447) | 447 ± 10 (437..458) | 324 ± 82 (236..396) |
| continental speed / velRef | 0.72 ± 0.31 (0.41..1.03) | 0.77 ± 0.10 (0.68..0.88) | 0.60 ± 0.08 (0.54..0.68) |
| |ledger residual| | 3.8E-009 ± 2.9E-009 (2.0E-009..7.1E-009) | 4.7E-009 ± 6.0E-009 (7.1E-011..1.1E-008) | 6.2E-009 ± 1.7E-009 (4.9E-009..8.0E-009) |
| live convection cells | 11.3 ± 1.2 (10.0..12.0) | 10.7 ± 0.6 (10.0..11.0) | 11.7 ± 0.6 (11.0..12.0) |
| cell temp jitter / step | 0.003 ± 0.000 (0.003..0.003) | 0.003 ± 0.000 (0.003..0.004) | 0.004 ± 0.000 (0.004..0.004) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | corr@1000 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 3.20 | -0.01 | 0.73 | 0.30 | -0.09 | NaN | 0.51 | 0.63 | 2.5 | 22.3 | ok | 258 | 6 |
| 2 | 2.95 | -0.02 | 0.80 | 0.38 | -0.11 | NaN | 0.43 | 0.57 | 2.7 | 31.3 | ok | 277 | 5 |
| 3 | 3.36 | -0.05 | 0.72 | 0.31 | -0.18 | NaN | 0.52 | 0.68 | 2.8 | 31.4 | ok | 260 | 6 |
| **mean** | 3.17 | -0.03 | 0.75 | 0.33 | -0.13 | NaN | 0.49 | 0.63 | 2.7 | 28.3 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.07 (450 Myr) | – |
| 2 | -0.07 (450 Myr) | – |
| 3 | 0.06 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.90 | 0.74 |
| 100 | 0.75 | 0.54 |
| 150 | 0.60 | 0.37 |
| 200 | 0.47 | 0.25 |
| 250 | 0.33 | 0.15 |
| 300 | 0.21 | 0.08 |
| 350 | 0.10 | 0.03 |
| 400 | 0.01 | 0.00 |
| 450 | -0.07 | -0.03 |

## Final region sizes (% of surface, largest first)

- seed 1: 19.4, 3.0, 0.3, 0.3, 0.3, 0.3, 0.2, 0.1, 0.1, 0.0
- seed 2: 23.7, 0.3, 0.3, 0.2, 0.1, 0.1, 0.1, 0.0, 0.0, 0.0, 0.0, 0.0, … (21 regions)
- seed 3: 19.6, 2.0, 1.2, 0.1, 0.0, 0.0
