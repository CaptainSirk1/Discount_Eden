# Tectonics batch: sweep_felsicSubductionFraction_hi

- Date: 2026-11-28 21:36
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 26.0 ± 1.7 (24.8..27.2) | 23.7 ± 5.9 (19.6..27.9) | 25.8 ± 2.0 (24.4..27.2) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 1.5 ± 0.7 (1.0..2.0) | 2.5 ± 0.7 (2.0..3.0) |
| fragments | 6.5 ± 3.5 (4.0..9.0) | 5.5 ± 4.9 (2.0..9.0) | 3.0 ± 4.2 (0.0..6.0) |
| largest region % of surface | 23.8 ± 3.7 (21.2..26.4) | 20.6 ± 2.4 (18.9..22.3) | 17.5 ± 8.2 (11.7..23.3) |
| largest share of continental % | 91 ± 8 (85..97) | 88 ± 12 (80..97) | 67 ± 26 (48..86) |
| aggregation | 0.60 ± 0.03 (0.59..0.62) | 0.63 ± 0.16 (0.51..0.74) | 0.50 ± 0.15 (0.39..0.61) |
| continental thickness km | 44.6 ± 4.6 (41.4..47.8) | 49.4 ± 5.6 (45.5..53.4) | 45.3 ± 5.2 (41.6..49.0) |
| oceanic thickness km | 8.8 ± 0.2 (8.6..8.9) | 7.0 ± 1.6 (5.9..8.2) | 6.5 ± 0.3 (6.3..6.8) |
| elevation contrast km | 6.48 ± 0.70 (5.99..6.98) | 7.49 ± 1.20 (6.64..8.34) | 7.25 ± 0.70 (6.75..7.74) |
| continental age Myr | 475 ± 7 (470..480) | 874 ± 25 (857..891) | 1245 ± 14 (1236..1255) |
| oceanic age Myr | 244 ± 12 (235..252) | 303 ± 61 (259..346) | 262 ± 22 (246..278) |
| continental speed / velRef | 1.28 ± 0.73 (0.76..1.79) | 0.92 ± 0.57 (0.52..1.32) | 0.77 ± 0.17 (0.65..0.89) |
| |ledger residual| | 1.4E-008 ± 5.8E-009 (9.9E-009..1.8E-008) | 1.2E-008 ± 1.6E-008 (6.1E-010..2.4E-008) | 2.4E-008 ± 2.3E-008 (7.6E-009..3.9E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.006 ± 0.001 (0.005..0.006) | 0.008 ± 0.001 (0.007..0.009) | 0.008 ± 0.001 (0.007..0.009) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 3.28 | -0.16 | 0.67 | 0.15 | -0.21 | 0.58 | 0.62 | 2.1 | 3.5 | ok | 42 | 36 |
| 2 | 3.50 | 0.19 | 0.64 | 0.28 | 0.09 | 0.56 | 0.74 | 1.6 | 4.7 | ok | 40 | 38 |
| **mean** | 3.39 | 0.01 | 0.65 | 0.21 | -0.06 | 0.57 | 0.68 | 1.9 | 4.1 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.03 (450 Myr) | – |
| 2 | -0.20 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.86 | 0.72 |
| 100 | 0.65 | 0.54 |
| 150 | 0.47 | 0.39 |
| 200 | 0.33 | 0.26 |
| 250 | 0.21 | 0.17 |
| 300 | 0.13 | 0.08 |
| 350 | 0.07 | 0.00 |
| 400 | 0.02 | -0.06 |
| 450 | -0.02 | -0.11 |

## Final region sizes (% of surface, largest first)

- seed 1: 23.3, 2.5, 1.3
- seed 2: 11.7, 11.3, 0.3, 0.1, 0.1, 0.1, 0.1, 0.1
