# Tectonics batch: sweep_minimumCrustKm_lo

- Date: 2026-11-28 19:01
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 25.4 ± 2.0 (24.0..26.8) | 25.8 ± 6.6 (21.2..30.5) | 26.6 ± 4.4 (23.5..29.8) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 1.5 ± 0.7 (1.0..2.0) | 1.5 ± 0.7 (1.0..2.0) |
| fragments | 6.5 ± 4.9 (3.0..10.0) | 6.0 ± 2.8 (4.0..8.0) | 2.0 ± 2.8 (0.0..4.0) |
| largest region % of surface | 23.2 ± 3.7 (20.6..25.8) | 23.4 ± 4.2 (20.4..26.4) | 24.9 ± 3.8 (22.2..27.6) |
| largest share of continental % | 91 ± 8 (86..96) | 92 ± 7 (86..97) | 94 ± 1 (93..95) |
| aggregation | 0.61 ± 0.02 (0.59..0.63) | 0.63 ± 0.15 (0.53..0.74) | 0.60 ± 0.04 (0.57..0.63) |
| continental thickness km | 45.1 ± 4.8 (41.7..48.5) | 48.8 ± 5.9 (44.6..53.0) | 47.7 ± 1.1 (46.9..48.5) |
| oceanic thickness km | 8.9 ± 0.4 (8.6..9.1) | 6.7 ± 1.4 (5.7..7.7) | 6.3 ± 0.3 (6.1..6.5) |
| elevation contrast km | 6.53 ± 0.78 (5.98..7.08) | 7.60 ± 1.31 (6.67..8.52) | 7.57 ± 0.16 (7.45..7.68) |
| continental age Myr | 475 ± 6 (471..480) | 872 ± 16 (861..883) | 1281 ± 65 (1235..1326) |
| oceanic age Myr | 249 ± 14 (239..259) | 339 ± 32 (317..362) | 298 ± 111 (219..377) |
| continental speed / velRef | 1.27 ± 0.75 (0.74..1.80) | 0.75 ± 0.80 (0.19..1.31) | 0.67 ± 0.00 (0.67..0.67) |
| |ledger residual| | 1.7E-008 ± 6.8E-009 (1.2E-008..2.2E-008) | 1.7E-008 ± 1.2E-008 (8.4E-009..2.5E-008) | 1.6E-008 ± 7.7E-009 (1.1E-008..2.2E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.006 ± 0.001 (0.005..0.006) | 0.007 ± 0.000 (0.007..0.007) | 0.008 ± 0.001 (0.007..0.009) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.98 | -0.12 | 0.75 | 0.27 | -0.20 | 0.57 | 0.62 | 1.9 | 5.0 | ok | 41 | 36 |
| 2 | 3.91 | 0.11 | 0.62 | 0.27 | -0.01 | 0.63 | 0.74 | 1.3 | 5.9 | ok | 40 | 37 |
| **mean** | 3.45 | -0.01 | 0.68 | 0.27 | -0.11 | 0.60 | 0.68 | 1.6 | 5.5 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | 0.00 (450 Myr) | – |
| 2 | -0.14 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.87 | 0.73 |
| 100 | 0.68 | 0.55 |
| 150 | 0.52 | 0.41 |
| 200 | 0.39 | 0.28 |
| 250 | 0.27 | 0.18 |
| 300 | 0.18 | 0.10 |
| 350 | 0.09 | 0.02 |
| 400 | 0.02 | -0.03 |
| 450 | -0.05 | -0.07 |

## Final region sizes (% of surface, largest first)

- seed 1: 27.6, 2.0
- seed 2: 22.2, 0.4, 0.2, 0.2, 0.1
