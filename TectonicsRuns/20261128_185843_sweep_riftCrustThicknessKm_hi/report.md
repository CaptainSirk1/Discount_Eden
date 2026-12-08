# Tectonics batch: sweep_riftCrustThicknessKm_hi

- Date: 2026-11-28 19:00
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 28.9 ± 1.6 (27.8..30.0) | 40.5 ± 2.1 (39.0..42.0) | 49.3 ± 2.7 (47.4..51.2) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 1.5 ± 0.7 (1.0..2.0) | 2.0 ± 1.4 (1.0..3.0) |
| fragments | 11.0 ± 4.2 (8.0..14.0) | 9.0 ± 1.4 (8.0..10.0) | 3.0 ± 1.4 (2.0..4.0) |
| largest region % of surface | 26.7 ± 2.6 (24.9..28.6) | 36.5 ± 1.7 (35.3..37.7) | 46.4 ± 0.0 (46.4..46.4) |
| largest share of continental % | 92 ± 4 (90..95) | 90 ± 9 (84..97) | 94 ± 5 (91..98) |
| aggregation | 0.58 ± 0.00 (0.58..0.58) | 0.39 ± 0.03 (0.37..0.41) | 0.40 ± 0.08 (0.34..0.45) |
| continental thickness km | 43.4 ± 5.7 (39.4..47.4) | 42.1 ± 1.5 (41.1..43.2) | 41.5 ± 0.5 (41.1..41.8) |
| oceanic thickness km | 12.6 ± 0.0 (12.6..12.6) | 12.2 ± 0.6 (11.7..12.6) | 11.4 ± 1.5 (10.3..12.4) |
| elevation contrast km | 5.79 ± 0.63 (5.34..6.23) | 5.66 ± 0.15 (5.55..5.77) | 5.85 ± 0.36 (5.59..6.10) |
| continental age Myr | 463 ± 0 (463..464) | 801 ± 12 (793..810) | 1113 ± 2 (1112..1115) |
| oceanic age Myr | 303 ± 41 (274..333) | 331 ± 40 (303..359) | 308 ± 51 (272..344) |
| continental speed / velRef | 0.80 ± 0.13 (0.71..0.90) | 0.60 ± 0.51 (0.24..0.96) | 0.55 ± 0.14 (0.45..0.65) |
| |ledger residual| | 5.0E-009 ± 1.9E-010 (4.8E-009..5.1E-009) | 5.5E-009 ± 4.2E-009 (2.6E-009..8.5E-009) | 4.4E-009 ± 2.7E-009 (2.5E-009..6.3E-009) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.005 ± 0.001 (0.005..0.006) | 0.007 ± 0.001 (0.006..0.008) | 0.007 ± 0.002 (0.006..0.009) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.24 | -0.11 | 0.73 | 0.28 | -0.17 | 0.42 | 0.59 | 2.5 | 7.1 | ok | 41 | 36 |
| 2 | 2.45 | 0.28 | 0.66 | 0.17 | -0.19 | 0.34 | 0.45 | 1.5 | 11.0 | ok | 40 | 37 |
| **mean** | 2.34 | 0.08 | 0.70 | 0.23 | -0.18 | 0.38 | 0.52 | 2.0 | 9.1 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.24 (450 Myr) | – |
| 2 | -0.32 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.88 | 0.76 |
| 100 | 0.70 | 0.57 |
| 150 | 0.53 | 0.41 |
| 200 | 0.37 | 0.25 |
| 250 | 0.23 | 0.12 |
| 300 | 0.10 | -0.01 |
| 350 | 0.00 | -0.12 |
| 400 | -0.08 | -0.22 |
| 450 | -0.13 | -0.28 |

## Final region sizes (% of surface, largest first)

- seed 1: 46.4, 2.5, 1.1, 0.2, 0.1, 0.0, 0.0
- seed 2: 46.4, 0.3, 0.1
