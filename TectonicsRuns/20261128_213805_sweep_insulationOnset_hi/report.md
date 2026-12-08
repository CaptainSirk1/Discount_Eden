# Tectonics batch: sweep_insulationOnset_hi

- Date: 2026-11-28 21:39
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 28.0 ± 2.8 (26.1..30.0) | 28.3 ± 6.9 (23.4..33.2) | 28.0 ± 2.9 (25.9..30.1) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.3 ± 0.3 (0.0..0.5) |
| continents | 2.0 ± 0.0 (2.0..2.0) | 1.0 ± 0.0 (1.0..1.0) | 3.5 ± 0.7 (3.0..4.0) |
| fragments | 8.5 ± 3.5 (6.0..11.0) | 2.0 ± 1.4 (1.0..3.0) | 4.5 ± 0.7 (4.0..5.0) |
| largest region % of surface | 23.0 ± 4.6 (19.7..26.2) | 27.8 ± 7.0 (22.8..32.8) | 23.1 ± 3.7 (20.5..25.7) |
| largest share of continental % | 81 ± 8 (76..87) | 98 ± 1 (97..99) | 82 ± 5 (79..85) |
| aggregation | 0.49 ± 0.03 (0.47..0.51) | 0.67 ± 0.09 (0.60..0.73) | 0.56 ± 0.00 (0.56..0.57) |
| continental thickness km | 38.3 ± 2.5 (36.5..40.0) | 45.0 ± 7.3 (39.9..50.2) | 43.5 ± 2.5 (41.8..45.3) |
| oceanic thickness km | 9.7 ± 0.3 (9.5..10.0) | 5.9 ± 0.1 (5.8..5.9) | 7.4 ± 0.5 (7.1..7.8) |
| elevation contrast km | 5.68 ± 0.49 (5.33..6.02) | 7.39 ± 0.85 (6.79..7.98) | 6.85 ± 0.02 (6.83..6.86) |
| continental age Myr | 480 ± 5 (476..484) | 895 ± 52 (858..932) | 1300 ± 59 (1258..1342) |
| oceanic age Myr | 331 ± 52 (294..368) | 391 ± 216 (238..543) | 290 ± 104 (217..364) |
| continental speed / velRef | 0.91 ± 0.88 (0.29..1.54) | 0.61 ± 0.08 (0.55..0.66) | 0.66 ± 0.29 (0.46..0.86) |
| |ledger residual| | 2.1E-009 ± 9.7E-010 (1.4E-009..2.8E-009) | 4.8E-009 ± 7.0E-010 (4.3E-009..5.3E-009) | 3.0E-009 ± 2.9E-010 (2.8E-009..3.2E-009) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.005 ± 0.000 (0.005..0.005) | 0.008 ± 0.000 (0.008..0.008) | 0.008 ± 0.001 (0.007..0.008) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.22 | 0.35 | 0.79 | 0.50 | 0.21 | 0.55 | 0.61 | 2.0 | 5.7 | ok | 41 | 37 |
| 2 | 3.28 | 0.25 | 0.65 | 0.36 | 0.13 | 0.62 | 0.74 | 2.0 | 5.6 | ok | 40 | 37 |
| **mean** | 2.75 | 0.30 | 0.72 | 0.43 | 0.17 | 0.58 | 0.68 | 2.0 | 5.7 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.15 (450 Myr) | – |
| 2 | -0.22 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.87 | 0.76 |
| 100 | 0.72 | 0.54 |
| 150 | 0.60 | 0.36 |
| 200 | 0.51 | 0.19 |
| 250 | 0.43 | 0.07 |
| 300 | 0.36 | -0.02 |
| 350 | 0.29 | -0.10 |
| 400 | 0.25 | -0.15 |
| 450 | 0.20 | -0.19 |

## Final region sizes (% of surface, largest first)

- seed 1: 25.7, 1.3, 1.1, 1.1, 0.2, 0.1, 0.1, 0.1, 0.1
- seed 2: 20.5, 3.7, 1.1, 0.1, 0.1, 0.1, 0.0
