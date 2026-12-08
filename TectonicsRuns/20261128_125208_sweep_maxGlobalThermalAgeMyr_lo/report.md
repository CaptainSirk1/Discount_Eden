# Tectonics batch: sweep_maxGlobalThermalAgeMyr_lo

- Date: 2026-11-28 12:53
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 27.1 ± 2.1 (25.6..28.6) | 29.6 ± 6.4 (25.1..34.1) | 30.7 ± 4.5 (27.6..33.9) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.2 ± 0.2 (0.0..0.3) |
| continents | 2.5 ± 2.1 (1.0..4.0) | 2.5 ± 0.7 (2.0..3.0) | 2.5 ± 0.7 (2.0..3.0) |
| fragments | 4.5 ± 4.9 (1.0..8.0) | 3.0 ± 1.4 (2.0..4.0) | 1.5 ± 2.1 (0.0..3.0) |
| largest region % of surface | 20.5 ± 10.9 (12.8..28.2) | 24.7 ± 6.4 (20.1..29.2) | 27.1 ± 2.3 (25.5..28.8) |
| largest share of continental % | 74 ± 35 (50..99) | 83 ± 4 (80..86) | 89 ± 5 (85..92) |
| aggregation | 0.49 ± 0.03 (0.47..0.52) | 0.40 ± 0.23 (0.24..0.57) | 0.45 ± 0.14 (0.35..0.55) |
| continental thickness km | 40.9 ± 6.0 (36.6..45.1) | 42.4 ± 3.2 (40.1..44.7) | 40.9 ± 0.1 (40.8..41.0) |
| oceanic thickness km | 9.2 ± 0.9 (8.5..9.8) | 6.9 ± 0.5 (6.5..7.2) | 6.8 ± 0.2 (6.7..7.0) |
| elevation contrast km | 6.07 ± 1.02 (5.34..6.79) | 6.78 ± 0.53 (6.41..7.16) | 6.62 ± 0.05 (6.59..6.66) |
| continental age Myr | 474 ± 7 (469..479) | 885 ± 53 (847..922) | 1286 ± 124 (1198..1374) |
| oceanic age Myr | 273 ± 6 (269..278) | 329 ± 29 (309..349) | 282 ± 98 (213..352) |
| continental speed / velRef | 0.83 ± 0.89 (0.20..1.46) | 0.56 ± 0.16 (0.45..0.67) | 0.52 ± 0.01 (0.52..0.53) |
| |ledger residual| | 3.8E-009 ± 5.3E-009 (4.7E-011..7.6E-009) | 4.0E-009 ± 1.1E-009 (3.2E-009..4.8E-009) | 5.7E-009 ± 1.3E-009 (4.8E-009..6.6E-009) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.006 ± 0.001 (0.005..0.006) | 0.008 ± 0.001 (0.007..0.009) | 0.008 ± 0.001 (0.008..0.009) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.30 | 0.30 | 0.82 | 0.51 | 0.24 | 0.31 | 0.46 | 2.4 | 2.6 | ok | 41 | 36 |
| 2 | 3.46 | 0.30 | 0.61 | 0.19 | 0.01 | 0.44 | 0.58 | 3.1 | 6.1 | ok | 40 | 38 |
| **mean** | 2.88 | 0.30 | 0.71 | 0.35 | 0.13 | 0.37 | 0.52 | 2.8 | 4.3 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.10 (400 Myr) | -0.10 (450 Myr) |
| 2 | -0.26 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.88 | 0.73 |
| 100 | 0.71 | 0.53 |
| 150 | 0.57 | 0.34 |
| 200 | 0.45 | 0.19 |
| 250 | 0.35 | 0.05 |
| 300 | 0.28 | -0.05 |
| 350 | 0.23 | -0.13 |
| 400 | 0.19 | -0.17 |
| 450 | 0.16 | -0.18 |

## Final region sizes (% of surface, largest first)

- seed 1: 28.8, 3.5, 1.5
- seed 2: 25.5, 1.4, 0.2, 0.1, 0.0
