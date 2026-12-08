# Tectonics batch: sweep_meshJitter_hi

- Date: 2026-11-28 21:12
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 26.0 ± 1.7 (24.8..27.2) | 30.4 ± 1.9 (29.0..31.8) | 28.7 ± 0.9 (28.1..29.4) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.1 ± 0.1 (0.0..0.1) | 0.1 ± 0.0 (0.1..0.1) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 1.5 ± 0.7 (1.0..2.0) | 3.5 ± 2.1 (2.0..5.0) |
| fragments | 4.0 ± 2.8 (2.0..6.0) | 5.5 ± 2.1 (4.0..7.0) | 2.5 ± 2.1 (1.0..4.0) |
| largest region % of surface | 24.7 ± 2.0 (23.3..26.1) | 28.0 ± 0.5 (27.7..28.4) | 21.4 ± 6.9 (16.5..26.3) |
| largest share of continental % | 95 ± 2 (94..96) | 92 ± 4 (89..95) | 75 ± 26 (56..94) |
| aggregation | 0.61 ± 0.04 (0.59..0.64) | 0.49 ± 0.02 (0.48..0.51) | 0.53 ± 0.20 (0.39..0.67) |
| continental thickness km | 44.5 ± 5.7 (40.5..48.5) | 41.9 ± 2.6 (40.1..43.8) | 44.0 ± 7.7 (38.6..49.4) |
| oceanic thickness km | 8.9 ± 0.3 (8.7..9.1) | 7.3 ± 0.5 (7.0..7.6) | 6.9 ± 1.4 (5.9..7.9) |
| elevation contrast km | 6.61 ± 0.63 (6.16..7.05) | 6.58 ± 0.01 (6.57..6.58) | 6.93 ± 1.23 (6.06..7.80) |
| continental age Myr | 479 ± 1 (478..480) | 882 ± 17 (870..894) | 1311 ± 33 (1288..1335) |
| oceanic age Myr | 286 ± 57 (246..326) | 296 ± 44 (265..327) | 315 ± 32 (293..338) |
| continental speed / velRef | 0.83 ± 0.14 (0.74..0.93) | 0.76 ± 0.76 (0.22..1.30) | 0.81 ± 0.14 (0.71..0.91) |
| |ledger residual| | 1.1E-008 ± 4.9E-009 (7.3E-009..1.4E-008) | 1.6E-008 ± 8.2E-009 (1.0E-008..2.2E-008) | 1.2E-008 ± 3.2E-009 (9.5E-009..1.4E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.005 ± 0.000 (0.005..0.005) | 0.007 ± 0.001 (0.007..0.007) | 0.007 ± 0.000 (0.007..0.007) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.97 | -0.04 | 0.74 | 0.28 | -0.09 | 0.59 | 0.67 | 2.0 | 5.0 | ok | 40 | 37 |
| 2 | 2.62 | 0.43 | 0.71 | 0.44 | 0.25 | 0.44 | 0.53 | 2.1 | 5.2 | ok | 40 | 38 |
| **mean** | 2.79 | 0.20 | 0.73 | 0.36 | 0.08 | 0.51 | 0.60 | 2.0 | 5.1 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.03 (450 Myr) | – |
| 2 | -0.14 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.89 | 0.74 |
| 100 | 0.73 | 0.53 |
| 150 | 0.58 | 0.35 |
| 200 | 0.46 | 0.20 |
| 250 | 0.36 | 0.08 |
| 300 | 0.28 | -0.01 |
| 350 | 0.22 | -0.05 |
| 400 | 0.17 | -0.07 |
| 450 | 0.12 | -0.09 |

## Final region sizes (% of surface, largest first)

- seed 1: 26.3, 1.5, 0.1
- seed 2: 16.5, 3.6, 3.1, 3.1, 1.6, 0.7, 0.1, 0.1, 0.1
