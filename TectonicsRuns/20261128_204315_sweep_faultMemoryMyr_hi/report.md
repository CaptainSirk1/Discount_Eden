# Tectonics batch: sweep_faultMemoryMyr_hi

- Date: 2026-11-28 20:44
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 26.6 ± 1.1 (25.8..27.3) | 27.3 ± 4.4 (24.1..30.4) | 28.9 ± 4.1 (26.0..31.8) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.1 ± 0.1 (0.0..0.1) |
| continents | 2.0 ± 1.4 (1.0..3.0) | 1.5 ± 0.7 (1.0..2.0) | 1.5 ± 0.7 (1.0..2.0) |
| fragments | 6.5 ± 6.4 (2.0..11.0) | 5.5 ± 2.1 (4.0..7.0) | 1.0 ± 1.4 (0.0..2.0) |
| largest region % of surface | 19.0 ± 10.4 (11.7..26.4) | 24.1 ± 1.3 (23.2..25.0) | 27.7 ± 4.8 (24.3..31.0) |
| largest share of continental % | 71 ± 36 (45..97) | 89 ± 10 (82..96) | 95 ± 3 (93..97) |
| aggregation | 0.53 ± 0.08 (0.47..0.59) | 0.62 ± 0.13 (0.53..0.71) | 0.60 ± 0.04 (0.58..0.63) |
| continental thickness km | 42.2 ± 8.6 (36.1..48.3) | 46.8 ± 3.8 (44.1..49.5) | 47.3 ± 3.7 (44.7..50.0) |
| oceanic thickness km | 9.5 ± 1.0 (8.8..10.3) | 7.7 ± 1.2 (6.8..8.5) | 6.8 ± 0.2 (6.6..6.9) |
| elevation contrast km | 6.08 ± 1.28 (5.18..6.99) | 7.02 ± 0.86 (6.41..7.64) | 7.44 ± 0.50 (7.09..7.80) |
| continental age Myr | 477 ± 1 (476..478) | 867 ± 27 (848..886) | 1226 ± 60 (1183..1268) |
| oceanic age Myr | 263 ± 19 (250..277) | 289 ± 89 (226..352) | 293 ± 137 (196..390) |
| continental speed / velRef | 1.17 ± 0.57 (0.77..1.57) | 0.95 ± 0.47 (0.62..1.28) | 0.63 ± 0.10 (0.56..0.69) |
| |ledger residual| | 4.7E-009 ± 6.5E-009 (2.2E-011..9.3E-009) | 4.8E-009 ± 4.6E-009 (1.6E-009..8.1E-009) | 9.2E-009 ± 1.1E-008 (1.7E-009..1.7E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.005 ± 0.000 (0.005..0.005) | 0.007 ± 0.000 (0.007..0.007) | 0.009 ± 0.001 (0.008..0.010) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.83 | -0.03 | 0.75 | 0.34 | -0.10 | 0.57 | 0.63 | 1.7 | 4.3 | ok | 41 | 36 |
| 2 | 3.26 | 0.18 | 0.65 | 0.27 | -0.08 | 0.59 | 0.71 | 2.2 | 5.6 | ok | 40 | 38 |
| **mean** | 3.05 | 0.08 | 0.70 | 0.30 | -0.09 | 0.58 | 0.67 | 2.0 | 4.9 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.10 (450 Myr) | – |
| 2 | -0.20 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.87 | 0.72 |
| 100 | 0.70 | 0.51 |
| 150 | 0.55 | 0.35 |
| 200 | 0.42 | 0.22 |
| 250 | 0.30 | 0.12 |
| 300 | 0.20 | 0.03 |
| 350 | 0.10 | -0.05 |
| 400 | 0.03 | -0.10 |
| 450 | -0.04 | -0.15 |

## Final region sizes (% of surface, largest first)

- seed 1: 31.0, 0.6, 0.1
- seed 2: 24.3, 1.4
