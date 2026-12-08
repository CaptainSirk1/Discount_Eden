# Tectonics batch: sweep_compressionMergeLength_lo

- Date: 2026-11-28 21:13
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 26.8 ± 0.4 (26.5..27.1) | 27.1 ± 3.9 (24.4..29.9) | 28.8 ± 1.9 (27.5..30.2) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.1 ± 0.1 (0.0..0.1) | 0.1 ± 0.1 (0.1..0.2) |
| continents | 1.5 ± 0.7 (1.0..2.0) | 2.0 ± 1.4 (1.0..3.0) | 2.5 ± 0.7 (2.0..3.0) |
| fragments | 6.5 ± 7.8 (1.0..12.0) | 6.5 ± 2.1 (5.0..8.0) | 0.0 ± 0.0 (0.0..0.0) |
| largest region % of surface | 23.6 ± 4.2 (20.6..26.6) | 23.3 ± 0.6 (22.9..23.7) | 23.2 ± 5.0 (19.7..26.8) |
| largest share of continental % | 88 ± 14 (78..98) | 87 ± 14 (77..97) | 80 ± 12 (72..89) |
| aggregation | 0.56 ± 0.06 (0.51..0.60) | 0.62 ± 0.15 (0.51..0.72) | 0.49 ± 0.08 (0.43..0.54) |
| continental thickness km | 41.3 ± 9.5 (34.6..48.0) | 45.5 ± 1.9 (44.2..46.9) | 44.0 ± 4.4 (40.9..47.1) |
| oceanic thickness km | 9.4 ± 1.1 (8.6..10.1) | 7.2 ± 1.4 (6.2..8.2) | 6.9 ± 0.3 (6.7..7.1) |
| elevation contrast km | 6.02 ± 1.44 (5.01..7.04) | 7.03 ± 0.77 (6.49..7.57) | 7.09 ± 0.59 (6.67..7.50) |
| continental age Myr | 483 ± 5 (479..486) | 885 ± 8 (879..890) | 1293 ± 2 (1292..1294) |
| oceanic age Myr | 274 ± 29 (253..294) | 305 ± 56 (265..345) | 311 ± 2 (309..312) |
| continental speed / velRef | 1.12 ± 0.52 (0.75..1.49) | 0.86 ± 0.58 (0.45..1.27) | 0.37 ± 0.18 (0.24..0.49) |
| |ledger residual| | 6.9E-009 ± 1.1E-009 (6.1E-009..7.6E-009) | 1.6E-008 ± 6.2E-009 (1.2E-008..2.1E-008) | 3.2E-008 ± 1.5E-009 (3.1E-008..3.3E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.005 ± 0.000 (0.005..0.005) | 0.008 ± 0.001 (0.007..0.009) | 0.008 ± 0.002 (0.006..0.009) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.84 | -0.11 | 0.73 | 0.28 | -0.19 | 0.57 | 0.63 | 1.8 | 4.0 | ok | 42 | 36 |
| 2 | 3.13 | 0.30 | 0.67 | 0.39 | 0.06 | 0.55 | 0.72 | 2.0 | 8.6 | ok | 42 | 36 |
| **mean** | 2.98 | 0.10 | 0.70 | 0.34 | -0.06 | 0.56 | 0.68 | 1.9 | 6.3 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | 0.01 (450 Myr) | – |
| 2 | -0.12 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.87 | 0.75 |
| 100 | 0.70 | 0.56 |
| 150 | 0.56 | 0.42 |
| 200 | 0.44 | 0.30 |
| 250 | 0.34 | 0.19 |
| 300 | 0.24 | 0.11 |
| 350 | 0.16 | 0.05 |
| 400 | 0.08 | 0.00 |
| 450 | 0.00 | -0.06 |

## Final region sizes (% of surface, largest first)

- seed 1: 26.8, 3.1
- seed 2: 19.7, 5.6, 1.6
