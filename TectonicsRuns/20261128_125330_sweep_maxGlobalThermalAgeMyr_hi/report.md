# Tectonics batch: sweep_maxGlobalThermalAgeMyr_hi

- Date: 2026-11-28 12:54
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 27.0 ± 2.4 (25.3..28.7) | 29.4 ± 0.7 (28.9..29.9) | 29.3 ± 2.2 (27.8..30.8) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.1 ± 0.1 (0.0..0.1) | 0.2 ± 0.1 (0.1..0.2) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 2.0 ± 1.4 (1.0..3.0) | 3.0 ± 1.4 (2.0..4.0) |
| fragments | 2.5 ± 3.5 (0.0..5.0) | 10.5 ± 9.2 (4.0..17.0) | 3.0 ± 0.0 (3.0..3.0) |
| largest region % of surface | 25.9 ± 1.8 (24.6..27.1) | 25.0 ± 4.2 (22.0..28.0) | 24.8 ± 4.3 (21.8..27.8) |
| largest share of continental % | 96 ± 2 (94..97) | 85 ± 16 (74..97) | 84 ± 8 (78..90) |
| aggregation | 0.64 ± 0.07 (0.59..0.69) | 0.50 ± 0.10 (0.43..0.57) | 0.49 ± 0.05 (0.45..0.53) |
| continental thickness km | 44.2 ± 3.0 (42.0..46.3) | 42.3 ± 2.0 (40.9..43.7) | 42.8 ± 1.5 (41.7..43.8) |
| oceanic thickness km | 8.3 ± 0.2 (8.2..8.4) | 7.5 ± 1.7 (6.3..8.7) | 6.9 ± 0.2 (6.8..7.1) |
| elevation contrast km | 6.76 ± 0.19 (6.63..6.90) | 6.54 ± 0.28 (6.34..6.74) | 6.84 ± 0.18 (6.71..6.97) |
| continental age Myr | 481 ± 3 (479..483) | 885 ± 34 (861..909) | 1292 ± 3 (1290..1295) |
| oceanic age Myr | 290 ± 37 (264..316) | 317 ± 67 (270..365) | 332 ± 94 (265..398) |
| continental speed / velRef | 0.89 ± 0.22 (0.74..1.05) | 0.81 ± 0.36 (0.56..1.07) | 0.46 ± 0.21 (0.31..0.61) |
| |ledger residual| | 2.6E-009 ± 4.9E-010 (2.2E-009..2.9E-009) | 6.2E-009 ± 7.5E-009 (9.2E-010..1.1E-008) | 2.1E-008 ± 1.6E-008 (9.5E-009..3.3E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.005 ± 0.001 (0.005..0.006) | 0.008 ± 0.001 (0.007..0.009) | 0.007 ± 0.001 (0.006..0.008) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.90 | -0.09 | 0.74 | 0.28 | -0.17 | 0.50 | 0.62 | 2.1 | 8.2 | ok | 42 | 36 |
| 2 | 3.10 | 0.19 | 0.65 | 0.27 | -0.01 | 0.46 | 0.58 | 1.9 | 3.9 | ok | 40 | 37 |
| **mean** | 3.00 | 0.05 | 0.69 | 0.28 | -0.09 | 0.48 | 0.60 | 2.0 | 6.1 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.08 (450 Myr) | – |
| 2 | -0.19 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.88 | 0.75 |
| 100 | 0.69 | 0.54 |
| 150 | 0.54 | 0.38 |
| 200 | 0.40 | 0.25 |
| 250 | 0.28 | 0.14 |
| 300 | 0.17 | 0.05 |
| 350 | 0.08 | -0.04 |
| 400 | 0.01 | -0.10 |
| 450 | -0.05 | -0.14 |

## Final region sizes (% of surface, largest first)

- seed 1: 27.8, 1.9, 0.6, 0.1, 0.0
- seed 2: 21.8, 2.1, 1.7, 1.6, 0.1, 0.1, 0.0
