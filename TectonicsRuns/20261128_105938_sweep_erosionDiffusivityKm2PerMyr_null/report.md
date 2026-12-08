# Tectonics batch: sweep_erosionDiffusivityKm2PerMyr_null

- Date: 2026-11-28 11:01
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1601.6 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 27.0 ± 0.7 (26.5..27.5) | 27.7 ± 4.3 (24.7..30.7) | 29.1 ± 1.8 (27.8..30.3) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| continents | 1.5 ± 0.7 (1.0..2.0) | 1.5 ± 0.7 (1.0..2.0) | 2.5 ± 0.7 (2.0..3.0) |
| fragments | 5.0 ± 4.2 (2.0..8.0) | 5.0 ± 0.0 (5.0..5.0) | 2.0 ± 1.4 (1.0..3.0) |
| largest region % of surface | 22.5 ± 5.8 (18.4..26.6) | 25.5 ± 2.1 (24.0..27.0) | 25.0 ± 2.3 (23.4..26.7) |
| largest share of continental % | 83 ± 19 (70..97) | 93 ± 7 (88..97) | 86 ± 3 (84..88) |
| aggregation | 0.53 ± 0.08 (0.47..0.59) | 0.60 ± 0.16 (0.49..0.71) | 0.55 ± 0.02 (0.53..0.57) |
| continental thickness km | 41.9 ± 8.1 (36.2..47.6) | 45.8 ± 3.5 (43.4..48.3) | 45.6 ± 2.7 (43.7..47.5) |
| oceanic thickness km | 9.3 ± 1.0 (8.6..10.0) | 7.2 ± 1.7 (6.0..8.3) | 6.7 ± 0.5 (6.4..7.0) |
| elevation contrast km | 6.10 ± 1.23 (5.23..6.97) | 7.05 ± 0.96 (6.37..7.73) | 7.34 ± 0.14 (7.24..7.44) |
| continental age Myr | 478 ± 1 (478..479) | 874 ± 20 (860..888) | 1238 ± 38 (1211..1265) |
| oceanic age Myr | 262 ± 15 (252..273) | 300 ± 53 (263..338) | 244 ± 11 (236..251) |
| continental speed / velRef | 1.17 ± 0.56 (0.78..1.56) | 0.83 ± 0.59 (0.41..1.25) | 0.49 ± 0.32 (0.27..0.71) |
| |ledger residual| | 4.9E-009 ± 5.5E-010 (4.5E-009..5.3E-009) | 9.4E-009 ± 5.5E-011 (9.3E-009..9.4E-009) | 1.0E-008 ± 8.5E-009 (4.3E-009..1.6E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.005 ± 0.000 (0.005..0.005) | 0.008 ± 0.001 (0.007..0.009) | 0.007 ± 0.003 (0.005..0.009) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 3.01 | -0.09 | 0.70 | 0.26 | -0.16 | 0.53 | 0.63 | 2.0 | 4.9 | ok | 42 | 36 |
| 2 | 3.27 | 0.31 | 0.59 | 0.22 | -0.12 | 0.55 | 0.71 | 2.1 | 5.1 | ok | 40 | 38 |
| **mean** | 3.14 | 0.11 | 0.65 | 0.24 | -0.14 | 0.54 | 0.67 | 2.1 | 5.0 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.05 (450 Myr) | – |
| 2 | -0.19 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.85 | 0.75 |
| 100 | 0.65 | 0.54 |
| 150 | 0.49 | 0.38 |
| 200 | 0.36 | 0.25 |
| 250 | 0.24 | 0.14 |
| 300 | 0.14 | 0.06 |
| 350 | 0.05 | -0.01 |
| 400 | -0.02 | -0.07 |
| 450 | -0.08 | -0.12 |

## Final region sizes (% of surface, largest first)

- seed 1: 26.7, 3.3, 0.1, 0.0, 0.0
- seed 2: 23.4, 2.0, 1.7, 0.2
