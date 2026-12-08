# Tectonics batch: sweep_transformDominance_lo

- Date: 2026-11-28 20:45
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 25.5 ± 2.5 (23.7..27.3) | 26.0 ± 6.0 (21.7..30.2) | 28.8 ± 2.8 (26.9..30.8) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.1 ± 0.1 (0.0..0.2) | 0.2 ± 0.2 (0.0..0.3) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 1.5 ± 0.7 (1.0..2.0) | 2.5 ± 0.7 (2.0..3.0) |
| fragments | 4.5 ± 4.9 (1.0..8.0) | 6.0 ± 5.7 (2.0..10.0) | 3.0 ± 1.4 (2.0..4.0) |
| largest region % of surface | 23.6 ± 3.9 (20.9..26.4) | 22.7 ± 2.1 (21.2..24.2) | 24.0 ± 1.0 (23.3..24.7) |
| largest share of continental % | 92 ± 6 (88..97) | 89 ± 12 (80..98) | 83 ± 5 (80..87) |
| aggregation | 0.61 ± 0.03 (0.59..0.63) | 0.58 ± 0.21 (0.43..0.73) | 0.51 ± 0.04 (0.48..0.54) |
| continental thickness km | 44.8 ± 4.2 (41.9..47.8) | 48.2 ± 6.7 (43.5..53.0) | 44.5 ± 1.2 (43.7..45.4) |
| oceanic thickness km | 9.0 ± 0.4 (8.7..9.3) | 7.3 ± 1.7 (6.0..8.5) | 6.5 ± 0.2 (6.4..6.7) |
| elevation contrast km | 6.49 ± 0.71 (5.99..6.99) | 7.33 ± 1.40 (6.34..8.32) | 7.08 ± 0.14 (6.99..7.18) |
| continental age Myr | 475 ± 5 (471..478) | 870 ± 15 (859..881) | 1243 ± 69 (1194..1291) |
| oceanic age Myr | 249 ± 13 (239..258) | 306 ± 50 (271..342) | 305 ± 142 (204..405) |
| continental speed / velRef | 1.29 ± 0.72 (0.77..1.80) | 0.89 ± 0.45 (0.57..1.20) | 0.68 ± 0.02 (0.67..0.70) |
| |ledger residual| | 1.6E-008 ± 4.6E-009 (1.3E-008..1.9E-008) | 1.7E-008 ± 1.5E-009 (1.6E-008..1.8E-008) | 2.2E-008 ± 2.7E-009 (2.0E-008..2.4E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.006 ± 0.001 (0.005..0.006) | 0.007 ± 0.000 (0.007..0.007) | 0.008 ± 0.000 (0.008..0.008) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.96 | -0.04 | 0.75 | 0.31 | -0.13 | 0.50 | 0.63 | 2.1 | 5.3 | ok | 41 | 37 |
| 2 | 3.66 | 0.10 | 0.63 | 0.22 | -0.02 | 0.56 | 0.73 | 1.6 | 5.1 | ok | 40 | 38 |
| **mean** | 3.31 | 0.03 | 0.69 | 0.27 | -0.08 | 0.53 | 0.68 | 1.9 | 5.2 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.09 (400 Myr) | -0.08 (450 Myr) |
| 2 | -0.20 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.87 | 0.75 |
| 100 | 0.69 | 0.56 |
| 150 | 0.52 | 0.39 |
| 200 | 0.38 | 0.23 |
| 250 | 0.27 | 0.11 |
| 300 | 0.17 | 0.01 |
| 350 | 0.10 | -0.07 |
| 400 | 0.04 | -0.12 |
| 450 | -0.02 | -0.14 |

## Final region sizes (% of surface, largest first)

- seed 1: 24.7, 3.1, 2.1, 0.5, 0.2, 0.1, 0.0
- seed 2: 23.3, 3.1, 0.1, 0.1
