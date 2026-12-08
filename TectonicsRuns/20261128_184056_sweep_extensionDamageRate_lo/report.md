# Tectonics batch: sweep_extensionDamageRate_lo

- Date: 2026-11-28 18:42
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 26.4 ± 2.2 (24.9..28.0) | 29.1 ± 0.1 (29.0..29.2) | 30.0 ± 0.2 (29.8..30.1) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.3 ± 0.2 (0.1..0.5) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 1.5 ± 0.7 (1.0..2.0) | 2.0 ± 0.0 (2.0..2.0) |
| fragments | 4.5 ± 0.7 (4.0..5.0) | 9.0 ± 8.5 (3.0..15.0) | 6.0 ± 0.0 (6.0..6.0) |
| largest region % of surface | 25.3 ± 2.5 (23.5..27.1) | 26.2 ± 3.4 (23.8..28.6) | 26.2 ± 1.4 (25.2..27.2) |
| largest share of continental % | 96 ± 2 (95..97) | 90 ± 11 (82..98) | 87 ± 5 (84..91) |
| aggregation | 0.63 ± 0.04 (0.60..0.66) | 0.59 ± 0.08 (0.54..0.65) | 0.44 ± 0.16 (0.33..0.56) |
| continental thickness km | 44.0 ± 4.7 (40.6..47.3) | 42.7 ± 3.0 (40.6..44.9) | 42.4 ± 4.6 (39.1..45.6) |
| oceanic thickness km | 8.7 ± 0.3 (8.5..9.0) | 7.5 ± 1.5 (6.4..8.6) | 7.5 ± 0.4 (7.2..7.8) |
| elevation contrast km | 6.59 ± 0.56 (6.20..6.98) | 6.58 ± 0.05 (6.55..6.62) | 6.50 ± 0.62 (6.05..6.94) |
| continental age Myr | 480 ± 1 (479..481) | 884 ± 35 (860..909) | 1273 ± 7 (1268..1278) |
| oceanic age Myr | 292 ± 52 (256..329) | 316 ± 103 (243..389) | 271 ± 45 (240..303) |
| continental speed / velRef | 0.92 ± 0.21 (0.77..1.07) | 0.95 ± 0.27 (0.76..1.15) | 0.90 ± 0.17 (0.78..1.02) |
| |ledger residual| | 9.3E-009 ± 3.6E-009 (6.8E-009..1.2E-008) | 4.8E-009 ± 1.7E-009 (3.5E-009..6.0E-009) | 1.1E-008 ± 1.5E-008 (4.5E-010..2.2E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.005 ± 0.000 (0.005..0.005) | 0.007 ± 0.000 (0.007..0.007) | 0.007 ± 0.001 (0.007..0.008) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 3.08 | -0.17 | 0.73 | 0.25 | -0.25 | 0.55 | 0.64 | 1.5 | 8.4 | ok | 42 | 36 |
| 2 | 3.50 | -0.10 | 0.57 | 0.11 | -0.18 | 0.51 | 0.66 | 1.9 | 6.1 | ok | 40 | 37 |
| **mean** | 3.29 | -0.13 | 0.65 | 0.18 | -0.21 | 0.53 | 0.65 | 1.7 | 7.3 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.02 (450 Myr) | – |
| 2 | -0.14 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.85 | 0.79 |
| 100 | 0.65 | 0.64 |
| 150 | 0.47 | 0.49 |
| 200 | 0.31 | 0.37 |
| 250 | 0.18 | 0.26 |
| 300 | 0.07 | 0.15 |
| 350 | -0.03 | 0.06 |
| 400 | -0.11 | -0.02 |
| 450 | -0.17 | -0.08 |

## Final region sizes (% of surface, largest first)

- seed 1: 27.2, 1.3, 0.4, 0.2, 0.1, 0.1, 0.1, 0.1
- seed 2: 25.2, 3.1, 0.4, 0.2, 0.1, 0.1, 0.1, 0.0
