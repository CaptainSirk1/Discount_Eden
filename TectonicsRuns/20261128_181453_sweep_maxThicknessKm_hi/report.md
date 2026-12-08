# Tectonics batch: sweep_maxThicknessKm_hi

- Date: 2026-11-28 18:16
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 26.2 ± 1.6 (25.1..27.3) | 28.5 ± 0.5 (28.2..28.8) | 34.2 ± 2.7 (32.3..36.1) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.1 ± 0.0 (0.0..0.1) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 1.5 ± 0.7 (1.0..2.0) | 2.5 ± 0.7 (2.0..3.0) |
| fragments | 4.5 ± 4.9 (1.0..8.0) | 4.0 ± 2.8 (2.0..6.0) | 4.5 ± 0.7 (4.0..5.0) |
| largest region % of surface | 24.4 ± 2.9 (22.4..26.4) | 26.1 ± 2.3 (24.4..27.7) | 25.9 ± 2.7 (24.0..27.8) |
| largest share of continental % | 93 ± 5 (89..97) | 91 ± 10 (85..98) | 76 ± 14 (66..86) |
| aggregation | 0.62 ± 0.04 (0.59..0.65) | 0.62 ± 0.07 (0.57..0.66) | 0.43 ± 0.15 (0.33..0.54) |
| continental thickness km | 49.5 ± 2.4 (47.8..51.2) | 50.4 ± 5.9 (46.2..54.5) | 43.7 ± 0.4 (43.4..44.0) |
| oceanic thickness km | 8.9 ± 0.4 (8.6..9.2) | 7.3 ± 1.2 (6.4..8.1) | 7.1 ± 0.6 (6.7..7.6) |
| elevation contrast km | 7.05 ± 0.05 (7.02..7.09) | 7.67 ± 1.12 (6.88..8.46) | 6.84 ± 0.21 (6.70..6.99) |
| continental age Myr | 468 ± 16 (457..479) | 863 ± 45 (831..895) | 1246 ± 74 (1194..1298) |
| oceanic age Myr | 247 ± 18 (235..260) | 344 ± 93 (279..410) | 306 ± 78 (251..361) |
| continental speed / velRef | 1.27 ± 0.72 (0.77..1.78) | 0.72 ± 0.51 (0.35..1.08) | 0.66 ± 0.05 (0.62..0.70) |
| |ledger residual| | 6.9E-009 ± 4.9E-009 (3.5E-009..1.0E-008) | 9.2E-009 ± 1.3E-008 (1.4E-010..1.8E-008) | 6.9E-009 ± 6.3E-009 (2.4E-009..1.1E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.006 ± 0.001 (0.005..0.006) | 0.007 ± 0.000 (0.007..0.007) | 0.007 ± 0.001 (0.006..0.008) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.76 | -0.01 | 0.78 | 0.38 | -0.08 | 0.60 | 0.63 | 1.5 | 4.8 | ok | 42 | 35 |
| 2 | 2.78 | 0.18 | 0.71 | 0.35 | 0.08 | 0.51 | 0.70 | 1.8 | 3.5 | ok | 42 | 36 |
| **mean** | 2.77 | 0.09 | 0.75 | 0.37 | 0.00 | 0.55 | 0.67 | 1.6 | 4.1 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | 0.02 (450 Myr) | – |
| 2 | -0.09 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.90 | 0.76 |
| 100 | 0.75 | 0.57 |
| 150 | 0.60 | 0.41 |
| 200 | 0.48 | 0.29 |
| 250 | 0.37 | 0.20 |
| 300 | 0.27 | 0.13 |
| 350 | 0.18 | 0.07 |
| 400 | 0.11 | 0.02 |
| 450 | 0.05 | -0.03 |

## Final region sizes (% of surface, largest first)

- seed 1: 27.8, 2.7, 0.8, 0.6, 0.1, 0.0
- seed 2: 24.0, 9.8, 1.1, 0.5, 0.1, 0.1, 0.1, 0.0
