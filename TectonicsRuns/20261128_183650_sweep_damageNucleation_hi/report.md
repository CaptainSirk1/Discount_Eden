# Tectonics batch: sweep_damageNucleation_hi

- Date: 2026-11-28 18:38
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 26.4 ± 0.4 (26.2..26.7) | 30.2 ± 2.0 (28.8..31.6) | 30.8 ± 1.8 (29.6..32.1) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.1 ± 0.1 (0.0..0.1) | 0.0 ± 0.0 (0.0..0.0) |
| continents | 1.5 ± 0.7 (1.0..2.0) | 1.5 ± 0.7 (1.0..2.0) | 3.0 ± 1.4 (2.0..4.0) |
| fragments | 6.0 ± 0.0 (6.0..6.0) | 5.0 ± 1.4 (4.0..6.0) | 4.0 ± 0.0 (4.0..4.0) |
| largest region % of surface | 23.2 ± 3.3 (20.8..25.5) | 27.9 ± 0.2 (27.7..28.0) | 23.9 ± 7.4 (18.7..29.1) |
| largest share of continental % | 88 ± 11 (79..96) | 93 ± 7 (88..97) | 77 ± 19 (63..91) |
| aggregation | 0.56 ± 0.06 (0.52..0.60) | 0.59 ± 0.11 (0.51..0.67) | 0.46 ± 0.11 (0.38..0.54) |
| continental thickness km | 42.8 ± 8.5 (36.8..48.8) | 42.7 ± 1.0 (42.0..43.4) | 41.7 ± 4.2 (38.7..44.6) |
| oceanic thickness km | 9.3 ± 0.8 (8.7..9.9) | 7.0 ± 1.2 (6.1..7.9) | 7.2 ± 0.7 (6.7..7.7) |
| elevation contrast km | 6.23 ± 1.21 (5.38..7.09) | 6.75 ± 0.39 (6.47..7.03) | 6.65 ± 0.76 (6.12..7.19) |
| continental age Myr | 477 ± 1 (476..478) | 869 ± 25 (852..887) | 1295 ± 21 (1280..1310) |
| oceanic age Myr | 264 ± 18 (251..277) | 314 ± 33 (291..337) | 295 ± 17 (283..307) |
| continental speed / velRef | 1.04 ± 0.39 (0.77..1.32) | 0.80 ± 0.75 (0.27..1.33) | 0.81 ± 0.19 (0.68..0.95) |
| |ledger residual| | 7.6E-009 ± 9.3E-009 (1.1E-009..1.4E-008) | 9.0E-009 ± 7.8E-009 (3.4E-009..1.4E-008) | 1.4E-008 ± 1.2E-008 (5.4E-009..2.3E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.004 ± 0.001 (0.004..0.005) | 0.007 ± 0.000 (0.007..0.008) | 0.007 ± 0.001 (0.006..0.008) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.93 | -0.13 | 0.73 | 0.24 | -0.19 | 0.57 | 0.63 | 1.9 | 5.3 | ok | 41 | 36 |
| 2 | 2.94 | 0.35 | 0.64 | 0.32 | 0.06 | 0.52 | 0.67 | 2.3 | 6.4 | ok | 40 | 37 |
| **mean** | 2.93 | 0.11 | 0.69 | 0.28 | -0.07 | 0.55 | 0.65 | 2.1 | 5.8 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.07 (450 Myr) | – |
| 2 | -0.21 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.87 | 0.75 |
| 100 | 0.69 | 0.55 |
| 150 | 0.53 | 0.39 |
| 200 | 0.40 | 0.26 |
| 250 | 0.28 | 0.15 |
| 300 | 0.18 | 0.06 |
| 350 | 0.10 | -0.02 |
| 400 | 0.03 | -0.08 |
| 450 | -0.02 | -0.14 |

## Final region sizes (% of surface, largest first)

- seed 1: 29.1, 2.2, 0.5, 0.1, 0.1, 0.0
- seed 2: 18.7, 4.9, 2.8, 1.6, 0.6, 0.1, 0.1, 0.0
