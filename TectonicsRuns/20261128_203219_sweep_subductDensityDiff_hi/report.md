# Tectonics batch: sweep_subductDensityDiff_hi

- Date: 2026-11-28 20:33
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 27.1 ± 0.9 (26.5..27.8) | 30.1 ± 6.8 (25.2..34.9) | 33.2 ± 0.8 (32.7..33.8) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| continents | 2.0 ± 1.4 (1.0..3.0) | 1.5 ± 0.7 (1.0..2.0) | 3.0 ± 1.4 (2.0..4.0) |
| fragments | 7.5 ± 2.1 (6.0..9.0) | 5.5 ± 0.7 (5.0..6.0) | 6.0 ± 2.8 (4.0..8.0) |
| largest region % of surface | 19.6 ± 10.3 (12.3..26.9) | 27.4 ± 4.4 (24.3..30.5) | 22.9 ± 9.5 (16.2..29.6) |
| largest share of continental % | 72 ± 35 (47..97) | 92 ± 6 (88..96) | 69 ± 30 (48..91) |
| aggregation | 0.52 ± 0.10 (0.45..0.58) | 0.59 ± 0.15 (0.49..0.70) | 0.43 ± 0.16 (0.32..0.55) |
| continental thickness km | 42.2 ± 8.7 (36.0..48.4) | 46.2 ± 4.1 (43.2..49.1) | 42.3 ± 4.6 (39.0..45.5) |
| oceanic thickness km | 9.9 ± 0.8 (9.4..10.5) | 7.4 ± 0.8 (6.8..8.0) | 7.9 ± 0.1 (7.8..7.9) |
| elevation contrast km | 5.99 ± 1.27 (5.09..6.88) | 6.96 ± 0.91 (6.32..7.60) | 6.47 ± 0.77 (5.92..7.01) |
| continental age Myr | 480 ± 2 (479..481) | 869 ± 17 (857..881) | 1262 ± 82 (1205..1320) |
| oceanic age Myr | 251 ± 19 (238..264) | 249 ± 23 (233..265) | 229 ± 82 (171..287) |
| continental speed / velRef | 1.15 ± 0.61 (0.72..1.58) | 0.93 ± 0.36 (0.68..1.18) | 0.81 ± 0.29 (0.60..1.01) |
| |ledger residual| | 8.0E-009 ± 4.5E-009 (4.8E-009..1.1E-008) | 8.4E-009 ± 3.5E-009 (5.9E-009..1.1E-008) | 1.3E-008 ± 8.7E-009 (6.9E-009..1.9E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.005 ± 0.000 (0.005..0.005) | 0.008 ± 0.002 (0.007..0.010) | 0.007 ± 0.001 (0.006..0.007) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.82 | -0.12 | 0.74 | 0.25 | -0.19 | 0.55 | 0.61 | 2.0 | 3.3 | ok | 42 | 36 |
| 2 | 3.22 | 0.43 | 0.60 | 0.32 | 0.09 | 0.50 | 0.71 | 2.4 | 9.6 | ok | 40 | 37 |
| **mean** | 3.02 | 0.15 | 0.67 | 0.28 | -0.05 | 0.52 | 0.66 | 2.2 | 6.4 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.06 (450 Myr) | – |
| 2 | -0.08 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.86 | 0.73 |
| 100 | 0.67 | 0.51 |
| 150 | 0.52 | 0.34 |
| 200 | 0.39 | 0.22 |
| 250 | 0.28 | 0.13 |
| 300 | 0.20 | 0.06 |
| 350 | 0.12 | 0.00 |
| 400 | 0.06 | -0.03 |
| 450 | 0.01 | -0.07 |

## Final region sizes (% of surface, largest first)

- seed 1: 29.6, 2.2, 0.2, 0.1, 0.1, 0.0
- seed 2: 16.2, 7.1, 6.6, 1.8, 0.4, 0.1, 0.1, 0.1, 0.1, 0.1, 0.1, 0.0
