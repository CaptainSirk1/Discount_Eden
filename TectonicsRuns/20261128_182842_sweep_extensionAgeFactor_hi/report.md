# Tectonics batch: sweep_extensionAgeFactor_hi

- Date: 2026-11-28 18:30
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 29.0 ± 2.5 (27.2..30.8) | 30.2 ± 1.6 (29.1..31.4) | 30.0 ± 2.1 (28.5..31.5) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.1 ± 0.1 (0.1..0.2) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 2.0 ± 1.4 (1.0..3.0) | 1.5 ± 0.7 (1.0..2.0) |
| fragments | 7.5 ± 0.7 (7.0..8.0) | 5.5 ± 4.9 (2.0..9.0) | 2.5 ± 0.7 (2.0..3.0) |
| largest region % of surface | 27.1 ± 3.4 (24.7..29.5) | 26.4 ± 2.5 (24.7..28.2) | 27.4 ± 1.3 (26.5..28.3) |
| largest share of continental % | 93 ± 4 (91..96) | 88 ± 13 (79..97) | 92 ± 2 (90..93) |
| aggregation | 0.56 ± 0.01 (0.56..0.57) | 0.54 ± 0.18 (0.41..0.67) | 0.55 ± 0.08 (0.49..0.60) |
| continental thickness km | 40.6 ± 3.8 (37.9..43.3) | 42.1 ± 1.0 (41.4..42.8) | 43.5 ± 0.1 (43.4..43.6) |
| oceanic thickness km | 8.7 ± 1.0 (8.0..9.4) | 7.2 ± 2.0 (5.8..8.6) | 6.1 ± 0.4 (5.9..6.4) |
| elevation contrast km | 6.20 ± 0.69 (5.71..6.69) | 6.69 ± 0.81 (6.12..7.26) | 7.10 ± 0.26 (6.92..7.29) |
| continental age Myr | 480 ± 0 (480..480) | 912 ± 46 (880..944) | 1301 ± 26 (1283..1320) |
| oceanic age Myr | 313 ± 14 (304..323) | 350 ± 53 (313..387) | 316 ± 43 (286..347) |
| continental speed / velRef | 0.99 ± 0.55 (0.60..1.38) | 0.62 ± 0.69 (0.13..1.10) | 0.42 ± 0.15 (0.31..0.53) |
| |ledger residual| | 8.0E-009 ± 8.0E-009 (2.3E-009..1.4E-008) | 1.5E-008 ± 1.5E-008 (5.0E-009..2.6E-008) | 1.1E-008 ± 1.5E-008 (3.8E-010..2.1E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.005 ± 0.000 (0.005..0.005) | 0.007 ± 0.000 (0.007..0.007) | 0.008 ± 0.002 (0.007..0.010) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.77 | -0.01 | 0.77 | 0.34 | -0.07 | 0.47 | 0.58 | 2.3 | 5.9 | ok | 41 | 36 |
| 2 | 2.99 | 0.17 | 0.66 | 0.33 | 0.00 | 0.55 | 0.67 | 1.4 | 4.5 | ok | 39 | 38 |
| **mean** | 2.88 | 0.08 | 0.71 | 0.33 | -0.04 | 0.51 | 0.62 | 1.9 | 5.2 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | 0.02 (450 Myr) | – |
| 2 | -0.14 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.88 | 0.72 |
| 100 | 0.71 | 0.53 |
| 150 | 0.57 | 0.37 |
| 200 | 0.45 | 0.25 |
| 250 | 0.33 | 0.16 |
| 300 | 0.23 | 0.08 |
| 350 | 0.15 | 0.02 |
| 400 | 0.07 | -0.04 |
| 450 | 0.01 | -0.06 |

## Final region sizes (% of surface, largest first)

- seed 1: 28.3, 2.2, 0.7, 0.1, 0.1
- seed 2: 26.5, 0.9, 0.7
