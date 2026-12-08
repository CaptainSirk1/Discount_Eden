# Tectonics batch: sweep_erosionBaseKm_hi

- Date: 2026-11-28 19:08
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 24.4 ± 2.9 (22.4..26.4) | 23.1 ± 7.0 (18.2..28.1) | 23.8 ± 4.3 (20.8..26.8) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.1 ± 0.1 (0.0..0.2) | 0.3 ± 0.1 (0.2..0.3) |
| continents | 1.5 ± 0.7 (1.0..2.0) | 1.0 ± 0.0 (1.0..1.0) | 2.0 ± 0.0 (2.0..2.0) |
| fragments | 5.0 ± 1.4 (4.0..6.0) | 4.5 ± 4.9 (1.0..8.0) | 5.5 ± 4.9 (2.0..9.0) |
| largest region % of surface | 22.2 ± 4.6 (19.0..25.5) | 21.9 ± 5.9 (17.8..26.1) | 17.5 ± 9.6 (10.7..24.3) |
| largest share of continental % | 91 ± 8 (85..96) | 95 ± 4 (93..98) | 71 ± 28 (52..91) |
| aggregation | 0.61 ± 0.02 (0.59..0.62) | 0.62 ± 0.16 (0.51..0.73) | 0.44 ± 0.27 (0.25..0.63) |
| continental thickness km | 47.2 ± 3.0 (45.2..49.3) | 54.2 ± 9.5 (47.5..61.0) | 54.3 ± 1.4 (53.3..55.3) |
| oceanic thickness km | 8.7 ± 0.1 (8.6..8.8) | 7.0 ± 1.4 (5.9..8.0) | 6.4 ± 0.3 (6.2..6.6) |
| elevation contrast km | 6.81 ± 0.49 (6.46..7.16) | 8.07 ± 1.53 (6.99..9.15) | 8.29 ± 0.31 (8.07..8.51) |
| continental age Myr | 482 ± 2 (481..483) | 920 ± 13 (911..929) | 1365 ± 24 (1348..1383) |
| oceanic age Myr | 245 ± 10 (238..253) | 303 ± 91 (239..367) | 305 ± 11 (298..313) |
| continental speed / velRef | 1.25 ± 0.75 (0.72..1.78) | 1.14 ± 0.31 (0.92..1.36) | 0.86 ± 0.15 (0.75..0.96) |
| |ledger residual| | 9.8E-009 ± 3.3E-009 (7.5E-009..1.2E-008) | 1.3E-008 ± 4.2E-009 (9.6E-009..1.5E-008) | 4.7E-009 ± 1.4E-009 (3.7E-009..5.7E-009) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.006 ± 0.001 (0.005..0.006) | 0.007 ± 0.000 (0.006..0.007) | 0.008 ± 0.001 (0.007..0.008) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 3.26 | -0.21 | 0.72 | 0.22 | -0.27 | 0.60 | 0.67 | 1.4 | 5.9 | ok | 40 | 37 |
| 2 | 3.73 | 0.18 | 0.67 | 0.32 | 0.11 | 0.53 | 0.74 | 1.6 | 4.7 | ok | 40 | 38 |
| **mean** | 3.49 | -0.02 | 0.70 | 0.27 | -0.08 | 0.57 | 0.71 | 1.5 | 5.3 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.01 (450 Myr) | – |
| 2 | -0.20 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.87 | 0.77 |
| 100 | 0.70 | 0.61 |
| 150 | 0.54 | 0.46 |
| 200 | 0.40 | 0.33 |
| 250 | 0.27 | 0.19 |
| 300 | 0.16 | 0.09 |
| 350 | 0.07 | 0.01 |
| 400 | 0.01 | -0.06 |
| 450 | -0.04 | -0.11 |

## Final region sizes (% of surface, largest first)

- seed 1: 24.3, 1.4, 0.8, 0.1
- seed 2: 10.7, 7.8, 1.0, 0.1, 0.1, 0.1, 0.1, 0.1, 0.0, 0.0, 0.0
