# Tectonics batch: sweep_convectionRadiusScale_hi

- Date: 2026-11-28 19:44
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 24.4 ± 2.5 (22.7..26.1) | 20.3 ± 3.2 (18.1..22.6) | 24.0 ± 2.9 (22.0..26.1) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.1) | 0.0 ± 0.0 (0.0..0.0) |
| continents | 2.5 ± 0.7 (2.0..3.0) | 1.0 ± 0.0 (1.0..1.0) | 1.5 ± 0.7 (1.0..2.0) |
| fragments | 16.0 ± 8.5 (10.0..22.0) | 1.0 ± 1.4 (0.0..2.0) | 3.5 ± 2.1 (2.0..5.0) |
| largest region % of surface | 17.4 ± 7.6 (12.0..22.8) | 20.0 ± 3.6 (17.5..22.6) | 22.2 ± 1.1 (21.5..23.0) |
| largest share of continental % | 70 ± 24 (53..87) | 98 ± 2 (97..100) | 93 ± 7 (88..98) |
| aggregation | 0.55 ± 0.06 (0.51..0.59) | 0.77 ± 0.02 (0.76..0.79) | 0.69 ± 0.06 (0.65..0.73) |
| continental thickness km | 36.6 ± 1.5 (35.5..37.7) | 55.3 ± 1.0 (54.6..56.0) | 45.2 ± 2.3 (43.6..46.9) |
| oceanic thickness km | 10.8 ± 0.3 (10.6..11.0) | 6.1 ± 0.7 (5.6..6.6) | 7.8 ± 0.0 (7.7..7.8) |
| elevation contrast km | 4.91 ± 0.13 (4.82..5.00) | 8.46 ± 0.37 (8.20..8.72) | 6.78 ± 0.32 (6.55..7.00) |
| continental age Myr | 474 ± 7 (469..479) | 862 ± 30 (840..883) | 1317 ± 21 (1302..1332) |
| oceanic age Myr | 253 ± 18 (240..266) | 225 ± 109 (148..301) | 269 ± 42 (239..299) |
| continental speed / velRef | 1.71 ± 0.23 (1.55..1.87) | 0.60 ± 0.01 (0.59..0.61) | 1.01 ± 0.03 (1.00..1.03) |
| |ledger residual| | 7.8E-009 ± 6.9E-009 (2.9E-009..1.3E-008) | 1.6E-008 ± 3.8E-009 (1.4E-008..1.9E-008) | 1.4E-008 ± 1.3E-008 (4.6E-009..2.3E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.006 ± 0.000 (0.006..0.006) | 0.009 ± 0.002 (0.008..0.011) | 0.007 ± 0.000 (0.006..0.007) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.97 | 0.27 | 0.79 | 0.51 | 0.21 | 0.71 | 0.76 | 1.3 | 1.4 | ok | 41 | 36 |
| 2 | 3.41 | 0.27 | 0.80 | 0.56 | 0.19 | 0.73 | 0.79 | 1.2 | 5.4 | ok | 40 | 37 |
| **mean** | 3.19 | 0.27 | 0.79 | 0.54 | 0.20 | 0.72 | 0.78 | 1.3 | 3.4 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | 0.05 (450 Myr) | – |
| 2 | 0.00 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.90 | 0.73 |
| 100 | 0.79 | 0.55 |
| 150 | 0.70 | 0.42 |
| 200 | 0.61 | 0.31 |
| 250 | 0.54 | 0.23 |
| 300 | 0.46 | 0.17 |
| 350 | 0.39 | 0.12 |
| 400 | 0.33 | 0.07 |
| 450 | 0.26 | 0.03 |

## Final region sizes (% of surface, largest first)

- seed 1: 23.0, 2.6, 0.1, 0.1, 0.1, 0.0, 0.0
- seed 2: 21.5, 0.2, 0.1
