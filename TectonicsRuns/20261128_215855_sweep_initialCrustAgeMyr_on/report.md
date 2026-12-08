# Tectonics batch: sweep_initialCrustAgeMyr_on

- Date: 2026-11-28 22:00
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 26.4 ± 1.1 (25.7..27.2) | 27.5 ± 0.5 (27.2..27.8) | 30.8 ± 4.3 (27.8..33.8) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.1 ± 0.1 (0.0..0.2) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 3.0 ± 2.8 (1.0..5.0) | 2.5 ± 2.1 (1.0..4.0) |
| fragments | 11.0 ± 8.5 (5.0..17.0) | 8.0 ± 8.5 (2.0..14.0) | 8.0 ± 0.0 (8.0..8.0) |
| largest region % of surface | 23.9 ± 1.0 (23.2..24.6) | 18.8 ± 12.1 (10.2..27.3) | 20.7 ± 5.5 (16.8..24.6) |
| largest share of continental % | 91 ± 7 (85..96) | 68 ± 43 (38..98) | 69 ± 28 (50..89) |
| aggregation | 0.55 ± 0.19 (0.42..0.68) | 0.47 ± 0.26 (0.29..0.65) | 0.28 ± 0.28 (0.08..0.48) |
| continental thickness km | 39.1 ± 8.7 (32.9..45.3) | 41.2 ± 11.3 (33.2..49.1) | 36.9 ± 2.3 (35.3..38.5) |
| oceanic thickness km | 10.8 ± 2.5 (9.0..12.5) | 8.2 ± 2.9 (6.1..10.2) | 7.3 ± 1.0 (6.7..8.0) |
| elevation contrast km | 5.47 ± 1.69 (4.27..6.66) | 6.36 ± 2.15 (4.84..7.88) | 5.97 ± 0.03 (5.96..5.99) |
| continental age Myr | 665 ± 4 (662..668) | 1077 ± 38 (1050..1104) | 1486 ± 40 (1457..1514) |
| oceanic age Myr | 437 ± 69 (389..486) | 422 ± 220 (267..578) | 442 ± 139 (343..540) |
| continental speed / velRef | 0.66 ± 0.46 (0.34..0.98) | 0.26 ± 0.04 (0.23..0.29) | 0.42 ± 0.30 (0.21..0.63) |
| |ledger residual| | 1.2E-009 ± 1.5E-010 (1.1E-009..1.3E-009) | 1.0E-008 ± 8.9E-010 (9.4E-009..1.1E-008) | 1.2E-008 ± 5.0E-009 (8.7E-009..1.6E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.007 ± 0.001 (0.006..0.008) | 0.006 ± 0.002 (0.005..0.007) | 0.007 ± 0.001 (0.006..0.008) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.84 | 0.27 | 0.79 | 0.47 | 0.20 | 0.36 | 0.48 | 3.0 | 16.3 | ok | 40 | 38 |
| 2 | 2.83 | 0.11 | 0.69 | 0.28 | -0.06 | 0.48 | 0.66 | 2.2 | 4.8 | ok | 41 | 36 |
| **mean** | 2.83 | 0.19 | 0.74 | 0.37 | 0.07 | 0.42 | 0.57 | 2.6 | 10.6 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.13 (450 Myr) | – |
| 2 | -0.27 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.89 | 0.71 |
| 100 | 0.74 | 0.51 |
| 150 | 0.60 | 0.36 |
| 200 | 0.48 | 0.25 |
| 250 | 0.37 | 0.14 |
| 300 | 0.29 | 0.04 |
| 350 | 0.21 | -0.04 |
| 400 | 0.16 | -0.12 |
| 450 | 0.11 | -0.20 |

## Final region sizes (% of surface, largest first)

- seed 1: 24.6, 0.9, 0.6, 0.6, 0.4, 0.1, 0.1, 0.1, 0.1
- seed 2: 16.8, 7.2, 4.5, 3.0, 0.3, 0.3, 0.2, 0.2, 0.1, 0.1, 0.1, 0.0
