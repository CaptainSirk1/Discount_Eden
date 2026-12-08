# Tectonics batch: sweep_convectionRadiusScale_lo

- Date: 2026-11-28 19:43
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 30.5 ± 3.8 (27.8..33.2) | 34.1 ± 2.6 (32.3..35.9) | 35.4 ± 4.0 (32.5..38.2) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| continents | 2.0 ± 0.0 (2.0..2.0) | 4.0 ± 1.4 (3.0..5.0) | 4.0 ± 2.8 (2.0..6.0) |
| fragments | 6.0 ± 0.0 (6.0..6.0) | 8.0 ± 11.3 (0.0..16.0) | 6.0 ± 1.4 (5.0..7.0) |
| largest region % of surface | 23.1 ± 0.3 (22.9..23.3) | 17.8 ± 4.6 (14.6..21.0) | 16.0 ± 4.0 (13.2..18.9) |
| largest share of continental % | 76 ± 9 (70..82) | 52 ± 9 (45..58) | 45 ± 6 (41..49) |
| aggregation | 0.34 ± 0.12 (0.25..0.42) | 0.12 ± 0.03 (0.10..0.15) | 0.14 ± 0.13 (0.06..0.23) |
| continental thickness km | 38.6 ± 2.3 (37.0..40.3) | 37.0 ± 1.1 (36.2..37.8) | 35.9 ± 1.0 (35.2..36.6) |
| oceanic thickness km | 10.1 ± 1.5 (9.0..11.1) | 8.5 ± 0.2 (8.4..8.7) | 7.6 ± 0.4 (7.3..8.0) |
| elevation contrast km | 5.70 ± 0.57 (5.29..6.11) | 5.81 ± 0.17 (5.69..5.92) | 5.85 ± 0.21 (5.71..6.00) |
| continental age Myr | 481 ± 0 (480..481) | 925 ± 0 (925..925) | 1383 ± 8 (1377..1389) |
| oceanic age Myr | 348 ± 34 (324..372) | 425 ± 7 (420..431) | 464 ± 51 (428..500) |
| continental speed / velRef | 0.23 ± 0.03 (0.21..0.25) | 0.32 ± 0.12 (0.24..0.40) | 0.22 ± 0.03 (0.19..0.24) |
| |ledger residual| | 3.1E-009 ± 1.7E-009 (2.0E-009..4.3E-009) | 2.3E-009 ± 1.9E-009 (9.5E-010..3.7E-009) | 2.6E-009 ± 2.2E-009 (1.1E-009..4.2E-009) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.006 ± 0.001 (0.005..0.006) | 0.007 ± 0.002 (0.006..0.009) | 0.008 ± 0.000 (0.008..0.008) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 1.86 | 0.45 | 0.90 | 0.67 | 0.41 | 0.14 | 0.25 | 3.1 | 5.0 | ok | 41 | 37 |
| 2 | 2.60 | 0.24 | 0.86 | 0.57 | 0.17 | 0.22 | 0.39 | 4.4 | 10.4 | ok | 41 | 36 |
| **mean** | 2.23 | 0.35 | 0.88 | 0.62 | 0.29 | 0.18 | 0.32 | 3.8 | 7.7 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.21 (450 Myr) | – |
| 2 | 0.05 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.95 | 0.78 |
| 100 | 0.88 | 0.59 |
| 150 | 0.79 | 0.45 |
| 200 | 0.70 | 0.34 |
| 250 | 0.62 | 0.24 |
| 300 | 0.54 | 0.14 |
| 350 | 0.47 | 0.05 |
| 400 | 0.41 | -0.02 |
| 450 | 0.34 | -0.08 |

## Final region sizes (% of surface, largest first)

- seed 1: 18.9, 16.8, 0.9, 0.8, 0.2, 0.2, 0.0
- seed 2: 13.2, 7.2, 4.2, 2.3, 1.9, 1.8, 0.5, 0.3, 0.3, 0.1, 0.1, 0.1, … (13 regions)
