# Tectonics batch: sweep_magmaticYouthBoost_lo

- Date: 2026-11-28 19:34
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 26.5 ± 0.8 (25.9..27.1) | 26.3 ± 4.1 (23.4..29.1) | 28.7 ± 1.1 (27.9..29.5) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.1 (0.0..0.1) | 0.0 ± 0.0 (0.0..0.0) |
| continents | 1.5 ± 0.7 (1.0..2.0) | 1.5 ± 0.7 (1.0..2.0) | 3.5 ± 0.7 (3.0..4.0) |
| fragments | 7.0 ± 1.4 (6.0..8.0) | 3.0 ± 0.0 (3.0..3.0) | 1.5 ± 0.7 (1.0..2.0) |
| largest region % of surface | 19.0 ± 9.8 (12.1..25.9) | 24.1 ± 2.0 (22.7..25.6) | 22.2 ± 2.2 (20.6..23.7) |
| largest share of continental % | 71 ± 35 (47..96) | 92 ± 6 (88..97) | 77 ± 5 (74..81) |
| aggregation | 0.54 ± 0.07 (0.49..0.59) | 0.58 ± 0.19 (0.45..0.72) | 0.47 ± 0.06 (0.43..0.52) |
| continental thickness km | 41.8 ± 8.0 (36.2..47.5) | 46.1 ± 3.8 (43.4..48.7) | 42.7 ± 4.7 (39.4..46.1) |
| oceanic thickness km | 9.2 ± 0.9 (8.5..9.8) | 7.3 ± 1.6 (6.1..8.4) | 7.1 ± 0.4 (6.8..7.3) |
| elevation contrast km | 6.13 ± 1.22 (5.27..7.00) | 7.06 ± 0.97 (6.37..7.75) | 6.85 ± 0.80 (6.29..7.41) |
| continental age Myr | 481 ± 1 (480..482) | 885 ± 29 (865..905) | 1280 ± 33 (1257..1304) |
| oceanic age Myr | 268 ± 15 (258..279) | 306 ± 73 (254..358) | 248 ± 38 (221..275) |
| continental speed / velRef | 1.15 ± 0.57 (0.75..1.56) | 0.81 ± 0.62 (0.38..1.25) | 0.54 ± 0.15 (0.44..0.65) |
| |ledger residual| | 3.8E-009 ± 2.1E-009 (2.3E-009..5.3E-009) | 3.0E-009 ± 1.6E-009 (1.8E-009..4.1E-009) | 9.0E-009 ± 6.9E-009 (4.1E-009..1.4E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.005 ± 0.000 (0.005..0.005) | 0.007 ± 0.001 (0.007..0.008) | 0.007 ± 0.001 (0.007..0.007) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 3.09 | -0.06 | 0.69 | 0.20 | -0.13 | 0.52 | 0.63 | 2.5 | 4.0 | ok | 42 | 36 |
| 2 | 3.38 | 0.38 | 0.57 | 0.25 | -0.04 | 0.52 | 0.72 | 2.4 | 6.9 | ok | 1508 | 1 |
| **mean** | 3.24 | 0.16 | 0.63 | 0.22 | -0.08 | 0.52 | 0.68 | 2.5 | 5.5 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.04 (450 Myr) | – |
| 2 | -0.16 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.84 | 0.73 |
| 100 | 0.63 | 0.52 |
| 150 | 0.46 | 0.35 |
| 200 | 0.33 | 0.22 |
| 250 | 0.22 | 0.12 |
| 300 | 0.14 | 0.06 |
| 350 | 0.08 | 0.01 |
| 400 | 0.02 | -0.05 |
| 450 | -0.04 | -0.10 |

## Final region sizes (% of surface, largest first)

- seed 1: 23.7, 2.3, 2.0, 1.2, 0.1
- seed 2: 20.6, 4.8, 1.7, 0.1, 0.1
