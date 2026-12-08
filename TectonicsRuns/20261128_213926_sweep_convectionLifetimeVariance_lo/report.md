# Tectonics batch: sweep_convectionLifetimeVariance_lo

- Date: 2026-11-28 21:40
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 28.1 ± 5.7 (24.1..32.1) | 28.4 ± 5.6 (24.5..32.4) | 30.5 ± 3.4 (28.1..32.9) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.1 ± 0.0 (0.1..0.2) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 2.0 ± 1.4 (1.0..3.0) | 3.0 ± 1.4 (2.0..4.0) |
| fragments | 3.5 ± 4.9 (0.0..7.0) | 5.5 ± 0.7 (5.0..6.0) | 3.0 ± 1.4 (2.0..4.0) |
| largest region % of surface | 26.8 ± 6.9 (21.9..31.8) | 24.6 ± 1.5 (23.6..25.7) | 19.3 ± 7.0 (14.4..24.3) |
| largest share of continental % | 95 ± 6 (91..99) | 88 ± 12 (79..96) | 65 ± 30 (44..87) |
| aggregation | 0.58 ± 0.13 (0.49..0.67) | 0.52 ± 0.25 (0.34..0.70) | 0.44 ± 0.25 (0.26..0.62) |
| continental thickness km | 41.5 ± 1.5 (40.4..42.5) | 44.8 ± 7.6 (39.4..50.1) | 41.5 ± 5.0 (37.9..45.0) |
| oceanic thickness km | 8.8 ± 0.1 (8.7..8.9) | 7.5 ± 1.3 (6.6..8.5) | 7.9 ± 0.2 (7.7..8.1) |
| elevation contrast km | 6.15 ± 0.02 (6.14..6.17) | 6.99 ± 1.15 (6.18..7.81) | 6.46 ± 0.57 (6.06..6.86) |
| continental age Myr | 477 ± 7 (472..482) | 865 ± 43 (835..895) | 1267 ± 96 (1198..1335) |
| oceanic age Myr | 269 ± 78 (214..323) | 297 ± 88 (235..360) | 316 ± 118 (232..399) |
| continental speed / velRef | 1.05 ± 0.60 (0.62..1.47) | 0.46 ± 0.14 (0.36..0.56) | 0.57 ± 0.20 (0.42..0.71) |
| |ledger residual| | 3.9E-009 ± 1.9E-009 (2.5E-009..5.2E-009) | 1.2E-008 ± 2.6E-010 (1.2E-008..1.3E-008) | 8.2E-009 ± 7.7E-009 (2.7E-009..1.4E-008) |
| live convection cells | 11.5 ± 0.7 (11.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 11.0 ± 1.4 (10.0..12.0) |
| cell temp jitter / step | 0.005 ± 0.001 (0.005..0.006) | 0.008 ± 0.001 (0.008..0.009) | 0.008 ± 0.002 (0.006..0.009) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 12 ± 1 (11..12) | 21 ± 2 (19..22) | 29 ± 1 (28..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.56 | 0.08 | 0.67 | 0.18 | -0.05 | 0.28 | 0.48 | 3.2 | 6.2 | ok | 43 | 35 |
| 2 | 3.55 | -0.15 | 0.68 | 0.26 | -0.22 | 0.65 | 0.71 | 1.1 | 5.8 | ok | 41 | 37 |
| **mean** | 3.06 | -0.04 | 0.68 | 0.22 | -0.14 | 0.46 | 0.59 | 2.2 | 6.0 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.40 (450 Myr) | – |
| 2 | -0.04 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.87 | 0.76 |
| 100 | 0.68 | 0.56 |
| 150 | 0.51 | 0.39 |
| 200 | 0.36 | 0.25 |
| 250 | 0.22 | 0.13 |
| 300 | 0.11 | 0.02 |
| 350 | 0.01 | -0.08 |
| 400 | -0.06 | -0.16 |
| 450 | -0.11 | -0.22 |

## Final region sizes (% of surface, largest first)

- seed 1: 14.4, 6.7, 6.3, 4.3, 0.4, 0.1, 0.1, 0.1
- seed 2: 24.3, 3.2, 0.2, 0.0
