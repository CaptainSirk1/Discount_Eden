# Tectonics batch: sweep_magmaticYouthBoost_hi

- Date: 2026-11-28 19:35
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 27.9 ± 0.3 (27.7..28.1) | 30.3 ± 5.4 (26.5..34.1) | 34.6 ± 2.0 (33.2..36.0) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.2 ± 0.2 (0.0..0.3) | 0.3 ± 0.2 (0.1..0.4) |
| continents | 2.0 ± 1.4 (1.0..3.0) | 1.5 ± 0.7 (1.0..2.0) | 2.0 ± 0.0 (2.0..2.0) |
| fragments | 8.5 ± 2.1 (7.0..10.0) | 3.5 ± 3.5 (1.0..6.0) | 5.0 ± 5.7 (1.0..9.0) |
| largest region % of surface | 18.9 ± 11.2 (10.9..26.8) | 28.3 ± 3.2 (26.0..30.5) | 24.8 ± 11.5 (16.7..33.0) |
| largest share of continental % | 67 ± 40 (40..95) | 94 ± 6 (89..98) | 71 ± 29 (50..92) |
| aggregation | 0.52 ± 0.10 (0.45..0.59) | 0.59 ± 0.16 (0.48..0.70) | 0.49 ± 0.02 (0.47..0.51) |
| continental thickness km | 42.6 ± 9.1 (36.1..49.0) | 46.6 ± 4.6 (43.4..49.9) | 42.3 ± 2.7 (40.4..44.3) |
| oceanic thickness km | 9.6 ± 1.1 (8.8..10.3) | 7.3 ± 1.2 (6.4..8.2) | 7.2 ± 0.9 (6.6..7.8) |
| elevation contrast km | 6.12 ± 1.36 (5.16..7.08) | 7.11 ± 0.97 (6.43..7.80) | 6.67 ± 0.61 (6.23..7.10) |
| continental age Myr | 472 ± 0 (472..472) | 850 ± 14 (840..859) | 1205 ± 85 (1145..1265) |
| oceanic age Myr | 255 ± 13 (246..264) | 290 ± 54 (252..329) | 277 ± 93 (212..343) |
| continental speed / velRef | 1.18 ± 0.57 (0.78..1.58) | 0.72 ± 0.44 (0.41..1.03) | 0.61 ± 0.21 (0.47..0.76) |
| |ledger residual| | 4.7E-009 ± 1.7E-009 (3.5E-009..5.9E-009) | 4.7E-009 ± 4.6E-009 (1.4E-009..7.9E-009) | 3.8E-009 ± 5.0E-009 (2.1E-010..7.3E-009) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.005 ± 0.000 (0.005..0.005) | 0.008 ± 0.000 (0.008..0.008) | 0.007 ± 0.002 (0.006..0.008) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.86 | -0.18 | 0.75 | 0.27 | -0.26 | 0.52 | 0.62 | 1.8 | 5.8 | ok | 42 | 35 |
| 2 | 3.25 | 0.31 | 0.57 | 0.22 | -0.09 | 0.51 | 0.70 | 2.4 | 6.4 | ok | 40 | 37 |
| **mean** | 3.05 | 0.07 | 0.66 | 0.24 | -0.18 | 0.51 | 0.66 | 2.1 | 6.1 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | 0.00 (450 Myr) | – |
| 2 | -0.18 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.86 | 0.75 |
| 100 | 0.66 | 0.54 |
| 150 | 0.49 | 0.38 |
| 200 | 0.36 | 0.26 |
| 250 | 0.24 | 0.17 |
| 300 | 0.14 | 0.10 |
| 350 | 0.05 | 0.04 |
| 400 | -0.04 | -0.02 |
| 450 | -0.11 | -0.09 |

## Final region sizes (% of surface, largest first)

- seed 1: 33.0, 2.1, 0.6
- seed 2: 16.7, 14.6, 0.3, 0.2, 0.2, 0.1, 0.1, 0.1, 0.1, 0.0, 0.0
