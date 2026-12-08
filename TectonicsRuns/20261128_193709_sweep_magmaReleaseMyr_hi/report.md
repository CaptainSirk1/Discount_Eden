# Tectonics batch: sweep_magmaReleaseMyr_hi

- Date: 2026-11-28 19:38
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 25.5 ± 2.8 (23.6..27.5) | 26.3 ± 6.6 (21.6..31.0) | 27.8 ± 6.0 (23.6..32.0) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 1.5 ± 0.7 (1.0..2.0) | 3.0 ± 2.8 (1.0..5.0) |
| fragments | 7.5 ± 3.5 (5.0..10.0) | 4.5 ± 2.1 (3.0..6.0) | 3.0 ± 1.4 (2.0..4.0) |
| largest region % of surface | 23.4 ± 4.0 (20.6..26.2) | 24.6 ± 4.9 (21.1..28.0) | 22.1 ± 1.0 (21.4..22.9) |
| largest share of continental % | 91 ± 6 (87..95) | 94 ± 5 (90..98) | 82 ± 21 (67..97) |
| aggregation | 0.60 ± 0.04 (0.57..0.63) | 0.60 ± 0.17 (0.48..0.72) | 0.57 ± 0.21 (0.42..0.72) |
| continental thickness km | 44.3 ± 3.2 (42.1..46.6) | 47.7 ± 6.6 (43.1..52.4) | 46.0 ± 3.3 (43.6..48.3) |
| oceanic thickness km | 9.2 ± 0.1 (9.1..9.2) | 6.8 ± 1.1 (6.0..7.6) | 7.0 ± 0.6 (6.6..7.5) |
| elevation contrast km | 6.41 ± 0.57 (6.00..6.81) | 7.45 ± 1.34 (6.50..8.39) | 7.15 ± 0.55 (6.77..7.54) |
| continental age Myr | 476 ± 6 (472..480) | 872 ± 21 (857..887) | 1291 ± 9 (1284..1297) |
| oceanic age Myr | 251 ± 17 (239..264) | 312 ± 14 (302..322) | 353 ± 76 (299..407) |
| continental speed / velRef | 1.14 ± 0.92 (0.49..1.79) | 0.65 ± 0.52 (0.28..1.02) | 0.59 ± 0.29 (0.38..0.79) |
| |ledger residual| | 6.2E-009 ± 6.2E-010 (5.8E-009..6.6E-009) | 6.6E-009 ± 7.9E-010 (6.0E-009..7.1E-009) | 5.2E-009 ± 3.4E-010 (4.9E-009..5.4E-009) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.006 ± 0.001 (0.005..0.006) | 0.008 ± 0.000 (0.007..0.008) | 0.008 ± 0.000 (0.008..0.008) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.90 | -0.09 | 0.72 | 0.27 | -0.16 | 0.49 | 0.57 | 2.7 | 4.2 | ok | 43 | 35 |
| 2 | 3.35 | 0.11 | 0.76 | 0.43 | 0.02 | 0.70 | 0.73 | 1.0 | 4.0 | ok | 40 | 37 |
| **mean** | 3.12 | 0.01 | 0.74 | 0.35 | -0.07 | 0.60 | 0.65 | 1.8 | 4.1 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.11 (450 Myr) | – |
| 2 | 0.08 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.89 | 0.77 |
| 100 | 0.74 | 0.61 |
| 150 | 0.59 | 0.47 |
| 200 | 0.46 | 0.35 |
| 250 | 0.35 | 0.25 |
| 300 | 0.25 | 0.16 |
| 350 | 0.16 | 0.08 |
| 400 | 0.08 | 0.02 |
| 450 | 0.01 | -0.01 |

## Final region sizes (% of surface, largest first)

- seed 1: 21.4, 4.3, 2.7, 1.2, 1.1, 0.7, 0.0
- seed 2: 22.9, 0.1, 0.1, 0.0, 0.0
