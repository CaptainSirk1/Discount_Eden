# Tectonics batch: sweep_convectionStrength_null

- Date: 2026-11-28 11:02
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.821 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 27.0 ± 0.9 (26.3..27.6) | 26.8 ± 2.6 (25.0..28.6) | 28.8 ± 1.1 (28.0..29.6) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.1 ± 0.1 (0.0..0.1) | 0.0 ± 0.0 (0.0..0.0) |
| continents | 1.5 ± 0.7 (1.0..2.0) | 1.5 ± 0.7 (1.0..2.0) | 1.5 ± 0.7 (1.0..2.0) |
| fragments | 5.0 ± 1.4 (4.0..6.0) | 6.5 ± 4.9 (3.0..10.0) | 2.0 ± 0.0 (2.0..2.0) |
| largest region % of surface | 22.5 ± 5.8 (18.4..26.6) | 24.7 ± 0.7 (24.2..25.2) | 27.7 ± 2.2 (26.1..29.2) |
| largest share of continental % | 83 ± 19 (70..96) | 93 ± 6 (88..97) | 96 ± 4 (93..99) |
| aggregation | 0.53 ± 0.07 (0.48..0.59) | 0.60 ± 0.15 (0.49..0.70) | 0.61 ± 0.00 (0.61..0.61) |
| continental thickness km | 41.9 ± 8.4 (36.0..47.8) | 46.6 ± 2.0 (45.2..48.0) | 45.8 ± 1.8 (44.5..47.1) |
| oceanic thickness km | 9.3 ± 1.1 (8.5..10.1) | 7.5 ± 1.5 (6.4..8.6) | 6.5 ± 0.6 (6.1..6.9) |
| elevation contrast km | 6.12 ± 1.29 (5.20..7.03) | 7.06 ± 0.72 (6.55..7.57) | 7.34 ± 0.25 (7.16..7.51) |
| continental age Myr | 478 ± 1 (478..479) | 871 ± 22 (856..887) | 1209 ± 0 (1209..1209) |
| oceanic age Myr | 265 ± 11 (257..273) | 301 ± 85 (241..361) | 299 ± 95 (232..367) |
| continental speed / velRef | 1.17 ± 0.56 (0.77..1.56) | 0.96 ± 0.45 (0.65..1.28) | 0.56 ± 0.13 (0.47..0.65) |
| |ledger residual| | 6.9E-009 ± 6.3E-009 (2.5E-009..1.1E-008) | 5.6E-009 ± 6.4E-009 (1.1E-009..1.0E-008) | 1.2E-008 ± 6.6E-009 (7.3E-009..1.7E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.005 ± 0.000 (0.005..0.005) | 0.007 ± 0.000 (0.007..0.008) | 0.006 ± 0.001 (0.006..0.007) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 3.05 | -0.11 | 0.74 | 0.26 | -0.18 | 0.56 | 0.62 | 1.4 | 5.5 | ok | 42 | 36 |
| 2 | 3.22 | 0.18 | 0.66 | 0.29 | -0.07 | 0.59 | 0.71 | 2.0 | 4.7 | ok | 40 | 37 |
| **mean** | 3.14 | 0.03 | 0.70 | 0.28 | -0.12 | 0.57 | 0.66 | 1.7 | 5.1 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.07 (450 Myr) | – |
| 2 | -0.19 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.87 | 0.74 |
| 100 | 0.70 | 0.55 |
| 150 | 0.55 | 0.39 |
| 200 | 0.41 | 0.25 |
| 250 | 0.28 | 0.14 |
| 300 | 0.16 | 0.05 |
| 350 | 0.06 | -0.03 |
| 400 | -0.02 | -0.09 |
| 450 | -0.08 | -0.13 |

## Final region sizes (% of surface, largest first)

- seed 1: 29.2, 0.0, 0.0
- seed 2: 26.1, 1.2, 0.1, 0.1
