# Tectonics batch: sweep_subductionCool_lo

- Date: 2026-11-28 19:57
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 26.7 ± 0.6 (26.2..27.1) | 29.5 ± 2.4 (27.8..31.2) | 32.1 ± 2.0 (30.7..33.5) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.1 (0.0..0.1) | 0.0 ± 0.0 (0.0..0.0) |
| continents | 2.5 ± 2.1 (1.0..4.0) | 1.5 ± 0.7 (1.0..2.0) | 3.0 ± 0.0 (3.0..3.0) |
| fragments | 9.0 ± 5.7 (5.0..13.0) | 7.5 ± 0.7 (7.0..8.0) | 4.0 ± 5.7 (0.0..8.0) |
| largest region % of surface | 19.0 ± 9.7 (12.2..25.9) | 26.3 ± 0.8 (25.7..26.9) | 26.1 ± 1.8 (24.8..27.3) |
| largest share of continental % | 71 ± 34 (47..95) | 89 ± 10 (82..97) | 81 ± 0 (81..81) |
| aggregation | 0.53 ± 0.09 (0.47..0.59) | 0.54 ± 0.17 (0.42..0.66) | 0.48 ± 0.04 (0.46..0.51) |
| continental thickness km | 42.3 ± 8.1 (36.5..48.0) | 42.7 ± 0.7 (42.1..43.2) | 41.0 ± 2.7 (39.1..43.0) |
| oceanic thickness km | 9.4 ± 0.9 (8.8..10.1) | 7.7 ± 1.6 (6.6..8.7) | 7.3 ± 0.2 (7.2..7.4) |
| elevation contrast km | 6.13 ± 1.24 (5.25..7.01) | 6.55 ± 0.65 (6.09..7.01) | 6.66 ± 0.42 (6.35..6.96) |
| continental age Myr | 479 ± 0 (478..479) | 877 ± 27 (858..896) | 1260 ± 5 (1256..1264) |
| oceanic age Myr | 264 ± 8 (258..270) | 298 ± 51 (262..334) | 275 ± 32 (252..298) |
| continental speed / velRef | 1.12 ± 0.61 (0.69..1.56) | 0.81 ± 0.48 (0.46..1.15) | 0.44 ± 0.10 (0.37..0.51) |
| |ledger residual| | 9.7E-009 ± 8.6E-009 (3.7E-009..1.6E-008) | 1.3E-008 ± 1.4E-009 (1.2E-008..1.4E-008) | 1.4E-008 ± 3.1E-009 (1.2E-008..1.7E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.005 ± 0.000 (0.005..0.005) | 0.007 ± 0.001 (0.007..0.007) | 0.006 ± 0.001 (0.006..0.007) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.80 | -0.01 | 0.74 | 0.30 | -0.08 | 0.49 | 0.62 | 2.5 | 5.1 | ok | 42 | 36 |
| 2 | 2.86 | 0.28 | 0.66 | 0.35 | 0.04 | 0.54 | 0.67 | 2.6 | 7.1 | ok | 41 | 37 |
| **mean** | 2.83 | 0.14 | 0.70 | 0.32 | -0.02 | 0.52 | 0.65 | 2.6 | 6.1 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.04 (450 Myr) | – |
| 2 | -0.19 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.87 | 0.75 |
| 100 | 0.70 | 0.53 |
| 150 | 0.55 | 0.39 |
| 200 | 0.43 | 0.27 |
| 250 | 0.32 | 0.17 |
| 300 | 0.24 | 0.09 |
| 350 | 0.16 | 0.02 |
| 400 | 0.09 | -0.05 |
| 450 | 0.03 | -0.11 |

## Final region sizes (% of surface, largest first)

- seed 1: 27.3, 3.2, 2.9
- seed 2: 24.8, 1.7, 1.6, 0.9, 0.4, 0.2, 0.2, 0.1, 0.1, 0.1, 0.0
