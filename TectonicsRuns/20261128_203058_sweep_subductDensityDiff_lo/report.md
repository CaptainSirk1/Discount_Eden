# Tectonics batch: sweep_subductDensityDiff_lo

- Date: 2026-11-28 20:32
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 25.0 ± 1.3 (24.1..26.0) | 25.5 ± 2.3 (23.9..27.1) | 26.3 ± 1.1 (25.5..27.1) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.1 ± 0.1 (0.0..0.2) | 0.2 ± 0.2 (0.1..0.4) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 1.5 ± 0.7 (1.0..2.0) | 2.5 ± 0.7 (2.0..3.0) |
| fragments | 3.0 ± 0.0 (3.0..3.0) | 7.5 ± 6.4 (3.0..12.0) | 2.0 ± 0.0 (2.0..2.0) |
| largest region % of surface | 24.2 ± 1.8 (23.0..25.5) | 22.9 ± 0.7 (22.4..23.4) | 21.9 ± 0.9 (21.2..22.5) |
| largest share of continental % | 97 ± 2 (95..98) | 90 ± 11 (83..98) | 83 ± 7 (78..88) |
| aggregation | 0.64 ± 0.03 (0.62..0.66) | 0.67 ± 0.08 (0.61..0.72) | 0.53 ± 0.21 (0.38..0.68) |
| continental thickness km | 44.8 ± 5.6 (40.9..48.8) | 47.0 ± 1.2 (46.1..47.9) | 46.4 ± 7.6 (41.0..51.7) |
| oceanic thickness km | 8.5 ± 0.3 (8.2..8.7) | 6.6 ± 1.2 (5.8..7.4) | 6.0 ± 0.7 (5.4..6.5) |
| elevation contrast km | 6.75 ± 0.67 (6.28..7.23) | 7.42 ± 0.54 (7.04..7.80) | 7.47 ± 1.08 (6.71..8.24) |
| continental age Myr | 477 ± 1 (476..478) | 888 ± 45 (856..920) | 1304 ± 50 (1269..1340) |
| oceanic age Myr | 280 ± 25 (262..298) | 337 ± 109 (260..414) | 330 ± 72 (279..381) |
| continental speed / velRef | 1.02 ± 0.34 (0.79..1.26) | 0.70 ± 0.57 (0.29..1.10) | 0.78 ± 0.07 (0.73..0.83) |
| |ledger residual| | 1.1E-008 ± 9.2E-009 (4.2E-009..1.7E-008) | 1.4E-008 ± 1.7E-008 (1.9E-009..2.6E-008) | 1.7E-008 ± 8.2E-009 (1.1E-008..2.2E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.005 ± 0.001 (0.005..0.006) | 0.007 ± 0.001 (0.007..0.007) | 0.007 ± 0.001 (0.006..0.008) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.91 | -0.05 | 0.79 | 0.38 | -0.12 | 0.65 | 0.68 | 1.4 | 4.5 | ok | 41 | 37 |
| 2 | 3.51 | 0.11 | 0.58 | 0.19 | -0.11 | 0.52 | 0.72 | 2.0 | 5.7 | ok | 40 | 37 |
| **mean** | 3.21 | 0.03 | 0.69 | 0.28 | -0.12 | 0.59 | 0.70 | 1.7 | 5.1 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | 0.07 (450 Myr) | – |
| 2 | -0.20 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.87 | 0.76 |
| 100 | 0.69 | 0.58 |
| 150 | 0.53 | 0.43 |
| 200 | 0.40 | 0.30 |
| 250 | 0.28 | 0.20 |
| 300 | 0.18 | 0.11 |
| 350 | 0.10 | 0.04 |
| 400 | 0.02 | -0.02 |
| 450 | -0.06 | -0.07 |

## Final region sizes (% of surface, largest first)

- seed 1: 22.5, 2.1, 0.7, 0.1
- seed 2: 21.2, 3.6, 1.4, 0.3, 0.1
