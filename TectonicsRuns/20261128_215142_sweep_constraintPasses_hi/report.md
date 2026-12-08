# Tectonics batch: sweep_constraintPasses_hi

- Date: 2026-11-28 21:53
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 28.0 ± 2.3 (26.4..29.7) | 29.5 ± 5.4 (25.7..33.3) | 30.0 ± 5.8 (25.8..34.1) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.1 ± 0.0 (0.1..0.1) |
| continents | 2.0 ± 1.4 (1.0..3.0) | 1.5 ± 0.7 (1.0..2.0) | 1.0 ± 0.0 (1.0..1.0) |
| fragments | 9.0 ± 7.1 (4.0..14.0) | 5.0 ± 0.0 (5.0..5.0) | 3.0 ± 2.8 (1.0..5.0) |
| largest region % of surface | 19.5 ± 13.6 (9.9..29.0) | 24.9 ± 0.2 (24.7..25.0) | 29.2 ± 4.9 (25.7..32.6) |
| largest share of continental % | 68 ± 43 (37..98) | 86 ± 16 (74..97) | 98 ± 3 (96..99) |
| aggregation | 0.47 ± 0.01 (0.46..0.47) | 0.42 ± 0.39 (0.14..0.70) | 0.46 ± 0.29 (0.25..0.66) |
| continental thickness km | 40.0 ± 5.4 (36.2..43.8) | 43.2 ± 4.6 (40.0..46.5) | 43.5 ± 6.3 (39.1..48.0) |
| oceanic thickness km | 9.3 ± 1.1 (8.5..10.1) | 6.8 ± 0.9 (6.1..7.4) | 6.7 ± 1.0 (6.0..7.4) |
| elevation contrast km | 5.95 ± 1.03 (5.22..6.68) | 6.92 ± 0.81 (6.35..7.49) | 7.01 ± 1.05 (6.27..7.75) |
| continental age Myr | 477 ± 3 (475..479) | 896 ± 56 (857..935) | 1316 ± 95 (1249..1384) |
| oceanic age Myr | 280 ± 13 (271..289) | 332 ± 90 (269..396) | 326 ± 76 (272..380) |
| continental speed / velRef | 0.88 ± 1.00 (0.18..1.58) | 0.66 ± 0.10 (0.59..0.73) | 0.33 ± 0.12 (0.25..0.42) |
| |ledger residual| | 1.6E-008 ± 6.6E-009 (1.1E-008..2.1E-008) | 1.6E-008 ± 1.8E-008 (2.5E-009..2.9E-008) | 1.8E-008 ± 1.5E-008 (7.9E-009..2.9E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.006 ± 0.001 (0.005..0.006) | 0.008 ± 0.000 (0.008..0.009) | 0.009 ± 0.001 (0.008..0.009) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.20 | 0.25 | 0.83 | 0.51 | 0.19 | 0.26 | 0.47 | 1.8 | 4.9 | ok | 47 | 32 |
| 2 | 3.02 | 0.22 | 0.71 | 0.47 | 0.12 | 0.60 | 0.70 | 1.8 | 6.3 | ok | 44 | 34 |
| **mean** | 2.61 | 0.24 | 0.77 | 0.49 | 0.15 | 0.43 | 0.59 | 1.8 | 5.6 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.17 (450 Myr) | – |
| 2 | -0.05 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.90 | 0.73 |
| 100 | 0.77 | 0.55 |
| 150 | 0.67 | 0.40 |
| 200 | 0.57 | 0.28 |
| 250 | 0.49 | 0.17 |
| 300 | 0.41 | 0.07 |
| 350 | 0.34 | -0.01 |
| 400 | 0.27 | -0.08 |
| 450 | 0.21 | -0.11 |

## Final region sizes (% of surface, largest first)

- seed 1: 32.6, 0.5, 0.4, 0.1, 0.1, 0.1
- seed 2: 25.7, 0.1
