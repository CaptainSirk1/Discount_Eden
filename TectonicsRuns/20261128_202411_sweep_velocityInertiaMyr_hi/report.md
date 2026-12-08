# Tectonics batch: sweep_velocityInertiaMyr_hi

- Date: 2026-11-28 20:25
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 24.6 ± 2.8 (22.7..26.6) | 25.3 ± 6.7 (20.5..30.0) | 25.1 ± 4.2 (22.2..28.1) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| continents | 1.5 ± 0.7 (1.0..2.0) | 2.5 ± 2.1 (1.0..4.0) | 2.0 ± 1.4 (1.0..3.0) |
| fragments | 2.0 ± 1.4 (1.0..3.0) | 4.5 ± 3.5 (2.0..7.0) | 2.5 ± 3.5 (0.0..5.0) |
| largest region % of surface | 19.0 ± 10.5 (11.5..26.4) | 21.1 ± 2.3 (19.4..22.7) | 21.7 ± 8.9 (15.4..27.9) |
| largest share of continental % | 75 ± 34 (51..99) | 85 ± 14 (76..95) | 84 ± 21 (69..99) |
| aggregation | 0.61 ± 0.02 (0.60..0.62) | 0.61 ± 0.19 (0.48..0.74) | 0.53 ± 0.11 (0.45..0.60) |
| continental thickness km | 43.8 ± 8.9 (37.6..50.1) | 47.8 ± 4.8 (44.4..51.2) | 48.4 ± 0.9 (47.7..49.0) |
| oceanic thickness km | 8.5 ± 1.1 (7.7..9.4) | 6.6 ± 1.4 (5.6..7.6) | 6.2 ± 0.6 (5.8..6.6) |
| elevation contrast km | 6.59 ± 1.29 (5.67..7.50) | 7.48 ± 1.08 (6.71..8.24) | 7.66 ± 0.23 (7.50..7.83) |
| continental age Myr | 481 ± 0 (481..481) | 861 ± 53 (824..899) | 1255 ± 79 (1200..1311) |
| oceanic age Myr | 305 ± 17 (293..317) | 319 ± 70 (270..369) | 317 ± 61 (274..360) |
| continental speed / velRef | 1.02 ± 0.33 (0.78..1.25) | 0.78 ± 0.74 (0.26..1.30) | 0.57 ± 0.28 (0.37..0.76) |
| |ledger residual| | 8.1E-009 ± 2.1E-009 (6.6E-009..9.5E-009) | 9.2E-009 ± 9.5E-009 (2.5E-009..1.6E-008) | 4.9E-009 ± 5.9E-009 (6.9E-010..9.0E-009) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.005 ± 0.000 (0.005..0.005) | 0.007 ± 0.000 (0.007..0.008) | 0.008 ± 0.001 (0.007..0.008) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 3.07 | -0.07 | 0.72 | 0.22 | -0.13 | 0.56 | 0.62 | 2.3 | 1.5 | ok | 40 | 38 |
| 2 | 3.86 | 0.06 | 0.60 | 0.25 | 0.01 | 0.55 | 0.74 | 2.2 | 7.0 | ok | 39 | 38 |
| **mean** | 3.46 | 0.00 | 0.66 | 0.24 | -0.06 | 0.56 | 0.68 | 2.3 | 4.3 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.07 (450 Myr) | – |
| 2 | -0.11 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.86 | 0.77 |
| 100 | 0.66 | 0.58 |
| 150 | 0.49 | 0.41 |
| 200 | 0.35 | 0.26 |
| 250 | 0.24 | 0.14 |
| 300 | 0.15 | 0.05 |
| 350 | 0.08 | -0.01 |
| 400 | 0.03 | -0.06 |
| 450 | -0.02 | -0.09 |

## Final region sizes (% of surface, largest first)

- seed 1: 27.9
- seed 2: 15.4, 3.5, 2.4, 0.3, 0.1, 0.1, 0.1, 0.1
