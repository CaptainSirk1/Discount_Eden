# Tectonics batch: sweep_strengthSolveTolerance_lo

- Date: 2026-11-28 21:19
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 25.6 ± 2.2 (24.1..27.1) | 26.8 ± 6.2 (22.4..31.2) | 27.7 ± 5.9 (23.5..31.8) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.1 ± 0.1 (0.0..0.1) | 0.2 ± 0.1 (0.2..0.3) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 1.0 ± 0.0 (1.0..1.0) | 2.0 ± 1.4 (1.0..3.0) |
| fragments | 6.5 ± 4.9 (3.0..10.0) | 10.0 ± 11.3 (2.0..18.0) | 2.0 ± 2.8 (0.0..4.0) |
| largest region % of surface | 23.2 ± 3.9 (20.5..26.0) | 25.0 ± 4.2 (22.0..28.0) | 24.7 ± 1.8 (23.4..26.0) |
| largest share of continental % | 90 ± 8 (85..96) | 94 ± 6 (90..98) | 91 ± 13 (82..100) |
| aggregation | 0.61 ± 0.03 (0.59..0.63) | 0.56 ± 0.23 (0.40..0.72) | 0.63 ± 0.17 (0.52..0.75) |
| continental thickness km | 45.0 ± 4.6 (41.8..48.2) | 47.0 ± 6.2 (42.6..51.4) | 46.9 ± 5.7 (42.9..51.0) |
| oceanic thickness km | 8.9 ± 0.3 (8.7..9.1) | 7.3 ± 1.7 (6.1..8.6) | 6.5 ± 1.5 (5.4..7.5) |
| elevation contrast km | 6.52 ± 0.77 (5.98..7.06) | 7.24 ± 1.46 (6.21..8.27) | 7.39 ± 1.07 (6.63..8.15) |
| continental age Myr | 475 ± 5 (471..479) | 876 ± 20 (862..890) | 1277 ± 9 (1271..1283) |
| oceanic age Myr | 244 ± 16 (233..256) | 323 ± 36 (298..348) | 349 ± 3 (347..352) |
| continental speed / velRef | 1.25 ± 0.78 (0.70..1.81) | 0.70 ± 0.63 (0.26..1.15) | 0.57 ± 0.04 (0.55..0.60) |
| |ledger residual| | 3.3E-009 ± 3.3E-009 (9.9E-010..5.7E-009) | 1.3E-008 ± 1.4E-008 (2.6E-009..2.3E-008) | 2.1E-008 ± 1.0E-008 (1.4E-008..2.9E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.006 ± 0.001 (0.005..0.006) | 0.008 ± 0.001 (0.007..0.008) | 0.007 ± 0.000 (0.007..0.007) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.94 | -0.08 | 0.74 | 0.30 | -0.16 | 0.50 | 0.61 | 1.7 | 7.9 | ok | 41 | 36 |
| 2 | 3.52 | -0.04 | 0.74 | 0.36 | -0.13 | 0.71 | 0.75 | 1.0 | 3.9 | ok | 42 | 36 |
| **mean** | 3.23 | -0.06 | 0.74 | 0.33 | -0.15 | 0.60 | 0.68 | 1.3 | 5.9 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.12 (450 Myr) | – |
| 2 | 0.10 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.90 | 0.76 |
| 100 | 0.74 | 0.57 |
| 150 | 0.59 | 0.44 |
| 200 | 0.46 | 0.34 |
| 250 | 0.33 | 0.25 |
| 300 | 0.21 | 0.17 |
| 350 | 0.11 | 0.09 |
| 400 | 0.02 | 0.04 |
| 450 | -0.07 | -0.01 |

## Final region sizes (% of surface, largest first)

- seed 1: 26.0, 3.6, 1.0, 0.5, 0.1, 0.0, 0.0
- seed 2: 23.4
