# Tectonics batch: sweep_extensionYield_hi

- Date: 2026-11-28 18:40
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 29.9 ± 3.2 (27.6..32.2) | 33.1 ± 4.0 (30.2..35.9) | 33.0 ± 1.9 (31.6..34.3) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.2 ± 0.2 (0.0..0.3) |
| continents | 1.5 ± 0.7 (1.0..2.0) | 2.0 ± 1.4 (1.0..3.0) | 1.5 ± 0.7 (1.0..2.0) |
| fragments | 2.5 ± 3.5 (0.0..5.0) | 5.5 ± 4.9 (2.0..9.0) | 2.0 ± 1.4 (1.0..3.0) |
| largest region % of surface | 27.8 ± 1.9 (26.4..29.2) | 25.9 ± 5.4 (22.1..29.7) | 27.6 ± 5.4 (23.8..31.4) |
| largest share of continental % | 93 ± 4 (91..96) | 80 ± 26 (61..98) | 84 ± 21 (69..99) |
| aggregation | 0.55 ± 0.07 (0.51..0.60) | 0.48 ± 0.22 (0.33..0.63) | 0.45 ± 0.25 (0.27..0.62) |
| continental thickness km | 39.8 ± 1.8 (38.5..41.0) | 39.1 ± 2.2 (37.6..40.6) | 39.6 ± 1.7 (38.4..40.8) |
| oceanic thickness km | 9.1 ± 0.6 (8.7..9.5) | 7.5 ± 1.9 (6.2..8.8) | 6.9 ± 0.7 (6.4..7.4) |
| elevation contrast km | 5.99 ± 0.43 (5.69..6.29) | 6.14 ± 0.91 (5.50..6.79) | 6.53 ± 0.24 (6.36..6.70) |
| continental age Myr | 481 ± 2 (479..483) | 895 ± 60 (852..937) | 1315 ± 6 (1311..1319) |
| oceanic age Myr | 280 ± 2 (279..281) | 271 ± 6 (267..275) | 310 ± 15 (299..321) |
| continental speed / velRef | 0.88 ± 0.59 (0.47..1.30) | 0.52 ± 0.02 (0.50..0.54) | 0.31 ± 0.10 (0.24..0.38) |
| |ledger residual| | 4.9E-009 ± 6.3E-009 (4.2E-010..9.3E-009) | 8.6E-009 ± 3.1E-009 (6.4E-009..1.1E-008) | 9.9E-009 ± 9.2E-009 (3.4E-009..1.6E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.005 ± 0.000 (0.005..0.005) | 0.007 ± 0.000 (0.007..0.007) | 0.008 ± 0.000 (0.008..0.008) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.36 | 0.15 | 0.83 | 0.47 | 0.08 | 0.33 | 0.50 | 2.3 | 5.5 | ok | 42 | 36 |
| 2 | 2.77 | 0.24 | 0.71 | 0.46 | 0.19 | 0.55 | 0.63 | 1.6 | 4.5 | ok | 40 | 37 |
| **mean** | 2.56 | 0.20 | 0.77 | 0.47 | 0.14 | 0.44 | 0.57 | 2.0 | 5.0 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | 0.14 (450 Myr) | – |
| 2 | -0.08 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.91 | 0.74 |
| 100 | 0.77 | 0.56 |
| 150 | 0.65 | 0.43 |
| 200 | 0.56 | 0.34 |
| 250 | 0.47 | 0.25 |
| 300 | 0.38 | 0.18 |
| 350 | 0.31 | 0.13 |
| 400 | 0.24 | 0.07 |
| 450 | 0.18 | 0.03 |

## Final region sizes (% of surface, largest first)

- seed 1: 23.8, 10.0, 0.2, 0.1, 0.1
- seed 2: 31.4, 0.1
