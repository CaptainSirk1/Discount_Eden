# Tectonics batch: sweep_transformDominance_hi

- Date: 2026-11-28 20:47
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 25.8 ± 2.1 (24.3..27.3) | 26.4 ± 6.6 (21.8..31.1) | 28.4 ± 1.4 (27.4..29.4) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.5 ± 0.2 (0.3..0.6) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 1.0 ± 0.0 (1.0..1.0) | 1.5 ± 0.7 (1.0..2.0) |
| fragments | 8.5 ± 6.4 (4.0..13.0) | 7.5 ± 3.5 (5.0..10.0) | 4.0 ± 1.4 (3.0..5.0) |
| largest region % of surface | 23.5 ± 3.8 (20.9..26.2) | 25.1 ± 5.8 (21.0..29.3) | 25.6 ± 4.0 (22.7..28.4) |
| largest share of continental % | 91 ± 7 (86..96) | 95 ± 2 (94..97) | 90 ± 10 (83..97) |
| aggregation | 0.60 ± 0.02 (0.59..0.62) | 0.61 ± 0.15 (0.51..0.72) | 0.52 ± 0.11 (0.44..0.60) |
| continental thickness km | 44.8 ± 4.5 (41.7..48.0) | 47.8 ± 7.3 (42.7..53.0) | 45.1 ± 2.7 (43.2..47.0) |
| oceanic thickness km | 8.9 ± 0.3 (8.8..9.1) | 7.2 ± 1.6 (6.1..8.4) | 6.3 ± 0.5 (5.9..6.6) |
| elevation contrast km | 6.47 ± 0.71 (5.97..6.97) | 7.31 ± 1.33 (6.37..8.25) | 7.29 ± 0.47 (6.95..7.62) |
| continental age Myr | 475 ± 5 (471..478) | 882 ± 31 (860..904) | 1253 ± 70 (1204..1303) |
| oceanic age Myr | 243 ± 11 (235..251) | 322 ± 90 (258..386) | 375 ± 196 (236..513) |
| continental speed / velRef | 1.28 ± 0.71 (0.78..1.78) | 0.87 ± 0.23 (0.71..1.04) | 0.49 ± 0.23 (0.33..0.66) |
| |ledger residual| | 4.5E-009 ± 9.3E-010 (3.8E-009..5.1E-009) | 1.4E-008 ± 3.0E-009 (1.2E-008..1.6E-008) | 1.0E-008 ± 3.4E-009 (7.6E-009..1.2E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.006 ± 0.001 (0.005..0.006) | 0.007 ± 0.000 (0.006..0.007) | 0.008 ± 0.001 (0.007..0.009) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.58 | 0.10 | 0.80 | 0.42 | 0.04 | 0.58 | 0.63 | 1.4 | 5.3 | ok | 41 | 37 |
| 2 | 3.63 | 0.06 | 0.64 | 0.20 | -0.05 | 0.53 | 0.72 | 1.7 | 4.7 | ok | 40 | 38 |
| **mean** | 3.11 | 0.08 | 0.72 | 0.31 | -0.01 | 0.55 | 0.68 | 1.6 | 5.0 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.01 (400 Myr) | 0.04 (450 Myr) |
| 2 | -0.20 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.89 | 0.77 |
| 100 | 0.72 | 0.59 |
| 150 | 0.56 | 0.43 |
| 200 | 0.43 | 0.29 |
| 250 | 0.31 | 0.16 |
| 300 | 0.22 | 0.05 |
| 350 | 0.15 | -0.03 |
| 400 | 0.09 | -0.08 |
| 450 | 0.04 | -0.08 |

## Final region sizes (% of surface, largest first)

- seed 1: 28.4, 0.5, 0.2, 0.1, 0.0, 0.0
- seed 2: 22.7, 3.5, 0.4, 0.2, 0.1
