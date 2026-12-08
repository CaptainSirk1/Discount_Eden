# Tectonics batch: sweep_strengthSolveIterations_hi

- Date: 2026-11-28 21:56
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 25.5 ± 2.7 (23.6..27.4) | 26.9 ± 6.6 (22.3..31.6) | 28.8 ± 8.3 (22.9..34.7) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.1) | 0.1 ± 0.1 (0.0..0.1) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 1.5 ± 0.7 (1.0..2.0) | 2.0 ± 1.4 (1.0..3.0) |
| fragments | 6.0 ± 4.2 (3.0..9.0) | 6.5 ± 6.4 (2.0..11.0) | 2.0 ± 1.4 (1.0..3.0) |
| largest region % of surface | 23.4 ± 4.7 (20.1..26.7) | 24.7 ± 4.2 (21.7..27.6) | 26.0 ± 4.6 (22.7..29.2) |
| largest share of continental % | 91 ± 9 (85..97) | 92 ± 7 (87..97) | 92 ± 11 (84..99) |
| aggregation | 0.62 ± 0.04 (0.59..0.64) | 0.60 ± 0.14 (0.50..0.70) | 0.58 ± 0.20 (0.44..0.73) |
| continental thickness km | 45.3 ± 3.9 (42.5..48.1) | 48.1 ± 6.3 (43.7..52.6) | 46.1 ± 7.8 (40.5..51.6) |
| oceanic thickness km | 8.8 ± 0.3 (8.6..9.1) | 6.8 ± 1.5 (5.8..7.9) | 6.6 ± 1.0 (5.9..7.4) |
| elevation contrast km | 6.57 ± 0.68 (6.09..7.05) | 7.50 ± 1.33 (6.56..8.44) | 7.32 ± 1.24 (6.44..8.20) |
| continental age Myr | 476 ± 4 (473..479) | 876 ± 21 (861..890) | 1310 ± 23 (1294..1326) |
| oceanic age Myr | 247 ± 14 (237..257) | 318 ± 35 (293..343) | 363 ± 76 (309..416) |
| continental speed / velRef | 1.26 ± 0.71 (0.75..1.77) | 0.78 ± 0.60 (0.35..1.21) | 0.63 ± 0.04 (0.60..0.65) |
| |ledger residual| | 1.0E-008 ± 9.6E-009 (3.2E-009..1.7E-008) | 7.0E-009 ± 3.0E-009 (4.9E-009..9.1E-009) | 1.4E-008 ± 6.0E-009 (9.7E-009..1.8E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.006 ± 0.001 (0.005..0.006) | 0.008 ± 0.000 (0.008..0.008) | 0.008 ± 0.002 (0.006..0.009) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.81 | -0.08 | 0.76 | 0.31 | -0.15 | 0.53 | 0.61 | 1.7 | 5.5 | ok | 63 | 24 |
| 2 | 3.42 | 0.03 | 0.72 | 0.34 | -0.07 | 0.69 | 0.73 | 1.1 | 3.0 | ok | 60 | 25 |
| **mean** | 3.12 | -0.03 | 0.74 | 0.33 | -0.11 | 0.61 | 0.67 | 1.4 | 4.2 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.10 (450 Myr) | – |
| 2 | -0.01 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.89 | 0.75 |
| 100 | 0.74 | 0.55 |
| 150 | 0.59 | 0.40 |
| 200 | 0.45 | 0.28 |
| 250 | 0.33 | 0.17 |
| 300 | 0.22 | 0.09 |
| 350 | 0.12 | 0.03 |
| 400 | 0.04 | -0.02 |
| 450 | -0.04 | -0.05 |

## Final region sizes (% of surface, largest first)

- seed 1: 29.2, 2.4, 2.0, 0.6, 0.1, 0.0
- seed 2: 22.7, 0.1
