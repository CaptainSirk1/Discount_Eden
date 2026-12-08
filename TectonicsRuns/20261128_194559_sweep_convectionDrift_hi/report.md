# Tectonics batch: sweep_convectionDrift_hi

- Date: 2026-11-28 19:47
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 26.8 ± 1.9 (25.4..28.2) | 29.8 ± 0.2 (29.6..30.0) | 31.5 ± 1.5 (30.4..32.5) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.1 (0.0..0.1) |
| continents | 2.0 ± 1.4 (1.0..3.0) | 2.0 ± 0.0 (2.0..2.0) | 2.0 ± 0.0 (2.0..2.0) |
| fragments | 5.0 ± 1.4 (4.0..6.0) | 4.5 ± 0.7 (4.0..5.0) | 6.0 ± 2.8 (4.0..8.0) |
| largest region % of surface | 22.5 ± 6.6 (17.8..27.2) | 23.1 ± 5.8 (19.1..27.2) | 27.6 ± 0.8 (27.0..28.1) |
| largest share of continental % | 83 ± 19 (70..97) | 78 ± 19 (64..91) | 88 ± 7 (83..92) |
| aggregation | 0.56 ± 0.02 (0.55..0.58) | 0.58 ± 0.01 (0.57..0.59) | 0.43 ± 0.04 (0.40..0.46) |
| continental thickness km | 42.0 ± 4.4 (38.9..45.1) | 42.9 ± 4.5 (39.7..46.0) | 40.6 ± 1.8 (39.3..41.8) |
| oceanic thickness km | 9.5 ± 0.1 (9.4..9.6) | 7.5 ± 0.0 (7.5..7.5) | 6.9 ± 0.8 (6.3..7.5) |
| elevation contrast km | 6.20 ± 0.56 (5.80..6.59) | 6.60 ± 0.36 (6.35..6.85) | 6.64 ± 0.01 (6.63..6.65) |
| continental age Myr | 478 ± 4 (476..481) | 884 ± 24 (867..901) | 1288 ± 28 (1269..1308) |
| oceanic age Myr | 286 ± 16 (275..298) | 283 ± 31 (261..305) | 394 ± 106 (319..469) |
| continental speed / velRef | 0.93 ± 0.53 (0.56..1.30) | 0.45 ± 0.20 (0.31..0.59) | 0.44 ± 0.01 (0.43..0.44) |
| |ledger residual| | 9.0E-010 ± 4.4E-010 (5.8E-010..1.2E-009) | 1.1E-008 ± 7.2E-009 (6.2E-009..1.6E-008) | 2.1E-008 ± 2.5E-009 (1.9E-008..2.3E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.005 ± 0.000 (0.005..0.005) | 0.008 ± 0.001 (0.007..0.008) | 0.007 ± 0.001 (0.006..0.008) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.42 | 0.18 | 0.72 | 0.36 | 0.09 | 0.50 | 0.63 | 1.9 | 7.0 | ok | 44 | 34 |
| 2 | 2.93 | 0.22 | 0.60 | 0.12 | -0.13 | 0.45 | 0.61 | 2.5 | 6.6 | ok | 42 | 36 |
| **mean** | 2.67 | 0.20 | 0.66 | 0.24 | -0.02 | 0.48 | 0.62 | 2.2 | 6.8 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.26 (450 Myr) | – |
| 2 | -0.28 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.86 | 0.73 |
| 100 | 0.66 | 0.51 |
| 150 | 0.49 | 0.33 |
| 200 | 0.35 | 0.18 |
| 250 | 0.24 | 0.06 |
| 300 | 0.15 | -0.04 |
| 350 | 0.09 | -0.13 |
| 400 | 0.04 | -0.21 |
| 450 | 0.00 | -0.27 |

## Final region sizes (% of surface, largest first)

- seed 1: 27.0, 3.3, 0.7, 0.3, 0.2, 0.1, 0.1, 0.1, 0.1, 0.0
- seed 2: 28.1, 1.4, 0.3, 0.1, 0.1, 0.1
