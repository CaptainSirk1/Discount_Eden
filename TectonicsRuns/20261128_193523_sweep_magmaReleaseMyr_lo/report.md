# Tectonics batch: sweep_magmaReleaseMyr_lo

- Date: 2026-11-28 19:37
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 26.9 ± 0.5 (26.5..27.3) | 27.0 ± 3.6 (24.4..29.5) | 30.2 ± 1.6 (29.0..31.3) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.1 ± 0.1 (0.0..0.1) | 0.0 ± 0.0 (0.0..0.0) |
| continents | 2.5 ± 2.1 (1.0..4.0) | 1.0 ± 0.0 (1.0..1.0) | 1.5 ± 0.7 (1.0..2.0) |
| fragments | 3.5 ± 0.7 (3.0..4.0) | 4.5 ± 4.9 (1.0..8.0) | 4.0 ± 1.4 (3.0..5.0) |
| largest region % of surface | 22.2 ± 6.0 (17.9..26.4) | 26.2 ± 2.9 (24.1..28.2) | 28.1 ± 0.4 (27.8..28.3) |
| largest share of continental % | 82 ± 21 (68..97) | 97 ± 2 (95..99) | 93 ± 4 (91..96) |
| aggregation | 0.54 ± 0.07 (0.49..0.59) | 0.63 ± 0.14 (0.53..0.72) | 0.51 ± 0.03 (0.49..0.54) |
| continental thickness km | 42.2 ± 8.6 (36.1..48.3) | 47.4 ± 2.3 (45.8..49.0) | 43.7 ± 3.4 (41.2..46.1) |
| oceanic thickness km | 9.3 ± 1.0 (8.6..10.0) | 7.1 ± 1.5 (6.0..8.2) | 6.4 ± 0.2 (6.2..6.5) |
| elevation contrast km | 6.16 ± 1.28 (5.25..7.07) | 7.26 ± 0.82 (6.68..7.84) | 7.08 ± 0.37 (6.82..7.35) |
| continental age Myr | 479 ± 1 (478..479) | 869 ± 17 (857..882) | 1253 ± 36 (1228..1278) |
| oceanic age Myr | 264 ± 19 (251..277) | 300 ± 46 (267..333) | 269 ± 40 (240..297) |
| continental speed / velRef | 1.14 ± 0.57 (0.74..1.55) | 0.84 ± 0.56 (0.44..1.24) | 0.62 ± 0.30 (0.41..0.84) |
| |ledger residual| | 1.2E-008 ± 5.6E-009 (7.9E-009..1.6E-008) | 1.9E-008 ± 6.3E-010 (1.8E-008..1.9E-008) | 2.6E-008 ± 6.8E-009 (2.1E-008..3.0E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.005 ± 0.000 (0.005..0.005) | 0.007 ± 0.000 (0.007..0.007) | 0.008 ± 0.001 (0.007..0.009) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.85 | -0.13 | 0.74 | 0.25 | -0.20 | 0.55 | 0.61 | 1.6 | 4.7 | ok | 42 | 36 |
| 2 | 3.50 | 0.20 | 0.54 | 0.11 | -0.13 | 0.48 | 0.72 | 2.0 | 6.2 | ok | 64 | 24 |
| **mean** | 3.18 | 0.03 | 0.64 | 0.18 | -0.17 | 0.52 | 0.67 | 1.8 | 5.5 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.05 (450 Myr) | – |
| 2 | -0.25 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.85 | 0.77 |
| 100 | 0.64 | 0.59 |
| 150 | 0.46 | 0.44 |
| 200 | 0.31 | 0.30 |
| 250 | 0.18 | 0.18 |
| 300 | 0.08 | 0.07 |
| 350 | 0.00 | -0.02 |
| 400 | -0.06 | -0.09 |
| 450 | -0.12 | -0.15 |

## Final region sizes (% of surface, largest first)

- seed 1: 28.3, 2.3, 0.1, 0.1, 0.1, 0.1, 0.0
- seed 2: 27.8, 0.5, 0.1, 0.1
