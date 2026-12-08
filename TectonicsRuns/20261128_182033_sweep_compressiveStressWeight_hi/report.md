# Tectonics batch: sweep_compressiveStressWeight_hi

- Date: 2026-11-28 18:21
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 24.4 ± 0.5 (24.0..24.8) | 25.8 ± 5.5 (21.9..29.7) | 25.2 ± 1.7 (24.0..26.4) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| continents | 2.0 ± 1.4 (1.0..3.0) | 1.5 ± 0.7 (1.0..2.0) | 2.0 ± 0.0 (2.0..2.0) |
| fragments | 4.5 ± 0.7 (4.0..5.0) | 5.5 ± 2.1 (4.0..7.0) | 3.5 ± 3.5 (1.0..6.0) |
| largest region % of surface | 17.9 ± 8.8 (11.7..24.2) | 23.5 ± 3.8 (20.8..26.1) | 20.4 ± 2.0 (19.0..21.8) |
| largest share of continental % | 73 ± 35 (49..98) | 92 ± 5 (88..95) | 81 ± 13 (72..91) |
| aggregation | 0.55 ± 0.08 (0.49..0.60) | 0.61 ± 0.14 (0.52..0.71) | 0.53 ± 0.23 (0.37..0.69) |
| continental thickness km | 44.0 ± 10.2 (36.8..51.2) | 46.8 ± 5.1 (43.2..50.4) | 43.4 ± 4.2 (40.4..46.4) |
| oceanic thickness km | 9.4 ± 1.1 (8.6..10.2) | 6.9 ± 1.2 (6.0..7.8) | 6.4 ± 0.8 (5.9..7.0) |
| elevation contrast km | 6.36 ± 1.51 (5.29..7.42) | 7.27 ± 1.13 (6.47..8.07) | 7.05 ± 0.78 (6.49..7.60) |
| continental age Myr | 474 ± 6 (470..479) | 857 ± 24 (841..874) | 1259 ± 58 (1218..1300) |
| oceanic age Myr | 268 ± 14 (258..278) | 304 ± 39 (277..332) | 322 ± 20 (308..336) |
| continental speed / velRef | 1.15 ± 0.51 (0.80..1.51) | 0.91 ± 0.72 (0.41..1.42) | 0.75 ± 0.26 (0.57..0.94) |
| |ledger residual| | 2.9E-009 ± 5.0E-010 (2.5E-009..3.3E-009) | 9.2E-009 ± 9.9E-009 (2.1E-009..1.6E-008) | 1.6E-008 ± 1.6E-008 (4.7E-009..2.8E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.005 ± 0.000 (0.005..0.005) | 0.007 ± 0.000 (0.007..0.008) | 0.007 ± 0.001 (0.006..0.008) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 3.30 | -0.12 | 0.71 | 0.22 | -0.18 | 0.61 | 0.69 | 1.8 | 4.8 | ok | 41 | 36 |
| 2 | 3.67 | 0.18 | 0.55 | 0.14 | -0.09 | 0.47 | 0.71 | 2.4 | 7.4 | ok | 40 | 37 |
| **mean** | 3.49 | 0.03 | 0.63 | 0.18 | -0.13 | 0.54 | 0.70 | 2.1 | 6.1 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.04 (450 Myr) | – |
| 2 | -0.27 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.84 | 0.75 |
| 100 | 0.63 | 0.55 |
| 150 | 0.45 | 0.39 |
| 200 | 0.30 | 0.25 |
| 250 | 0.18 | 0.14 |
| 300 | 0.08 | 0.05 |
| 350 | 0.01 | -0.04 |
| 400 | -0.05 | -0.10 |
| 450 | -0.09 | -0.15 |

## Final region sizes (% of surface, largest first)

- seed 1: 21.8, 2.0, 0.0
- seed 2: 19.0, 5.5, 0.5, 0.3, 0.2, 0.1, 0.0, 0.0
