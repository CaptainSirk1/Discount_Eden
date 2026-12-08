# Tectonics batch: sweep_oceanicCoherenceFactor_hi

- Date: 2026-11-28 21:23
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 25.6 ± 1.8 (24.4..26.9) | 27.5 ± 2.3 (25.8..29.1) | 28.5 ± 2.6 (26.6..30.3) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.1 ± 0.0 (0.0..0.1) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 1.5 ± 0.7 (1.0..2.0) | 3.0 ± 1.4 (2.0..4.0) |
| fragments | 2.0 ± 1.4 (1.0..3.0) | 8.0 ± 9.9 (1.0..15.0) | 4.5 ± 3.5 (2.0..7.0) |
| largest region % of surface | 25.1 ± 1.8 (23.8..26.4) | 22.9 ± 3.3 (20.6..25.3) | 23.4 ± 2.8 (21.4..25.4) |
| largest share of continental % | 98 ± 0 (98..98) | 84 ± 19 (71..98) | 82 ± 2 (80..84) |
| aggregation | 0.67 ± 0.06 (0.62..0.71) | 0.54 ± 0.21 (0.40..0.69) | 0.55 ± 0.04 (0.52..0.57) |
| continental thickness km | 44.8 ± 5.4 (41.0..48.7) | 42.8 ± 1.9 (41.5..44.1) | 42.1 ± 0.6 (41.6..42.5) |
| oceanic thickness km | 8.0 ± 0.2 (7.8..8.1) | 7.3 ± 2.3 (5.6..8.9) | 6.3 ± 0.2 (6.1..6.4) |
| elevation contrast km | 6.95 ± 0.58 (6.54..7.36) | 6.72 ± 0.88 (6.09..7.34) | 6.96 ± 0.18 (6.83..7.09) |
| continental age Myr | 481 ± 1 (480..482) | 899 ± 34 (875..923) | 1341 ± 0 (1341..1342) |
| oceanic age Myr | 337 ± 24 (320..354) | 347 ± 95 (279..414) | 422 ± 106 (347..496) |
| continental speed / velRef | 0.89 ± 0.21 (0.74..1.04) | 0.82 ± 0.57 (0.42..1.22) | 0.56 ± 0.40 (0.28..0.85) |
| |ledger residual| | 1.3E-008 ± 6.6E-009 (8.7E-009..1.8E-008) | 1.4E-008 ± 1.6E-008 (2.9E-009..2.5E-008) | 9.2E-009 ± 3.6E-009 (6.6E-009..1.2E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.006 ± 0.001 (0.005..0.006) | 0.008 ± 0.001 (0.007..0.008) | 0.008 ± 0.001 (0.007..0.008) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 3.03 | -0.09 | 0.73 | 0.29 | -0.18 | 0.52 | 0.66 | 1.9 | 6.7 | ok | 40 | 38 |
| 2 | 3.50 | 0.20 | 0.66 | 0.38 | 0.16 | 0.59 | 0.70 | 2.2 | 3.0 | ok | 39 | 38 |
| **mean** | 3.26 | 0.06 | 0.69 | 0.33 | -0.01 | 0.55 | 0.68 | 2.1 | 4.9 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.03 (450 Myr) | – |
| 2 | -0.06 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.87 | 0.77 |
| 100 | 0.69 | 0.58 |
| 150 | 0.55 | 0.41 |
| 200 | 0.43 | 0.29 |
| 250 | 0.33 | 0.20 |
| 300 | 0.25 | 0.12 |
| 350 | 0.17 | 0.04 |
| 400 | 0.10 | -0.02 |
| 450 | 0.04 | -0.04 |

## Final region sizes (% of surface, largest first)

- seed 1: 25.4, 2.8, 0.7, 0.4, 0.3, 0.1, 0.1, 0.1, 0.1
- seed 2: 21.4, 1.6, 1.5, 1.1, 0.2, 0.1
