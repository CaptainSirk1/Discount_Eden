# Tectonics batch: sweep_ageResistance_lo

- Date: 2026-11-28 20:18
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 26.0 ± 0.9 (25.4..26.6) | 26.3 ± 1.9 (24.9..27.7) | 28.9 ± 1.0 (28.2..29.6) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.1 ± 0.1 (0.0..0.1) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 2.0 ± 0.0 (2.0..2.0) | 3.0 ± 1.4 (2.0..4.0) |
| fragments | 4.0 ± 2.8 (2.0..6.0) | 4.0 ± 2.8 (2.0..6.0) | 2.0 ± 1.4 (1.0..3.0) |
| largest region % of surface | 24.3 ± 2.2 (22.8..25.9) | 22.7 ± 1.4 (21.7..23.7) | 21.9 ± 4.7 (18.5..25.2) |
| largest share of continental % | 93 ± 5 (90..97) | 86 ± 1 (86..87) | 76 ± 19 (63..89) |
| aggregation | 0.61 ± 0.01 (0.60..0.62) | 0.60 ± 0.06 (0.56..0.65) | 0.48 ± 0.06 (0.44..0.53) |
| continental thickness km | 44.8 ± 7.2 (39.7..49.9) | 47.4 ± 3.2 (45.1..49.7) | 41.9 ± 2.6 (40.1..43.7) |
| oceanic thickness km | 8.2 ± 0.1 (8.1..8.3) | 6.6 ± 0.4 (6.3..6.9) | 6.8 ± 0.2 (6.7..6.9) |
| elevation contrast km | 6.76 ± 0.88 (6.14..7.38) | 7.36 ± 0.09 (7.29..7.42) | 6.69 ± 0.22 (6.53..6.84) |
| continental age Myr | 476 ± 3 (475..478) | 881 ± 34 (857..905) | 1278 ± 14 (1268..1288) |
| oceanic age Myr | 268 ± 18 (255..281) | 268 ± 4 (266..271) | 285 ± 35 (260..309) |
| continental speed / velRef | 1.01 ± 0.53 (0.64..1.39) | 0.79 ± 0.31 (0.57..1.02) | 1.03 ± 0.04 (1.01..1.06) |
| |ledger residual| | 3.9E-009 ± 3.1E-009 (1.7E-009..6.1E-009) | 8.0E-009 ± 2.8E-009 (6.0E-009..1.0E-008) | 3.1E-009 ± 2.4E-009 (1.4E-009..4.8E-009) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.005 ± 0.001 (0.004..0.005) | 0.008 ± 0.000 (0.008..0.008) | 0.007 ± 0.000 (0.007..0.007) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 3.10 | 0.03 | 0.61 | 0.14 | -0.06 | 0.53 | 0.66 | 2.3 | 4.6 | ok | 40 | 37 |
| 2 | 3.21 | 0.28 | 0.66 | 0.34 | 0.10 | 0.55 | 0.65 | 2.2 | 3.5 | ok | 39 | 38 |
| **mean** | 3.15 | 0.16 | 0.63 | 0.24 | 0.02 | 0.54 | 0.66 | 2.2 | 4.0 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.24 (450 Myr) | – |
| 2 | -0.14 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.84 | 0.70 |
| 100 | 0.63 | 0.45 |
| 150 | 0.46 | 0.28 |
| 200 | 0.33 | 0.17 |
| 250 | 0.24 | 0.09 |
| 300 | 0.17 | 0.01 |
| 350 | 0.11 | -0.07 |
| 400 | 0.07 | -0.14 |
| 450 | 0.04 | -0.19 |

## Final region sizes (% of surface, largest first)

- seed 1: 18.5, 7.1, 1.4, 1.0, 0.4, 0.1, 0.1
- seed 2: 25.2, 2.6, 0.0
