# Tectonics batch: sweep_barrierStart_lo

- Date: 2026-11-28 17:58
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 25.5 ± 2.3 (23.9..27.1) | 27.5 ± 7.0 (22.6..32.5) | 29.7 ± 4.5 (26.5..32.9) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.2 ± 0.2 (0.0..0.4) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 2.5 ± 2.1 (1.0..4.0) | 2.0 ± 0.0 (2.0..2.0) |
| fragments | 8.5 ± 7.8 (3.0..14.0) | 6.5 ± 4.9 (3.0..10.0) | 4.0 ± 4.2 (1.0..7.0) |
| largest region % of surface | 23.3 ± 4.2 (20.3..26.3) | 20.6 ± 1.9 (19.2..21.9) | 26.9 ± 6.1 (22.6..31.3) |
| largest share of continental % | 91 ± 8 (85..97) | 78 ± 27 (59..97) | 90 ± 7 (85..95) |
| aggregation | 0.61 ± 0.03 (0.59..0.64) | 0.53 ± 0.26 (0.34..0.71) | 0.53 ± 0.06 (0.49..0.57) |
| continental thickness km | 45.8 ± 4.5 (42.6..49.0) | 47.2 ± 8.0 (41.6..52.8) | 44.8 ± 1.2 (43.9..45.6) |
| oceanic thickness km | 8.9 ± 0.3 (8.6..9.1) | 7.3 ± 2.0 (5.9..8.7) | 6.5 ± 0.2 (6.3..6.6) |
| elevation contrast km | 6.61 ± 0.74 (6.08..7.13) | 7.31 ± 1.62 (6.16..8.45) | 7.20 ± 0.11 (7.12..7.28) |
| continental age Myr | 472 ± 9 (465..478) | 865 ± 40 (836..893) | 1184 ± 105 (1110..1258) |
| oceanic age Myr | 242 ± 8 (237..248) | 335 ± 61 (292..378) | 261 ± 61 (217..304) |
| continental speed / velRef | 1.29 ± 0.71 (0.79..1.79) | 0.65 ± 0.54 (0.27..1.03) | 0.35 ± 0.09 (0.29..0.42) |
| |ledger residual| | 1.1E-008 ± 8.5E-009 (4.7E-009..1.7E-008) | 1.3E-008 ± 1.5E-008 (2.4E-009..2.4E-008) | 2.5E-008 ± 1.1E-008 (1.8E-008..3.3E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.005 ± 0.001 (0.005..0.006) | 0.008 ± 0.001 (0.007..0.008) | 0.008 ± 0.001 (0.007..0.009) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.88 | 0.04 | 0.74 | 0.26 | -0.17 | 0.46 | 0.63 | 3.2 | 5.7 | ok | 18001 | 0 |
| 2 | 3.67 | 0.08 | 0.64 | 0.24 | -0.06 | 0.58 | 0.72 | 1.6 | 6.9 | ok | 44 | 34 |
| **mean** | 3.28 | 0.06 | 0.69 | 0.25 | -0.12 | 0.52 | 0.67 | 2.4 | 6.3 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.04 (450 Myr) | – |
| 2 | -0.16 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.88 | 0.70 |
| 100 | 0.69 | 0.52 |
| 150 | 0.52 | 0.36 |
| 200 | 0.37 | 0.24 |
| 250 | 0.25 | 0.13 |
| 300 | 0.14 | 0.04 |
| 350 | 0.06 | -0.02 |
| 400 | -0.01 | -0.06 |
| 450 | -0.07 | -0.10 |

## Final region sizes (% of surface, largest first)

- seed 1: 31.3, 1.3, 0.0
- seed 2: 22.6, 1.3, 0.6, 0.5, 0.4, 0.2, 0.2, 0.1, 0.1
