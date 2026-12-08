# Tectonics batch: sweep_barrierStiffness_hi

- Date: 2026-11-28 18:02
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 26.7 ± 0.5 (26.4..27.1) | 28.3 ± 5.0 (24.8..31.8) | 28.6 ± 5.3 (24.9..32.3) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.1 ± 0.1 (0.0..0.2) | 0.1 ± 0.1 (0.0..0.2) |
| continents | 1.5 ± 0.7 (1.0..2.0) | 2.0 ± 1.4 (1.0..3.0) | 2.0 ± 0.0 (2.0..2.0) |
| fragments | 6.5 ± 2.1 (5.0..8.0) | 6.0 ± 1.4 (5.0..7.0) | 1.5 ± 0.7 (1.0..2.0) |
| largest region % of surface | 19.1 ± 10.1 (12.0..26.3) | 24.7 ± 1.1 (23.9..25.5) | 25.6 ± 5.3 (21.8..29.3) |
| largest share of continental % | 71 ± 36 (46..97) | 88 ± 12 (80..96) | 89 ± 2 (88..91) |
| aggregation | 0.53 ± 0.10 (0.46..0.59) | 0.59 ± 0.15 (0.48..0.70) | 0.55 ± 0.05 (0.51..0.58) |
| continental thickness km | 42.1 ± 8.8 (35.9..48.3) | 45.7 ± 3.9 (43.0..48.4) | 46.2 ± 2.9 (44.1..48.3) |
| oceanic thickness km | 9.4 ± 1.0 (8.7..10.1) | 7.1 ± 1.3 (6.2..8.1) | 6.6 ± 0.3 (6.3..6.8) |
| elevation contrast km | 6.10 ± 1.34 (5.16..7.05) | 7.05 ± 0.94 (6.39..7.72) | 7.32 ± 0.09 (7.26..7.38) |
| continental age Myr | 477 ± 2 (476..478) | 871 ± 27 (852..890) | 1262 ± 43 (1231..1293) |
| oceanic age Myr | 261 ± 14 (252..271) | 298 ± 56 (258..338) | 270 ± 140 (171..369) |
| continental speed / velRef | 1.18 ± 0.59 (0.76..1.60) | 0.70 ± 0.59 (0.28..1.11) | 0.47 ± 0.09 (0.41..0.54) |
| |ledger residual| | 7.2E-009 ± 8.2E-009 (1.4E-009..1.3E-008) | 4.5E-009 ± 2.6E-011 (4.4E-009..4.5E-009) | 1.5E-008 ± 5.0E-009 (1.2E-008..1.9E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.005 ± 0.000 (0.005..0.005) | 0.008 ± 0.000 (0.008..0.008) | 0.007 ± 0.002 (0.006..0.009) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.91 | -0.18 | 0.74 | 0.25 | -0.24 | 0.53 | 0.62 | 1.8 | 5.0 | ok | 41 | 36 |
| 2 | 3.35 | 0.24 | 0.56 | 0.21 | -0.08 | 0.55 | 0.70 | 2.2 | 6.4 | ok | 40 | 37 |
| **mean** | 3.13 | 0.03 | 0.65 | 0.23 | -0.16 | 0.54 | 0.66 | 2.0 | 5.7 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.01 (450 Myr) | – |
| 2 | -0.16 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.85 | 0.75 |
| 100 | 0.65 | 0.55 |
| 150 | 0.49 | 0.40 |
| 200 | 0.35 | 0.28 |
| 250 | 0.23 | 0.18 |
| 300 | 0.12 | 0.10 |
| 350 | 0.04 | 0.02 |
| 400 | -0.04 | -0.04 |
| 450 | -0.10 | -0.09 |

## Final region sizes (% of surface, largest first)

- seed 1: 29.3, 2.4, 0.4
- seed 2: 21.8, 1.4, 0.7, 0.3
