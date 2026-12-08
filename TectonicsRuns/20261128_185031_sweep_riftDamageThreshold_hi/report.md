# Tectonics batch: sweep_riftDamageThreshold_hi

- Date: 2026-11-28 18:51
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 24.6 ± 4.2 (21.6..27.6) | 25.2 ± 4.9 (21.7..28.6) | 27.4 ± 3.4 (25.0..29.7) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.1 ± 0.1 (0.0..0.2) | 0.2 ± 0.0 (0.1..0.2) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 1.5 ± 0.7 (1.0..2.0) | 2.0 ± 1.4 (1.0..3.0) |
| fragments | 4.0 ± 2.8 (2.0..6.0) | 5.5 ± 3.5 (3.0..8.0) | 2.0 ± 0.0 (2.0..2.0) |
| largest region % of surface | 23.2 ± 4.7 (19.9..26.5) | 23.2 ± 2.7 (21.3..25.1) | 24.4 ± 6.2 (20.1..28.8) |
| largest share of continental % | 94 ± 3 (92..96) | 93 ± 7 (87..98) | 89 ± 12 (80..97) |
| aggregation | 0.62 ± 0.05 (0.59..0.66) | 0.61 ± 0.18 (0.48..0.73) | 0.55 ± 0.08 (0.49..0.61) |
| continental thickness km | 44.6 ± 4.5 (41.4..47.8) | 47.8 ± 5.0 (44.2..51.3) | 43.5 ± 2.7 (41.5..45.4) |
| oceanic thickness km | 9.2 ± 0.9 (8.6..9.9) | 7.2 ± 1.8 (5.9..8.5) | 6.7 ± 0.4 (6.4..7.0) |
| elevation contrast km | 6.43 ± 0.82 (5.86..7.01) | 7.32 ± 1.20 (6.47..8.17) | 6.99 ± 0.36 (6.74..7.25) |
| continental age Myr | 481 ± 3 (479..483) | 905 ± 5 (901..908) | 1313 ± 10 (1306..1321) |
| oceanic age Myr | 262 ± 13 (252..271) | 344 ± 60 (301..386) | 361 ± 28 (342..381) |
| continental speed / velRef | 1.28 ± 0.76 (0.74..1.82) | 0.83 ± 0.50 (0.48..1.18) | 0.53 ± 0.18 (0.40..0.66) |
| |ledger residual| | 6.3E-009 ± 8.4E-009 (4.2E-010..1.2E-008) | 5.4E-009 ± 7.3E-009 (2.3E-010..1.0E-008) | 1.2E-008 ± 7.7E-009 (6.7E-009..1.8E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.006 ± 0.001 (0.005..0.006) | 0.008 ± 0.000 (0.008..0.008) | 0.009 ± 0.000 (0.009..0.009) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 3.04 | -0.16 | 0.74 | 0.25 | -0.24 | 0.56 | 0.62 | 1.6 | 4.9 | ok | 41 | 36 |
| 2 | 3.57 | 0.14 | 0.63 | 0.22 | -0.03 | 0.60 | 0.75 | 2.0 | 3.7 | ok | 40 | 37 |
| **mean** | 3.31 | -0.01 | 0.68 | 0.24 | -0.13 | 0.58 | 0.68 | 1.8 | 4.3 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.09 (450 Myr) | – |
| 2 | -0.15 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.87 | 0.76 |
| 100 | 0.68 | 0.55 |
| 150 | 0.51 | 0.36 |
| 200 | 0.36 | 0.20 |
| 250 | 0.24 | 0.08 |
| 300 | 0.13 | 0.00 |
| 350 | 0.05 | -0.06 |
| 400 | -0.02 | -0.10 |
| 450 | -0.08 | -0.12 |

## Final region sizes (% of surface, largest first)

- seed 1: 28.8, 0.8, 0.0
- seed 2: 20.1, 3.0, 1.4, 0.1, 0.0
