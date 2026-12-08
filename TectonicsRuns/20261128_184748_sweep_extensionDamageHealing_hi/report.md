# Tectonics batch: sweep_extensionDamageHealing_hi

- Date: 2026-11-28 18:49
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 26.9 ± 3.6 (24.4..29.4) | 31.2 ± 4.4 (28.1..34.3) | 31.0 ± 1.6 (29.9..32.1) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.1) | 0.2 ± 0.3 (0.0..0.5) |
| continents | 2.0 ± 0.0 (2.0..2.0) | 2.0 ± 1.4 (1.0..3.0) | 2.0 ± 0.0 (2.0..2.0) |
| fragments | 1.5 ± 2.1 (0.0..3.0) | 4.0 ± 2.8 (2.0..6.0) | 2.0 ± 0.0 (2.0..2.0) |
| largest region % of surface | 23.8 ± 5.3 (20.0..27.6) | 28.1 ± 0.8 (27.6..28.6) | 27.0 ± 2.5 (25.3..28.8) |
| largest share of continental % | 88 ± 8 (82..94) | 91 ± 10 (83..98) | 87 ± 4 (85..90) |
| aggregation | 0.59 ± 0.05 (0.56..0.63) | 0.48 ± 0.24 (0.31..0.65) | 0.51 ± 0.06 (0.47..0.55) |
| continental thickness km | 43.4 ± 3.0 (41.3..45.5) | 41.8 ± 1.3 (40.9..42.7) | 42.9 ± 1.7 (41.8..44.1) |
| oceanic thickness km | 8.8 ± 0.5 (8.4..9.1) | 7.5 ± 0.8 (6.9..8.0) | 6.5 ± 0.4 (6.2..6.8) |
| elevation contrast km | 6.51 ± 0.38 (6.24..6.77) | 6.34 ± 0.40 (6.05..6.62) | 6.92 ± 0.05 (6.88..6.95) |
| continental age Myr | 476 ± 3 (473..478) | 871 ± 38 (844..898) | 1284 ± 51 (1248..1320) |
| oceanic age Myr | 282 ± 48 (248..316) | 216 ± 26 (197..234) | 317 ± 15 (306..327) |
| continental speed / velRef | 0.96 ± 0.33 (0.73..1.19) | 1.05 ± 0.20 (0.91..1.20) | 0.64 ± 0.12 (0.55..0.73) |
| |ledger residual| | 4.0E-009 ± 2.8E-009 (2.0E-009..5.9E-009) | 9.4E-009 ± 3.6E-009 (6.9E-009..1.2E-008) | 1.0E-008 ± 3.5E-009 (7.5E-009..1.2E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.005 ± 0.001 (0.005..0.006) | 0.007 ± 0.000 (0.007..0.007) | 0.009 ± 0.002 (0.007..0.010) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.77 | -0.03 | 0.73 | 0.28 | -0.11 | 0.47 | 0.58 | 2.6 | 3.1 | ok | 41 | 36 |
| 2 | 3.36 | -0.03 | 0.60 | 0.12 | -0.19 | 0.49 | 0.65 | 2.2 | 4.4 | ok | 40 | 37 |
| **mean** | 3.06 | -0.03 | 0.66 | 0.20 | -0.15 | 0.48 | 0.61 | 2.4 | 3.8 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.06 (400 Myr) | -0.04 (450 Myr) |
| 2 | -0.14 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.86 | 0.75 |
| 100 | 0.66 | 0.57 |
| 150 | 0.48 | 0.43 |
| 200 | 0.33 | 0.29 |
| 250 | 0.20 | 0.17 |
| 300 | 0.09 | 0.06 |
| 350 | 0.00 | -0.02 |
| 400 | -0.06 | -0.06 |
| 450 | -0.11 | -0.09 |

## Final region sizes (% of surface, largest first)

- seed 1: 28.8, 3.0, 0.0, 0.0
- seed 2: 25.3, 3.6, 0.6, 0.0
