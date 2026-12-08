# Tectonics batch: sweep_convectionPointCount_hi

- Date: 2026-11-28 21:58
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 24 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 28.2 ± 1.4 (27.2..29.2) | 27.9 ± 4.7 (24.6..31.3) | 33.0 ± 4.2 (30.0..36.0) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.2 ± 0.3 (0.0..0.5) |
| continents | 2.0 ± 0.0 (2.0..2.0) | 2.0 ± 0.0 (2.0..2.0) | 2.5 ± 0.7 (2.0..3.0) |
| fragments | 1.0 ± 1.4 (0.0..2.0) | 0.0 ± 0.0 (0.0..0.0) | 4.5 ± 0.7 (4.0..5.0) |
| largest region % of surface | 18.2 ± 1.9 (16.9..19.5) | 20.8 ± 3.5 (18.3..23.3) | 21.7 ± 0.4 (21.4..22.0) |
| largest share of continental % | 64 ± 4 (62..67) | 77 ± 25 (59..95) | 66 ± 7 (61..71) |
| aggregation | 0.21 ± 0.02 (0.19..0.22) | 0.43 ± 0.02 (0.42..0.45) | 0.40 ± 0.03 (0.37..0.42) |
| continental thickness km | 48.2 ± 7.1 (43.2..53.2) | 49.0 ± 0.6 (48.5..49.4) | 42.9 ± 0.9 (42.3..43.6) |
| oceanic thickness km | 7.3 ± 0.5 (6.9..7.6) | 6.9 ± 0.6 (6.4..7.3) | 7.6 ± 0.2 (7.4..7.7) |
| elevation contrast km | 7.14 ± 1.24 (6.26..8.02) | 7.46 ± 0.37 (7.20..7.72) | 6.56 ± 0.25 (6.39..6.73) |
| continental age Myr | 447 ± 3 (445..449) | 799 ± 0 (799..799) | 1170 ± 25 (1152..1188) |
| oceanic age Myr | 175 ± 42 (145..205) | 189 ± 48 (155..224) | 205 ± 1 (204..206) |
| continental speed / velRef | 0.78 ± 0.35 (0.53..1.03) | 0.61 ± 0.09 (0.55..0.68) | 0.57 ± 0.15 (0.47..0.68) |
| |ledger residual| | 6.1E-009 ± 7.9E-009 (4.8E-010..1.2E-008) | 1.4E-008 ± 1.4E-008 (3.9E-009..2.4E-008) | 1.2E-008 ± 1.0E-008 (4.6E-009..1.9E-008) |
| live convection cells | 23.0 ± 1.4 (22.0..24.0) | 22.0 ± 1.4 (21.0..23.0) | 24.0 ± 0.0 (24.0..24.0) |
| cell temp jitter / step | 0.005 ± 0.001 (0.004..0.006) | 0.007 ± 0.001 (0.006..0.008) | 0.006 ± 0.002 (0.005..0.008) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 21 ± 2 (19..22) | 38 ± 0 (38..38) | 59 ± 1 (58..59) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.87 | -0.06 | 0.66 | 0.20 | -0.09 | 0.37 | 0.47 | 1.9 | 2.8 | ok | 41 | 36 |
| 2 | 2.92 | 0.35 | 0.81 | 0.58 | 0.28 | 0.42 | 0.52 | 2.0 | 1.9 | ok | 41 | 37 |
| **mean** | 2.90 | 0.15 | 0.74 | 0.39 | 0.10 | 0.40 | 0.49 | 2.0 | 2.3 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.15 (450 Myr) | – |
| 2 | 0.05 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.90 | 0.71 |
| 100 | 0.74 | 0.49 |
| 150 | 0.60 | 0.33 |
| 200 | 0.49 | 0.22 |
| 250 | 0.39 | 0.14 |
| 300 | 0.31 | 0.07 |
| 350 | 0.25 | 0.00 |
| 400 | 0.19 | -0.03 |
| 450 | 0.14 | -0.05 |

## Final region sizes (% of surface, largest first)

- seed 1: 22.0, 12.7, 0.3, 0.1, 0.1, 0.0, 0.0
- seed 2: 21.4, 6.6, 1.3, 0.1, 0.1, 0.0, 0.0
