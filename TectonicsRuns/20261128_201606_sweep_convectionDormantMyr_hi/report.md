# Tectonics batch: sweep_convectionDormantMyr_hi

- Date: 2026-11-28 20:17
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 28.1 ± 5.0 (24.6..31.7) | 31.3 ± 3.2 (29.0..33.6) | 31.2 ± 4.2 (28.2..34.2) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.2 ± 0.2 (0.1..0.4) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 3.0 ± 1.4 (2.0..4.0) | 2.0 ± 0.0 (2.0..2.0) |
| fragments | 1.5 ± 0.7 (1.0..2.0) | 1.0 ± 0.0 (1.0..1.0) | 2.5 ± 2.1 (1.0..4.0) |
| largest region % of surface | 27.4 ± 5.0 (23.9..31.0) | 23.9 ± 1.8 (22.6..25.1) | 28.8 ± 4.4 (25.7..31.9) |
| largest share of continental % | 97 ± 1 (97..98) | 77 ± 14 (67..87) | 92 ± 2 (91..93) |
| aggregation | 0.45 ± 0.33 (0.22..0.68) | 0.32 ± 0.01 (0.32..0.33) | 0.53 ± 0.05 (0.50..0.56) |
| continental thickness km | 40.8 ± 0.1 (40.7..40.9) | 38.8 ± 1.1 (38.0..39.6) | 40.5 ± 0.1 (40.5..40.6) |
| oceanic thickness km | 8.6 ± 0.1 (8.5..8.7) | 7.5 ± 0.4 (7.3..7.8) | 6.6 ± 0.7 (6.0..7.1) |
| elevation contrast km | 6.31 ± 0.12 (6.22..6.39) | 6.20 ± 0.01 (6.19..6.21) | 6.66 ± 0.18 (6.53..6.79) |
| continental age Myr | 480 ± 3 (478..482) | 897 ± 42 (868..927) | 1314 ± 52 (1277..1351) |
| oceanic age Myr | 327 ± 4 (324..330) | 357 ± 48 (323..392) | 317 ± 24 (300..334) |
| continental speed / velRef | 0.85 ± 0.13 (0.76..0.94) | 0.54 ± 0.33 (0.30..0.77) | 0.37 ± 0.07 (0.32..0.41) |
| |ledger residual| | 1.1E-008 ± 2.8E-009 (9.5E-009..1.3E-008) | 9.2E-009 ± 7.5E-009 (3.9E-009..1.5E-008) | 8.8E-009 ± 5.3E-009 (5.1E-009..1.3E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 10.0 ± 1.4 (9.0..11.0) | 9.5 ± 0.7 (9.0..10.0) |
| cell temp jitter / step | 0.006 ± 0.002 (0.005..0.007) | 0.007 ± 0.003 (0.005..0.009) | 0.007 ± 0.001 (0.007..0.008) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 18 ± 3 (16..20) | 26 ± 1 (25..26) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.35 | 0.22 | 0.76 | 0.35 | 0.05 | 0.38 | 0.50 | 2.7 | 4.2 | ok | 40 | 37 |
| 2 | 3.07 | 0.24 | 0.56 | 0.16 | 0.01 | 0.32 | 0.58 | 3.4 | 2.6 | ok | 40 | 38 |
| **mean** | 2.71 | 0.23 | 0.66 | 0.25 | 0.03 | 0.35 | 0.54 | 3.0 | 3.4 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.27 (450 Myr) | – |
| 2 | -0.14 (400 Myr) | -0.13 (450 Myr) |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.86 | 0.74 |
| 100 | 0.66 | 0.52 |
| 150 | 0.48 | 0.34 |
| 200 | 0.35 | 0.18 |
| 250 | 0.25 | 0.06 |
| 300 | 0.18 | -0.05 |
| 350 | 0.12 | -0.13 |
| 400 | 0.08 | -0.18 |
| 450 | 0.05 | -0.20 |

## Final region sizes (% of surface, largest first)

- seed 1: 31.9, 1.8, 0.2, 0.1, 0.0, 0.0
- seed 2: 25.7, 2.3, 0.1
