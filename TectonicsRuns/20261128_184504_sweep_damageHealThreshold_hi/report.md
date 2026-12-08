# Tectonics batch: sweep_damageHealThreshold_hi

- Date: 2026-11-28 18:46
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 25.4 ± 3.0 (23.3..27.5) | 27.0 ± 6.2 (22.7..31.4) | 29.0 ± 0.9 (28.4..29.6) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.1 ± 0.1 (0.0..0.1) | 0.1 ± 0.1 (0.1..0.2) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 2.0 ± 1.4 (1.0..3.0) | 2.5 ± 0.7 (2.0..3.0) |
| fragments | 7.0 ± 4.2 (4.0..10.0) | 3.5 ± 3.5 (1.0..6.0) | 4.5 ± 4.9 (1.0..8.0) |
| largest region % of surface | 23.0 ± 5.0 (19.5..26.6) | 23.1 ± 1.1 (22.3..23.8) | 24.0 ± 3.3 (21.6..26.3) |
| largest share of continental % | 90 ± 9 (84..97) | 87 ± 16 (76..98) | 82 ± 9 (76..89) |
| aggregation | 0.61 ± 0.03 (0.59..0.63) | 0.59 ± 0.17 (0.47..0.71) | 0.48 ± 0.08 (0.42..0.53) |
| continental thickness km | 45.4 ± 3.3 (43.1..47.7) | 47.2 ± 5.2 (43.5..50.9) | 44.9 ± 5.8 (40.8..49.0) |
| oceanic thickness km | 8.9 ± 0.3 (8.7..9.2) | 7.1 ± 1.4 (6.1..8.1) | 6.6 ± 0.8 (6.0..7.2) |
| elevation contrast km | 6.56 ± 0.60 (6.13..6.98) | 7.25 ± 1.13 (6.45..8.04) | 7.20 ± 0.93 (6.54..7.85) |
| continental age Myr | 474 ± 7 (470..479) | 874 ± 23 (857..890) | 1252 ± 27 (1233..1271) |
| oceanic age Myr | 245 ± 14 (235..254) | 307 ± 45 (275..339) | 250 ± 40 (222..279) |
| continental speed / velRef | 1.26 ± 0.72 (0.75..1.77) | 0.95 ± 0.40 (0.66..1.23) | 0.33 ± 0.15 (0.23..0.43) |
| |ledger residual| | 6.4E-009 ± 6.1E-009 (2.1E-009..1.1E-008) | 5.5E-009 ± 2.7E-009 (3.6E-009..7.4E-009) | 1.0E-008 ± 8.8E-009 (4.1E-009..1.7E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.006 ± 0.001 (0.005..0.006) | 0.007 ± 0.000 (0.007..0.007) | 0.008 ± 0.002 (0.006..0.009) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.96 | -0.18 | 0.74 | 0.24 | -0.24 | 0.52 | 0.61 | 1.9 | 3.9 | ok | 42 | 35 |
| 2 | 3.46 | 0.18 | 0.64 | 0.27 | 0.07 | 0.55 | 0.71 | 1.8 | 5.0 | ok | 40 | 37 |
| **mean** | 3.21 | 0.00 | 0.69 | 0.25 | -0.08 | 0.54 | 0.66 | 1.8 | 4.5 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | 0.06 (450 Myr) | – |
| 2 | -0.15 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.88 | 0.73 |
| 100 | 0.69 | 0.53 |
| 150 | 0.52 | 0.37 |
| 200 | 0.37 | 0.23 |
| 250 | 0.25 | 0.14 |
| 300 | 0.15 | 0.06 |
| 350 | 0.07 | 0.00 |
| 400 | 0.01 | -0.03 |
| 450 | -0.04 | -0.05 |

## Final region sizes (% of surface, largest first)

- seed 1: 26.3, 3.1, 0.0
- seed 2: 21.6, 3.2, 2.0, 0.2, 0.1, 0.1, 0.1, 0.1, 0.1, 0.1, 0.0
