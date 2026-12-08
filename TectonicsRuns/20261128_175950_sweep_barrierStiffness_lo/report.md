# Tectonics batch: sweep_barrierStiffness_lo

- Date: 2026-11-28 18:01
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 28.2 ± 2.2 (26.6..29.7) | 29.2 ± 7.3 (24.1..34.3) | 31.8 ± 3.5 (29.3..34.3) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.1 ± 0.0 (0.1..0.1) |
| continents | 1.5 ± 0.7 (1.0..2.0) | 1.0 ± 0.0 (1.0..1.0) | 1.5 ± 0.7 (1.0..2.0) |
| fragments | 3.5 ± 4.9 (0.0..7.0) | 4.5 ± 0.7 (4.0..5.0) | 5.5 ± 0.7 (5.0..6.0) |
| largest region % of surface | 21.0 ± 11.9 (12.6..29.3) | 28.3 ± 7.4 (23.1..33.5) | 28.2 ± 7.5 (22.9..33.5) |
| largest share of continental % | 73 ± 37 (47..99) | 97 ± 1 (96..98) | 88 ± 14 (78..98) |
| aggregation | 0.47 ± 0.00 (0.47..0.47) | 0.45 ± 0.38 (0.18..0.72) | 0.37 ± 0.02 (0.35..0.38) |
| continental thickness km | 40.0 ± 5.6 (36.1..44.0) | 44.3 ± 6.9 (39.4..49.2) | 40.4 ± 0.9 (39.8..41.0) |
| oceanic thickness km | 9.1 ± 1.1 (8.3..9.9) | 6.9 ± 0.8 (6.3..7.4) | 7.1 ± 0.4 (6.8..7.4) |
| elevation contrast km | 5.99 ± 1.04 (5.25..6.72) | 7.01 ± 1.04 (6.28..7.74) | 6.49 ± 0.13 (6.40..6.58) |
| continental age Myr | 478 ± 2 (477..480) | 892 ± 59 (850..934) | 1292 ± 116 (1210..1375) |
| oceanic age Myr | 282 ± 11 (275..290) | 308 ± 81 (251..365) | 292 ± 145 (189..394) |
| continental speed / velRef | 0.87 ± 0.97 (0.18..1.55) | 0.68 ± 0.19 (0.54..0.82) | 0.59 ± 0.67 (0.12..1.07) |
| |ledger residual| | 4.5E-009 ± 4.0E-009 (1.7E-009..7.3E-009) | 1.1E-008 ± 4.7E-009 (7.2E-009..1.4E-008) | 6.7E-009 ± 2.3E-009 (5.1E-009..8.3E-009) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.006 ± 0.001 (0.005..0.006) | 0.009 ± 0.001 (0.008..0.009) | 0.008 ± 0.001 (0.007..0.009) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.22 | 0.20 | 0.83 | 0.50 | 0.12 | 0.29 | 0.47 | 1.3 | 3.9 | ok | 41 | 36 |
| 2 | 3.37 | 0.28 | 0.58 | 0.28 | 0.06 | 0.52 | 0.72 | 2.3 | 8.1 | ok | 40 | 37 |
| **mean** | 2.79 | 0.24 | 0.71 | 0.39 | 0.09 | 0.41 | 0.59 | 1.8 | 6.0 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.13 (450 Myr) | – |
| 2 | -0.18 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.87 | 0.71 |
| 100 | 0.71 | 0.50 |
| 150 | 0.58 | 0.33 |
| 200 | 0.47 | 0.19 |
| 250 | 0.39 | 0.09 |
| 300 | 0.32 | 0.00 |
| 350 | 0.26 | -0.06 |
| 400 | 0.21 | -0.12 |
| 450 | 0.15 | -0.16 |

## Final region sizes (% of surface, largest first)

- seed 1: 33.5, 0.2, 0.2, 0.1, 0.1, 0.0
- seed 2: 22.9, 4.3, 0.6, 0.2, 0.1, 0.1, 0.1, 0.1
