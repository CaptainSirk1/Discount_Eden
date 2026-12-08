# Tectonics batch: sweep_insulationHeat_hi

- Date: 2026-11-28 19:53
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 27.1 ± 1.1 (26.3..27.9) | 29.4 ± 4.4 (26.3..32.5) | 31.6 ± 1.4 (30.6..32.6) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.1 ± 0.1 (0.0..0.1) | 0.0 ± 0.0 (0.0..0.0) |
| continents | 1.5 ± 0.7 (1.0..2.0) | 2.0 ± 0.0 (2.0..2.0) | 3.5 ± 0.7 (3.0..4.0) |
| fragments | 8.0 ± 2.8 (6.0..10.0) | 2.5 ± 3.5 (0.0..5.0) | 4.0 ± 1.4 (3.0..5.0) |
| largest region % of surface | 23.3 ± 0.7 (22.7..23.8) | 27.1 ± 3.0 (25.0..29.2) | 20.1 ± 5.3 (16.4..23.8) |
| largest share of continental % | 86 ± 1 (85..86) | 92 ± 4 (90..95) | 63 ± 14 (53..73) |
| aggregation | 0.54 ± 0.01 (0.53..0.55) | 0.59 ± 0.14 (0.50..0.69) | 0.39 ± 0.05 (0.36..0.43) |
| continental thickness km | 41.9 ± 5.9 (37.7..46.0) | 43.9 ± 3.0 (41.9..46.0) | 40.5 ± 0.8 (39.9..41.0) |
| oceanic thickness km | 9.4 ± 0.8 (8.9..10.0) | 7.3 ± 1.0 (6.6..8.0) | 7.7 ± 0.1 (7.6..7.7) |
| elevation contrast km | 6.09 ± 0.93 (5.44..6.75) | 6.77 ± 0.73 (6.26..7.28) | 6.36 ± 0.08 (6.30..6.42) |
| continental age Myr | 476 ± 4 (473..479) | 881 ± 27 (862..900) | 1313 ± 65 (1268..1359) |
| oceanic age Myr | 268 ± 4 (265..270) | 282 ± 60 (239..324) | 323 ± 108 (247..400) |
| continental speed / velRef | 1.08 ± 0.58 (0.68..1.49) | 0.89 ± 0.39 (0.62..1.17) | 0.62 ± 0.18 (0.50..0.75) |
| |ledger residual| | 5.0E-009 ± 4.2E-009 (2.0E-009..7.9E-009) | 2.1E-009 ± 2.1E-009 (5.9E-010..3.6E-009) | 6.9E-009 ± 2.7E-009 (5.0E-009..8.8E-009) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.005 ± 0.000 (0.005..0.005) | 0.008 ± 0.001 (0.007..0.009) | 0.007 ± 0.002 (0.006..0.009) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.73 | 0.05 | 0.75 | 0.31 | 0.00 | 0.52 | 0.60 | 2.2 | 4.1 | ok | 41 | 36 |
| 2 | 2.89 | 0.27 | 0.65 | 0.33 | 0.04 | 0.48 | 0.71 | 2.6 | 3.6 | ok | 41 | 37 |
| **mean** | 2.81 | 0.16 | 0.70 | 0.32 | 0.02 | 0.50 | 0.66 | 2.4 | 3.8 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.24 (450 Myr) | – |
| 2 | -0.16 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.88 | 0.74 |
| 100 | 0.70 | 0.51 |
| 150 | 0.55 | 0.32 |
| 200 | 0.42 | 0.17 |
| 250 | 0.32 | 0.05 |
| 300 | 0.24 | -0.04 |
| 350 | 0.17 | -0.12 |
| 400 | 0.12 | -0.16 |
| 450 | 0.07 | -0.20 |

## Final region sizes (% of surface, largest first)

- seed 1: 23.8, 6.3, 1.7, 0.1, 0.1, 0.0
- seed 2: 16.4, 5.4, 5.2, 2.3, 0.5, 0.0, 0.0, 0.0, 0.0
