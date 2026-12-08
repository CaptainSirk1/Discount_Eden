# Tectonics batch: sweep_sliverAltitude_hi

- Date: 2026-11-28 21:17
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 25.2 ± 4.5 (22.0..28.4) | 22.3 ± 3.2 (20.0..24.6) | 20.9 ± 0.8 (20.3..21.5) |
| felsic area % | 0.8 ± 0.2 (0.7..1.0) | 4.1 ± 1.3 (3.2..5.0) | 8.8 ± 1.2 (8.0..9.6) |
| continents | 1.5 ± 0.7 (1.0..2.0) | 1.5 ± 0.7 (1.0..2.0) | 2.5 ± 0.7 (2.0..3.0) |
| fragments | 5.0 ± 2.8 (3.0..7.0) | 3.5 ± 2.1 (2.0..5.0) | 2.5 ± 0.7 (2.0..3.0) |
| largest region % of surface | 21.1 ± 0.7 (20.6..21.6) | 20.7 ± 1.7 (19.5..21.9) | 15.4 ± 4.7 (12.1..18.7) |
| largest share of continental % | 85 ± 12 (76..94) | 93 ± 6 (89..97) | 73 ± 20 (59..87) |
| aggregation | 0.59 ± 0.15 (0.49..0.70) | 0.65 ± 0.16 (0.54..0.77) | 0.55 ± 0.07 (0.50..0.60) |
| continental thickness km | 42.4 ± 1.5 (41.3..43.5) | 44.7 ± 5.5 (40.8..48.6) | 40.9 ± 1.9 (39.5..42.3) |
| oceanic thickness km | 8.1 ± 0.1 (8.1..8.2) | 6.5 ± 1.0 (5.8..7.2) | 7.1 ± 0.4 (6.8..7.3) |
| elevation contrast km | 6.21 ± 0.16 (6.10..6.32) | 7.00 ± 1.10 (6.22..7.78) | 6.35 ± 0.43 (6.05..6.65) |
| continental age Myr | 477 ± 8 (472..483) | 862 ± 37 (836..887) | 1241 ± 29 (1221..1261) |
| oceanic age Myr | 205 ± 10 (198..211) | 239 ± 4 (236..242) | 240 ± 66 (194..287) |
| continental speed / velRef | 1.10 ± 0.71 (0.60..1.60) | 0.71 ± 0.29 (0.51..0.92) | 1.00 ± 0.00 (1.00..1.00) |
| |ledger residual| | 2.4E-009 ± 2.4E-009 (7.0E-010..4.1E-009) | 3.0E-009 ± 4.1E-009 (1.2E-010..5.9E-009) | 4.3E-009 ± 4.3E-009 (1.2E-009..7.4E-009) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.006 ± 0.002 (0.005..0.007) | 0.008 ± 0.001 (0.007..0.008) | 0.007 ± 0.001 (0.006..0.008) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 3.75 | -0.14 | 0.59 | 0.07 | -0.18 | 0.48 | 0.62 | 2.5 | 4.1 | ok | 41 | 37 |
| 2 | 3.22 | 0.48 | 0.70 | 0.45 | 0.40 | 0.70 | 0.77 | 1.4 | 3.3 | ok | 40 | 38 |
| **mean** | 3.48 | 0.17 | 0.65 | 0.26 | 0.11 | 0.59 | 0.69 | 2.0 | 3.7 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.16 (450 Myr) | – |
| 2 | -0.39 (350 Myr) | -0.30 (450 Myr) |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.85 | 0.75 |
| 100 | 0.65 | 0.53 |
| 150 | 0.49 | 0.32 |
| 200 | 0.36 | 0.14 |
| 250 | 0.26 | -0.03 |
| 300 | 0.19 | -0.15 |
| 350 | 0.15 | -0.22 |
| 400 | 0.13 | -0.24 |
| 450 | 0.12 | -0.23 |

## Final region sizes (% of surface, largest first)

- seed 1: 18.7, 2.2, 0.1, 0.1, 0.1
- seed 2: 12.1, 6.1, 1.7, 0.1, 0.1
