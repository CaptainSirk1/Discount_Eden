# Tectonics batch: sweep_slabPull_null

- Date: 2026-11-28 10:59
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 25.6 ± 2.4 (23.9..27.3) | 26.8 ± 5.8 (22.7..30.8) | 29.5 ± 2.0 (28.0..30.9) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.1 (0.0..0.1) | 0.1 ± 0.1 (0.0..0.2) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 1.5 ± 0.7 (1.0..2.0) | 2.0 ± 0.0 (2.0..2.0) |
| fragments | 7.0 ± 4.2 (4.0..10.0) | 2.5 ± 2.1 (1.0..4.0) | 5.5 ± 3.5 (3.0..8.0) |
| largest region % of surface | 23.4 ± 4.2 (20.4..26.4) | 24.8 ± 3.5 (22.3..27.3) | 21.1 ± 10.5 (13.7..28.5) |
| largest share of continental % | 91 ± 8 (86..97) | 93 ± 7 (88..98) | 70 ± 31 (49..92) |
| aggregation | 0.61 ± 0.03 (0.59..0.64) | 0.60 ± 0.16 (0.49..0.71) | 0.35 ± 0.30 (0.14..0.56) |
| continental thickness km | 45.3 ± 4.0 (42.4..48.1) | 48.3 ± 5.4 (44.5..52.1) | 44.1 ± 2.3 (42.5..45.8) |
| oceanic thickness km | 8.9 ± 0.1 (8.8..8.9) | 7.0 ± 1.3 (6.1..7.9) | 6.6 ± 0.0 (6.5..6.6) |
| elevation contrast km | 6.55 ± 0.63 (6.10..7.00) | 7.32 ± 1.07 (6.56..8.07) | 7.08 ± 0.26 (6.89..7.27) |
| continental age Myr | 476 ± 4 (473..478) | 867 ± 23 (851..883) | 1267 ± 17 (1255..1279) |
| oceanic age Myr | 242 ± 10 (236..249) | 283 ± 50 (248..319) | 337 ± 56 (297..377) |
| continental speed / velRef | 1.27 ± 0.74 (0.75..1.80) | 1.02 ± 0.38 (0.76..1.29) | 0.76 ± 0.15 (0.65..0.87) |
| |ledger residual| | 5.2E-009 ± 1.5E-009 (4.1E-009..6.2E-009) | 1.7E-009 ± 6.3E-010 (1.2E-009..2.1E-009) | 7.0E-009 ± 4.3E-009 (4.0E-009..1.0E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.005 ± 0.001 (0.005..0.006) | 0.007 ± 0.000 (0.007..0.008) | 0.007 ± 0.002 (0.006..0.008) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.96 | -0.16 | 0.73 | 0.24 | -0.23 | 0.56 | 0.61 | 2.0 | 3.6 | ok | 42 | 36 |
| 2 | 2.71 | 0.31 | 0.74 | 0.42 | 0.26 | 0.57 | 0.71 | 1.2 | 4.8 | ok | 40 | 38 |
| **mean** | 2.83 | 0.07 | 0.74 | 0.33 | 0.02 | 0.56 | 0.66 | 1.6 | 4.2 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.02 (450 Myr) | – |
| 2 | -0.24 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.89 | 0.78 |
| 100 | 0.74 | 0.61 |
| 150 | 0.58 | 0.45 |
| 200 | 0.45 | 0.31 |
| 250 | 0.33 | 0.17 |
| 300 | 0.23 | 0.06 |
| 350 | 0.15 | -0.03 |
| 400 | 0.08 | -0.09 |
| 450 | 0.04 | -0.13 |

## Final region sizes (% of surface, largest first)

- seed 1: 28.5, 2.0, 0.0, 0.0, 0.0
- seed 2: 13.7, 13.4, 0.1, 0.1, 0.1, 0.1, 0.1, 0.0, 0.0, 0.0
