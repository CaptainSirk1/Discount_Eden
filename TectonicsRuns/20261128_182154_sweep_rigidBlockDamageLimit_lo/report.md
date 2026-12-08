# Tectonics batch: sweep_rigidBlockDamageLimit_lo

- Date: 2026-11-28 18:23
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 28.0 ± 2.1 (26.5..29.4) | 29.8 ± 7.0 (24.8..34.7) | 30.5 ± 5.0 (26.9..34.0) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| continents | 1.5 ± 0.7 (1.0..2.0) | 1.0 ± 0.0 (1.0..1.0) | 1.0 ± 0.0 (1.0..1.0) |
| fragments | 3.0 ± 2.8 (1.0..5.0) | 4.0 ± 1.4 (3.0..5.0) | 2.5 ± 0.7 (2.0..3.0) |
| largest region % of surface | 20.7 ± 11.7 (12.5..29.0) | 28.9 ± 7.1 (23.8..33.9) | 29.4 ± 5.8 (25.3..33.5) |
| largest share of continental % | 73 ± 36 (47..99) | 97 ± 1 (96..98) | 96 ± 3 (94..98) |
| aggregation | 0.47 ± 0.01 (0.47..0.48) | 0.45 ± 0.37 (0.19..0.71) | 0.47 ± 0.15 (0.36..0.58) |
| continental thickness km | 40.1 ± 5.9 (35.9..44.2) | 43.8 ± 6.3 (39.4..48.3) | 42.9 ± 2.6 (41.0..44.7) |
| oceanic thickness km | 9.2 ± 1.2 (8.4..10.1) | 6.6 ± 0.8 (6.1..7.2) | 6.1 ± 0.6 (5.7..6.5) |
| elevation contrast km | 5.96 ± 1.12 (5.17..6.75) | 7.08 ± 1.06 (6.33..7.82) | 7.11 ± 0.16 (7.00..7.23) |
| continental age Myr | 480 ± 1 (479..481) | 898 ± 59 (856..940) | 1325 ± 104 (1251..1399) |
| oceanic age Myr | 282 ± 18 (270..295) | 337 ± 71 (286..387) | 411 ± 138 (314..508) |
| continental speed / velRef | 0.88 ± 0.98 (0.18..1.57) | 0.51 ± 0.28 (0.31..0.71) | 0.22 ± 0.11 (0.15..0.30) |
| |ledger residual| | 6.0E-009 ± 7.4E-009 (7.6E-010..1.1E-008) | 1.0E-008 ± 6.3E-009 (5.8E-009..1.5E-008) | 8.4E-009 ± 9.8E-009 (1.5E-009..1.5E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.006 ± 0.001 (0.005..0.006) | 0.008 ± 0.001 (0.007..0.008) | 0.008 ± 0.001 (0.007..0.009) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.27 | 0.13 | 0.83 | 0.49 | 0.04 | 0.30 | 0.47 | 1.4 | 2.9 | ok | 41 | 37 |
| 2 | 2.97 | 0.22 | 0.65 | 0.31 | -0.01 | 0.54 | 0.72 | 2.0 | 6.8 | ok | 40 | 38 |
| **mean** | 2.62 | 0.18 | 0.74 | 0.40 | 0.01 | 0.42 | 0.59 | 1.7 | 4.8 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.04 (450 Myr) | – |
| 2 | -0.29 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.89 | 0.72 |
| 100 | 0.74 | 0.48 |
| 150 | 0.62 | 0.32 |
| 200 | 0.51 | 0.20 |
| 250 | 0.40 | 0.09 |
| 300 | 0.30 | -0.01 |
| 350 | 0.21 | -0.09 |
| 400 | 0.14 | -0.14 |
| 450 | 0.07 | -0.16 |

## Final region sizes (% of surface, largest first)

- seed 1: 33.5, 0.2, 0.1
- seed 2: 25.3, 1.0, 0.2, 0.1
