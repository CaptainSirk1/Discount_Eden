# Tectonics batch: sweep_gravityLockMarginKm_hi

- Date: 2026-11-28 18:13
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 25.4 ± 2.6 (23.6..27.3) | 25.8 ± 5.8 (21.7..29.9) | 28.9 ± 0.8 (28.3..29.5) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.2 ± 0.2 (0.1..0.3) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 2.0 ± 1.4 (1.0..3.0) | 2.0 ± 0.0 (2.0..2.0) |
| fragments | 7.0 ± 7.1 (2.0..12.0) | 5.0 ± 5.7 (1.0..9.0) | 5.0 ± 2.8 (3.0..7.0) |
| largest region % of surface | 23.4 ± 4.4 (20.3..26.4) | 22.0 ± 1.0 (21.3..22.8) | 23.2 ± 3.2 (21.0..25.5) |
| largest share of continental % | 91 ± 8 (86..97) | 87 ± 15 (76..98) | 80 ± 9 (74..86) |
| aggregation | 0.62 ± 0.04 (0.59..0.64) | 0.63 ± 0.15 (0.52..0.73) | 0.51 ± 0.11 (0.43..0.58) |
| continental thickness km | 45.2 ± 3.8 (42.5..47.9) | 48.4 ± 5.7 (44.4..52.4) | 43.6 ± 3.8 (41.0..46.3) |
| oceanic thickness km | 8.9 ± 0.4 (8.6..9.2) | 7.1 ± 1.6 (6.0..8.3) | 6.9 ± 0.5 (6.5..7.2) |
| elevation contrast km | 6.54 ± 0.67 (6.07..7.01) | 7.37 ± 1.22 (6.51..8.24) | 6.99 ± 0.36 (6.74..7.25) |
| continental age Myr | 476 ± 5 (472..480) | 875 ± 23 (859..891) | 1227 ± 59 (1185..1269) |
| oceanic age Myr | 245 ± 13 (236..254) | 318 ± 73 (266..369) | 304 ± 73 (252..355) |
| continental speed / velRef | 1.28 ± 0.73 (0.77..1.80) | 0.97 ± 0.34 (0.72..1.21) | 0.56 ± 0.18 (0.44..0.68) |
| |ledger residual| | 9.6E-009 ± 8.4E-009 (3.7E-009..1.6E-008) | 1.5E-008 ± 5.2E-009 (1.1E-008..1.8E-008) | 1.5E-008 ± 1.7E-008 (3.0E-009..2.7E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.006 ± 0.001 (0.005..0.006) | 0.007 ± 0.000 (0.007..0.008) | 0.008 ± 0.001 (0.008..0.009) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 3.01 | -0.10 | 0.73 | 0.27 | -0.17 | 0.57 | 0.63 | 2.1 | 4.7 | ok | 43 | 35 |
| 2 | 3.73 | 0.13 | 0.61 | 0.20 | -0.01 | 0.56 | 0.73 | 1.6 | 4.8 | ok | 41 | 37 |
| **mean** | 3.37 | 0.01 | 0.67 | 0.23 | -0.09 | 0.56 | 0.68 | 1.8 | 4.7 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.09 (450 Myr) | – |
| 2 | -0.18 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.87 | 0.75 |
| 100 | 0.67 | 0.54 |
| 150 | 0.50 | 0.37 |
| 200 | 0.35 | 0.23 |
| 250 | 0.23 | 0.11 |
| 300 | 0.14 | 0.02 |
| 350 | 0.07 | -0.05 |
| 400 | 0.00 | -0.10 |
| 450 | -0.04 | -0.13 |

## Final region sizes (% of surface, largest first)

- seed 1: 25.5, 3.7, 0.1, 0.1, 0.0
- seed 2: 21.0, 5.7, 0.4, 0.3, 0.2, 0.2, 0.1, 0.1, 0.1
