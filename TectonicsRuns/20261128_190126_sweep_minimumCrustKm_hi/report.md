# Tectonics batch: sweep_minimumCrustKm_hi

- Date: 2026-11-28 19:02
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 26.8 ± 1.4 (25.8..27.8) | 32.2 ± 2.3 (30.6..33.8) | 34.8 ± 0.5 (34.4..35.2) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 1.0 ± 0.0 (1.0..1.0) | 3.5 ± 2.1 (2.0..5.0) |
| fragments | 2.0 ± 0.0 (2.0..2.0) | 5.5 ± 3.5 (3.0..8.0) | 1.0 ± 1.4 (0.0..2.0) |
| largest region % of surface | 25.8 ± 1.3 (24.9..26.7) | 30.6 ± 1.3 (29.6..31.5) | 29.4 ± 3.7 (26.8..32.0) |
| largest share of continental % | 96 ± 0 (96..96) | 95 ± 3 (93..97) | 85 ± 12 (76..93) |
| aggregation | 0.60 ± 0.00 (0.60..0.60) | 0.51 ± 0.15 (0.40..0.62) | 0.49 ± 0.05 (0.46..0.52) |
| continental thickness km | 43.3 ± 7.5 (38.0..48.6) | 43.5 ± 0.6 (43.1..43.9) | 43.6 ± 1.2 (42.7..44.5) |
| oceanic thickness km | 10.7 ± 0.6 (10.3..11.1) | 9.5 ± 1.3 (8.5..10.4) | 9.2 ± 0.9 (8.6..9.9) |
| elevation contrast km | 6.12 ± 0.93 (5.46..6.77) | 6.40 ± 0.70 (5.91..6.89) | 6.58 ± 0.16 (6.47..6.70) |
| continental age Myr | 476 ± 3 (474..479) | 842 ± 22 (826..858) | 1199 ± 40 (1171..1227) |
| oceanic age Myr | 272 ± 50 (236..307) | 262 ± 49 (227..296) | 279 ± 89 (216..341) |
| continental speed / velRef | 0.97 ± 0.27 (0.78..1.16) | 0.76 ± 0.52 (0.40..1.13) | 0.44 ± 0.29 (0.24..0.65) |
| |ledger residual| | 7.8E-009 ± 9.7E-010 (7.2E-009..8.5E-009) | 4.2E-009 ± 3.2E-009 (2.0E-009..6.5E-009) | 5.0E-009 ± 1.7E-010 (4.9E-009..5.2E-009) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.005 ± 0.001 (0.005..0.005) | 0.008 ± 0.000 (0.008..0.008) | 0.009 ± 0.001 (0.008..0.010) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.77 | -0.09 | 0.73 | 0.28 | -0.15 | 0.49 | 0.63 | 2.2 | 4.8 | ok | 42 | 36 |
| 2 | 3.05 | 0.16 | 0.55 | 0.08 | -0.15 | 0.44 | 0.62 | 2.2 | 6.1 | ok | 40 | 38 |
| **mean** | 2.91 | 0.03 | 0.64 | 0.18 | -0.15 | 0.47 | 0.62 | 2.2 | 5.5 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.16 (450 Myr) | – |
| 2 | -0.26 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.85 | 0.70 |
| 100 | 0.64 | 0.52 |
| 150 | 0.46 | 0.35 |
| 200 | 0.31 | 0.19 |
| 250 | 0.18 | 0.05 |
| 300 | 0.08 | -0.06 |
| 350 | 0.00 | -0.13 |
| 400 | -0.06 | -0.18 |
| 450 | -0.11 | -0.21 |

## Final region sizes (% of surface, largest first)

- seed 1: 26.8, 2.6, 2.2, 1.4, 1.2, 0.4, 0.0
- seed 2: 32.0, 2.0
