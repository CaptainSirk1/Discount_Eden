# Tectonics batch: sweep_constraintPasses_lo

- Date: 2026-11-28 21:51
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 25.6 ± 2.1 (24.2..27.1) | 25.8 ± 5.6 (21.8..29.7) | 28.2 ± 1.6 (27.0..29.3) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.1 ± 0.1 (0.0..0.1) | 0.1 ± 0.0 (0.1..0.1) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 1.5 ± 0.7 (1.0..2.0) | 2.5 ± 0.7 (2.0..3.0) |
| fragments | 6.0 ± 1.4 (5.0..7.0) | 7.5 ± 7.8 (2.0..13.0) | 3.0 ± 2.8 (1.0..5.0) |
| largest region % of surface | 23.4 ± 3.8 (20.7..26.2) | 23.1 ± 2.1 (21.6..24.6) | 21.8 ± 6.9 (16.9..26.7) |
| largest share of continental % | 91 ± 8 (86..97) | 91 ± 11 (83..99) | 77 ± 20 (63..91) |
| aggregation | 0.61 ± 0.03 (0.59..0.62) | 0.60 ± 0.18 (0.48..0.73) | 0.50 ± 0.09 (0.44..0.56) |
| continental thickness km | 45.3 ± 4.4 (42.2..48.4) | 48.5 ± 5.6 (44.5..52.5) | 45.3 ± 4.9 (41.9..48.8) |
| oceanic thickness km | 8.9 ± 0.3 (8.7..9.1) | 7.1 ± 1.9 (5.7..8.4) | 6.5 ± 0.7 (6.0..7.0) |
| elevation contrast km | 6.56 ± 0.73 (6.04..7.08) | 7.45 ± 1.41 (6.46..8.45) | 7.26 ± 0.85 (6.66..7.86) |
| continental age Myr | 476 ± 5 (472..479) | 867 ± 23 (851..883) | 1264 ± 7 (1259..1269) |
| oceanic age Myr | 244 ± 18 (231..256) | 318 ± 29 (298..339) | 331 ± 21 (316..346) |
| continental speed / velRef | 1.29 ± 0.75 (0.76..1.81) | 0.75 ± 0.68 (0.27..1.23) | 0.39 ± 0.37 (0.13..0.65) |
| |ledger residual| | 3.9E-009 ± 2.1E-009 (2.5E-009..5.4E-009) | 7.2E-009 ± 3.5E-010 (6.9E-009..7.4E-009) | 6.2E-009 ± 3.3E-009 (3.8E-009..8.5E-009) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.006 ± 0.001 (0.005..0.006) | 0.008 ± 0.000 (0.008..0.008) | 0.007 ± 0.001 (0.006..0.008) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 3.05 | -0.19 | 0.75 | 0.25 | -0.27 | 0.55 | 0.62 | 1.6 | 4.9 | ok | 40 | 37 |
| 2 | 2.69 | 0.53 | 0.78 | 0.59 | 0.47 | 0.66 | 0.73 | 1.2 | 4.1 | ok | 40 | 38 |
| **mean** | 2.87 | 0.17 | 0.76 | 0.42 | 0.10 | 0.60 | 0.68 | 1.4 | 4.5 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | 0.03 (450 Myr) | – |
| 2 | -0.24 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.90 | 0.75 |
| 100 | 0.76 | 0.57 |
| 150 | 0.64 | 0.41 |
| 200 | 0.52 | 0.27 |
| 250 | 0.42 | 0.15 |
| 300 | 0.33 | 0.05 |
| 350 | 0.24 | -0.03 |
| 400 | 0.18 | -0.09 |
| 450 | 0.14 | -0.11 |

## Final region sizes (% of surface, largest first)

- seed 1: 26.7, 2.0, 0.4
- seed 2: 16.9, 4.8, 4.1, 0.2, 0.1, 0.1, 0.1, 0.1
