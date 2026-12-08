# Tectonics batch: sweep_convectionRampMyr_hi

- Date: 2026-11-28 20:14
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 25.2 ± 10.4 (17.8..32.5) | 28.2 ± 6.2 (23.8..32.5) | 29.4 ± 4.7 (26.1..32.7) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.2 ± 0.3 (0.0..0.4) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 2.0 ± 1.4 (1.0..3.0) | 3.0 ± 1.4 (2.0..4.0) |
| fragments | 3.5 ± 4.9 (0.0..7.0) | 6.5 ± 3.5 (4.0..9.0) | 5.5 ± 3.5 (3.0..8.0) |
| largest region % of surface | 24.5 ± 9.8 (17.6..31.4) | 23.3 ± 9.4 (16.6..29.9) | 19.8 ± 7.8 (14.3..25.3) |
| largest share of continental % | 98 ± 1 (97..99) | 81 ± 16 (70..92) | 66 ± 16 (55..77) |
| aggregation | 0.60 ± 0.29 (0.40..0.81) | 0.32 ± 0.07 (0.26..0.37) | 0.34 ± 0.09 (0.28..0.41) |
| continental thickness km | 48.1 ± 9.5 (41.4..54.8) | 41.4 ± 2.1 (39.9..42.8) | 39.0 ± 1.8 (37.7..40.2) |
| oceanic thickness km | 7.5 ± 0.5 (7.1..7.9) | 8.3 ± 0.9 (7.6..8.9) | 7.5 ± 1.2 (6.6..8.4) |
| elevation contrast km | 7.51 ± 1.34 (6.56..8.46) | 6.24 ± 0.39 (5.96..6.51) | 6.11 ± 0.52 (5.74..6.48) |
| continental age Myr | 478 ± 4 (475..480) | 910 ± 53 (872..947) | 1299 ± 1 (1298..1299) |
| oceanic age Myr | 313 ± 41 (283..342) | 341 ± 93 (275..407) | 386 ± 43 (356..416) |
| continental speed / velRef | 0.27 ± 0.16 (0.15..0.38) | 0.73 ± 0.17 (0.61..0.85) | 0.82 ± 0.20 (0.68..0.95) |
| |ledger residual| | 9.8E-009 ± 1.1E-008 (2.4E-009..1.7E-008) | 1.3E-008 ± 7.4E-009 (7.4E-009..1.8E-008) | 9.0E-009 ± 1.2E-008 (2.7E-010..1.8E-008) |
| live convection cells | 10.5 ± 0.7 (10.0..11.0) | 12.0 ± 0.0 (12.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.005 ± 0.000 (0.005..0.005) | 0.005 ± 0.001 (0.004..0.006) | 0.003 ± 0.001 (0.003..0.004) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 9 ± 1 (8..10) | 12 ± 0 (12..12) | 24 ± 1 (23..24) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.56 | 0.12 | 0.83 | 0.49 | 0.03 | 0.37 | 0.47 | 1.5 | 6.3 | ok | 41 | 37 |
| 2 | 3.11 | 0.16 | 0.70 | 0.35 | 0.11 | 0.43 | 0.80 | 2.4 | 4.2 | ok | 40 | 37 |
| **mean** | 2.83 | 0.14 | 0.76 | 0.42 | 0.07 | 0.40 | 0.63 | 2.0 | 5.3 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | 0.13 (450 Myr) | – |
| 2 | -0.24 (400 Myr) | -0.24 (450 Myr) |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.90 | 0.74 |
| 100 | 0.76 | 0.56 |
| 150 | 0.64 | 0.42 |
| 200 | 0.52 | 0.28 |
| 250 | 0.42 | 0.17 |
| 300 | 0.34 | 0.08 |
| 350 | 0.26 | 0.01 |
| 400 | 0.20 | -0.03 |
| 450 | 0.13 | -0.06 |

## Final region sizes (% of surface, largest first)

- seed 1: 25.3, 6.7, 0.1, 0.1, 0.0
- seed 2: 14.3, 5.0, 2.9, 1.5, 0.7, 0.5, 0.1, 0.1, 0.1, 0.1, 0.1, 0.0
