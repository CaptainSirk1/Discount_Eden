# Tectonics batch: sweep_rigidBlockMinVertices_hi

- Date: 2026-11-28 21:47
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 26.8 ± 0.1 (26.7..26.8) | 30.1 ± 0.7 (29.6..30.6) | 29.8 ± 0.5 (29.4..30.2) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.1 ± 0.1 (0.0..0.2) | 0.0 ± 0.0 (0.0..0.1) |
| continents | 1.5 ± 0.7 (1.0..2.0) | 2.5 ± 0.7 (2.0..3.0) | 2.5 ± 0.7 (2.0..3.0) |
| fragments | 8.5 ± 6.4 (4.0..13.0) | 6.0 ± 2.8 (4.0..8.0) | 1.5 ± 0.7 (1.0..2.0) |
| largest region % of surface | 22.6 ± 4.7 (19.3..26.0) | 24.1 ± 1.7 (23.0..25.3) | 26.1 ± 0.1 (26.1..26.2) |
| largest share of continental % | 84 ± 17 (72..97) | 80 ± 7 (75..86) | 88 ± 1 (87..89) |
| aggregation | 0.54 ± 0.06 (0.50..0.59) | 0.56 ± 0.07 (0.51..0.60) | 0.53 ± 0.00 (0.53..0.54) |
| continental thickness km | 42.2 ± 8.7 (36.1..48.3) | 41.1 ± 4.1 (38.2..44.0) | 43.3 ± 5.5 (39.5..47.2) |
| oceanic thickness km | 9.4 ± 0.8 (8.8..10.0) | 7.6 ± 0.7 (7.1..8.0) | 6.8 ± 0.3 (6.6..7.0) |
| elevation contrast km | 6.15 ± 1.25 (5.26..7.03) | 6.40 ± 0.12 (6.32..6.49) | 6.97 ± 0.42 (6.67..7.27) |
| continental age Myr | 477 ± 3 (475..479) | 880 ± 22 (864..895) | 1279 ± 17 (1267..1291) |
| oceanic age Myr | 265 ± 17 (253..277) | 327 ± 25 (309..345) | 297 ± 19 (284..311) |
| continental speed / velRef | 1.03 ± 0.42 (0.73..1.33) | 0.69 ± 0.83 (0.10..1.27) | 0.55 ± 0.57 (0.15..0.96) |
| |ledger residual| | 6.2E-009 ± 2.4E-009 (4.5E-009..7.9E-009) | 8.8E-009 ± 7.1E-009 (3.8E-009..1.4E-008) | 7.4E-009 ± 6.8E-010 (6.9E-009..7.8E-009) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.004 ± 0.001 (0.004..0.005) | 0.007 ± 0.000 (0.007..0.007) | 0.007 ± 0.001 (0.006..0.008) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 3.13 | -0.19 | 0.70 | 0.19 | -0.25 | 0.56 | 0.62 | 1.9 | 4.7 | ok | 41 | 36 |
| 2 | 2.96 | 0.31 | 0.66 | 0.29 | -0.02 | 0.51 | 0.61 | 2.7 | 8.0 | ok | 40 | 37 |
| **mean** | 3.04 | 0.06 | 0.68 | 0.24 | -0.14 | 0.54 | 0.61 | 2.3 | 6.3 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | 0.01 (450 Myr) | – |
| 2 | -0.17 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.87 | 0.71 |
| 100 | 0.68 | 0.52 |
| 150 | 0.51 | 0.37 |
| 200 | 0.37 | 0.25 |
| 250 | 0.24 | 0.16 |
| 300 | 0.14 | 0.08 |
| 350 | 0.05 | 0.02 |
| 400 | -0.02 | -0.03 |
| 450 | -0.09 | -0.08 |

## Final region sizes (% of surface, largest first)

- seed 1: 26.2, 2.0, 1.6, 0.1, 0.0
- seed 2: 26.1, 2.6, 0.7
