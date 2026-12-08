# Tectonics batch: sweep_barrierAgeFactor_hi

- Date: 2026-11-28 18:05
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 25.6 ± 2.6 (23.8..27.4) | 25.6 ± 4.3 (22.5..28.6) | 27.0 ± 4.0 (24.2..29.8) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 1.5 ± 0.7 (1.0..2.0) | 1.5 ± 0.7 (1.0..2.0) |
| fragments | 7.5 ± 3.5 (5.0..10.0) | 7.5 ± 6.4 (3.0..12.0) | 2.0 ± 1.4 (1.0..3.0) |
| largest region % of surface | 23.5 ± 4.1 (20.6..26.4) | 23.2 ± 2.2 (21.6..24.7) | 25.5 ± 3.4 (23.1..27.9) |
| largest share of continental % | 91 ± 7 (87..96) | 91 ± 7 (86..96) | 94 ± 1 (93..95) |
| aggregation | 0.61 ± 0.03 (0.59..0.63) | 0.60 ± 0.13 (0.51..0.69) | 0.63 ± 0.06 (0.59..0.68) |
| continental thickness km | 44.8 ± 4.1 (41.9..47.7) | 48.0 ± 3.6 (45.5..50.6) | 48.7 ± 0.1 (48.6..48.8) |
| oceanic thickness km | 8.9 ± 0.4 (8.6..9.2) | 7.2 ± 1.8 (6.0..8.5) | 6.0 ± 0.3 (5.8..6.2) |
| elevation contrast km | 6.50 ± 0.71 (6.00..7.00) | 7.38 ± 1.11 (6.60..8.17) | 7.82 ± 0.12 (7.73..7.91) |
| continental age Myr | 474 ± 7 (469..478) | 874 ± 24 (857..891) | 1235 ± 19 (1221..1249) |
| oceanic age Myr | 248 ± 13 (239..257) | 328 ± 42 (299..358) | 259 ± 78 (204..314) |
| continental speed / velRef | 1.28 ± 0.74 (0.75..1.80) | 0.76 ± 0.67 (0.29..1.23) | 0.41 ± 0.40 (0.12..0.69) |
| |ledger residual| | 1.9E-009 ± 2.2E-009 (3.7E-010..3.4E-009) | 6.3E-009 ± 6.4E-010 (5.9E-009..6.8E-009) | 2.9E-009 ± 3.2E-009 (6.8E-010..5.2E-009) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.006 ± 0.001 (0.005..0.006) | 0.007 ± 0.000 (0.007..0.007) | 0.007 ± 0.001 (0.007..0.008) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 3.17 | -0.23 | 0.74 | 0.23 | -0.30 | 0.57 | 0.63 | 1.6 | 5.2 | ok | 41 | 36 |
| 2 | 3.65 | 0.05 | 0.66 | 0.27 | -0.05 | 0.62 | 0.70 | 1.4 | 4.3 | ok | 40 | 38 |
| **mean** | 3.41 | -0.09 | 0.70 | 0.25 | -0.18 | 0.59 | 0.66 | 1.5 | 4.7 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | 0.04 (450 Myr) | – |
| 2 | -0.14 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.88 | 0.74 |
| 100 | 0.70 | 0.55 |
| 150 | 0.52 | 0.39 |
| 200 | 0.37 | 0.27 |
| 250 | 0.25 | 0.18 |
| 300 | 0.13 | 0.10 |
| 350 | 0.03 | 0.04 |
| 400 | -0.06 | -0.01 |
| 450 | -0.12 | -0.05 |

## Final region sizes (% of surface, largest first)

- seed 1: 27.9, 1.7, 0.1, 0.1, 0.0
- seed 2: 23.1, 0.9
