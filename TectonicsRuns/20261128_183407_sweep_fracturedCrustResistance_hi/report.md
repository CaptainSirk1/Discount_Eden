# Tectonics batch: sweep_fracturedCrustResistance_hi

- Date: 2026-11-28 18:35
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 26.0 ± 0.6 (25.6..26.4) | 27.0 ± 4.6 (23.8..30.3) | 27.2 ± 0.8 (26.6..27.7) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| continents | 1.5 ± 0.7 (1.0..2.0) | 1.5 ± 0.7 (1.0..2.0) | 3.0 ± 0.0 (3.0..3.0) |
| fragments | 6.5 ± 4.9 (3.0..10.0) | 6.5 ± 3.5 (4.0..9.0) | 4.5 ± 3.5 (2.0..7.0) |
| largest region % of surface | 22.8 ± 4.5 (19.6..25.9) | 24.3 ± 2.0 (22.9..25.7) | 18.8 ± 6.9 (13.9..23.7) |
| largest share of continental % | 88 ± 15 (77..98) | 91 ± 8 (85..96) | 70 ± 27 (50..89) |
| aggregation | 0.58 ± 0.05 (0.54..0.61) | 0.58 ± 0.20 (0.44..0.72) | 0.46 ± 0.27 (0.26..0.65) |
| continental thickness km | 42.8 ± 9.2 (36.3..49.4) | 44.7 ± 3.3 (42.3..47.0) | 42.7 ± 6.9 (37.8..47.6) |
| oceanic thickness km | 8.7 ± 1.1 (7.9..9.5) | 7.0 ± 1.9 (5.7..8.3) | 6.6 ± 0.5 (6.2..7.0) |
| elevation contrast km | 6.42 ± 1.37 (5.45..7.39) | 7.01 ± 1.07 (6.25..7.77) | 6.95 ± 0.93 (6.29..7.60) |
| continental age Myr | 481 ± 1 (480..482) | 886 ± 31 (864..908) | 1297 ± 40 (1268..1325) |
| oceanic age Myr | 299 ± 9 (293..306) | 326 ± 30 (305..347) | 390 ± 61 (347..433) |
| continental speed / velRef | 1.14 ± 0.54 (0.76..1.52) | 0.79 ± 0.81 (0.22..1.36) | 0.49 ± 0.08 (0.43..0.55) |
| |ledger residual| | 5.4E-009 ± 1.1E-009 (4.6E-009..6.1E-009) | 2.0E-008 ± 1.8E-009 (1.9E-008..2.1E-008) | 2.3E-008 ± 1.0E-008 (1.6E-008..3.0E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.005 ± 0.000 (0.005..0.005) | 0.007 ± 0.001 (0.007..0.008) | 0.008 ± 0.001 (0.007..0.008) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.94 | 0.03 | 0.74 | 0.32 | -0.04 | 0.58 | 0.65 | 2.0 | 5.1 | ok | 41 | 37 |
| 2 | 3.44 | 0.22 | 0.59 | 0.22 | -0.05 | 0.48 | 0.72 | 2.2 | 8.7 | ok | 40 | 38 |
| **mean** | 3.19 | 0.12 | 0.66 | 0.27 | -0.04 | 0.53 | 0.69 | 2.1 | 6.9 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.10 (450 Myr) | – |
| 2 | -0.20 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.86 | 0.73 |
| 100 | 0.66 | 0.53 |
| 150 | 0.50 | 0.35 |
| 200 | 0.37 | 0.21 |
| 250 | 0.27 | 0.09 |
| 300 | 0.19 | -0.01 |
| 350 | 0.12 | -0.06 |
| 400 | 0.06 | -0.12 |
| 450 | 0.01 | -0.15 |

## Final region sizes (% of surface, largest first)

- seed 1: 23.7, 1.5, 1.0, 0.1, 0.1
- seed 2: 13.9, 6.8, 5.9, 0.1, 0.1, 0.1, 0.1, 0.1, 0.1, 0.1
