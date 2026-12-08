# Tectonics batch: sweep_maxStepFraction_hi

- Date: 2026-11-28 21:09
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 3.645 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 26.2 ± 1.9 (24.9..27.5) | 29.6 ± 0.9 (29.0..30.2) | 31.0 ± 0.8 (30.4..31.5) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.1) | 0.1 ± 0.1 (0.0..0.2) |
| continents | 1.5 ± 0.7 (1.0..2.0) | 1.5 ± 0.7 (1.0..2.0) | 4.0 ± 0.0 (4.0..4.0) |
| fragments | 5.5 ± 0.7 (5.0..6.0) | 5.0 ± 4.2 (2.0..8.0) | 2.5 ± 3.5 (0.0..5.0) |
| largest region % of surface | 22.9 ± 4.6 (19.7..26.1) | 27.4 ± 1.6 (26.2..28.6) | 19.0 ± 6.8 (14.2..23.8) |
| largest share of continental % | 87 ± 11 (79..95) | 93 ± 8 (87..99) | 61 ± 21 (47..76) |
| aggregation | 0.59 ± 0.00 (0.59..0.59) | 0.55 ± 0.15 (0.45..0.65) | 0.40 ± 0.12 (0.32..0.48) |
| continental thickness km | 43.6 ± 6.0 (39.4..47.8) | 42.8 ± 1.8 (41.5..44.0) | 42.1 ± 4.9 (38.6..45.5) |
| oceanic thickness km | 8.9 ± 0.6 (8.5..9.4) | 7.4 ± 1.3 (6.5..8.4) | 7.4 ± 0.0 (7.4..7.4) |
| elevation contrast km | 6.47 ± 0.81 (5.89..7.04) | 6.54 ± 0.20 (6.40..6.68) | 6.65 ± 0.59 (6.23..7.06) |
| continental age Myr | 496 ± 1 (495..496) | 899 ± 18 (886..912) | 1274 ± 2 (1272..1276) |
| oceanic age Myr | 288 ± 32 (266..310) | 279 ± 73 (227..331) | 271 ± 26 (252..289) |
| continental speed / velRef | 1.05 ± 0.42 (0.75..1.34) | 0.89 ± 0.41 (0.60..1.18) | 0.72 ± 0.32 (0.49..0.95) |
| |ledger residual| | 1.5E-009 ± 3.7E-010 (1.2E-009..1.8E-009) | 5.2E-009 ± 3.5E-009 (2.7E-009..7.6E-009) | 5.2E-009 ± 2.5E-009 (3.5E-009..6.9E-009) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.0 ± 0.0 (11.0..11.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.009 ± 0.001 (0.008..0.010) | 0.017 ± 0.002 (0.015..0.018) | 0.014 ± 0.003 (0.012..0.015) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 21 ± 1 (20..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 3.06 | -0.04 | 0.68 | 0.20 | -0.16 | 0.51 | 0.62 | 2.3 | 5.2 | ok | 22 | 70 |
| 2 | 3.48 | 0.04 | 0.52 | 0.09 | -0.12 | 0.46 | 0.65 | 2.8 | 5.1 | ok | 20 | 76 |
| **mean** | 3.27 | 0.00 | 0.60 | 0.14 | -0.14 | 0.49 | 0.64 | 2.5 | 5.2 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.10 (450 Myr) | – |
| 2 | -0.17 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.83 | 0.75 |
| 100 | 0.60 | 0.58 |
| 150 | 0.40 | 0.42 |
| 200 | 0.25 | 0.27 |
| 250 | 0.14 | 0.17 |
| 300 | 0.06 | 0.07 |
| 350 | 0.00 | -0.01 |
| 400 | -0.06 | -0.08 |
| 450 | -0.11 | -0.13 |

## Final region sizes (% of surface, largest first)

- seed 1: 23.8, 3.4, 2.1, 1.9
- seed 2: 14.2, 5.8, 4.4, 4.1, 0.4, 0.2, 0.2, 0.1, 0.1
