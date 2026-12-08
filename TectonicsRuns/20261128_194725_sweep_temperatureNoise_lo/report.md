# Tectonics batch: sweep_temperatureNoise_lo

- Date: 2026-11-28 19:48
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 27.2 ± 1.0 (26.5..27.9) | 27.2 ± 3.1 (25.0..29.4) | 27.9 ± 0.4 (27.6..28.2) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.1 ± 0.1 (0.0..0.1) |
| continents | 1.5 ± 0.7 (1.0..2.0) | 1.0 ± 0.0 (1.0..1.0) | 2.0 ± 1.4 (1.0..3.0) |
| fragments | 5.5 ± 0.7 (5.0..6.0) | 6.5 ± 3.5 (4.0..9.0) | 1.5 ± 0.7 (1.0..2.0) |
| largest region % of surface | 22.5 ± 6.0 (18.3..26.7) | 25.8 ± 2.4 (24.2..27.5) | 25.4 ± 2.6 (23.6..27.2) |
| largest share of continental % | 82 ± 19 (69..96) | 95 ± 2 (94..97) | 91 ± 11 (84..99) |
| aggregation | 0.52 ± 0.09 (0.46..0.58) | 0.62 ± 0.13 (0.53..0.72) | 0.61 ± 0.08 (0.56..0.67) |
| continental thickness km | 41.8 ± 8.0 (36.2..47.4) | 46.2 ± 1.9 (44.9..47.5) | 46.9 ± 6.0 (42.7..51.1) |
| oceanic thickness km | 9.3 ± 1.1 (8.5..10.1) | 7.3 ± 1.3 (6.3..8.2) | 6.5 ± 0.3 (6.2..6.7) |
| elevation contrast km | 6.10 ± 1.24 (5.22..6.97) | 7.09 ± 0.70 (6.60..7.59) | 7.49 ± 0.63 (7.05..7.94) |
| continental age Myr | 479 ± 0 (479..479) | 880 ± 21 (865..895) | 1244 ± 8 (1238..1250) |
| oceanic age Myr | 261 ± 15 (251..272) | 318 ± 91 (254..383) | 292 ± 89 (229..355) |
| continental speed / velRef | 1.17 ± 0.56 (0.77..1.56) | 0.78 ± 0.76 (0.24..1.32) | 0.66 ± 0.19 (0.52..0.79) |
| |ledger residual| | 2.7E-010 ± 3.2E-011 (2.5E-010..2.9E-010) | 3.8E-009 ± 1.6E-009 (2.6E-009..5.0E-009) | 8.5E-009 ± 6.7E-009 (3.8E-009..1.3E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.004 ± 0.000 (0.004..0.004) | 0.007 ± 0.000 (0.007..0.007) | 0.007 ± 0.000 (0.007..0.007) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 3.04 | -0.09 | 0.73 | 0.31 | -0.19 | 0.61 | 0.67 | 1.5 | 4.3 | ok | 45 | 33 |
| 2 | 3.14 | 0.31 | 0.63 | 0.22 | -0.08 | 0.56 | 0.72 | 2.3 | 7.1 | ok | 42 | 35 |
| **mean** | 3.09 | 0.11 | 0.68 | 0.27 | -0.14 | 0.59 | 0.69 | 1.9 | 5.7 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | 0.03 (450 Myr) | – |
| 2 | -0.21 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.87 | 0.71 |
| 100 | 0.68 | 0.53 |
| 150 | 0.52 | 0.39 |
| 200 | 0.38 | 0.26 |
| 250 | 0.27 | 0.15 |
| 300 | 0.16 | 0.06 |
| 350 | 0.08 | -0.01 |
| 400 | 0.00 | -0.05 |
| 450 | -0.07 | -0.09 |

## Final region sizes (% of surface, largest first)

- seed 1: 27.2, 0.1
- seed 2: 23.6, 2.6, 1.0, 0.3, 0.1
