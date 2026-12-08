# Tectonics batch: sweep_slabPull_lo

- Date: 2026-11-28 20:26
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 25.5 ± 2.7 (23.6..27.4) | 28.0 ± 4.9 (24.6..31.4) | 32.7 ± 5.1 (29.1..36.3) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.2 ± 0.3 (0.0..0.5) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 1.5 ± 0.7 (1.0..2.0) | 2.0 ± 0.0 (2.0..2.0) |
| fragments | 7.5 ± 2.1 (6.0..9.0) | 11.0 ± 8.5 (5.0..17.0) | 3.5 ± 2.1 (2.0..5.0) |
| largest region % of surface | 23.5 ± 3.9 (20.8..26.3) | 20.4 ± 4.3 (17.4..23.5) | 23.5 ± 6.9 (18.5..28.4) |
| largest share of continental % | 92 ± 6 (88..96) | 75 ± 28 (55..96) | 71 ± 10 (64..78) |
| aggregation | 0.63 ± 0.05 (0.60..0.66) | 0.48 ± 0.27 (0.28..0.67) | 0.36 ± 0.00 (0.35..0.36) |
| continental thickness km | 45.8 ± 3.5 (43.3..48.3) | 45.0 ± 4.6 (41.7..48.3) | 39.8 ± 0.9 (39.2..40.5) |
| oceanic thickness km | 8.6 ± 0.3 (8.4..8.9) | 7.6 ± 1.9 (6.2..9.0) | 7.5 ± 0.3 (7.2..7.7) |
| elevation contrast km | 6.70 ± 0.63 (6.25..7.14) | 6.92 ± 1.19 (6.08..7.77) | 6.30 ± 0.20 (6.16..6.44) |
| continental age Myr | 476 ± 6 (472..480) | 896 ± 33 (873..920) | 1300 ± 26 (1282..1318) |
| oceanic age Myr | 258 ± 14 (248..268) | 338 ± 56 (299..378) | 260 ± 15 (250..271) |
| continental speed / velRef | 1.22 ± 0.63 (0.78..1.67) | 0.94 ± 0.37 (0.68..1.20) | 0.95 ± 0.32 (0.73..1.18) |
| |ledger residual| | 8.8E-010 ± 1.2E-009 (5.1E-011..1.7E-009) | 2.7E-009 ± 1.3E-009 (1.8E-009..3.6E-009) | 5.6E-009 ± 6.6E-010 (5.1E-009..6.1E-009) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.005 ± 0.000 (0.004..0.005) | 0.008 ± 0.000 (0.007..0.008) | 0.008 ± 0.000 (0.008..0.008) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.65 | 0.05 | 0.78 | 0.37 | -0.17 | 0.44 | 0.64 | 1.8 | 6.5 | ok | 42 | 36 |
| 2 | 3.17 | 0.26 | 0.68 | 0.36 | 0.12 | 0.55 | 0.68 | 1.5 | 5.5 | ok | 40 | 37 |
| **mean** | 2.91 | 0.15 | 0.73 | 0.37 | -0.02 | 0.49 | 0.66 | 1.6 | 6.0 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.20 (450 Myr) | – |
| 2 | -0.09 (250 Myr) | 0.04 (400 Myr) |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.89 | 0.70 |
| 100 | 0.73 | 0.44 |
| 150 | 0.59 | 0.23 |
| 200 | 0.47 | 0.09 |
| 250 | 0.37 | -0.02 |
| 300 | 0.28 | -0.08 |
| 350 | 0.20 | -0.08 |
| 400 | 0.12 | -0.07 |
| 450 | 0.05 | -0.08 |

## Final region sizes (% of surface, largest first)

- seed 1: 28.4, 7.4, 0.1, 0.1
- seed 2: 18.5, 9.0, 0.5, 0.2, 0.1, 0.1, 0.0
