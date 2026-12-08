# Tectonics batch: sweep_temperatureNoise_hi

- Date: 2026-11-28 19:50
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 25.2 ± 2.2 (23.6..26.8) | 26.7 ± 5.6 (22.8..30.6) | 26.4 ± 0.8 (25.9..26.9) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.1 ± 0.2 (0.0..0.3) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 1.5 ± 0.7 (1.0..2.0) | 2.0 ± 1.4 (1.0..3.0) |
| fragments | 8.5 ± 3.5 (6.0..11.0) | 6.0 ± 2.8 (4.0..8.0) | 3.5 ± 0.7 (3.0..4.0) |
| largest region % of surface | 23.2 ± 3.9 (20.4..25.9) | 23.8 ± 2.7 (21.9..25.7) | 20.4 ± 7.8 (14.9..26.0) |
| largest share of continental % | 92 ± 7 (86..97) | 90 ± 9 (84..96) | 77 ± 27 (58..96) |
| aggregation | 0.61 ± 0.02 (0.59..0.63) | 0.58 ± 0.16 (0.47..0.70) | 0.52 ± 0.21 (0.38..0.67) |
| continental thickness km | 45.2 ± 4.9 (41.8..48.7) | 46.7 ± 3.9 (43.9..49.4) | 46.5 ± 3.5 (44.1..49.0) |
| oceanic thickness km | 8.9 ± 0.3 (8.7..9.1) | 7.3 ± 1.5 (6.2..8.3) | 6.5 ± 0.1 (6.4..6.5) |
| elevation contrast km | 6.54 ± 0.78 (5.99..7.09) | 7.12 ± 1.04 (6.39..7.86) | 7.40 ± 0.36 (7.15..7.65) |
| continental age Myr | 475 ± 4 (472..478) | 875 ± 14 (865..885) | 1268 ± 44 (1237..1300) |
| oceanic age Myr | 249 ± 7 (244..253) | 290 ± 29 (269..311) | 336 ± 80 (280..393) |
| continental speed / velRef | 1.28 ± 0.73 (0.77..1.80) | 0.89 ± 0.53 (0.51..1.26) | 0.71 ± 0.10 (0.64..0.78) |
| |ledger residual| | 1.0E-008 ± 6.4E-009 (5.7E-009..1.5E-008) | 1.6E-008 ± 1.4E-008 (6.8E-009..2.6E-008) | 2.3E-008 ± 1.1E-008 (1.5E-008..3.1E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.008 ± 0.000 (0.007..0.008) | 0.008 ± 0.000 (0.008..0.008) | 0.010 ± 0.002 (0.009..0.011) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.83 | 0.04 | 0.74 | 0.32 | -0.03 | 0.60 | 0.67 | 1.9 | 5.3 | ok | 45 | 33 |
| 2 | 3.10 | 0.23 | 0.68 | 0.32 | 0.16 | 0.54 | 0.72 | 1.8 | 5.8 | ok | 42 | 36 |
| **mean** | 2.97 | 0.13 | 0.71 | 0.32 | 0.07 | 0.57 | 0.70 | 1.8 | 5.6 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.10 (450 Myr) | – |
| 2 | -0.19 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.88 | 0.74 |
| 100 | 0.71 | 0.53 |
| 150 | 0.55 | 0.34 |
| 200 | 0.42 | 0.18 |
| 250 | 0.32 | 0.04 |
| 300 | 0.24 | -0.06 |
| 350 | 0.19 | -0.11 |
| 400 | 0.15 | -0.13 |
| 450 | 0.11 | -0.14 |

## Final region sizes (% of surface, largest first)

- seed 1: 26.0, 0.7, 0.1, 0.0
- seed 2: 14.9, 5.9, 3.8, 0.6, 0.2, 0.1, 0.1
