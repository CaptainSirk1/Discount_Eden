# Tectonics batch: regression_solver_single_job

- Date: 2026-12-08 12:47
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1000 Myr, 14 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr |
|---|---|---|
| continental area % | 48.0 ± 0.2 (47.8..48.2) | 48.8 ± 2.9 (46.7..50.8) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| continents | 1.5 ± 0.7 (1.0..2.0) | 3.5 ± 0.7 (3.0..4.0) |
| fragments | 6.5 ± 7.8 (1.0..12.0) | 9.0 ± 1.4 (8.0..10.0) |
| largest region % of surface | 44.8 ± 0.1 (44.8..44.9) | 28.4 ± 2.1 (26.9..29.8) |
| largest share of continental % | 93 ± 1 (93..94) | 58 ± 1 (58..59) |
| aggregation | 0.26 ± 0.15 (0.15..0.36) | 0.19 ± 0.06 (0.15..0.23) |
| continental thickness km | 40.7 ± 1.4 (39.7..41.7) | 40.1 ± 0.5 (39.8..40.5) |
| oceanic thickness km | 10.4 ± 0.7 (9.9..10.9) | 9.7 ± 0.2 (9.6..9.8) |
| elevation contrast km | 5.50 ± 0.29 (5.29..5.70) | 5.68 ± 0.09 (5.62..5.74) |
| continental age Myr | 473 ± 18 (460..486) | 907 ± 35 (882..931) |
| oceanic age Myr | 219 ± 100 (148..290) | 266 ± 66 (219..312) |
| continental speed / velRef | 0.95 ± 0.06 (0.91..0.99) | 0.68 ± 0.32 (0.45..0.91) |
| |ledger residual| | 6.9E-009 ± 9.6E-009 (1.6E-010..1.4E-008) | 1.1E-008 ± 9.5E-009 (4.2E-009..1.8E-008) |
| live convection cells | 13.0 ± 1.4 (12.0..14.0) | 12.5 ± 0.7 (12.0..13.0) |
| cell temp jitter / step | 0.010 ± 0.001 (0.010..0.011) | 0.008 ± 0.002 (0.006..0.009) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 13 ± 1 (12..14) | 23 ± 1 (22..24) |

## History (after 300 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 1.66 | 0.38 | 0.75 | 0.41 | 0.16 | 0.21 | 2.3 | 7.4 | ok | 27 | 37 |
| 2 | 2.12 | 0.29 | 0.49 | -0.02 | 0.28 | 0.46 | 1.7 | 11.1 | ok | 27 | 37 |
| **mean** | 1.89 | 0.33 | 0.62 | 0.20 | 0.22 | 0.34 | 2.0 | 9.2 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.35 (250 Myr) | -0.25 (300 Myr) |
| 2 | -0.55 (300 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.82 | 0.63 |
| 100 | 0.62 | 0.27 |
| 150 | 0.45 | -0.07 |
| 200 | 0.31 | -0.30 |
| 250 | 0.20 | -0.42 |
| 300 | 0.11 | -0.40 |

## Final region sizes (% of surface, largest first)

- seed 1: 29.8, 13.0, 3.9, 1.7, 1.0, 0.2, 0.1, 0.1, 0.1, 0.1, 0.0, 0.0, … (14 regions)
- seed 2: 26.9, 15.3, 1.5, 0.7, 0.4, 0.3, 0.3, 0.2, 0.1, 0.1, 0.0
