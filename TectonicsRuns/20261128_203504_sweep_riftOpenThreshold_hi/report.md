# Tectonics batch: sweep_riftOpenThreshold_hi

- Date: 2026-11-28 20:36
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 26.3 ± 1.1 (25.5..27.1) | 27.6 ± 3.5 (25.1..30.0) | 30.1 ± 5.0 (26.5..33.6) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.2 ± 0.3 (0.1..0.4) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 1.5 ± 0.7 (1.0..2.0) | 4.5 ± 0.7 (4.0..5.0) |
| fragments | 4.5 ± 0.7 (4.0..5.0) | 3.0 ± 1.4 (2.0..4.0) | 4.5 ± 2.1 (3.0..6.0) |
| largest region % of surface | 24.8 ± 1.8 (23.6..26.1) | 25.5 ± 1.4 (24.5..26.5) | 15.6 ± 3.7 (13.0..18.2) |
| largest share of continental % | 94 ± 3 (92..96) | 93 ± 7 (88..97) | 54 ± 21 (39..69) |
| aggregation | 0.57 ± 0.03 (0.54..0.59) | 0.53 ± 0.24 (0.36..0.70) | 0.30 ± 0.19 (0.17..0.43) |
| continental thickness km | 42.5 ± 7.4 (37.3..47.7) | 42.4 ± 1.1 (41.6..43.2) | 37.8 ± 0.4 (37.5..38.0) |
| oceanic thickness km | 7.7 ± 1.2 (6.9..8.5) | 6.7 ± 1.4 (5.7..7.7) | 6.6 ± 0.3 (6.4..6.8) |
| elevation contrast km | 6.63 ± 1.19 (5.79..7.47) | 6.89 ± 0.51 (6.53..7.26) | 6.35 ± 0.18 (6.22..6.47) |
| continental age Myr | 481 ± 1 (480..481) | 908 ± 46 (875..941) | 1338 ± 45 (1306..1371) |
| oceanic age Myr | 340 ± 1 (340..340) | 383 ± 145 (281..486) | 381 ± 14 (371..391) |
| continental speed / velRef | 1.09 ± 0.59 (0.67..1.51) | 0.66 ± 0.38 (0.39..0.92) | 0.43 ± 0.12 (0.35..0.52) |
| |ledger residual| | 5.8E-009 ± 1.9E-009 (4.5E-009..7.2E-009) | 9.6E-009 ± 9.0E-009 (3.2E-009..1.6E-008) | 1.4E-008 ± 4.6E-010 (1.4E-008..1.4E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.005 ± 0.000 (0.005..0.005) | 0.008 ± 0.000 (0.008..0.009) | 0.007 ± 0.001 (0.006..0.007) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.80 | -0.01 | 0.75 | 0.28 | -0.05 | 0.40 | 0.61 | 3.1 | 3.9 | ok | 41 | 37 |
| 2 | 3.21 | 0.22 | 0.64 | 0.30 | -0.04 | 0.51 | 0.70 | 2.5 | 5.1 | ok | 40 | 38 |
| **mean** | 3.00 | 0.10 | 0.69 | 0.29 | -0.04 | 0.46 | 0.66 | 2.8 | 4.5 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.19 (450 Myr) | – |
| 2 | -0.12 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.87 | 0.74 |
| 100 | 0.69 | 0.53 |
| 150 | 0.54 | 0.36 |
| 200 | 0.41 | 0.24 |
| 250 | 0.29 | 0.13 |
| 300 | 0.19 | 0.05 |
| 350 | 0.11 | -0.04 |
| 400 | 0.04 | -0.11 |
| 450 | -0.01 | -0.15 |

## Final region sizes (% of surface, largest first)

- seed 1: 13.0, 5.4, 5.3, 4.8, 4.5, 0.2, 0.1, 0.0
- seed 2: 18.2, 3.1, 2.0, 1.4, 0.7, 0.4, 0.1, 0.1, 0.1, 0.0
