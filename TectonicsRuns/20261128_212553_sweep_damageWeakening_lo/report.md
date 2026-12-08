# Tectonics batch: sweep_damageWeakening_lo

- Date: 2026-11-28 21:27
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 29.1 ± 1.8 (27.8..30.4) | 32.4 ± 3.8 (29.8..35.1) | 32.5 ± 5.1 (28.9..36.1) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.1 ± 0.1 (0.0..0.2) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 1.5 ± 0.7 (1.0..2.0) | 2.0 ± 0.0 (2.0..2.0) |
| fragments | 2.5 ± 0.7 (2.0..3.0) | 3.0 ± 2.8 (1.0..5.0) | 2.5 ± 0.7 (2.0..3.0) |
| largest region % of surface | 28.2 ± 2.4 (26.5..29.9) | 28.4 ± 0.4 (28.1..28.7) | 22.1 ± 4.5 (18.9..25.3) |
| largest share of continental % | 97 ± 2 (95..98) | 88 ± 11 (80..96) | 70 ± 25 (52..88) |
| aggregation | 0.52 ± 0.05 (0.48..0.55) | 0.42 ± 0.35 (0.17..0.66) | 0.31 ± 0.29 (0.10..0.51) |
| continental thickness km | 39.5 ± 5.2 (35.8..43.2) | 39.4 ± 2.1 (37.9..40.9) | 39.5 ± 4.1 (36.5..42.4) |
| oceanic thickness km | 8.9 ± 1.3 (8.0..9.8) | 6.6 ± 1.1 (5.9..7.3) | 6.6 ± 1.0 (5.9..7.3) |
| elevation contrast km | 6.03 ± 1.00 (5.33..6.74) | 6.48 ± 0.64 (6.03..6.94) | 6.56 ± 0.75 (6.03..7.09) |
| continental age Myr | 480 ± 1 (479..481) | 905 ± 51 (868..941) | 1348 ± 84 (1289..1407) |
| oceanic age Myr | 308 ± 12 (300..316) | 346 ± 66 (299..392) | 362 ± 105 (288..436) |
| continental speed / velRef | 0.71 ± 0.78 (0.15..1.26) | 0.60 ± 0.23 (0.44..0.76) | 0.65 ± 0.12 (0.57..0.74) |
| |ledger residual| | 5.1E-009 ± 3.5E-009 (2.6E-009..7.6E-009) | 1.0E-008 ± 6.8E-009 (5.5E-009..1.5E-008) | 1.2E-008 ± 4.9E-009 (8.2E-009..1.5E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.005 ± 0.002 (0.004..0.006) | 0.008 ± 0.001 (0.008..0.009) | 0.007 ± 0.001 (0.007..0.008) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.26 | 0.15 | 0.81 | 0.46 | 0.10 | 0.24 | 0.48 | 1.8 | 4.1 | ok | 41 | 37 |
| 2 | 3.00 | 0.19 | 0.67 | 0.33 | 0.06 | 0.55 | 0.66 | 1.5 | 7.9 | ok | 40 | 38 |
| **mean** | 2.63 | 0.17 | 0.74 | 0.39 | 0.08 | 0.39 | 0.57 | 1.6 | 6.0 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.21 (450 Myr) | – |
| 2 | -0.21 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.89 | 0.74 |
| 100 | 0.74 | 0.55 |
| 150 | 0.61 | 0.39 |
| 200 | 0.50 | 0.25 |
| 250 | 0.39 | 0.12 |
| 300 | 0.31 | 0.01 |
| 350 | 0.23 | -0.08 |
| 400 | 0.16 | -0.16 |
| 450 | 0.11 | -0.21 |

## Final region sizes (% of surface, largest first)

- seed 1: 18.9, 15.6, 1.0, 0.2, 0.1
- seed 2: 25.3, 3.2, 0.1, 0.0
