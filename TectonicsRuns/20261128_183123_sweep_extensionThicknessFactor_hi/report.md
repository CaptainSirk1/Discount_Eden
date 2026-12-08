# Tectonics batch: sweep_extensionThicknessFactor_hi

- Date: 2026-11-28 18:32
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 28.1 ± 5.2 (24.4..31.7) | 31.1 ± 2.5 (29.3..32.8) | 32.5 ± 2.6 (30.7..34.3) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.1 ± 0.2 (0.0..0.3) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 1.5 ± 0.7 (1.0..2.0) | 1.5 ± 0.7 (1.0..2.0) |
| fragments | 3.5 ± 4.9 (0.0..7.0) | 4.5 ± 3.5 (2.0..7.0) | 1.0 ± 1.4 (0.0..2.0) |
| largest region % of surface | 27.2 ± 4.6 (23.9..30.4) | 28.5 ± 0.2 (28.3..28.7) | 30.4 ± 5.3 (26.6..34.1) |
| largest share of continental % | 97 ± 1 (96..98) | 92 ± 8 (86..98) | 93 ± 9 (87..100) |
| aggregation | 0.63 ± 0.13 (0.54..0.72) | 0.53 ± 0.11 (0.46..0.61) | 0.52 ± 0.00 (0.52..0.52) |
| continental thickness km | 43.8 ± 2.5 (42.1..45.6) | 42.7 ± 2.0 (41.3..44.1) | 42.2 ± 1.1 (41.4..43.0) |
| oceanic thickness km | 8.6 ± 0.1 (8.5..8.7) | 7.6 ± 1.4 (6.6..8.6) | 6.5 ± 1.2 (5.7..7.3) |
| elevation contrast km | 6.60 ± 0.43 (6.29..6.90) | 6.53 ± 0.62 (6.09..6.97) | 6.85 ± 0.46 (6.52..7.17) |
| continental age Myr | 481 ± 2 (480..483) | 877 ± 56 (838..916) | 1289 ± 20 (1275..1303) |
| oceanic age Myr | 278 ± 57 (238..318) | 265 ± 99 (195..335) | 325 ± 79 (269..381) |
| continental speed / velRef | 0.64 ± 0.05 (0.61..0.68) | 0.71 ± 0.29 (0.51..0.92) | 0.50 ± 0.40 (0.21..0.78) |
| |ledger residual| | 4.9E-009 ± 1.1E-009 (4.2E-009..5.7E-009) | 8.2E-009 ± 4.1E-009 (5.3E-009..1.1E-008) | 4.2E-009 ± 3.2E-009 (1.9E-009..6.5E-009) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.005 ± 0.000 (0.005..0.005) | 0.008 ± 0.001 (0.007..0.008) | 0.009 ± 0.000 (0.009..0.009) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.44 | -0.05 | 0.83 | 0.47 | -0.17 | 0.50 | 0.55 | 1.1 | 6.8 | ok | 42 | 36 |
| 2 | 3.07 | 0.21 | 0.66 | 0.31 | 0.11 | 0.56 | 0.67 | 1.7 | 4.6 | ok | 41 | 37 |
| **mean** | 2.76 | 0.08 | 0.75 | 0.39 | -0.03 | 0.53 | 0.61 | 1.4 | 5.7 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | 0.13 (450 Myr) | – |
| 2 | -0.19 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.90 | 0.71 |
| 100 | 0.75 | 0.49 |
| 150 | 0.61 | 0.35 |
| 200 | 0.49 | 0.25 |
| 250 | 0.39 | 0.18 |
| 300 | 0.29 | 0.14 |
| 350 | 0.20 | 0.09 |
| 400 | 0.12 | 0.04 |
| 450 | 0.04 | -0.03 |

## Final region sizes (% of surface, largest first)

- seed 1: 34.1
- seed 2: 26.6, 3.2, 0.3, 0.1
