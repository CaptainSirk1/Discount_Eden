# Tectonics batch: sweep_convectionDrift_lo

- Date: 2026-11-28 19:45
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 26.8 ± 5.3 (23.0..30.5) | 29.4 ± 3.5 (27.0..31.9) | 31.8 ± 3.0 (29.7..33.9) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.2 ± 0.2 (0.0..0.3) |
| continents | 2.0 ± 0.0 (2.0..2.0) | 1.5 ± 0.7 (1.0..2.0) | 2.5 ± 0.7 (2.0..3.0) |
| fragments | 5.5 ± 2.1 (4.0..7.0) | 7.0 ± 5.7 (3.0..11.0) | 4.5 ± 0.7 (4.0..5.0) |
| largest region % of surface | 23.4 ± 5.0 (19.9..27.0) | 21.1 ± 6.1 (16.8..25.4) | 20.7 ± 8.0 (15.0..26.4) |
| largest share of continental % | 87 ± 1 (86..88) | 73 ± 29 (53..94) | 67 ± 32 (44..89) |
| aggregation | 0.57 ± 0.19 (0.44..0.71) | 0.43 ± 0.35 (0.18..0.68) | 0.40 ± 0.14 (0.30..0.50) |
| continental thickness km | 42.2 ± 3.0 (40.1..44.4) | 42.1 ± 3.4 (39.6..44.5) | 39.6 ± 0.7 (39.1..40.1) |
| oceanic thickness km | 8.9 ± 0.5 (8.6..9.3) | 7.2 ± 1.1 (6.5..8.0) | 7.3 ± 0.6 (6.9..7.7) |
| elevation contrast km | 6.40 ± 0.48 (6.06..6.74) | 6.66 ± 0.65 (6.19..7.12) | 6.46 ± 0.07 (6.41..6.51) |
| continental age Myr | 482 ± 1 (482..483) | 896 ± 63 (851..941) | 1331 ± 81 (1273..1388) |
| oceanic age Myr | 337 ± 22 (321..352) | 309 ± 123 (222..396) | 309 ± 59 (268..350) |
| continental speed / velRef | 0.60 ± 0.52 (0.23..0.97) | 0.35 ± 0.14 (0.25..0.45) | 0.42 ± 0.08 (0.37..0.47) |
| |ledger residual| | 5.6E-009 ± 5.0E-009 (2.1E-009..9.1E-009) | 4.4E-009 ± 4.9E-009 (9.0E-010..7.8E-009) | 1.4E-008 ± 2.6E-009 (1.2E-008..1.6E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.005 ± 0.000 (0.005..0.006) | 0.008 ± 0.001 (0.007..0.008) | 0.008 ± 0.001 (0.007..0.008) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.17 | 0.32 | 0.82 | 0.49 | 0.24 | 0.21 | 0.42 | 2.5 | 8.1 | ok | 42 | 36 |
| 2 | 2.82 | 0.40 | 0.67 | 0.27 | 0.11 | 0.61 | 0.68 | 1.7 | 6.0 | ok | 44 | 34 |
| **mean** | 2.50 | 0.36 | 0.74 | 0.38 | 0.17 | 0.41 | 0.55 | 2.1 | 7.0 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.18 (450 Myr) | – |
| 2 | -0.32 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.90 | 0.74 |
| 100 | 0.74 | 0.53 |
| 150 | 0.60 | 0.36 |
| 200 | 0.48 | 0.21 |
| 250 | 0.38 | 0.09 |
| 300 | 0.31 | -0.02 |
| 350 | 0.25 | -0.12 |
| 400 | 0.21 | -0.20 |
| 450 | 0.19 | -0.25 |

## Final region sizes (% of surface, largest first)

- seed 1: 15.0, 13.7, 4.0, 0.5, 0.3, 0.1, 0.0
- seed 2: 26.4, 1.7, 0.9, 0.2, 0.1, 0.1, 0.0
