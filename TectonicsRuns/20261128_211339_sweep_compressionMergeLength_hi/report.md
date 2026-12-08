# Tectonics batch: sweep_compressionMergeLength_hi

- Date: 2026-11-28 21:14
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 26.8 ± 3.9 (24.0..29.6) | 28.4 ± 9.3 (21.9..35.0) | 31.2 ± 6.2 (26.7..35.6) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.1) | 0.0 ± 0.0 (0.0..0.0) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 2.5 ± 2.1 (1.0..4.0) | 3.0 ± 1.4 (2.0..4.0) |
| fragments | 6.0 ± 5.7 (2.0..10.0) | 3.0 ± 1.4 (2.0..4.0) | 1.0 ± 1.4 (0.0..2.0) |
| largest region % of surface | 25.0 ± 5.7 (21.0..29.0) | 18.6 ± 3.9 (15.8..21.4) | 13.8 ± 6.8 (9.0..18.6) |
| largest share of continental % | 93 ± 8 (87..98) | 71 ± 37 (45..98) | 43 ± 13 (34..52) |
| aggregation | 0.55 ± 0.12 (0.47..0.63) | 0.43 ± 0.42 (0.13..0.72) | 0.26 ± 0.04 (0.23..0.29) |
| continental thickness km | 43.4 ± 1.2 (42.6..44.2) | 46.2 ± 10.1 (39.0..53.4) | 41.4 ± 3.8 (38.7..44.1) |
| oceanic thickness km | 8.7 ± 0.6 (8.3..9.2) | 6.7 ± 0.7 (6.2..7.2) | 6.5 ± 0.5 (6.2..6.9) |
| elevation contrast km | 6.42 ± 0.51 (6.06..6.78) | 7.24 ± 1.44 (6.23..8.26) | 6.80 ± 0.32 (6.57..7.02) |
| continental age Myr | 468 ± 16 (457..479) | 887 ± 65 (841..932) | 1281 ± 127 (1191..1371) |
| oceanic age Myr | 266 ± 47 (233..299) | 309 ± 90 (246..373) | 356 ± 101 (284..427) |
| continental speed / velRef | 0.99 ± 1.17 (0.16..1.82) | 0.67 ± 0.00 (0.67..0.67) | 0.47 ± 0.15 (0.36..0.58) |
| |ledger residual| | 3.6E-009 ± 3.8E-009 (9.2E-010..6.3E-009) | 1.7E-009 ± 4.0E-010 (1.5E-009..2.0E-009) | 8.2E-009 ± 1.1E-008 (6.6E-010..1.6E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.006 ± 0.000 (0.006..0.006) | 0.007 ± 0.001 (0.006..0.008) | 0.009 ± 0.000 (0.009..0.009) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.29 | 0.10 | 0.81 | 0.46 | 0.01 | 0.25 | 0.47 | 1.7 | 3.0 | ok | 40 | 37 |
| 2 | 3.36 | 0.17 | 0.65 | 0.26 | 0.03 | 0.53 | 0.72 | 2.0 | 4.1 | ok | 40 | 38 |
| **mean** | 2.82 | 0.13 | 0.73 | 0.36 | 0.02 | 0.39 | 0.59 | 1.9 | 3.6 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.03 (450 Myr) | – |
| 2 | -0.15 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.89 | 0.74 |
| 100 | 0.73 | 0.56 |
| 150 | 0.58 | 0.42 |
| 200 | 0.46 | 0.29 |
| 250 | 0.36 | 0.18 |
| 300 | 0.27 | 0.10 |
| 350 | 0.20 | 0.03 |
| 400 | 0.14 | -0.04 |
| 450 | 0.08 | -0.09 |

## Final region sizes (% of surface, largest first)

- seed 1: 18.6, 16.8
- seed 2: 9.0, 8.0, 5.7, 2.9, 0.3, 0.1
