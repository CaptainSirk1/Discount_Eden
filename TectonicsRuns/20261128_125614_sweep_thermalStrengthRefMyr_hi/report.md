# Tectonics batch: sweep_thermalStrengthRefMyr_hi

- Date: 2026-11-28 12:57
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 24.8 ± 0.8 (24.2..25.4) | 28.3 ± 0.7 (27.8..28.8) | 24.5 ± 1.3 (23.5..25.4) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.1 ± 0.1 (0.0..0.2) |
| continents | 1.5 ± 0.7 (1.0..2.0) | 2.5 ± 0.7 (2.0..3.0) | 2.0 ± 0.0 (2.0..2.0) |
| fragments | 8.0 ± 9.9 (1.0..15.0) | 8.0 ± 2.8 (6.0..10.0) | 1.5 ± 0.7 (1.0..2.0) |
| largest region % of surface | 20.9 ± 5.8 (16.8..25.0) | 23.1 ± 3.4 (20.7..25.5) | 22.7 ± 1.4 (21.7..23.7) |
| largest share of continental % | 84 ± 21 (69..98) | 81 ± 10 (74..88) | 93 ± 1 (92..93) |
| aggregation | 0.55 ± 0.06 (0.50..0.59) | 0.58 ± 0.05 (0.55..0.61) | 0.67 ± 0.05 (0.64..0.70) |
| continental thickness km | 43.4 ± 10.1 (36.2..50.5) | 42.2 ± 4.0 (39.3..45.0) | 47.9 ± 3.6 (45.4..50.4) |
| oceanic thickness km | 9.5 ± 0.9 (8.9..10.2) | 7.7 ± 0.9 (7.0..8.3) | 6.3 ± 0.0 (6.3..6.3) |
| elevation contrast km | 6.18 ± 1.40 (5.19..7.16) | 6.48 ± 0.02 (6.47..6.50) | 7.64 ± 0.45 (7.32..7.96) |
| continental age Myr | 473 ± 6 (469..478) | 851 ± 32 (828..873) | 1262 ± 31 (1240..1284) |
| oceanic age Myr | 248 ± 15 (238..259) | 300 ± 19 (286..314) | 314 ± 81 (257..371) |
| continental speed / velRef | 1.07 ± 0.39 (0.79..1.34) | 0.89 ± 0.87 (0.28..1.51) | 0.35 ± 0.04 (0.32..0.38) |
| |ledger residual| | 8.7E-009 ± 1.8E-009 (7.4E-009..1.0E-008) | 2.8E-009 ± 3.1E-009 (6.5E-010..5.0E-009) | 1.3E-009 ± 1.4E-009 (3.3E-010..2.3E-009) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.004 ± 0.001 (0.004..0.005) | 0.007 ± 0.000 (0.007..0.007) | 0.009 ± 0.001 (0.009..0.009) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 3.27 | -0.10 | 0.74 | 0.31 | -0.20 | 0.64 | 0.71 | 2.2 | 4.1 | ok | 42 | 36 |
| 2 | 3.29 | 0.18 | 0.64 | 0.24 | -0.08 | 0.54 | 0.64 | 2.6 | 8.3 | ok | 44 | 34 |
| **mean** | 3.28 | 0.04 | 0.69 | 0.28 | -0.14 | 0.59 | 0.68 | 2.4 | 6.2 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.07 (450 Myr) | – |
| 2 | -0.09 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.87 | 0.75 |
| 100 | 0.69 | 0.54 |
| 150 | 0.53 | 0.39 |
| 200 | 0.40 | 0.28 |
| 250 | 0.28 | 0.17 |
| 300 | 0.17 | 0.08 |
| 350 | 0.07 | 0.01 |
| 400 | -0.01 | -0.04 |
| 450 | -0.08 | -0.08 |

## Final region sizes (% of surface, largest first)

- seed 1: 21.7, 1.6, 0.1
- seed 2: 23.7, 1.4, 0.1, 0.0
