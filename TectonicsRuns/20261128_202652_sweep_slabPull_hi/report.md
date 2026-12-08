# Tectonics batch: sweep_slabPull_hi

- Date: 2026-11-28 20:28
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 26.0 ± 1.3 (25.1..27.0) | 29.5 ± 3.1 (27.3..31.7) | 29.3 ± 5.2 (25.6..33.0) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.2 ± 0.3 (0.0..0.5) | 0.2 ± 0.0 (0.2..0.2) |
| continents | 1.5 ± 0.7 (1.0..2.0) | 2.0 ± 0.0 (2.0..2.0) | 2.0 ± 0.0 (2.0..2.0) |
| fragments | 4.5 ± 0.7 (4.0..5.0) | 5.0 ± 0.0 (5.0..5.0) | 3.0 ± 0.0 (3.0..3.0) |
| largest region % of surface | 23.1 ± 3.9 (20.4..25.9) | 23.4 ± 5.6 (19.4..27.4) | 26.6 ± 4.5 (23.4..29.8) |
| largest share of continental % | 89 ± 10 (81..96) | 79 ± 11 (71..86) | 91 ± 1 (90..91) |
| aggregation | 0.61 ± 0.03 (0.59..0.63) | 0.49 ± 0.03 (0.47..0.52) | 0.57 ± 0.08 (0.52..0.62) |
| continental thickness km | 44.6 ± 6.3 (40.2..49.1) | 43.5 ± 1.5 (42.4..44.6) | 46.7 ± 1.1 (45.9..47.5) |
| oceanic thickness km | 9.1 ± 0.1 (9.0..9.1) | 7.9 ± 0.5 (7.5..8.2) | 6.9 ± 0.1 (6.9..7.0) |
| elevation contrast km | 6.49 ± 0.65 (6.03..6.95) | 6.54 ± 0.14 (6.44..6.64) | 7.15 ± 0.10 (7.08..7.23) |
| continental age Myr | 473 ± 0 (473..473) | 851 ± 10 (844..858) | 1223 ± 24 (1206..1240) |
| oceanic age Myr | 240 ± 42 (210..270) | 248 ± 24 (231..265) | 198 ± 41 (169..227) |
| continental speed / velRef | 0.86 ± 0.15 (0.75..0.97) | 0.73 ± 0.65 (0.27..1.19) | 0.91 ± 0.01 (0.90..0.91) |
| |ledger residual| | 9.3E-009 ± 3.8E-010 (9.0E-009..9.5E-009) | 3.4E-009 ± 6.1E-010 (2.9E-009..3.8E-009) | 1.0E-008 ± 4.6E-009 (7.1E-009..1.4E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.005 ± 0.001 (0.005..0.006) | 0.007 ± 0.001 (0.007..0.008) | 0.007 ± 0.001 (0.006..0.008) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 3.06 | -0.23 | 0.70 | 0.19 | -0.29 | 0.53 | 0.62 | 1.8 | 5.0 | ok | 42 | 36 |
| 2 | 2.97 | 0.29 | 0.59 | 0.12 | -0.06 | 0.41 | 0.62 | 2.4 | 5.7 | ok | 40 | 37 |
| **mean** | 3.01 | 0.03 | 0.64 | 0.15 | -0.17 | 0.47 | 0.62 | 2.1 | 5.4 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.04 (450 Myr) | – |
| 2 | -0.28 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.85 | 0.75 |
| 100 | 0.64 | 0.56 |
| 150 | 0.46 | 0.42 |
| 200 | 0.29 | 0.29 |
| 250 | 0.15 | 0.18 |
| 300 | 0.05 | 0.07 |
| 350 | -0.04 | -0.02 |
| 400 | -0.10 | -0.09 |
| 450 | -0.15 | -0.16 |

## Final region sizes (% of surface, largest first)

- seed 1: 29.8, 2.8, 0.1, 0.1, 0.1
- seed 2: 23.4, 1.3, 0.1, 0.1, 0.1
