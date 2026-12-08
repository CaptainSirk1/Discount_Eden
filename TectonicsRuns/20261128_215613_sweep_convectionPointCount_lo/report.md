# Tectonics batch: sweep_convectionPointCount_lo

- Date: 2026-11-28 21:57
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 6 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 26.2 ± 8.6 (20.2..32.3) | 29.4 ± 6.0 (25.1..33.7) | 30.6 ± 2.7 (28.7..32.5) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.1 (0.0..0.1) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 2.0 ± 0.0 (2.0..2.0) | 3.5 ± 0.7 (3.0..4.0) |
| fragments | 1.5 ± 2.1 (0.0..3.0) | 5.0 ± 4.2 (2.0..8.0) | 6.5 ± 0.7 (6.0..7.0) |
| largest region % of surface | 25.3 ± 8.4 (19.4..31.3) | 26.4 ± 7.4 (21.2..31.6) | 18.5 ± 10.8 (10.8..26.1) |
| largest share of continental % | 97 ± 1 (96..97) | 89 ± 7 (84..94) | 59 ± 30 (38..80) |
| aggregation | 0.69 ± 0.11 (0.61..0.77) | 0.60 ± 0.05 (0.57..0.64) | 0.31 ± 0.26 (0.13..0.50) |
| continental thickness km | 43.0 ± 6.4 (38.4..47.5) | 42.2 ± 0.3 (42.0..42.4) | 38.6 ± 2.4 (36.9..40.4) |
| oceanic thickness km | 9.5 ± 0.1 (9.4..9.6) | 7.0 ± 1.6 (5.8..8.1) | 8.1 ± 0.4 (7.8..8.3) |
| elevation contrast km | 6.36 ± 0.78 (5.81..6.91) | 6.89 ± 0.18 (6.76..7.02) | 6.09 ± 0.31 (5.87..6.30) |
| continental age Myr | 486 ± 2 (484..487) | 916 ± 6 (911..920) | 1354 ± 32 (1331..1376) |
| oceanic age Myr | 366 ± 4 (363..369) | 308 ± 64 (262..353) | 375 ± 83 (316..433) |
| continental speed / velRef | 0.83 ± 0.07 (0.78..0.88) | 0.29 ± 0.24 (0.12..0.46) | 0.68 ± 0.02 (0.67..0.69) |
| |ledger residual| | 8.8E-009 ± 4.3E-009 (5.8E-009..1.2E-008) | 8.3E-009 ± 4.4E-009 (5.3E-009..1.1E-008) | 8.2E-009 ± 5.7E-010 (7.8E-009..8.6E-009) |
| live convection cells | 5.5 ± 0.7 (5.0..6.0) | 6.0 ± 0.0 (6.0..6.0) | 6.0 ± 0.0 (6.0..6.0) |
| cell temp jitter / step | 0.008 ± 0.003 (0.006..0.010) | 0.011 ± 0.001 (0.010..0.012) | 0.007 ± 0.000 (0.007..0.007) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 6 ± 1 (5..6) | 10 ± 1 (9..10) | 15 ± 1 (14..15) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.61 | 0.23 | 0.77 | 0.45 | 0.18 | 0.50 | 0.59 | 2.3 | 4.4 | ok | 40 | 38 |
| 2 | 2.73 | 0.39 | 0.77 | 0.41 | 0.26 | 0.51 | 0.76 | 2.5 | 12.3 | ok | 40 | 38 |
| **mean** | 2.67 | 0.31 | 0.77 | 0.43 | 0.22 | 0.51 | 0.68 | 2.4 | 8.4 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.04 (450 Myr) | – |
| 2 | -0.09 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.90 | 0.73 |
| 100 | 0.77 | 0.57 |
| 150 | 0.63 | 0.44 |
| 200 | 0.52 | 0.32 |
| 250 | 0.43 | 0.21 |
| 300 | 0.37 | 0.12 |
| 350 | 0.32 | 0.05 |
| 400 | 0.29 | -0.01 |
| 450 | 0.25 | -0.07 |

## Final region sizes (% of surface, largest first)

- seed 1: 26.1, 3.7, 1.4, 0.1, 0.1, 0.1, 0.1, 0.1, 0.0, 0.0
- seed 2: 10.8, 8.3, 6.4, 1.6, 0.1, 0.1, 0.1, 0.1, 0.1, 0.0
