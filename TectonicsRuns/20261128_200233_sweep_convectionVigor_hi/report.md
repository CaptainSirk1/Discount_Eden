# Tectonics batch: sweep_convectionVigor_hi

- Date: 2026-11-28 20:03
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 21.9 ± 1.3 (21.0..22.8) | 19.2 ± 1.6 (18.1..20.3) | 16.1 ± 0.2 (16.0..16.2) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| continents | 2.0 ± 0.0 (2.0..2.0) | 1.5 ± 0.7 (1.0..2.0) | 1.5 ± 0.7 (1.0..2.0) |
| fragments | 4.5 ± 3.5 (2.0..7.0) | 4.5 ± 3.5 (2.0..7.0) | 2.0 ± 1.4 (1.0..3.0) |
| largest region % of surface | 18.1 ± 0.4 (17.9..18.4) | 16.2 ± 2.1 (14.7..17.7) | 13.7 ± 2.5 (12.0..15.5) |
| largest share of continental % | 83 ± 6 (78..87) | 85 ± 18 (72..98) | 86 ± 17 (74..97) |
| aggregation | 0.66 ± 0.04 (0.63..0.69) | 0.64 ± 0.14 (0.54..0.74) | 0.65 ± 0.20 (0.51..0.79) |
| continental thickness km | 49.6 ± 14.9 (39.0..60.2) | 52.8 ± 3.0 (50.6..54.9) | 53.0 ± 3.2 (50.8..55.3) |
| oceanic thickness km | 8.2 ± 0.8 (7.6..8.8) | 6.9 ± 0.2 (6.8..7.1) | 6.3 ± 0.6 (5.9..6.7) |
| elevation contrast km | 7.14 ± 1.82 (5.86..8.43) | 7.81 ± 0.21 (7.65..7.96) | 8.08 ± 0.61 (7.65..8.51) |
| continental age Myr | 470 ± 6 (466..475) | 831 ± 3 (829..833) | 1160 ± 13 (1151..1169) |
| oceanic age Myr | 205 ± 77 (150..259) | 178 ± 27 (159..198) | 208 ± 31 (186..230) |
| continental speed / velRef | 1.47 ± 0.14 (1.38..1.57) | 1.24 ± 0.68 (0.75..1.72) | 0.74 ± 0.06 (0.70..0.78) |
| |ledger residual| | 5.1E-009 ± 2.7E-009 (3.1E-009..7.0E-009) | 1.5E-008 ± 3.6E-009 (1.2E-008..1.7E-008) | 1.7E-008 ± 6.5E-009 (1.2E-008..2.1E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.008 ± 0.000 (0.008..0.009) | 0.014 ± 0.000 (0.014..0.014) | 0.014 ± 0.002 (0.013..0.015) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 4.78 | -0.08 | 0.53 | 0.05 | -0.12 | 0.63 | 0.76 | 2.0 | 4.7 | ok | 41 | 36 |
| 2 | 4.08 | 0.22 | 0.54 | 0.07 | -0.09 | 0.61 | 0.79 | 1.9 | 5.0 | ok | 40 | 38 |
| **mean** | 4.43 | 0.07 | 0.54 | 0.06 | -0.11 | 0.62 | 0.77 | 2.0 | 4.8 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.09 (400 Myr) | -0.06 (450 Myr) |
| 2 | -0.18 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.80 | 0.67 |
| 100 | 0.54 | 0.44 |
| 150 | 0.32 | 0.26 |
| 200 | 0.16 | 0.14 |
| 250 | 0.06 | 0.03 |
| 300 | -0.01 | -0.05 |
| 350 | -0.06 | -0.10 |
| 400 | -0.08 | -0.13 |
| 450 | -0.10 | -0.12 |

## Final region sizes (% of surface, largest first)

- seed 1: 12.0, 3.2, 0.3, 0.2, 0.1
- seed 2: 15.5, 0.2
