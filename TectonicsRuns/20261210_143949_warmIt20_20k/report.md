# Tectonics batch: warmIt20_20k

- Date: 2026-12-10 14:46
- Seeds: 1, 2, 3
- Settings: scene PlanetTectonicsMesh; ~20000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 0.891 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 22.7 ± 5.0 (17.6..27.6) | 26.1 ± 2.4 (24.0..28.7) | 22.7 ± 3.4 (19.2..25.9) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.1 (0.0..0.1) | 0.1 ± 0.1 (0.0..0.1) |
| continents | 2.0 ± 1.0 (1.0..3.0) | 3.0 ± 1.0 (2.0..4.0) | 1.3 ± 0.6 (1.0..2.0) |
| fragments | 27.3 ± 22.2 (9.0..52.0) | 36.3 ± 26.3 (16.0..66.0) | 7.0 ± 3.6 (3.0..10.0) |
| largest region % of surface | 17.6 ± 8.6 (7.6..22.8) | 16.6 ± 6.9 (9.7..23.4) | 21.2 ± 3.1 (18.9..24.7) |
| largest share of continental % | 75 ± 28 (43..98) | 63 ± 23 (38..82) | 94 ± 6 (87..98) |
| aggregation | 0.52 ± 0.08 (0.43..0.59) | 0.37 ± 0.24 (0.09..0.52) | 0.65 ± 0.09 (0.59..0.75) |
| continental thickness km | 42.1 ± 1.6 (40.3..43.2) | 41.0 ± 3.6 (36.9..44.0) | 48.9 ± 3.5 (46.4..53.0) |
| oceanic thickness km | 9.9 ± 1.4 (8.4..11.2) | 7.5 ± 0.9 (6.7..8.5) | 5.2 ± 0.9 (4.6..6.2) |
| elevation contrast km | 6.13 ± 0.35 (5.72..6.34) | 6.42 ± 0.52 (5.95..6.97) | 7.99 ± 0.55 (7.46..8.55) |
| continental age Myr | 491 ± 2 (488..492) | 942 ± 24 (915..956) | 1316 ± 63 (1243..1356) |
| oceanic age Myr | 411 ± 47 (357..440) | 437 ± 82 (376..531) | 307 ± 76 (230..381) |
| continental speed / velRef | 0.72 ± 0.35 (0.38..1.09) | 0.79 ± 0.14 (0.70..0.95) | 0.62 ± 0.07 (0.56..0.69) |
| |ledger residual| | 2.4E-009 ± 1.5E-009 (7.0E-010..3.4E-009) | 4.0E-009 ± 6.0E-009 (3.2E-010..1.1E-008) | 7.1E-009 ± 5.4E-009 (2.2E-009..1.3E-008) |
| live convection cells | 11.3 ± 1.2 (10.0..12.0) | 10.7 ± 0.6 (10.0..11.0) | 11.7 ± 0.6 (11.0..12.0) |
| cell temp jitter / step | 0.003 ± 0.000 (0.003..0.003) | 0.003 ± 0.001 (0.002..0.004) | 0.004 ± 0.001 (0.004..0.005) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | corr@1000 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 3.17 | -0.05 | 0.72 | 0.26 | -0.13 | NaN | 0.53 | 0.61 | 2.4 | 15.6 | ok | 167 | 9 |
| 2 | 3.57 | -0.16 | 0.72 | 0.20 | -0.24 | NaN | 0.45 | 0.76 | 2.8 | 29.6 | ok | 93 | 16 |
| 3 | 3.05 | -0.09 | 0.78 | 0.36 | -0.17 | NaN | 0.56 | 0.67 | 1.7 | 34.4 | ok | 112 | 13 |
| **mean** | 3.26 | -0.10 | 0.74 | 0.27 | -0.18 | NaN | 0.51 | 0.68 | 2.3 | 26.5 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | 0.00 (450 Myr) | – |
| 2 | -0.01 (450 Myr) | – |
| 3 | 0.03 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.90 | 0.74 |
| 100 | 0.74 | 0.56 |
| 150 | 0.58 | 0.42 |
| 200 | 0.42 | 0.31 |
| 250 | 0.27 | 0.22 |
| 300 | 0.15 | 0.14 |
| 350 | 0.04 | 0.09 |
| 400 | -0.05 | 0.04 |
| 450 | -0.12 | 0.01 |

## Final region sizes (% of surface, largest first)

- seed 1: 19.9, 1.9, 0.8, 0.2, 0.0
- seed 2: 18.9, 0.1, 0.1, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0
- seed 3: 24.7, 0.8, 0.1, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0
