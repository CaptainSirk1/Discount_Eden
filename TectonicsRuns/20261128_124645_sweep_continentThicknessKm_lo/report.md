# Tectonics batch: sweep_continentThicknessKm_lo

- Date: 2026-11-28 12:48
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 57.2 ± 7.9 (51.6..62.8) | 53.5 ± 11.7 (45.2..61.7) | 62.4 ± 9.4 (55.7..69.1) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| continents | 2.0 ± 0.0 (2.0..2.0) | 1.0 ± 0.0 (1.0..1.0) | 1.5 ± 0.7 (1.0..2.0) |
| fragments | 9.0 ± 8.5 (3.0..15.0) | 6.5 ± 0.7 (6.0..7.0) | 5.0 ± 0.0 (5.0..5.0) |
| largest region % of surface | 50.1 ± 12.0 (41.6..58.6) | 50.9 ± 12.3 (42.2..59.6) | 60.4 ± 11.4 (52.4..68.5) |
| largest share of continental % | 87 ± 9 (81..93) | 95 ± 2 (93..97) | 97 ± 4 (94..99) |
| aggregation | 0.27 ± 0.08 (0.21..0.32) | 0.35 ± 0.12 (0.26..0.43) | 0.17 ± 0.11 (0.10..0.25) |
| continental thickness km | 29.4 ± 0.2 (29.3..29.6) | 34.7 ± 4.2 (31.8..37.7) | 31.8 ± 2.5 (30.0..33.5) |
| oceanic thickness km | 6.9 ± 0.2 (6.8..7.0) | 6.6 ± 0.0 (6.6..6.6) | 6.9 ± 0.1 (6.8..7.0) |
| elevation contrast km | 4.75 ± 0.00 (4.75..4.75) | 5.77 ± 0.48 (5.43..6.10) | 5.31 ± 0.35 (5.06..5.55) |
| continental age Myr | 463 ± 20 (449..476) | 856 ± 56 (816..895) | 1212 ± 52 (1175..1249) |
| oceanic age Myr | 156 ± 13 (147..165) | 196 ± 7 (191..201) | 220 ± 2 (219..222) |
| continental speed / velRef | 0.85 ± 0.50 (0.50..1.20) | 0.40 ± 0.28 (0.20..0.60) | 0.43 ± 0.15 (0.32..0.54) |
| |ledger residual| | 3.9E-009 ± 1.5E-009 (2.8E-009..5.0E-009) | 3.6E-009 ± 2.6E-011 (3.5E-009..3.6E-009) | 1.2E-008 ± 7.8E-009 (6.7E-009..1.8E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.007 ± 0.001 (0.006..0.007) | 0.005 ± 0.000 (0.005..0.006) | 0.008 ± 0.003 (0.006..0.010) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 1.50 | 0.41 | 0.80 | 0.51 | 0.31 | 0.21 | 0.27 | 1.6 | 5.8 | ok | 40 | 37 |
| 2 | 1.93 | 0.43 | 0.76 | 0.48 | 0.20 | 0.37 | 0.50 | 1.8 | 6.5 | ok | 40 | 37 |
| **mean** | 1.71 | 0.42 | 0.78 | 0.49 | 0.26 | 0.29 | 0.39 | 1.7 | 6.2 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.42 (450 Myr) | – |
| 2 | -0.21 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.90 | 0.70 |
| 100 | 0.78 | 0.45 |
| 150 | 0.67 | 0.27 |
| 200 | 0.58 | 0.12 |
| 250 | 0.49 | -0.03 |
| 300 | 0.42 | -0.15 |
| 350 | 0.36 | -0.24 |
| 400 | 0.32 | -0.30 |
| 450 | 0.28 | -0.32 |

## Final region sizes (% of surface, largest first)

- seed 1: 68.5, 0.1, 0.1, 0.1, 0.0, 0.0
- seed 2: 52.4, 2.1, 0.1, 0.1, 0.1, 0.1, 0.0
