# Tectonics batch: sweep_barrierStart_hi

- Date: 2026-11-28 17:59
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 26.3 ± 3.5 (23.8..28.7) | 27.5 ± 4.3 (24.4..30.5) | 29.5 ± 2.8 (27.5..31.5) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.1 ± 0.1 (0.0..0.2) | 0.1 ± 0.1 (0.0..0.2) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 1.5 ± 0.7 (1.0..2.0) | 2.0 ± 0.0 (2.0..2.0) |
| fragments | 7.0 ± 1.4 (6.0..8.0) | 6.0 ± 8.5 (0.0..12.0) | 4.5 ± 3.5 (2.0..7.0) |
| largest region % of surface | 24.2 ± 4.9 (20.7..27.6) | 24.7 ± 0.8 (24.2..25.3) | 24.6 ± 4.3 (21.5..27.6) |
| largest share of continental % | 92 ± 6 (87..96) | 91 ± 11 (83..99) | 83 ± 7 (78..88) |
| aggregation | 0.60 ± 0.04 (0.57..0.63) | 0.56 ± 0.19 (0.42..0.69) | 0.50 ± 0.12 (0.42..0.59) |
| continental thickness km | 43.8 ± 2.2 (42.3..45.4) | 45.4 ± 3.6 (42.9..47.9) | 41.9 ± 1.7 (40.7..43.2) |
| oceanic thickness km | 9.1 ± 0.3 (8.9..9.2) | 7.2 ± 1.5 (6.1..8.2) | 7.5 ± 0.6 (7.1..7.9) |
| elevation contrast km | 6.38 ± 0.49 (6.04..6.73) | 7.10 ± 0.95 (6.43..7.77) | 6.57 ± 0.38 (6.30..6.83) |
| continental age Myr | 470 ± 13 (461..480) | 857 ± 20 (843..871) | 1276 ± 12 (1267..1284) |
| oceanic age Myr | 248 ± 22 (232..263) | 327 ± 46 (294..360) | 309 ± 67 (261..356) |
| continental speed / velRef | 1.15 ± 0.92 (0.50..1.80) | 0.44 ± 0.34 (0.20..0.68) | 0.45 ± 0.07 (0.40..0.50) |
| |ledger residual| | 1.2E-008 ± 1.6E-009 (1.1E-008..1.3E-008) | 8.7E-009 ± 6.2E-009 (4.3E-009..1.3E-008) | 1.0E-008 ± 7.5E-009 (5.1E-009..1.6E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.006 ± 0.001 (0.005..0.006) | 0.007 ± 0.000 (0.007..0.007) | 0.007 ± 0.001 (0.007..0.008) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.78 | 0.09 | 0.76 | 0.36 | 0.02 | 0.45 | 0.56 | 2.2 | 10.3 | ok | 45 | 34 |
| 2 | 3.18 | 0.11 | 0.74 | 0.40 | 0.03 | 0.64 | 0.72 | 1.3 | 2.7 | ok | 40 | 37 |
| **mean** | 2.98 | 0.10 | 0.75 | 0.38 | 0.03 | 0.54 | 0.64 | 1.7 | 6.5 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.05 (400 Myr) | -0.03 (450 Myr) |
| 2 | -0.02 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.90 | 0.73 |
| 100 | 0.75 | 0.54 |
| 150 | 0.61 | 0.39 |
| 200 | 0.48 | 0.26 |
| 250 | 0.38 | 0.15 |
| 300 | 0.29 | 0.07 |
| 350 | 0.22 | 0.01 |
| 400 | 0.16 | -0.02 |
| 450 | 0.09 | -0.03 |

## Final region sizes (% of surface, largest first)

- seed 1: 27.6, 2.1, 0.4, 0.2, 0.1, 0.1, 0.1, 0.0, 0.0
- seed 2: 21.5, 4.7, 0.8, 0.1
