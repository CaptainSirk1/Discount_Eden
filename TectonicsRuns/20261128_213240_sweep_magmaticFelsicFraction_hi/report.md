# Tectonics batch: sweep_magmaticFelsicFraction_hi

- Date: 2026-11-28 21:34
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 25.7 ± 2.5 (23.9..27.4) | 26.7 ± 6.5 (22.0..31.3) | 30.4 ± 2.7 (28.5..32.3) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 1.1 ± 1.5 (0.0..2.2) | 2.5 ± 0.2 (2.3..2.6) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 1.5 ± 0.7 (1.0..2.0) | 2.5 ± 0.7 (2.0..3.0) |
| fragments | 5.5 ± 4.9 (2.0..9.0) | 5.5 ± 2.1 (4.0..7.0) | 1.0 ± 0.0 (1.0..1.0) |
| largest region % of surface | 23.4 ± 4.3 (20.4..26.5) | 23.7 ± 2.9 (21.6..25.7) | 25.7 ± 3.0 (23.6..27.8) |
| largest share of continental % | 91 ± 8 (85..97) | 90 ± 11 (82..98) | 84 ± 2 (83..86) |
| aggregation | 0.61 ± 0.03 (0.59..0.63) | 0.60 ± 0.16 (0.49..0.72) | 0.49 ± 0.02 (0.48..0.51) |
| continental thickness km | 45.3 ± 4.2 (42.4..48.3) | 48.8 ± 6.6 (44.2..53.4) | 44.2 ± 1.5 (43.1..45.2) |
| oceanic thickness km | 8.9 ± 0.3 (8.7..9.1) | 7.1 ± 1.5 (6.1..8.2) | 6.7 ± 0.2 (6.5..6.8) |
| elevation contrast km | 6.55 ± 0.72 (6.04..7.06) | 7.42 ± 1.33 (6.48..8.36) | 7.16 ± 0.14 (7.06..7.26) |
| continental age Myr | 474 ± 7 (469..478) | 864 ± 19 (851..878) | 1241 ± 75 (1188..1293) |
| oceanic age Myr | 243 ± 14 (233..253) | 305 ± 62 (262..349) | 322 ± 91 (258..386) |
| continental speed / velRef | 1.27 ± 0.74 (0.74..1.79) | 0.92 ± 0.39 (0.65..1.20) | 0.19 ± 0.06 (0.15..0.23) |
| |ledger residual| | 9.0E-009 ± 3.1E-010 (8.8E-009..9.2E-009) | 1.5E-009 ± 1.0E-009 (7.7E-010..2.2E-009) | 4.1E-009 ± 8.0E-010 (3.5E-009..4.7E-009) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.006 ± 0.001 (0.005..0.006) | 0.007 ± 0.001 (0.007..0.008) | 0.008 ± 0.001 (0.007..0.009) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.82 | -0.07 | 0.77 | 0.32 | -0.16 | 0.53 | 0.62 | 2.1 | 5.2 | ok | 41 | 36 |
| 2 | 3.65 | 0.10 | 0.64 | 0.22 | -0.03 | 0.56 | 0.72 | 1.6 | 4.2 | ok | 40 | 37 |
| **mean** | 3.24 | 0.01 | 0.70 | 0.27 | -0.09 | 0.54 | 0.67 | 1.8 | 4.7 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.03 (450 Myr) | – |
| 2 | -0.18 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.88 | 0.71 |
| 100 | 0.70 | 0.53 |
| 150 | 0.53 | 0.36 |
| 200 | 0.39 | 0.22 |
| 250 | 0.27 | 0.12 |
| 300 | 0.17 | 0.03 |
| 350 | 0.09 | -0.03 |
| 400 | 0.03 | -0.08 |
| 450 | -0.03 | -0.10 |

## Final region sizes (% of surface, largest first)

- seed 1: 27.8, 3.1, 1.1, 0.1
- seed 2: 23.6, 4.0, 0.3
