# Tectonics batch: sweep_convectionLifetimeMyr_lo

- Date: 2026-11-28 20:10
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 27.3 ± 0.7 (26.8..27.9) | 30.1 ± 2.0 (28.7..31.5) | 31.9 ± 0.6 (31.5..32.3) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.1 ± 0.1 (0.0..0.2) |
| continents | 1.5 ± 0.7 (1.0..2.0) | 1.5 ± 0.7 (1.0..2.0) | 3.0 ± 0.0 (3.0..3.0) |
| fragments | 12.5 ± 3.5 (10.0..15.0) | 5.5 ± 6.4 (1.0..10.0) | 4.0 ± 0.0 (4.0..4.0) |
| largest region % of surface | 23.6 ± 3.0 (21.4..25.7) | 27.0 ± 1.4 (26.0..28.0) | 22.2 ± 3.6 (19.7..24.8) |
| largest share of continental % | 86 ± 13 (77..96) | 90 ± 11 (83..98) | 70 ± 13 (61..79) |
| aggregation | 0.51 ± 0.09 (0.45..0.57) | 0.57 ± 0.12 (0.48..0.66) | 0.40 ± 0.04 (0.37..0.43) |
| continental thickness km | 42.3 ± 6.4 (37.8..46.8) | 40.4 ± 5.0 (36.8..43.9) | 38.0 ± 0.2 (37.9..38.2) |
| oceanic thickness km | 9.7 ± 1.0 (8.9..10.4) | 7.3 ± 0.8 (6.8..7.9) | 7.0 ± 1.4 (6.0..8.0) |
| elevation contrast km | 5.85 ± 0.87 (5.24..6.47) | 6.37 ± 0.74 (5.85..6.90) | 6.30 ± 0.33 (6.07..6.53) |
| continental age Myr | 477 ± 7 (472..482) | 912 ± 20 (898..926) | 1354 ± 19 (1341..1368) |
| oceanic age Myr | 246 ± 59 (204..288) | 329 ± 15 (318..340) | 407 ± 56 (367..447) |
| continental speed / velRef | 1.34 ± 0.06 (1.29..1.38) | 0.44 ± 0.15 (0.33..0.54) | 0.27 ± 0.06 (0.23..0.31) |
| |ledger residual| | 8.0E-009 ± 2.5E-009 (6.2E-009..9.8E-009) | 8.4E-009 ± 9.6E-009 (1.7E-009..1.5E-008) | 9.4E-009 ± 7.7E-009 (3.9E-009..1.5E-008) |
| live convection cells | 12.0 ± 0.0 (12.0..12.0) | 10.5 ± 2.1 (9.0..12.0) | 11.5 ± 0.7 (11.0..12.0) |
| cell temp jitter / step | 0.007 ± 0.003 (0.005..0.008) | 0.010 ± 0.000 (0.009..0.010) | 0.007 ± 0.002 (0.006..0.008) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 12 ± 0 (12..12) | 26 ± 1 (25..26) | 42 ± 1 (41..42) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 1.91 | 0.55 | 0.87 | 0.70 | 0.51 | 0.60 | 0.70 | 1.4 | 3.8 | ok | 40 | 37 |
| 2 | 2.58 | 0.34 | 0.79 | 0.47 | 0.16 | 0.41 | 0.50 | 2.9 | 10.4 | ok | 40 | 38 |
| **mean** | 2.25 | 0.45 | 0.83 | 0.58 | 0.33 | 0.51 | 0.60 | 2.1 | 7.1 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.23 (450 Myr) | – |
| 2 | -0.12 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.93 | 0.71 |
| 100 | 0.83 | 0.44 |
| 150 | 0.74 | 0.27 |
| 200 | 0.65 | 0.15 |
| 250 | 0.58 | 0.04 |
| 300 | 0.52 | -0.05 |
| 350 | 0.46 | -0.12 |
| 400 | 0.41 | -0.17 |
| 450 | 0.37 | -0.17 |

## Final region sizes (% of surface, largest first)

- seed 1: 19.7, 7.2, 3.9, 0.7, 0.3, 0.1, 0.0
- seed 2: 24.8, 3.1, 2.7, 0.3, 0.2, 0.2, 0.0
