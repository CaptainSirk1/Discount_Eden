# Tectonics batch: sweep_extensionThicknessFactor_lo

- Date: 2026-11-28 18:31
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 24.5 ± 0.7 (24.0..25.0) | 25.3 ± 6.7 (20.5..30.0) | 23.1 ± 4.5 (19.9..26.3) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.1 ± 0.1 (0.0..0.1) | 0.0 ± 0.0 (0.0..0.0) |
| continents | 2.5 ± 0.7 (2.0..3.0) | 1.5 ± 0.7 (1.0..2.0) | 1.0 ± 0.0 (1.0..1.0) |
| fragments | 9.0 ± 8.5 (3.0..15.0) | 6.5 ± 4.9 (3.0..10.0) | 4.5 ± 0.7 (4.0..5.0) |
| largest region % of surface | 18.6 ± 3.8 (15.9..21.2) | 22.4 ± 3.6 (19.9..25.0) | 20.8 ± 4.3 (17.8..23.9) |
| largest share of continental % | 76 ± 18 (63..88) | 90 ± 10 (83..97) | 90 ± 1 (89..91) |
| aggregation | 0.55 ± 0.10 (0.47..0.62) | 0.62 ± 0.20 (0.48..0.77) | 0.66 ± 0.05 (0.62..0.70) |
| continental thickness km | 43.5 ± 11.2 (35.6..51.5) | 46.8 ± 7.1 (41.8..51.8) | 49.4 ± 4.1 (46.5..52.3) |
| oceanic thickness km | 9.5 ± 1.0 (8.8..10.2) | 6.9 ± 1.4 (5.9..7.8) | 5.7 ± 0.0 (5.7..5.7) |
| elevation contrast km | 6.25 ± 1.60 (5.12..7.38) | 7.31 ± 1.38 (6.34..8.29) | 7.96 ± 0.49 (7.61..8.31) |
| continental age Myr | 476 ± 3 (475..478) | 863 ± 33 (840..886) | 1249 ± 62 (1205..1294) |
| oceanic age Myr | 269 ± 7 (264..274) | 317 ± 67 (270..365) | 383 ± 178 (256..509) |
| continental speed / velRef | 1.18 ± 0.52 (0.81..1.55) | 0.78 ± 0.70 (0.29..1.28) | 0.46 ± 0.35 (0.21..0.71) |
| |ledger residual| | 9.7E-009 ± 9.4E-009 (3.0E-009..1.6E-008) | 6.6E-009 ± 8.9E-009 (2.9E-010..1.3E-008) | 1.6E-008 ± 1.8E-009 (1.5E-008..1.7E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.005 ± 0.000 (0.005..0.005) | 0.008 ± 0.000 (0.008..0.008) | 0.008 ± 0.001 (0.007..0.009) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.86 | 0.00 | 0.71 | 0.27 | -0.03 | 0.58 | 0.66 | 1.7 | 6.3 | ok | 40 | 37 |
| 2 | 3.46 | 0.26 | 0.65 | 0.29 | -0.06 | 0.64 | 0.77 | 1.6 | 7.9 | ok | 40 | 38 |
| **mean** | 3.16 | 0.13 | 0.68 | 0.28 | -0.04 | 0.61 | 0.71 | 1.6 | 7.1 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.21 (450 Myr) | – |
| 2 | -0.16 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.86 | 0.71 |
| 100 | 0.68 | 0.51 |
| 150 | 0.53 | 0.34 |
| 200 | 0.39 | 0.20 |
| 250 | 0.28 | 0.09 |
| 300 | 0.17 | 0.00 |
| 350 | 0.09 | -0.08 |
| 400 | 0.02 | -0.15 |
| 450 | -0.02 | -0.19 |

## Final region sizes (% of surface, largest first)

- seed 1: 23.9, 0.8, 0.8, 0.4, 0.2, 0.0
- seed 2: 17.8, 0.7, 0.6, 0.2, 0.1
