# Tectonics batch: sweep_planetaryCoolingTimescaleMyr_lo

- Date: 2026-11-28 12:50
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 28.0 ± 1.3 (27.0..28.9) | 30.1 ± 1.3 (29.2..31.0) | 31.4 ± 3.0 (29.3..33.6) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.3 ± 0.3 (0.1..0.5) |
| continents | 1.5 ± 0.7 (1.0..2.0) | 1.5 ± 0.7 (1.0..2.0) | 3.5 ± 0.7 (3.0..4.0) |
| fragments | 5.5 ± 0.7 (5.0..6.0) | 7.5 ± 3.5 (5.0..10.0) | 2.5 ± 2.1 (1.0..4.0) |
| largest region % of surface | 21.1 ± 9.7 (14.2..27.9) | 21.6 ± 9.4 (14.9..28.2) | 21.6 ± 5.1 (18.0..25.2) |
| largest share of continental % | 75 ± 31 (53..96) | 72 ± 34 (48..97) | 70 ± 23 (53..86) |
| aggregation | 0.54 ± 0.06 (0.50..0.58) | 0.50 ± 0.22 (0.35..0.66) | 0.38 ± 0.17 (0.26..0.50) |
| continental thickness km | 40.7 ± 6.4 (36.2..45.2) | 40.7 ± 0.3 (40.5..40.9) | 38.6 ± 0.4 (38.3..38.8) |
| oceanic thickness km | 9.2 ± 1.1 (8.4..10.0) | 7.4 ± 2.3 (5.7..9.0) | 7.2 ± 0.3 (7.0..7.4) |
| elevation contrast km | 6.05 ± 1.06 (5.30..6.80) | 6.53 ± 0.62 (6.09..6.96) | 6.31 ± 0.18 (6.18..6.44) |
| continental age Myr | 482 ± 2 (481..483) | 910 ± 55 (871..948) | 1358 ± 25 (1340..1376) |
| oceanic age Myr | 286 ± 12 (278..295) | 384 ± 124 (296..471) | 394 ± 47 (360..427) |
| continental speed / velRef | 1.04 ± 0.53 (0.66..1.42) | 0.64 ± 0.21 (0.49..0.78) | 0.35 ± 0.05 (0.32..0.39) |
| |ledger residual| | 1.6E-008 ± 1.1E-008 (7.8E-009..2.3E-008) | 9.7E-009 ± 6.4E-009 (5.1E-009..1.4E-008) | 1.5E-008 ± 1.7E-008 (3.0E-009..2.7E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.004 ± 0.000 (0.004..0.004) | 0.007 ± 0.001 (0.007..0.008) | 0.007 ± 0.001 (0.006..0.008) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.36 | 0.18 | 0.83 | 0.50 | 0.12 | 0.35 | 0.60 | 2.1 | 7.6 | ok | 42 | 36 |
| 2 | 2.80 | 0.30 | 0.71 | 0.49 | 0.22 | 0.55 | 0.66 | 2.0 | 5.0 | ok | 40 | 37 |
| **mean** | 2.58 | 0.24 | 0.77 | 0.50 | 0.17 | 0.45 | 0.63 | 2.1 | 6.3 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.06 (450 Myr) | – |
| 2 | -0.04 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.90 | 0.76 |
| 100 | 0.77 | 0.57 |
| 150 | 0.66 | 0.43 |
| 200 | 0.58 | 0.32 |
| 250 | 0.50 | 0.23 |
| 300 | 0.42 | 0.14 |
| 350 | 0.34 | 0.06 |
| 400 | 0.27 | 0.00 |
| 450 | 0.22 | -0.05 |

## Final region sizes (% of surface, largest first)

- seed 1: 18.0, 5.9, 5.4, 2.9, 0.8, 0.1, 0.1, 0.1
- seed 2: 25.2, 1.9, 1.3, 0.3
