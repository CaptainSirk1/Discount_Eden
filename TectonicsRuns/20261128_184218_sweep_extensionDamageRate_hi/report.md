# Tectonics batch: sweep_extensionDamageRate_hi

- Date: 2026-11-28 18:43
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 26.3 ± 2.0 (24.9..27.8) | 31.7 ± 3.7 (29.1..34.3) | 32.8 ± 3.4 (30.4..35.1) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.1) | 0.1 ± 0.0 (0.0..0.1) |
| continents | 2.5 ± 0.7 (2.0..3.0) | 3.5 ± 0.7 (3.0..4.0) | 2.0 ± 0.0 (2.0..2.0) |
| fragments | 3.0 ± 2.8 (1.0..5.0) | 8.0 ± 1.4 (7.0..9.0) | 1.0 ± 1.4 (0.0..2.0) |
| largest region % of surface | 16.8 ± 9.1 (10.3..23.2) | 17.8 ± 3.8 (15.1..20.4) | 28.6 ± 6.0 (24.4..32.9) |
| largest share of continental % | 63 ± 30 (41..84) | 56 ± 5 (52..60) | 87 ± 10 (80..94) |
| aggregation | 0.59 ± 0.03 (0.57..0.61) | 0.25 ± 0.08 (0.19..0.31) | 0.55 ± 0.01 (0.54..0.56) |
| continental thickness km | 44.3 ± 4.8 (40.9..47.8) | 38.9 ± 1.3 (37.9..39.8) | 39.4 ± 3.1 (37.2..41.6) |
| oceanic thickness km | 8.7 ± 0.3 (8.5..8.9) | 8.0 ± 0.7 (7.4..8.5) | 6.2 ± 0.2 (6.1..6.4) |
| elevation contrast km | 6.59 ± 0.51 (6.23..6.95) | 6.05 ± 0.17 (5.93..6.17) | 6.64 ± 0.47 (6.31..6.98) |
| continental age Myr | 475 ± 4 (472..478) | 880 ± 9 (873..886) | 1280 ± 8 (1274..1285) |
| oceanic age Myr | 274 ± 48 (240..308) | 315 ± 83 (256..374) | 380 ± 70 (331..430) |
| continental speed / velRef | 0.90 ± 0.14 (0.80..0.99) | 0.64 ± 0.37 (0.37..0.90) | 0.38 ± 0.09 (0.32..0.44) |
| |ledger residual| | 6.9E-009 ± 3.1E-009 (4.7E-009..9.2E-009) | 1.4E-008 ± 2.6E-009 (1.2E-008..1.6E-008) | 1.4E-008 ± 6.7E-009 (9.3E-009..1.9E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.005 ± 0.001 (0.005..0.006) | 0.007 ± 0.002 (0.006..0.008) | 0.007 ± 0.001 (0.006..0.008) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.92 | -0.16 | 0.71 | 0.13 | -0.31 | 0.45 | 0.59 | 2.8 | 4.9 | ok | 42 | 36 |
| 2 | 2.78 | 0.31 | 0.67 | 0.20 | -0.05 | 0.34 | 0.59 | 2.7 | 4.3 | ok | 42 | 36 |
| **mean** | 2.85 | 0.07 | 0.69 | 0.17 | -0.18 | 0.40 | 0.59 | 2.7 | 4.6 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.01 (450 Myr) | – |
| 2 | -0.29 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.88 | 0.75 |
| 100 | 0.69 | 0.52 |
| 150 | 0.50 | 0.36 |
| 200 | 0.32 | 0.23 |
| 250 | 0.17 | 0.12 |
| 300 | 0.04 | 0.02 |
| 350 | -0.05 | -0.05 |
| 400 | -0.11 | -0.11 |
| 450 | -0.16 | -0.15 |

## Final region sizes (% of surface, largest first)

- seed 1: 32.9, 2.1
- seed 2: 24.4, 4.7, 0.8, 0.4
