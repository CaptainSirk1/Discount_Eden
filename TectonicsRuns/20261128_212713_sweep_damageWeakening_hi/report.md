# Tectonics batch: sweep_damageWeakening_hi

- Date: 2026-11-28 21:28
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 25.8 ± 1.3 (24.9..26.7) | 27.1 ± 6.6 (22.4..31.8) | 27.8 ± 2.2 (26.3..29.4) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| continents | 1.5 ± 0.7 (1.0..2.0) | 1.5 ± 0.7 (1.0..2.0) | 2.0 ± 0.0 (2.0..2.0) |
| fragments | 7.0 ± 7.1 (2.0..12.0) | 4.0 ± 1.4 (3.0..5.0) | 5.5 ± 6.4 (1.0..10.0) |
| largest region % of surface | 21.9 ± 5.2 (18.2..25.5) | 24.5 ± 3.8 (21.8..27.2) | 18.8 ± 10.1 (11.7..26.0) |
| largest share of continental % | 84 ± 16 (73..95) | 91 ± 8 (86..97) | 66 ± 31 (44..88) |
| aggregation | 0.53 ± 0.08 (0.48..0.59) | 0.62 ± 0.18 (0.49..0.75) | 0.43 ± 0.21 (0.28..0.57) |
| continental thickness km | 42.6 ± 8.9 (36.3..48.9) | 46.5 ± 4.6 (43.3..49.8) | 43.4 ± 2.7 (41.5..45.3) |
| oceanic thickness km | 9.5 ± 1.0 (8.8..10.2) | 7.0 ± 1.2 (6.1..7.8) | 7.5 ± 0.8 (6.9..8.1) |
| elevation contrast km | 6.13 ± 1.32 (5.19..7.06) | 7.21 ± 1.06 (6.45..7.96) | 6.72 ± 0.71 (6.21..7.22) |
| continental age Myr | 477 ± 1 (476..478) | 866 ± 20 (852..880) | 1264 ± 72 (1213..1314) |
| oceanic age Myr | 256 ± 16 (245..268) | 285 ± 42 (255..315) | 243 ± 93 (178..309) |
| continental speed / velRef | 1.18 ± 0.57 (0.78..1.58) | 0.82 ± 0.67 (0.35..1.29) | 0.79 ± 0.31 (0.57..1.01) |
| |ledger residual| | 8.7E-009 ± 7.6E-009 (3.3E-009..1.4E-008) | 7.5E-009 ± 5.0E-009 (4.0E-009..1.1E-008) | 7.9E-009 ± 8.9E-009 (1.6E-009..1.4E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.005 ± 0.000 (0.005..0.005) | 0.008 ± 0.001 (0.007..0.009) | 0.007 ± 0.001 (0.006..0.008) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.98 | -0.10 | 0.72 | 0.22 | -0.17 | 0.57 | 0.62 | 1.9 | 3.2 | ok | 41 | 36 |
| 2 | 3.50 | 0.24 | 0.57 | 0.30 | 0.04 | 0.53 | 0.75 | 1.8 | 9.1 | ok | 41 | 37 |
| **mean** | 3.24 | 0.07 | 0.64 | 0.26 | -0.06 | 0.55 | 0.68 | 1.9 | 6.2 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.02 (450 Myr) | – |
| 2 | -0.18 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.84 | 0.75 |
| 100 | 0.64 | 0.58 |
| 150 | 0.49 | 0.43 |
| 200 | 0.36 | 0.30 |
| 250 | 0.26 | 0.19 |
| 300 | 0.18 | 0.09 |
| 350 | 0.11 | 0.01 |
| 400 | 0.04 | -0.06 |
| 450 | -0.01 | -0.10 |

## Final region sizes (% of surface, largest first)

- seed 1: 26.0, 3.0, 0.1
- seed 2: 11.7, 11.3, 0.6, 0.3, 0.2, 0.2, 0.1, 0.1, 0.1, 0.1, 0.1, 0.1
