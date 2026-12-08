# Tectonics batch: sweep_ageSaturationMyr_hi

- Date: 2026-11-28 20:22
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 26.2 ± 1.3 (25.3..27.1) | 29.0 ± 3.7 (26.5..31.6) | 29.8 ± 1.6 (28.7..30.9) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| continents | 1.5 ± 0.7 (1.0..2.0) | 1.5 ± 0.7 (1.0..2.0) | 2.0 ± 0.0 (2.0..2.0) |
| fragments | 2.0 ± 0.0 (2.0..2.0) | 4.5 ± 0.7 (4.0..5.0) | 2.0 ± 2.8 (0.0..4.0) |
| largest region % of surface | 24.7 ± 2.7 (22.8..26.7) | 27.0 ± 2.0 (25.6..28.4) | 22.8 ± 8.6 (16.7..28.8) |
| largest share of continental % | 94 ± 6 (90..98) | 93 ± 5 (90..97) | 76 ± 25 (58..93) |
| aggregation | 0.61 ± 0.00 (0.61..0.62) | 0.56 ± 0.10 (0.48..0.63) | 0.47 ± 0.06 (0.43..0.51) |
| continental thickness km | 44.7 ± 6.8 (39.9..49.5) | 43.8 ± 1.3 (42.9..44.7) | 42.3 ± 4.6 (39.1..45.5) |
| oceanic thickness km | 8.2 ± 0.1 (8.1..8.3) | 6.8 ± 0.4 (6.5..7.1) | 6.9 ± 0.3 (6.7..7.1) |
| elevation contrast km | 6.75 ± 0.83 (6.16..7.33) | 6.89 ± 0.14 (6.79..6.99) | 6.68 ± 0.56 (6.29..7.08) |
| continental age Myr | 476 ± 2 (475..478) | 872 ± 27 (853..892) | 1270 ± 4 (1268..1273) |
| oceanic age Myr | 267 ± 22 (251..282) | 259 ± 7 (254..264) | 299 ± 5 (296..303) |
| continental speed / velRef | 0.92 ± 0.48 (0.58..1.26) | 0.80 ± 0.42 (0.50..1.10) | 0.88 ± 0.09 (0.82..0.94) |
| |ledger residual| | 7.0E-009 ± 2.8E-009 (5.0E-009..9.0E-009) | 9.5E-009 ± 5.2E-009 (5.8E-009..1.3E-008) | 7.8E-009 ± 5.2E-009 (4.2E-009..1.2E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.005 ± 0.001 (0.004..0.005) | 0.008 ± 0.001 (0.008..0.008) | 0.008 ± 0.001 (0.007..0.008) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.78 | 0.02 | 0.68 | 0.23 | -0.04 | 0.52 | 0.60 | 2.0 | 3.5 | ok | 41 | 37 |
| 2 | 3.39 | 0.07 | 0.64 | 0.25 | -0.01 | 0.55 | 0.64 | 1.4 | 5.8 | ok | 39 | 38 |
| **mean** | 3.08 | 0.05 | 0.66 | 0.24 | -0.02 | 0.53 | 0.62 | 1.7 | 4.6 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.24 (450 Myr) | – |
| 2 | -0.14 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.86 | 0.75 |
| 100 | 0.66 | 0.55 |
| 150 | 0.48 | 0.39 |
| 200 | 0.34 | 0.26 |
| 250 | 0.24 | 0.14 |
| 300 | 0.16 | 0.03 |
| 350 | 0.09 | -0.08 |
| 400 | 0.04 | -0.15 |
| 450 | 0.01 | -0.19 |

## Final region sizes (% of surface, largest first)

- seed 1: 28.8, 1.8
- seed 2: 16.7, 10.7, 0.7, 0.2, 0.1, 0.1
