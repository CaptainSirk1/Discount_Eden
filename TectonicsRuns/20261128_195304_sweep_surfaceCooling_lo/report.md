# Tectonics batch: sweep_surfaceCooling_lo

- Date: 2026-11-28 19:54
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 26.4 ± 1.2 (25.5..27.3) | 29.5 ± 1.6 (28.4..30.6) | 28.2 ± 6.9 (23.3..33.0) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.4 ± 0.3 (0.2..0.6) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 1.0 ± 0.0 (1.0..1.0) | 1.0 ± 0.0 (1.0..1.0) |
| fragments | 2.5 ± 3.5 (0.0..5.0) | 3.5 ± 2.1 (2.0..5.0) | 1.5 ± 2.1 (0.0..3.0) |
| largest region % of surface | 25.3 ± 2.4 (23.6..27.0) | 28.2 ± 0.5 (27.9..28.6) | 27.6 ± 6.1 (23.3..31.9) |
| largest share of continental % | 96 ± 5 (92..99) | 96 ± 4 (93..98) | 98 ± 2 (96..100) |
| aggregation | 0.62 ± 0.04 (0.59..0.65) | 0.62 ± 0.07 (0.57..0.66) | 0.64 ± 0.13 (0.55..0.73) |
| continental thickness km | 44.1 ± 8.8 (37.9..50.3) | 42.9 ± 2.2 (41.4..44.5) | 46.1 ± 4.5 (43.0..49.3) |
| oceanic thickness km | 8.7 ± 1.1 (8.0..9.5) | 7.1 ± 1.2 (6.3..7.9) | 5.9 ± 0.4 (5.6..6.2) |
| elevation contrast km | 6.54 ± 1.20 (5.69..7.39) | 6.81 ± 0.07 (6.76..6.86) | 7.48 ± 0.56 (7.09..7.88) |
| continental age Myr | 478 ± 2 (476..479) | 880 ± 46 (848..912) | 1285 ± 25 (1267..1302) |
| oceanic age Myr | 265 ± 44 (234..297) | 333 ± 108 (257..410) | 332 ± 121 (247..418) |
| continental speed / velRef | 1.01 ± 0.22 (0.86..1.17) | 0.67 ± 0.43 (0.37..0.97) | 0.68 ± 0.39 (0.40..0.95) |
| |ledger residual| | 2.6E-009 ± 1.9E-010 (2.5E-009..2.7E-009) | 8.9E-009 ± 1.2E-008 (2.0E-010..1.8E-008) | 5.8E-009 ± 3.2E-009 (3.6E-009..8.0E-009) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.004 ± 0.000 (0.004..0.004) | 0.006 ± 0.001 (0.006..0.007) | 0.007 ± 0.001 (0.006..0.008) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.82 | -0.13 | 0.77 | 0.34 | -0.23 | 0.58 | 0.67 | 1.1 | 3.5 | ok | 41 | 36 |
| 2 | 3.10 | 0.19 | 0.67 | 0.33 | 0.03 | 0.61 | 0.73 | 1.6 | 3.5 | ok | 40 | 37 |
| **mean** | 2.96 | 0.03 | 0.72 | 0.34 | -0.10 | 0.59 | 0.70 | 1.4 | 3.5 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | 0.10 (450 Myr) | – |
| 2 | -0.09 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.88 | 0.80 |
| 100 | 0.72 | 0.62 |
| 150 | 0.58 | 0.49 |
| 200 | 0.45 | 0.38 |
| 250 | 0.34 | 0.28 |
| 300 | 0.23 | 0.20 |
| 350 | 0.12 | 0.13 |
| 400 | 0.04 | 0.06 |
| 450 | -0.04 | 0.01 |

## Final region sizes (% of surface, largest first)

- seed 1: 31.9, 0.8, 0.1, 0.0
- seed 2: 23.3
