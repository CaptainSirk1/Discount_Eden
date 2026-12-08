# Tectonics batch: sweep_ageSaturationMyr_lo

- Date: 2026-11-28 20:21
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 27.4 ± 0.4 (27.1..27.7) | 28.9 ± 3.0 (26.8..31.0) | 32.2 ± 2.4 (30.6..33.9) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.3 ± 0.4 (0.0..0.5) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 2.5 ± 2.1 (1.0..4.0) | 2.5 ± 0.7 (2.0..3.0) |
| fragments | 6.5 ± 3.5 (4.0..9.0) | 7.0 ± 4.2 (4.0..10.0) | 6.0 ± 2.8 (4.0..8.0) |
| largest region % of surface | 25.1 ± 1.6 (24.0..26.3) | 19.2 ± 8.8 (12.9..25.4) | 25.1 ± 2.1 (23.7..26.6) |
| largest share of continental % | 92 ± 5 (89..95) | 68 ± 38 (42..95) | 78 ± 1 (77..78) |
| aggregation | 0.52 ± 0.11 (0.43..0.60) | 0.48 ± 0.28 (0.28..0.68) | 0.38 ± 0.00 (0.38..0.38) |
| continental thickness km | 40.5 ± 7.1 (35.5..45.6) | 43.6 ± 5.2 (39.9..47.3) | 38.8 ± 0.2 (38.7..39.0) |
| oceanic thickness km | 9.8 ± 1.5 (8.7..10.8) | 7.7 ± 2.2 (6.1..9.2) | 7.7 ± 0.1 (7.6..7.7) |
| elevation contrast km | 5.87 ± 1.25 (4.99..6.75) | 6.76 ± 1.32 (5.82..7.69) | 6.22 ± 0.12 (6.13..6.30) |
| continental age Myr | 480 ± 1 (479..480) | 898 ± 48 (864..932) | 1301 ± 53 (1263..1338) |
| oceanic age Myr | 296 ± 6 (291..300) | 362 ± 106 (287..437) | 327 ± 25 (310..345) |
| continental speed / velRef | 1.14 ± 0.58 (0.73..1.55) | 0.68 ± 0.74 (0.16..1.20) | 0.41 ± 0.12 (0.33..0.50) |
| |ledger residual| | 4.9E-009 ± 2.0E-009 (3.5E-009..6.4E-009) | 1.2E-008 ± 5.1E-009 (8.7E-009..1.6E-008) | 4.6E-009 ± 4.0E-009 (1.8E-009..7.4E-009) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.005 ± 0.000 (0.005..0.005) | 0.008 ± 0.000 (0.007..0.008) | 0.008 ± 0.000 (0.008..0.009) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.80 | 0.00 | 0.75 | 0.34 | -0.22 | 0.44 | 0.63 | 2.3 | 6.0 | ok | 41 | 37 |
| 2 | 2.94 | 0.35 | 0.63 | 0.29 | -0.01 | 0.50 | 0.69 | 2.9 | 8.2 | ok | 40 | 37 |
| **mean** | 2.87 | 0.18 | 0.69 | 0.31 | -0.12 | 0.47 | 0.66 | 2.6 | 7.1 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.17 (450 Myr) | – |
| 2 | -0.17 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.86 | 0.72 |
| 100 | 0.69 | 0.49 |
| 150 | 0.55 | 0.31 |
| 200 | 0.43 | 0.15 |
| 250 | 0.31 | 0.04 |
| 300 | 0.21 | -0.05 |
| 350 | 0.12 | -0.09 |
| 400 | 0.03 | -0.13 |
| 450 | -0.05 | -0.17 |

## Final region sizes (% of surface, largest first)

- seed 1: 26.6, 6.6, 0.2, 0.1, 0.1, 0.0
- seed 2: 23.7, 2.5, 1.6, 0.7, 0.6, 0.3, 0.1, 0.1, 0.1, 0.1, 0.1
