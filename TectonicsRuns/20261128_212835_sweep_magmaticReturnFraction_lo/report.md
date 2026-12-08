# Tectonics batch: sweep_magmaticReturnFraction_lo

- Date: 2026-11-28 21:29
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 25.8 ± 0.9 (25.2..26.5) | 24.0 ± 2.5 (22.2..25.7) | 24.6 ± 1.4 (23.6..25.7) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 2.5 ± 2.1 (1.0..4.0) | 1.5 ± 0.7 (1.0..2.0) |
| fragments | 6.5 ± 3.5 (4.0..9.0) | 5.0 ± 5.7 (1.0..9.0) | 5.5 ± 2.1 (4.0..7.0) |
| largest region % of surface | 24.0 ± 2.3 (22.3..25.6) | 20.1 ± 2.3 (18.5..21.7) | 20.8 ± 3.9 (18.1..23.6) |
| largest share of continental % | 93 ± 6 (89..97) | 85 ± 18 (72..98) | 84 ± 11 (76..92) |
| aggregation | 0.54 ± 0.07 (0.50..0.59) | 0.63 ± 0.16 (0.51..0.74) | 0.56 ± 0.07 (0.52..0.61) |
| continental thickness km | 41.8 ± 7.8 (36.3..47.3) | 46.1 ± 0.7 (45.6..46.5) | 42.1 ± 3.4 (39.7..44.5) |
| oceanic thickness km | 9.0 ± 1.0 (8.3..9.7) | 6.9 ± 1.9 (5.6..8.3) | 6.5 ± 0.1 (6.4..6.5) |
| elevation contrast km | 6.16 ± 1.18 (5.33..6.99) | 7.17 ± 0.71 (6.66..7.67) | 6.86 ± 0.32 (6.64..7.08) |
| continental age Myr | 483 ± 4 (480..485) | 912 ± 43 (882..942) | 1327 ± 23 (1311..1343) |
| oceanic age Myr | 271 ± 21 (256..286) | 328 ± 54 (290..366) | 337 ± 81 (280..394) |
| continental speed / velRef | 1.17 ± 0.59 (0.75..1.59) | 0.88 ± 0.46 (0.55..1.20) | 0.64 ± 0.20 (0.50..0.78) |
| |ledger residual| | 4.0E-009 ± 4.8E-009 (6.1E-010..7.4E-009) | 1.3E-008 ± 1.3E-008 (3.6E-009..2.2E-008) | 1.3E-008 ± 1.1E-008 (4.9E-009..2.1E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.005 ± 0.000 (0.005..0.005) | 0.007 ± 0.000 (0.007..0.008) | 0.008 ± 0.001 (0.007..0.008) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 3.19 | -0.07 | 0.73 | 0.28 | -0.13 | 0.58 | 0.63 | 1.6 | 5.1 | ok | 41 | 36 |
| 2 | 3.77 | 0.23 | 0.53 | 0.11 | -0.11 | 0.53 | 0.75 | 2.5 | 7.3 | ok | 40 | 38 |
| **mean** | 3.48 | 0.08 | 0.63 | 0.20 | -0.12 | 0.55 | 0.69 | 2.0 | 6.2 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.09 (450 Myr) | – |
| 2 | -0.23 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.84 | 0.73 |
| 100 | 0.63 | 0.54 |
| 150 | 0.46 | 0.38 |
| 200 | 0.32 | 0.25 |
| 250 | 0.20 | 0.13 |
| 300 | 0.10 | 0.04 |
| 350 | 0.03 | -0.05 |
| 400 | -0.03 | -0.12 |
| 450 | -0.08 | -0.16 |

## Final region sizes (% of surface, largest first)

- seed 1: 23.6, 0.7, 0.5, 0.2, 0.2, 0.1, 0.1, 0.0
- seed 2: 18.1, 3.0, 0.9, 0.4, 0.2, 0.1
