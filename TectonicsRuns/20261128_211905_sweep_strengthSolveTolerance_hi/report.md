# Tectonics batch: sweep_strengthSolveTolerance_hi

- Date: 2026-11-28 21:20
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 26.9 ± 1.1 (26.1..27.7) | 30.4 ± 1.8 (29.1..31.6) | 32.4 ± 4.2 (29.5..35.4) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.1 ± 0.1 (0.0..0.2) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 3.0 ± 2.8 (1.0..5.0) | 3.0 ± 1.4 (2.0..4.0) |
| fragments | 5.5 ± 6.4 (1.0..10.0) | 9.0 ± 0.0 (9.0..9.0) | 6.0 ± 0.0 (6.0..6.0) |
| largest region % of surface | 25.4 ± 2.8 (23.4..27.3) | 20.2 ± 10.2 (12.9..27.4) | 23.0 ± 5.6 (19.0..26.9) |
| largest share of continental % | 94 ± 6 (90..99) | 68 ± 38 (41..94) | 70 ± 8 (65..76) |
| aggregation | 0.55 ± 0.08 (0.49..0.60) | 0.46 ± 0.23 (0.29..0.62) | 0.38 ± 0.08 (0.33..0.44) |
| continental thickness km | 42.1 ± 8.1 (36.4..47.8) | 40.5 ± 0.6 (40.1..41.0) | 39.1 ± 1.3 (38.2..40.0) |
| oceanic thickness km | 9.2 ± 1.0 (8.5..10.0) | 7.9 ± 1.6 (6.8..9.0) | 7.5 ± 0.1 (7.5..7.6) |
| elevation contrast km | 6.16 ± 1.21 (5.30..7.02) | 6.29 ± 0.47 (5.96..6.62) | 6.25 ± 0.13 (6.16..6.34) |
| continental age Myr | 478 ± 1 (477..479) | 887 ± 34 (863..911) | 1305 ± 32 (1283..1328) |
| oceanic age Myr | 265 ± 17 (253..277) | 333 ± 46 (300..366) | 330 ± 117 (248..412) |
| continental speed / velRef | 1.04 ± 0.40 (0.76..1.33) | 0.66 ± 0.75 (0.13..1.19) | 0.44 ± 0.01 (0.43..0.45) |
| |ledger residual| | 3.8E-009 ± 3.7E-009 (1.2E-009..6.4E-009) | 7.7E-009 ± 4.1E-009 (4.8E-009..1.1E-008) | 1.4E-008 ± 7.4E-009 (9.1E-009..2.0E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.004 ± 0.001 (0.004..0.005) | 0.007 ± 0.000 (0.007..0.007) | 0.007 ± 0.000 (0.007..0.007) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.92 | 0.01 | 0.70 | 0.26 | -0.23 | 0.46 | 0.65 | 2.6 | 5.0 | ok | 42 | 35 |
| 2 | 2.79 | 0.41 | 0.69 | 0.38 | 0.13 | 0.47 | 0.62 | 2.3 | 9.0 | ok | 40 | 37 |
| **mean** | 2.85 | 0.21 | 0.69 | 0.32 | -0.05 | 0.47 | 0.64 | 2.5 | 7.0 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.19 (450 Myr) | – |
| 2 | -0.18 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.88 | 0.71 |
| 100 | 0.69 | 0.46 |
| 150 | 0.54 | 0.26 |
| 200 | 0.42 | 0.11 |
| 250 | 0.32 | 0.00 |
| 300 | 0.22 | -0.09 |
| 350 | 0.14 | -0.14 |
| 400 | 0.06 | -0.16 |
| 450 | 0.00 | -0.19 |

## Final region sizes (% of surface, largest first)

- seed 1: 26.9, 6.7, 0.9, 0.2, 0.1, 0.1, 0.0, 0.0
- seed 2: 19.0, 4.4, 3.6, 1.4, 0.2, 0.1, 0.1, 0.1, 0.1, 0.0
