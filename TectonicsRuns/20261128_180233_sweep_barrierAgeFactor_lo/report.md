# Tectonics batch: sweep_barrierAgeFactor_lo

- Date: 2026-11-28 18:03
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 26.9 ± 0.7 (26.4..27.4) | 27.1 ± 4.5 (23.9..30.3) | 30.2 ± 1.8 (28.9..31.4) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.1 ± 0.1 (0.0..0.1) | 0.0 ± 0.0 (0.0..0.0) |
| continents | 2.0 ± 1.4 (1.0..3.0) | 1.5 ± 0.7 (1.0..2.0) | 4.0 ± 1.4 (3.0..5.0) |
| fragments | 6.5 ± 7.8 (1.0..12.0) | 4.5 ± 2.1 (3.0..6.0) | 4.5 ± 2.1 (3.0..6.0) |
| largest region % of surface | 18.4 ± 12.0 (9.9..26.9) | 24.6 ± 2.4 (22.9..26.3) | 17.5 ± 11.9 (9.1..25.9) |
| largest share of continental % | 68 ± 43 (38..98) | 91 ± 6 (87..96) | 57 ± 36 (31..82) |
| aggregation | 0.53 ± 0.09 (0.46..0.59) | 0.60 ± 0.14 (0.50..0.70) | 0.31 ± 0.26 (0.12..0.49) |
| continental thickness km | 42.0 ± 8.5 (36.0..48.0) | 47.1 ± 4.1 (44.2..50.1) | 42.0 ± 3.3 (39.7..44.3) |
| oceanic thickness km | 9.4 ± 1.1 (8.6..10.1) | 7.2 ± 1.3 (6.3..8.2) | 7.5 ± 0.8 (6.9..8.1) |
| elevation contrast km | 6.09 ± 1.32 (5.15..7.02) | 7.20 ± 0.97 (6.51..7.88) | 6.62 ± 0.77 (6.08..7.17) |
| continental age Myr | 479 ± 0 (478..479) | 871 ± 22 (855..887) | 1286 ± 22 (1271..1302) |
| oceanic age Myr | 265 ± 8 (259..271) | 295 ± 64 (250..341) | 349 ± 99 (279..419) |
| continental speed / velRef | 1.17 ± 0.58 (0.76..1.58) | 0.63 ± 0.73 (0.11..1.14) | 0.64 ± 0.71 (0.14..1.14) |
| |ledger residual| | 5.9E-009 ± 3.1E-009 (3.7E-009..8.0E-009) | 8.0E-009 ± 5.5E-009 (4.1E-009..1.2E-008) | 9.2E-009 ± 1.1E-008 (1.2E-009..1.7E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.005 ± 0.000 (0.005..0.005) | 0.008 ± 0.000 (0.008..0.008) | 0.007 ± 0.000 (0.007..0.007) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.88 | -0.06 | 0.77 | 0.30 | -0.14 | 0.52 | 0.62 | 2.1 | 4.9 | ok | 42 | 36 |
| 2 | 3.28 | 0.30 | 0.61 | 0.39 | 0.16 | 0.50 | 0.71 | 2.3 | 7.4 | ok | 40 | 37 |
| **mean** | 3.08 | 0.12 | 0.69 | 0.34 | 0.01 | 0.51 | 0.66 | 2.2 | 6.2 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.04 (450 Myr) | – |
| 2 | -0.14 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.86 | 0.68 |
| 100 | 0.69 | 0.42 |
| 150 | 0.55 | 0.27 |
| 200 | 0.44 | 0.18 |
| 250 | 0.34 | 0.13 |
| 300 | 0.26 | 0.07 |
| 350 | 0.19 | 0.01 |
| 400 | 0.12 | -0.05 |
| 450 | 0.06 | -0.09 |

## Final region sizes (% of surface, largest first)

- seed 1: 25.9, 2.4, 2.0, 0.6, 0.2, 0.1
- seed 2: 9.1, 8.9, 4.7, 2.9, 1.6, 0.3, 0.1, 0.1, 0.1, 0.0, 0.0
