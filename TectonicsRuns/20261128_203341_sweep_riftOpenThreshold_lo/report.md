# Tectonics batch: sweep_riftOpenThreshold_lo

- Date: 2026-11-28 20:35
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 26.7 ± 2.0 (25.2..28.1) | 32.7 ± 2.1 (31.2..34.3) | 32.8 ± 0.2 (32.7..32.9) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.1) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 1.5 ± 0.7 (1.0..2.0) | 2.5 ± 0.7 (2.0..3.0) |
| fragments | 3.5 ± 0.7 (3.0..4.0) | 4.0 ± 1.4 (3.0..5.0) | 3.0 ± 0.0 (3.0..3.0) |
| largest region % of surface | 25.3 ± 2.5 (23.5..27.1) | 30.6 ± 0.1 (30.5..30.6) | 29.4 ± 1.5 (28.4..30.5) |
| largest share of continental % | 95 ± 2 (93..96) | 94 ± 6 (89..98) | 90 ± 4 (87..93) |
| aggregation | 0.62 ± 0.04 (0.59..0.65) | 0.56 ± 0.09 (0.49..0.62) | 0.55 ± 0.02 (0.53..0.56) |
| continental thickness km | 44.6 ± 4.7 (41.3..47.9) | 41.8 ± 2.2 (40.3..43.3) | 43.3 ± 3.6 (40.8..45.9) |
| oceanic thickness km | 9.6 ± 0.1 (9.5..9.7) | 8.0 ± 0.7 (7.5..8.4) | 7.4 ± 0.0 (7.3..7.4) |
| elevation contrast km | 6.41 ± 0.42 (6.12..6.70) | 6.24 ± 0.04 (6.21..6.27) | 6.81 ± 0.54 (6.43..7.19) |
| continental age Myr | 478 ± 1 (477..479) | 867 ± 25 (849..884) | 1276 ± 55 (1238..1315) |
| oceanic age Myr | 256 ± 47 (223..288) | 225 ± 52 (188..262) | 249 ± 50 (214..285) |
| continental speed / velRef | 0.88 ± 0.18 (0.75..1.00) | 0.88 ± 0.32 (0.66..1.10) | 0.63 ± 0.03 (0.61..0.65) |
| |ledger residual| | 6.1E-009 ± 3.8E-009 (3.4E-009..8.8E-009) | 4.0E-009 ± 2.2E-009 (2.4E-009..5.5E-009) | 3.4E-009 ± 1.1E-009 (2.6E-009..4.2E-009) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.005 ± 0.000 (0.005..0.005) | 0.007 ± 0.001 (0.007..0.008) | 0.007 ± 0.001 (0.006..0.008) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.86 | -0.14 | 0.75 | 0.26 | -0.20 | 0.56 | 0.61 | 2.0 | 5.0 | ok | 42 | 36 |
| 2 | 3.23 | 0.22 | 0.54 | 0.03 | -0.15 | 0.48 | 0.62 | 2.5 | 6.0 | ok | 41 | 37 |
| **mean** | 3.04 | 0.04 | 0.65 | 0.14 | -0.18 | 0.52 | 0.61 | 2.3 | 5.5 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.05 (450 Myr) | – |
| 2 | -0.22 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.86 | 0.77 |
| 100 | 0.65 | 0.59 |
| 150 | 0.45 | 0.42 |
| 200 | 0.28 | 0.27 |
| 250 | 0.14 | 0.14 |
| 300 | 0.03 | 0.04 |
| 350 | -0.05 | -0.05 |
| 400 | -0.11 | -0.10 |
| 450 | -0.15 | -0.13 |

## Final region sizes (% of surface, largest first)

- seed 1: 30.5, 2.0, 0.2, 0.1, 0.0
- seed 2: 28.4, 1.9, 1.5, 0.1, 0.0, 0.0
