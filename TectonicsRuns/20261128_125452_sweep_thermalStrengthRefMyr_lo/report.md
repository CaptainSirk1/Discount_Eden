# Tectonics batch: sweep_thermalStrengthRefMyr_lo

- Date: 2026-11-28 12:56
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 29.3 ± 1.3 (28.4..30.3) | 28.1 ± 1.4 (27.1..29.1) | 29.0 ± 1.3 (28.1..30.0) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.1) | 0.0 ± 0.0 (0.0..0.1) |
| continents | 1.5 ± 0.7 (1.0..2.0) | 1.5 ± 0.7 (1.0..2.0) | 1.5 ± 0.7 (1.0..2.0) |
| fragments | 6.0 ± 1.4 (5.0..7.0) | 6.0 ± 4.2 (3.0..9.0) | 0.5 ± 0.7 (0.0..1.0) |
| largest region % of surface | 21.6 ± 10.6 (14.1..29.1) | 24.2 ± 2.3 (22.6..25.8) | 28.0 ± 0.1 (27.9..28.1) |
| largest share of continental % | 73 ± 33 (49..96) | 86 ± 12 (78..95) | 97 ± 4 (94..99) |
| aggregation | 0.53 ± 0.06 (0.49..0.57) | 0.58 ± 0.16 (0.47..0.69) | 0.62 ± 0.05 (0.58..0.65) |
| continental thickness km | 40.2 ± 5.2 (36.6..43.9) | 45.1 ± 1.0 (44.3..45.8) | 46.6 ± 0.5 (46.2..46.9) |
| oceanic thickness km | 9.0 ± 0.9 (8.3..9.6) | 7.3 ± 1.7 (6.2..8.5) | 5.8 ± 0.6 (5.4..6.2) |
| elevation contrast km | 6.04 ± 0.86 (5.43..6.65) | 6.90 ± 0.65 (6.45..7.36) | 7.65 ± 0.17 (7.53..7.77) |
| continental age Myr | 482 ± 2 (480..484) | 894 ± 26 (875..912) | 1266 ± 31 (1244..1288) |
| oceanic age Myr | 282 ± 15 (272..292) | 307 ± 73 (255..358) | 302 ± 35 (277..326) |
| continental speed / velRef | 1.09 ± 0.62 (0.65..1.53) | 0.91 ± 0.26 (0.72..1.09) | 0.21 ± 0.09 (0.15..0.27) |
| |ledger residual| | 8.3E-009 ± 4.7E-009 (5.0E-009..1.2E-008) | 1.5E-008 ± 1.1E-009 (1.4E-008..1.6E-008) | 2.7E-008 ± 2.5E-009 (2.5E-008..2.9E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.005 ± 0.000 (0.005..0.005) | 0.008 ± 0.001 (0.007..0.009) | 0.008 ± 0.001 (0.007..0.008) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 3.04 | -0.20 | 0.74 | 0.23 | -0.27 | 0.53 | 0.58 | 1.7 | 5.3 | ok | 42 | 36 |
| 2 | 3.03 | 0.16 | 0.70 | 0.43 | 0.08 | 0.60 | 0.69 | 1.2 | 3.3 | ok | 41 | 37 |
| **mean** | 3.04 | -0.02 | 0.72 | 0.33 | -0.09 | 0.56 | 0.63 | 1.5 | 4.3 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | 0.08 (450 Myr) | – |
| 2 | -0.09 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.88 | 0.76 |
| 100 | 0.72 | 0.59 |
| 150 | 0.58 | 0.46 |
| 200 | 0.45 | 0.36 |
| 250 | 0.33 | 0.27 |
| 300 | 0.22 | 0.19 |
| 350 | 0.12 | 0.12 |
| 400 | 0.03 | 0.05 |
| 450 | -0.04 | 0.00 |

## Final region sizes (% of surface, largest first)

- seed 1: 28.1, 1.8
- seed 2: 27.9, 0.0
