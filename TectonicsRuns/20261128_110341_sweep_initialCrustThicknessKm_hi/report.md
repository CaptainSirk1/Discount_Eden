# Tectonics batch: sweep_initialCrustThicknessKm_hi

- Date: 2026-11-28 11:05
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 60.3 ± 12.1 (51.7..68.9) | 57.3 ± 13.1 (48.0..66.5) | 56.5 ± 11.0 (48.8..64.3) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 1.5 ± 0.7 (1.0..2.0) | 1.0 ± 0.0 (1.0..1.0) |
| fragments | 11.5 ± 3.5 (9.0..14.0) | 3.0 ± 2.8 (1.0..5.0) | 5.5 ± 3.5 (3.0..8.0) |
| largest region % of surface | 56.8 ± 13.6 (47.1..66.4) | 53.3 ± 17.9 (40.7..66.0) | 55.3 ± 11.0 (47.5..63.0) |
| largest share of continental % | 94 ± 4 (91..96) | 92 ± 10 (85..99) | 98 ± 0 (97..98) |
| aggregation | 0.22 ± 0.13 (0.12..0.31) | 0.24 ± 0.02 (0.23..0.26) | 0.22 ± 0.20 (0.08..0.36) |
| continental thickness km | 45.3 ± 3.3 (43.0..47.7) | 47.6 ± 0.7 (47.1..48.1) | 46.0 ± 0.7 (45.5..46.5) |
| oceanic thickness km | 9.8 ± 0.4 (9.6..10.1) | 8.3 ± 0.3 (8.1..8.5) | 8.6 ± 1.9 (7.3..9.9) |
| elevation contrast km | 6.33 ± 0.37 (6.07..6.59) | 6.80 ± 0.10 (6.73..6.87) | 6.70 ± 0.47 (6.37..7.04) |
| continental age Myr | 475 ± 9 (469..482) | 902 ± 27 (883..921) | 1286 ± 25 (1268..1303) |
| oceanic age Myr | 224 ± 55 (184..263) | 186 ± 51 (150..221) | 294 ± 21 (280..309) |
| continental speed / velRef | 0.57 ± 0.46 (0.24..0.89) | 0.48 ± 0.10 (0.40..0.55) | 0.42 ± 0.21 (0.27..0.57) |
| |ledger residual| | 7.1E-009 ± 1.9E-009 (5.8E-009..8.5E-009) | 1.2E-008 ± 5.7E-009 (7.7E-009..1.6E-008) | 8.1E-009 ± 8.4E-009 (2.2E-009..1.4E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.005 ± 0.001 (0.005..0.006) | 0.005 ± 0.002 (0.004..0.007) | 0.008 ± 0.000 (0.008..0.009) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 1.46 | 0.13 | 0.80 | 0.45 | 0.08 | 0.14 | 0.25 | 1.0 | 5.0 | ok | 40 | 38 |
| 2 | 1.86 | 0.41 | 0.78 | 0.43 | 0.16 | 0.28 | 0.36 | 1.7 | 3.6 | ok | 39 | 38 |
| **mean** | 1.66 | 0.27 | 0.79 | 0.44 | 0.12 | 0.21 | 0.31 | 1.4 | 4.3 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.36 (450 Myr) | – |
| 2 | -0.39 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.92 | 0.78 |
| 100 | 0.79 | 0.60 |
| 150 | 0.66 | 0.44 |
| 200 | 0.55 | 0.29 |
| 250 | 0.44 | 0.14 |
| 300 | 0.35 | 0.01 |
| 350 | 0.28 | -0.12 |
| 400 | 0.22 | -0.26 |
| 450 | 0.16 | -0.38 |

## Final region sizes (% of surface, largest first)

- seed 1: 63.0, 0.2, 0.2, 0.2, 0.1, 0.1, 0.1, 0.0, 0.0
- seed 2: 47.5, 0.7, 0.1, 0.0
