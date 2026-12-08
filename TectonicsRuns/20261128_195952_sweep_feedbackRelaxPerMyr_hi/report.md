# Tectonics batch: sweep_feedbackRelaxPerMyr_hi

- Date: 2026-11-28 20:01
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 25.2 ± 4.2 (22.2..28.1) | 28.5 ± 7.8 (23.0..34.1) | 30.0 ± 2.7 (28.1..31.9) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.1 ± 0.1 (0.0..0.2) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 1.0 ± 0.0 (1.0..1.0) | 2.5 ± 2.1 (1.0..4.0) |
| fragments | 3.0 ± 4.2 (0.0..6.0) | 4.0 ± 2.8 (2.0..6.0) | 1.0 ± 1.4 (0.0..2.0) |
| largest region % of surface | 23.7 ± 5.8 (19.6..27.7) | 27.4 ± 7.6 (22.1..32.8) | 22.4 ± 13.2 (13.1..31.8) |
| largest share of continental % | 93 ± 7 (88..99) | 96 ± 0 (96..96) | 73 ± 38 (46..100) |
| aggregation | 0.66 ± 0.05 (0.63..0.70) | 0.56 ± 0.21 (0.42..0.71) | 0.40 ± 0.22 (0.25..0.55) |
| continental thickness km | 46.9 ± 2.5 (45.1..48.7) | 46.5 ± 8.1 (40.7..52.2) | 44.0 ± 3.3 (41.7..46.3) |
| oceanic thickness km | 8.4 ± 0.6 (7.9..8.8) | 7.1 ± 1.7 (5.8..8.3) | 6.6 ± 1.1 (5.8..7.4) |
| elevation contrast km | 6.87 ± 0.49 (6.53..7.22) | 7.16 ± 1.54 (6.07..8.25) | 6.97 ± 0.56 (6.57..7.36) |
| continental age Myr | 475 ± 3 (473..477) | 893 ± 47 (860..926) | 1267 ± 1 (1266..1267) |
| oceanic age Myr | 245 ± 4 (243..248) | 301 ± 38 (274..328) | 296 ± 61 (253..339) |
| continental speed / velRef | 1.24 ± 0.62 (0.80..1.68) | 0.71 ± 0.40 (0.42..0.99) | 0.89 ± 0.21 (0.74..1.04) |
| |ledger residual| | 8.8E-009 ± 7.2E-009 (3.7E-009..1.4E-008) | 1.7E-009 ± 2.5E-010 (1.5E-009..1.8E-009) | 4.3E-009 ± 1.5E-009 (3.2E-009..5.3E-009) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.005 ± 0.000 (0.005..0.005) | 0.007 ± 0.000 (0.007..0.007) | 0.008 ± 0.000 (0.008..0.008) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.66 | -0.05 | 0.74 | 0.37 | -0.16 | 0.51 | 0.65 | 1.5 | 3.3 | ok | 41 | 36 |
| 2 | 2.43 | 0.53 | 0.77 | 0.55 | 0.38 | 0.61 | 0.71 | 1.5 | 2.9 | ok | 40 | 37 |
| **mean** | 2.55 | 0.24 | 0.76 | 0.46 | 0.11 | 0.56 | 0.68 | 1.5 | 3.1 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | 0.19 (450 Myr) | – |
| 2 | -0.12 (250 Myr) | 0.13 (400 Myr) |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.90 | 0.71 |
| 100 | 0.76 | 0.45 |
| 150 | 0.64 | 0.25 |
| 200 | 0.54 | 0.15 |
| 250 | 0.46 | 0.09 |
| 300 | 0.39 | 0.11 |
| 350 | 0.32 | 0.13 |
| 400 | 0.25 | 0.16 |
| 450 | 0.18 | 0.13 |

## Final region sizes (% of surface, largest first)

- seed 1: 31.8
- seed 2: 13.1, 6.8, 6.2, 1.0, 0.1, 0.1
