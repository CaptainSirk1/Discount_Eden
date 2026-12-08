# Tectonics batch: sweep_velocityReference_hi

- Date: 2026-11-28 20:39
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 26.5 ± 4.2 (23.5..29.4) | 26.4 ± 2.7 (24.5..28.3) | 26.7 ± 2.6 (24.8..28.5) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.1 ± 0.1 (0.0..0.1) | 0.6 ± 0.4 (0.3..0.9) |
| continents | 1.5 ± 0.7 (1.0..2.0) | 2.0 ± 0.0 (2.0..2.0) | 3.0 ± 0.0 (3.0..3.0) |
| fragments | 4.0 ± 4.2 (1.0..7.0) | 5.5 ± 0.7 (5.0..6.0) | 5.0 ± 2.8 (3.0..7.0) |
| largest region % of surface | 25.3 ± 2.8 (23.3..27.3) | 20.6 ± 6.8 (15.8..25.4) | 18.8 ± 3.2 (16.5..21.1) |
| largest share of continental % | 96 ± 5 (93..99) | 77 ± 18 (65..90) | 70 ± 5 (67..74) |
| aggregation | 0.63 ± 0.16 (0.51..0.74) | 0.41 ± 0.07 (0.36..0.46) | 0.41 ± 0.02 (0.39..0.42) |
| continental thickness km | 43.5 ± 2.5 (41.7..45.3) | 41.0 ± 2.0 (39.6..42.4) | 38.5 ± 0.8 (37.9..39.0) |
| oceanic thickness km | 7.2 ± 0.1 (7.1..7.3) | 7.3 ± 1.2 (6.5..8.1) | 6.4 ± 0.1 (6.3..6.5) |
| elevation contrast km | 6.92 ± 0.21 (6.78..7.07) | 6.50 ± 0.56 (6.10..6.89) | 6.46 ± 0.16 (6.35..6.57) |
| continental age Myr | 483 ± 3 (481..486) | 912 ± 63 (867..957) | 1351 ± 47 (1318..1384) |
| oceanic age Myr | 379 ± 22 (363..394) | 393 ± 127 (303..482) | 440 ± 32 (417..462) |
| continental speed / velRef | 0.23 ± 0.16 (0.12..0.34) | 0.22 ± 0.09 (0.15..0.28) | 0.26 ± 0.05 (0.22..0.29) |
| |ledger residual| | 6.4E-009 ± 1.8E-009 (5.1E-009..7.7E-009) | 1.1E-008 ± 4.8E-009 (8.0E-009..1.5E-008) | 1.1E-008 ± 9.4E-009 (4.4E-009..1.8E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.006 ± 0.001 (0.005..0.006) | 0.007 ± 0.001 (0.007..0.008) | 0.006 ± 0.001 (0.006..0.007) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.47 | 0.15 | 0.82 | 0.50 | 0.08 | 0.46 | 0.52 | 1.9 | 6.2 | ok | 43 | 35 |
| 2 | 3.31 | 0.22 | 0.67 | 0.31 | 0.13 | 0.46 | 0.70 | 2.0 | 6.9 | ok | 41 | 37 |
| **mean** | 2.89 | 0.19 | 0.75 | 0.41 | 0.10 | 0.46 | 0.61 | 2.0 | 6.5 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | 0.18 (450 Myr) | – |
| 2 | -0.18 (400 Myr) | -0.18 (450 Myr) |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.89 | 0.75 |
| 100 | 0.75 | 0.54 |
| 150 | 0.62 | 0.38 |
| 200 | 0.50 | 0.26 |
| 250 | 0.41 | 0.17 |
| 300 | 0.32 | 0.10 |
| 350 | 0.25 | 0.05 |
| 400 | 0.19 | 0.02 |
| 450 | 0.15 | 0.00 |

## Final region sizes (% of surface, largest first)

- seed 1: 21.1, 3.4, 3.1, 0.5, 0.2, 0.0
- seed 2: 16.5, 5.9, 1.3, 0.3, 0.1, 0.1, 0.1, 0.1, 0.0, 0.0
