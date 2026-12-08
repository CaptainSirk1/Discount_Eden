# Tectonics batch: sweep_surfaceCooling_hi

- Date: 2026-11-28 19:55
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 27.3 ± 0.7 (26.8..27.8) | 31.4 ± 2.8 (29.4..33.4) | 31.8 ± 1.9 (30.4..33.2) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.1) | 0.0 ± 0.1 (0.0..0.1) |
| continents | 2.5 ± 0.7 (2.0..3.0) | 3.0 ± 1.4 (2.0..4.0) | 3.5 ± 0.7 (3.0..4.0) |
| fragments | 5.5 ± 4.9 (2.0..9.0) | 9.0 ± 5.7 (5.0..13.0) | 5.0 ± 1.4 (4.0..6.0) |
| largest region % of surface | 20.0 ± 3.7 (17.4..22.6) | 23.4 ± 3.3 (21.0..25.8) | 23.8 ± 1.2 (22.9..24.6) |
| largest share of continental % | 73 ± 12 (65..81) | 75 ± 17 (63..88) | 75 ± 8 (69..81) |
| aggregation | 0.48 ± 0.04 (0.45..0.51) | 0.47 ± 0.18 (0.34..0.60) | 0.42 ± 0.04 (0.39..0.46) |
| continental thickness km | 40.0 ± 3.5 (37.5..42.5) | 39.9 ± 3.5 (37.4..42.4) | 39.3 ± 1.4 (38.3..40.2) |
| oceanic thickness km | 10.3 ± 0.4 (10.0..10.5) | 7.9 ± 1.3 (7.0..8.9) | 7.9 ± 0.2 (7.7..8.0) |
| elevation contrast km | 5.65 ± 0.73 (5.13..6.17) | 6.09 ± 0.93 (5.43..6.75) | 6.18 ± 0.22 (6.02..6.33) |
| continental age Myr | 473 ± 12 (465..482) | 893 ± 38 (866..920) | 1297 ± 27 (1278..1316) |
| oceanic age Myr | 285 ± 38 (258..312) | 264 ± 39 (237..291) | 297 ± 42 (267..326) |
| continental speed / velRef | 0.93 ± 0.93 (0.27..1.58) | 0.94 ± 0.11 (0.86..1.02) | 0.56 ± 0.27 (0.36..0.75) |
| |ledger residual| | 5.1E-009 ± 7.1E-009 (8.8E-012..1.0E-008) | 9.8E-009 ± 7.4E-009 (4.6E-009..1.5E-008) | 1.1E-008 ± 6.0E-009 (6.6E-009..1.5E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.007 ± 0.000 (0.007..0.007) | 0.009 ± 0.001 (0.008..0.010) | 0.006 ± 0.002 (0.005..0.008) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.90 | -0.11 | 0.62 | 0.14 | -0.19 | 0.39 | 0.48 | 3.4 | 9.2 | ok | 41 | 37 |
| 2 | 2.73 | 0.29 | 0.73 | 0.44 | 0.25 | 0.55 | 0.66 | 1.9 | 5.3 | ok | 40 | 37 |
| **mean** | 2.81 | 0.09 | 0.67 | 0.29 | 0.03 | 0.47 | 0.57 | 2.6 | 7.2 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.20 (450 Myr) | – |
| 2 | -0.12 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.86 | 0.72 |
| 100 | 0.67 | 0.50 |
| 150 | 0.52 | 0.34 |
| 200 | 0.39 | 0.22 |
| 250 | 0.29 | 0.11 |
| 300 | 0.21 | 0.02 |
| 350 | 0.15 | -0.05 |
| 400 | 0.09 | -0.12 |
| 450 | 0.06 | -0.16 |

## Final region sizes (% of surface, largest first)

- seed 1: 22.9, 3.7, 3.4, 1.8, 0.2, 0.2, 0.1, 0.1, 0.1, 0.0
- seed 2: 24.6, 2.6, 1.3, 0.6, 0.4, 0.1, 0.0
