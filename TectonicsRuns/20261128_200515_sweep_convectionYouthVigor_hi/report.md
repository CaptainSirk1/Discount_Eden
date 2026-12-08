# Tectonics batch: sweep_convectionYouthVigor_hi

- Date: 2026-11-28 20:06
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 24.1 ± 3.1 (21.9..26.3) | 26.4 ± 6.9 (21.5..31.3) | 29.4 ± 6.3 (24.9..33.9) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.1 ± 0.2 (0.0..0.3) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 2.5 ± 2.1 (1.0..4.0) | 1.5 ± 0.7 (1.0..2.0) |
| fragments | 0.5 ± 0.7 (0.0..1.0) | 4.5 ± 0.7 (4.0..5.0) | 2.5 ± 0.7 (2.0..3.0) |
| largest region % of surface | 23.5 ± 3.5 (21.0..26.0) | 22.2 ± 3.3 (19.9..24.5) | 27.0 ± 8.5 (21.0..33.0) |
| largest share of continental % | 97 ± 2 (96..99) | 85 ± 10 (78..92) | 91 ± 9 (84..97) |
| aggregation | 0.69 ± 0.06 (0.65..0.73) | 0.58 ± 0.13 (0.49..0.68) | 0.57 ± 0.11 (0.49..0.65) |
| continental thickness km | 49.2 ± 6.7 (44.5..54.0) | 49.3 ± 1.7 (48.1..50.6) | 45.3 ± 1.3 (44.3..46.2) |
| oceanic thickness km | 8.1 ± 0.5 (7.7..8.4) | 7.0 ± 0.5 (6.7..7.3) | 7.0 ± 0.5 (6.6..7.3) |
| elevation contrast km | 7.15 ± 1.00 (6.44..7.86) | 7.52 ± 0.51 (7.16..7.88) | 7.01 ± 0.43 (6.71..7.31) |
| continental age Myr | 475 ± 4 (472..478) | 858 ± 3 (856..860) | 1220 ± 2 (1219..1222) |
| oceanic age Myr | 196 ± 17 (184..208) | 220 ± 36 (195..246) | 222 ± 85 (162..282) |
| continental speed / velRef | 1.29 ± 0.59 (0.88..1.71) | 1.01 ± 0.18 (0.89..1.14) | 0.90 ± 0.11 (0.82..0.98) |
| |ledger residual| | 1.7E-009 ± 1.8E-009 (4.6E-010..3.0E-009) | 3.8E-009 ± 5.0E-009 (2.6E-010..7.3E-009) | 9.5E-009 ± 9.4E-009 (2.8E-009..1.6E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.008 ± 0.002 (0.006..0.009) | 0.010 ± 0.000 (0.010..0.011) | 0.008 ± 0.000 (0.008..0.009) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 3.24 | -0.20 | 0.55 | -0.03 | -0.28 | 0.51 | 0.66 | 2.3 | 3.3 | ok | 42 | 36 |
| 2 | 3.00 | 0.55 | 0.65 | 0.26 | 0.05 | 0.67 | 0.72 | 1.4 | 4.0 | ok | 42 | 36 |
| **mean** | 3.12 | 0.17 | 0.60 | 0.12 | -0.11 | 0.59 | 0.69 | 1.8 | 3.7 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.24 (450 Myr) | – |
| 2 | -0.25 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.83 | 0.75 |
| 100 | 0.60 | 0.53 |
| 150 | 0.40 | 0.34 |
| 200 | 0.24 | 0.17 |
| 250 | 0.12 | 0.03 |
| 300 | 0.03 | -0.08 |
| 350 | -0.04 | -0.16 |
| 400 | -0.08 | -0.21 |
| 450 | -0.11 | -0.24 |

## Final region sizes (% of surface, largest first)

- seed 1: 33.0, 0.5, 0.1, 0.0
- seed 2: 21.0, 3.4, 0.1, 0.1
