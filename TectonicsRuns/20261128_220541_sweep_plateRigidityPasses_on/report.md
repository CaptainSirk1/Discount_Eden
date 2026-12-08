# Tectonics batch: sweep_plateRigidityPasses_on

- Date: 2026-11-28 22:07
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 28.1 ± 3.7 (25.5..30.7) | 32.4 ± 3.8 (29.7..35.1) | 30.8 ± 3.4 (28.4..33.2) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.1) |
| continents | 1.5 ± 0.7 (1.0..2.0) | 1.5 ± 0.7 (1.0..2.0) | 1.5 ± 0.7 (1.0..2.0) |
| fragments | 2.0 ± 2.8 (0.0..4.0) | 4.0 ± 2.8 (2.0..6.0) | 2.5 ± 2.1 (1.0..4.0) |
| largest region % of surface | 24.6 ± 0.0 (24.6..24.6) | 27.2 ± 2.2 (25.7..28.8) | 28.3 ± 4.9 (24.8..31.8) |
| largest share of continental % | 88 ± 12 (80..97) | 85 ± 17 (73..97) | 91 ± 6 (87..96) |
| aggregation | 0.54 ± 0.10 (0.47..0.61) | 0.42 ± 0.28 (0.22..0.62) | 0.42 ± 0.18 (0.29..0.55) |
| continental thickness km | 40.7 ± 3.5 (38.3..43.1) | 39.4 ± 0.8 (38.9..40.0) | 41.3 ± 0.9 (40.6..41.9) |
| oceanic thickness km | 8.8 ± 1.0 (8.1..9.5) | 6.8 ± 0.9 (6.2..7.5) | 7.2 ± 0.7 (6.8..7.7) |
| elevation contrast km | 6.16 ± 0.50 (5.81..6.51) | 6.43 ± 0.50 (6.08..6.79) | 6.67 ± 0.25 (6.49..6.85) |
| continental age Myr | 479 ± 1 (479..480) | 902 ± 55 (863..941) | 1310 ± 61 (1268..1353) |
| oceanic age Myr | 300 ± 41 (272..329) | 343 ± 97 (275..412) | 268 ± 50 (232..303) |
| continental speed / velRef | 0.80 ± 0.53 (0.43..1.17) | 0.66 ± 0.41 (0.37..0.95) | 0.40 ± 0.15 (0.30..0.51) |
| |ledger residual| | 6.1E-009 ± 2.2E-009 (4.6E-009..7.6E-009) | 6.6E-009 ± 8.5E-009 (5.9E-010..1.3E-008) | 4.7E-009 ± 3.0E-009 (2.6E-009..6.9E-009) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.006 ± 0.000 (0.006..0.006) | 0.008 ± 0.001 (0.007..0.009) | 0.007 ± 0.001 (0.006..0.008) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.54 | 0.06 | 0.73 | 0.27 | -0.07 | 0.32 | 0.49 | 2.1 | 3.8 | ok | 41 | 36 |
| 2 | 3.15 | 0.28 | 0.60 | 0.18 | -0.13 | 0.48 | 0.62 | 2.2 | 4.3 | ok | 40 | 37 |
| **mean** | 2.85 | 0.17 | 0.66 | 0.23 | -0.10 | 0.40 | 0.55 | 2.2 | 4.0 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.34 (450 Myr) | – |
| 2 | -0.19 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.86 | 0.70 |
| 100 | 0.66 | 0.47 |
| 150 | 0.49 | 0.30 |
| 200 | 0.35 | 0.16 |
| 250 | 0.23 | 0.04 |
| 300 | 0.12 | -0.07 |
| 350 | 0.04 | -0.16 |
| 400 | -0.02 | -0.22 |
| 450 | -0.07 | -0.27 |

## Final region sizes (% of surface, largest first)

- seed 1: 31.8, 0.5, 0.3, 0.1, 0.0
- seed 2: 24.8, 3.1, 0.0
