# Tectonics batch: sweep_convectionLifetimeVariance_hi

- Date: 2026-11-28 21:42
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 27.0 ± 0.6 (26.6..27.5) | 26.6 ± 2.2 (25.1..28.2) | 28.4 ± 0.7 (27.9..28.9) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.4 ± 0.4 (0.2..0.7) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 1.0 ± 0.0 (1.0..1.0) | 2.0 ± 1.4 (1.0..3.0) |
| fragments | 9.0 ± 2.8 (7.0..11.0) | 3.5 ± 0.7 (3.0..4.0) | 3.0 ± 2.8 (1.0..5.0) |
| largest region % of surface | 24.5 ± 1.0 (23.8..25.2) | 25.7 ± 2.5 (23.9..27.5) | 19.2 ± 12.1 (10.7..27.7) |
| largest share of continental % | 91 ± 2 (89..92) | 96 ± 2 (95..98) | 68 ± 44 (37..99) |
| aggregation | 0.51 ± 0.01 (0.51..0.52) | 0.67 ± 0.03 (0.65..0.69) | 0.46 ± 0.32 (0.23..0.68) |
| continental thickness km | 41.9 ± 7.4 (36.7..47.1) | 44.1 ± 1.6 (43.0..45.3) | 41.5 ± 3.5 (39.1..44.0) |
| oceanic thickness km | 9.3 ± 0.7 (8.8..9.8) | 6.2 ± 0.5 (5.8..6.5) | 6.5 ± 0.7 (6.0..7.0) |
| elevation contrast km | 5.98 ± 0.84 (5.38..6.58) | 7.23 ± 0.03 (7.21..7.26) | 6.79 ± 0.64 (6.34..7.25) |
| continental age Myr | 479 ± 1 (478..480) | 879 ± 49 (845..914) | 1290 ± 34 (1266..1314) |
| oceanic age Myr | 244 ± 52 (207..281) | 326 ± 74 (274..378) | 359 ± 115 (278..440) |
| continental speed / velRef | 1.43 ± 0.13 (1.34..1.53) | 0.54 ± 0.23 (0.37..0.70) | 0.67 ± 0.01 (0.66..0.67) |
| |ledger residual| | 2.2E-009 ± 1.2E-009 (1.3E-009..3.0E-009) | 1.2E-008 ± 1.2E-010 (1.2E-008..1.3E-008) | 1.3E-008 ± 3.5E-009 (1.0E-008..1.5E-008) |
| live convection cells | 12.0 ± 0.0 (12.0..12.0) | 10.5 ± 0.7 (10.0..11.0) | 11.5 ± 0.7 (11.0..12.0) |
| cell temp jitter / step | 0.006 ± 0.000 (0.005..0.006) | 0.007 ± 0.001 (0.007..0.008) | 0.004 ± 0.001 (0.003..0.005) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 19 ± 1 (18..20) | 29 ± 1 (28..30) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.60 | 0.15 | 0.80 | 0.50 | 0.08 | 0.56 | 0.70 | 1.6 | 5.8 | ok | 42 | 36 |
| 2 | 2.82 | 0.23 | 0.71 | 0.45 | 0.13 | 0.58 | 0.68 | 1.4 | 4.4 | ok | 40 | 37 |
| **mean** | 2.71 | 0.19 | 0.75 | 0.47 | 0.11 | 0.57 | 0.69 | 1.5 | 5.1 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.22 (450 Myr) | – |
| 2 | -0.24 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.89 | 0.73 |
| 100 | 0.75 | 0.52 |
| 150 | 0.64 | 0.35 |
| 200 | 0.56 | 0.22 |
| 250 | 0.47 | 0.11 |
| 300 | 0.39 | 0.01 |
| 350 | 0.32 | -0.09 |
| 400 | 0.24 | -0.17 |
| 450 | 0.17 | -0.23 |

## Final region sizes (% of surface, largest first)

- seed 1: 10.7, 10.5, 5.9, 0.8, 0.4, 0.1, 0.1, 0.0
- seed 2: 27.7, 0.1
