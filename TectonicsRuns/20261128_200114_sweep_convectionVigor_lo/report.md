# Tectonics batch: sweep_convectionVigor_lo

- Date: 2026-11-28 20:02
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 26.8 ± 3.1 (24.6..29.0) | 28.3 ± 0.0 (28.2..28.3) | 28.2 ± 1.3 (27.2..29.1) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 2.5 ± 0.7 (2.0..3.0) | 3.0 ± 0.0 (3.0..3.0) |
| fragments | 3.0 ± 2.8 (1.0..5.0) | 15.0 ± 4.2 (12.0..18.0) | 16.5 ± 12.0 (8.0..25.0) |
| largest region % of surface | 26.1 ± 2.6 (24.3..27.9) | 17.7 ± 2.8 (15.7..19.6) | 16.3 ± 4.2 (13.3..19.3) |
| largest share of continental % | 97 ± 2 (96..99) | 62 ± 10 (56..69) | 58 ± 12 (49..66) |
| aggregation | 0.61 ± 0.16 (0.50..0.72) | 0.40 ± 0.08 (0.34..0.46) | 0.33 ± 0.05 (0.29..0.36) |
| continental thickness km | 39.0 ± 6.5 (34.3..43.6) | 36.4 ± 3.2 (34.1..38.7) | 35.4 ± 1.9 (34.1..36.8) |
| oceanic thickness km | 10.6 ± 1.4 (9.6..11.6) | 9.4 ± 1.3 (8.5..10.3) | 8.6 ± 1.1 (7.8..9.4) |
| elevation contrast km | 5.71 ± 1.18 (4.87..6.54) | 5.60 ± 0.70 (5.11..6.10) | 5.67 ± 0.46 (5.35..6.00) |
| continental age Myr | 486 ± 1 (486..487) | 945 ± 32 (923..968) | 1426 ± 46 (1394..1459) |
| oceanic age Myr | 429 ± 21 (414..444) | 607 ± 279 (409..804) | 706 ± 204 (562..851) |
| continental speed / velRef | 0.34 ± 0.39 (0.06..0.61) | 0.19 ± 0.12 (0.11..0.28) | 0.26 ± 0.18 (0.13..0.39) |
| |ledger residual| | 6.8E-009 ± 2.0E-009 (5.4E-009..8.2E-009) | 1.1E-008 ± 1.7E-010 (1.1E-008..1.1E-008) | 6.0E-009 ± 4.0E-009 (3.2E-009..8.8E-009) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.004 ± 0.001 (0.003..0.004) | 0.004 ± 0.002 (0.003..0.006) | 0.004 ± 0.000 (0.004..0.004) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 1.94 | 0.64 | 0.94 | 0.81 | 0.59 | 0.41 | 0.51 | 2.0 | 18.0 | ok | 39 | 39 |
| 2 | 3.00 | 0.20 | 0.80 | 0.47 | 0.14 | 0.37 | 0.67 | 2.7 | 12.4 | ok | 40 | 37 |
| **mean** | 2.47 | 0.42 | 0.87 | 0.64 | 0.36 | 0.39 | 0.59 | 2.3 | 15.2 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | 0.17 (450 Myr) | – |
| 2 | 0.05 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.95 | 0.79 |
| 100 | 0.87 | 0.62 |
| 150 | 0.79 | 0.48 |
| 200 | 0.71 | 0.38 |
| 250 | 0.64 | 0.30 |
| 300 | 0.58 | 0.25 |
| 350 | 0.52 | 0.20 |
| 400 | 0.47 | 0.15 |
| 450 | 0.42 | 0.11 |

## Final region sizes (% of surface, largest first)

- seed 1: 13.3, 7.8, 1.3, 0.9, 0.9, 0.3, 0.2, 0.2, 0.1, 0.1, 0.1, 0.1, … (28 regions)
- seed 2: 19.3, 5.3, 3.0, 0.1, 0.1, 0.1, 0.1, 0.1, 0.1, 0.1, 0.1
