# Tectonics batch: sweep_erosionDiffusivityKm2PerMyr_hi

- Date: 2026-11-28 19:05
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 3200 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 28.0 ± 0.1 (28.0..28.0) | 29.1 ± 3.9 (26.3..31.9) | 32.3 ± 1.5 (31.2..33.4) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| continents | 1.5 ± 0.7 (1.0..2.0) | 1.5 ± 0.7 (1.0..2.0) | 2.0 ± 0.0 (2.0..2.0) |
| fragments | 5.5 ± 3.5 (3.0..8.0) | 5.5 ± 2.1 (4.0..7.0) | 2.0 ± 2.8 (0.0..4.0) |
| largest region % of surface | 20.3 ± 9.7 (13.5..27.1) | 26.1 ± 1.3 (25.2..27.0) | 29.2 ± 1.3 (28.2..30.1) |
| largest share of continental % | 73 ± 35 (48..97) | 90 ± 8 (85..96) | 90 ± 0 (90..90) |
| aggregation | 0.53 ± 0.08 (0.47..0.59) | 0.59 ± 0.15 (0.49..0.69) | 0.46 ± 0.08 (0.40..0.52) |
| continental thickness km | 41.1 ± 8.7 (35.0..47.3) | 44.6 ± 2.5 (42.8..46.4) | 41.8 ± 3.2 (39.5..44.1) |
| oceanic thickness km | 9.4 ± 0.9 (8.7..10.1) | 7.3 ± 1.5 (6.2..8.3) | 6.5 ± 0.4 (6.2..6.8) |
| elevation contrast km | 5.99 ± 1.32 (5.06..6.93) | 6.92 ± 0.89 (6.29..7.55) | 6.91 ± 0.33 (6.68..7.15) |
| continental age Myr | 474 ± 2 (472..475) | 853 ± 16 (842..865) | 1233 ± 28 (1214..1253) |
| oceanic age Myr | 263 ± 11 (256..271) | 309 ± 37 (283..335) | 368 ± 13 (359..377) |
| continental speed / velRef | 1.16 ± 0.57 (0.76..1.57) | 0.71 ± 0.64 (0.25..1.16) | 0.30 ± 0.18 (0.17..0.43) |
| |ledger residual| | 8.8E-009 ± 9.8E-010 (8.1E-009..9.5E-009) | 8.8E-009 ± 1.2E-008 (6.2E-010..1.7E-008) | 1.1E-008 ± 1.5E-008 (1.2E-009..2.2E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.005 ± 0.000 (0.005..0.005) | 0.008 ± 0.000 (0.007..0.008) | 0.008 ± 0.001 (0.007..0.009) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.73 | -0.07 | 0.77 | 0.34 | -0.15 | 0.53 | 0.61 | 1.9 | 5.7 | ok | 41 | 36 |
| 2 | 2.89 | 0.29 | 0.66 | 0.28 | -0.05 | 0.48 | 0.70 | 2.0 | 7.7 | ok | 40 | 37 |
| **mean** | 2.81 | 0.11 | 0.72 | 0.31 | -0.10 | 0.51 | 0.66 | 1.9 | 6.7 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.05 (450 Myr) | – |
| 2 | -0.22 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.88 | 0.70 |
| 100 | 0.72 | 0.47 |
| 150 | 0.57 | 0.29 |
| 200 | 0.43 | 0.17 |
| 250 | 0.31 | 0.07 |
| 300 | 0.20 | 0.01 |
| 350 | 0.11 | -0.04 |
| 400 | 0.02 | -0.10 |
| 450 | -0.04 | -0.14 |

## Final region sizes (% of surface, largest first)

- seed 1: 30.1, 2.7, 0.1, 0.1, 0.1, 0.1
- seed 2: 28.2, 2.7
