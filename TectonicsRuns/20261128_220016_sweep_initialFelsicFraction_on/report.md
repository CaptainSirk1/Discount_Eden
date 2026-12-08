# Tectonics batch: sweep_initialFelsicFraction_on

- Date: 2026-11-28 22:01
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 29.0 ± 2.1 (27.5..30.4) | 30.7 ± 6.0 (26.5..35.0) | 33.9 ± 3.7 (31.2..36.5) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.2 ± 0.2 (0.1..0.3) | 0.7 ± 0.6 (0.3..1.2) |
| continents | 1.5 ± 0.7 (1.0..2.0) | 1.5 ± 0.7 (1.0..2.0) | 2.0 ± 1.4 (1.0..3.0) |
| fragments | 6.0 ± 5.7 (2.0..10.0) | 3.5 ± 2.1 (2.0..5.0) | 4.0 ± 1.4 (3.0..5.0) |
| largest region % of surface | 21.3 ± 12.2 (12.6..29.9) | 27.7 ± 2.2 (26.1..29.2) | 24.2 ± 16.1 (12.8..35.6) |
| largest share of continental % | 72 ± 37 (46..98) | 91 ± 10 (84..98) | 69 ± 40 (41..97) |
| aggregation | 0.46 ± 0.02 (0.45..0.47) | 0.44 ± 0.36 (0.18..0.69) | 0.31 ± 0.04 (0.28..0.34) |
| continental thickness km | 40.3 ± 5.9 (36.1..44.5) | 44.7 ± 4.8 (41.2..48.1) | 39.3 ± 0.1 (39.3..39.4) |
| oceanic thickness km | 9.4 ± 1.2 (8.5..10.2) | 6.9 ± 0.9 (6.3..7.5) | 8.1 ± 0.3 (7.8..8.3) |
| elevation contrast km | 5.96 ± 1.13 (5.16..6.76) | 7.07 ± 0.81 (6.50..7.64) | 6.16 ± 0.06 (6.11..6.20) |
| continental age Myr | 480 ± 1 (479..481) | 892 ± 53 (854..929) | 1290 ± 88 (1228..1353) |
| oceanic age Myr | 286 ± 15 (276..297) | 313 ± 71 (263..364) | 322 ± 114 (241..402) |
| continental speed / velRef | 0.87 ± 1.01 (0.16..1.58) | 0.46 ± 0.06 (0.42..0.50) | 0.44 ± 0.25 (0.27..0.62) |
| |ledger residual| | 5.4E-009 ± 4.1E-009 (2.5E-009..8.3E-009) | 1.5E-008 ± 6.9E-009 (9.8E-009..2.0E-008) | 2.3E-008 ± 7.1E-009 (1.8E-008..2.8E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.006 ± 0.001 (0.005..0.007) | 0.008 ± 0.000 (0.008..0.008) | 0.008 ± 0.001 (0.008..0.009) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.07 | 0.33 | 0.83 | 0.54 | 0.28 | 0.25 | 0.47 | 2.0 | 4.3 | ok | 41 | 37 |
| 2 | 3.13 | 0.31 | 0.61 | 0.28 | -0.02 | 0.49 | 0.70 | 2.3 | 6.1 | ok | 40 | 37 |
| **mean** | 2.60 | 0.32 | 0.72 | 0.41 | 0.13 | 0.37 | 0.58 | 2.1 | 5.2 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.17 (450 Myr) | – |
| 2 | -0.18 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.87 | 0.71 |
| 100 | 0.72 | 0.49 |
| 150 | 0.59 | 0.30 |
| 200 | 0.49 | 0.17 |
| 250 | 0.41 | 0.07 |
| 300 | 0.34 | -0.02 |
| 350 | 0.28 | -0.09 |
| 400 | 0.23 | -0.14 |
| 450 | 0.18 | -0.18 |

## Final region sizes (% of surface, largest first)

- seed 1: 35.6, 0.3, 0.1, 0.0
- seed 2: 12.8, 12.0, 5.0, 0.4, 0.1, 0.0, 0.0, 0.0
