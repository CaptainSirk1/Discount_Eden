# Tectonics batch: sweep_maxStepFraction_lo

- Date: 2026-11-28 21:08
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 0.911 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 25.9 ± 1.0 (25.2..26.7) | 30.1 ± 2.3 (28.4..31.7) | 31.5 ± 3.5 (29.0..33.9) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.2 ± 0.2 (0.0..0.4) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 3.5 ± 0.7 (3.0..4.0) | 2.0 ± 0.0 (2.0..2.0) |
| fragments | 7.5 ± 2.1 (6.0..9.0) | 10.0 ± 1.4 (9.0..11.0) | 3.5 ± 2.1 (2.0..5.0) |
| largest region % of surface | 24.2 ± 1.2 (23.4..25.1) | 16.5 ± 2.4 (14.8..18.2) | 27.5 ± 2.6 (25.7..29.3) |
| largest share of continental % | 93 ± 1 (93..94) | 55 ± 12 (47..64) | 87 ± 2 (86..88) |
| aggregation | 0.62 ± 0.01 (0.61..0.63) | 0.28 ± 0.06 (0.24..0.32) | 0.47 ± 0.03 (0.44..0.49) |
| continental thickness km | 44.6 ± 6.5 (40.0..49.1) | 39.9 ± 2.4 (38.3..41.6) | 39.6 ± 3.3 (37.2..41.9) |
| oceanic thickness km | 8.8 ± 0.4 (8.5..9.1) | 8.2 ± 0.3 (8.0..8.4) | 6.2 ± 0.8 (5.6..6.8) |
| elevation contrast km | 6.66 ± 0.76 (6.12..7.20) | 6.15 ± 0.15 (6.04..6.26) | 6.69 ± 0.61 (6.26..7.12) |
| continental age Myr | 486 ± 2 (484..487) | 911 ± 23 (894..927) | 1307 ± 2 (1305..1308) |
| oceanic age Myr | 295 ± 57 (255..336) | 366 ± 44 (335..397) | 389 ± 54 (351..427) |
| continental speed / velRef | 0.79 ± 0.07 (0.74..0.84) | 0.63 ± 0.29 (0.43..0.84) | 0.19 ± 0.08 (0.14..0.25) |
| |ledger residual| | 5.5E-009 ± 5.3E-009 (1.7E-009..9.2E-009) | 6.8E-009 ± 5.6E-009 (2.9E-009..1.1E-008) | 2.4E-008 ± 4.0E-009 (2.1E-008..2.7E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 10.5 ± 0.7 (10.0..11.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.003 ± 0.000 (0.003..0.003) | 0.004 ± 0.000 (0.004..0.004) | 0.004 ± 0.001 (0.003..0.004) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.58 | 0.11 | 0.77 | 0.35 | -0.07 | 0.49 | 0.64 | 2.3 | 6.3 | ok | 79 | 19 |
| 2 | 2.70 | 0.23 | 0.69 | 0.32 | 0.18 | 0.30 | 0.63 | 3.0 | 9.0 | ok | 79 | 19 |
| **mean** | 2.64 | 0.17 | 0.73 | 0.33 | 0.05 | 0.40 | 0.63 | 2.7 | 7.7 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.07 (450 Myr) | – |
| 2 | -0.23 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.89 | 0.73 |
| 100 | 0.73 | 0.54 |
| 150 | 0.57 | 0.37 |
| 200 | 0.44 | 0.22 |
| 250 | 0.33 | 0.09 |
| 300 | 0.24 | 0.00 |
| 350 | 0.18 | -0.07 |
| 400 | 0.12 | -0.11 |
| 450 | 0.08 | -0.15 |

## Final region sizes (% of surface, largest first)

- seed 1: 29.3, 3.6, 0.5, 0.4
- seed 2: 25.7, 1.9, 0.7, 0.2, 0.1, 0.1, 0.0
