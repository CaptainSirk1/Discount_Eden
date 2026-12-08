# Tectonics batch: sweep_delaminationRatePerMyr_hi

- Date: 2026-11-28 18:57
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 25.6 ± 2.5 (23.8..27.4) | 24.9 ± 5.4 (21.1..28.8) | 27.3 ± 3.1 (25.0..29.5) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.1 (0.0..0.1) | 0.1 ± 0.1 (0.1..0.2) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 1.0 ± 0.0 (1.0..1.0) | 1.5 ± 0.7 (1.0..2.0) |
| fragments | 8.0 ± 8.5 (2.0..14.0) | 6.5 ± 4.9 (3.0..10.0) | 3.5 ± 2.1 (2.0..5.0) |
| largest region % of surface | 23.5 ± 4.4 (20.4..26.6) | 23.6 ± 4.1 (20.7..26.5) | 24.1 ± 0.6 (23.7..24.5) |
| largest share of continental % | 91 ± 8 (86..97) | 95 ± 4 (92..98) | 89 ± 8 (83..95) |
| aggregation | 0.60 ± 0.03 (0.58..0.63) | 0.65 ± 0.12 (0.57..0.74) | 0.59 ± 0.02 (0.58..0.60) |
| continental thickness km | 44.5 ± 4.7 (41.2..47.8) | 48.8 ± 4.9 (45.3..52.3) | 45.8 ± 1.9 (44.5..47.1) |
| oceanic thickness km | 8.9 ± 0.4 (8.7..9.2) | 7.0 ± 1.8 (5.8..8.3) | 6.2 ± 0.6 (5.7..6.6) |
| elevation contrast km | 6.45 ± 0.77 (5.91..7.00) | 7.54 ± 1.24 (6.67..8.41) | 7.40 ± 0.48 (7.06..7.74) |
| continental age Myr | 477 ± 2 (476..479) | 880 ± 30 (858..901) | 1261 ± 33 (1238..1284) |
| oceanic age Myr | 245 ± 14 (235..256) | 345 ± 77 (291..400) | 359 ± 66 (312..405) |
| continental speed / velRef | 1.28 ± 0.72 (0.76..1.79) | 0.73 ± 0.69 (0.25..1.22) | 0.50 ± 0.32 (0.27..0.73) |
| |ledger residual| | 3.6E-009 ± 2.6E-009 (1.7E-009..5.5E-009) | 5.2E-009 ± 4.0E-009 (2.4E-009..8.0E-009) | 4.5E-009 ± 1.1E-009 (3.7E-009..5.3E-009) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.006 ± 0.001 (0.005..0.006) | 0.007 ± 0.000 (0.007..0.007) | 0.009 ± 0.001 (0.008..0.009) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.92 | -0.09 | 0.77 | 0.31 | -0.16 | 0.59 | 0.63 | 1.6 | 6.0 | ok | 41 | 36 |
| 2 | 3.30 | 0.27 | 0.71 | 0.44 | 0.19 | 0.65 | 0.74 | 1.4 | 5.0 | ok | 42 | 35 |
| **mean** | 3.11 | 0.09 | 0.74 | 0.38 | 0.01 | 0.62 | 0.68 | 1.5 | 5.5 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.07 (450 Myr) | – |
| 2 | -0.07 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.89 | 0.75 |
| 100 | 0.74 | 0.53 |
| 150 | 0.60 | 0.36 |
| 200 | 0.48 | 0.24 |
| 250 | 0.38 | 0.15 |
| 300 | 0.28 | 0.08 |
| 350 | 0.20 | 0.02 |
| 400 | 0.13 | -0.03 |
| 450 | 0.07 | -0.07 |

## Final region sizes (% of surface, largest first)

- seed 1: 24.5, 3.8, 0.4, 0.4, 0.1, 0.1, 0.0
- seed 2: 23.7, 0.8, 0.1
