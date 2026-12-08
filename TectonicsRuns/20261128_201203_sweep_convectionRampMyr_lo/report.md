# Tectonics batch: sweep_convectionRampMyr_lo

- Date: 2026-11-28 20:13
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 25.6 ± 1.7 (24.4..26.8) | 31.1 ± 4.4 (28.0..34.2) | 32.0 ± 3.8 (29.3..34.7) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.1) | 0.0 ± 0.0 (0.0..0.0) |
| continents | 3.5 ± 2.1 (2.0..5.0) | 1.5 ± 0.7 (1.0..2.0) | 2.5 ± 2.1 (1.0..4.0) |
| fragments | 21.0 ± 18.4 (8.0..34.0) | 3.5 ± 0.7 (3.0..4.0) | 5.0 ± 2.8 (3.0..7.0) |
| largest region % of surface | 15.6 ± 9.1 (9.2..22.0) | 29.3 ± 3.4 (26.9..31.7) | 25.6 ± 3.6 (23.1..28.1) |
| largest share of continental % | 62 ± 39 (34..90) | 95 ± 2 (93..96) | 81 ± 21 (67..96) |
| aggregation | 0.42 ± 0.37 (0.15..0.68) | 0.54 ± 0.12 (0.46..0.62) | 0.50 ± 0.08 (0.44..0.56) |
| continental thickness km | 43.6 ± 11.7 (35.3..51.9) | 40.9 ± 0.4 (40.6..41.1) | 39.8 ± 0.9 (39.1..40.4) |
| oceanic thickness km | 9.5 ± 1.9 (8.2..10.9) | 7.4 ± 0.1 (7.3..7.5) | 6.9 ± 1.1 (6.2..7.7) |
| elevation contrast km | 6.21 ± 2.15 (4.69..7.72) | 6.33 ± 0.18 (6.21..6.46) | 6.51 ± 0.42 (6.22..6.81) |
| continental age Myr | 471 ± 6 (467..475) | 878 ± 16 (867..890) | 1242 ± 74 (1190..1295) |
| oceanic age Myr | 243 ± 56 (204..282) | 208 ± 61 (165..251) | 322 ± 10 (315..329) |
| continental speed / velRef | 1.00 ± 1.26 (0.12..1.89) | 1.10 ± 0.10 (1.03..1.17) | 0.47 ± 0.10 (0.40..0.54) |
| |ledger residual| | 5.1E-009 ± 1.6E-009 (3.9E-009..6.2E-009) | 4.0E-009 ± 2.5E-009 (2.2E-009..5.7E-009) | 2.4E-009 ± 8.6E-010 (1.8E-009..3.1E-009) |
| live convection cells | 12.0 ± 0.0 (12.0..12.0) | 12.0 ± 0.0 (12.0..12.0) | 11.0 ± 0.0 (11.0..11.0) |
| cell temp jitter / step | 0.004 ± 0.001 (0.003..0.005) | 0.008 ± 0.003 (0.006..0.010) | 0.007 ± 0.004 (0.004..0.010) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 12 ± 0 (12..12) | 24 ± 1 (23..24) | 35 ± 0 (35..35) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.87 | -0.12 | 0.70 | 0.28 | -0.20 | 0.52 | 0.68 | 2.0 | 6.2 | ok | 41 | 37 |
| 2 | 3.44 | -0.10 | 0.67 | 0.24 | -0.23 | 0.54 | 0.73 | 1.7 | 8.2 | ok | 40 | 38 |
| **mean** | 3.15 | -0.11 | 0.69 | 0.26 | -0.22 | 0.53 | 0.70 | 1.8 | 7.2 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.17 (450 Myr) | – |
| 2 | -0.23 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.86 | 0.67 |
| 100 | 0.69 | 0.45 |
| 150 | 0.54 | 0.30 |
| 200 | 0.40 | 0.15 |
| 250 | 0.26 | 0.04 |
| 300 | 0.13 | -0.06 |
| 350 | 0.01 | -0.13 |
| 400 | -0.08 | -0.18 |
| 450 | -0.16 | -0.20 |

## Final region sizes (% of surface, largest first)

- seed 1: 23.1, 4.3, 3.8, 1.6, 0.6, 0.4, 0.2, 0.2, 0.1, 0.1, 0.1
- seed 2: 28.1, 0.3, 0.2, 0.2
