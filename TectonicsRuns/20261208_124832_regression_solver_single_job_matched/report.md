# Tectonics batch: regression_solver_single_job_matched

- Date: 2026-12-08 12:49
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1000 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr |
|---|---|---|
| continental area % | 25.5 ± 2.2 (24.0..27.1) | 26.4 ± 6.6 (21.7..31.0) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.1 ± 0.1 (0.0..0.2) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 1.5 ± 0.7 (1.0..2.0) |
| fragments | 6.0 ± 7.1 (1.0..11.0) | 7.0 ± 7.1 (2.0..12.0) |
| largest region % of surface | 23.2 ± 4.3 (20.2..26.2) | 23.9 ± 3.9 (21.1..26.7) |
| largest share of continental % | 90 ± 9 (84..97) | 92 ± 8 (86..97) |
| aggregation | 0.61 ± 0.02 (0.59..0.62) | 0.56 ± 0.21 (0.41..0.71) |
| continental thickness km | 45.0 ± 4.4 (41.9..48.0) | 47.7 ± 6.5 (43.1..52.3) |
| oceanic thickness km | 8.9 ± 0.3 (8.7..9.2) | 7.1 ± 1.9 (5.8..8.5) |
| elevation contrast km | 6.50 ± 0.71 (6.00..7.00) | 7.36 ± 1.49 (6.30..8.41) |
| continental age Myr | 475 ± 5 (472..478) | 885 ± 12 (876..894) |
| oceanic age Myr | 246 ± 13 (237..256) | 316 ± 17 (304..328) |
| continental speed / velRef | 1.29 ± 0.73 (0.77..1.81) | 0.70 ± 0.58 (0.29..1.11) |
| |ledger residual| | 1.6E-008 ± 1.9E-008 (2.2E-009..2.9E-008) | 1.1E-008 ± 1.5E-008 (7.0E-010..2.1E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 10.5 ± 0.7 (10.0..11.0) |
| cell temp jitter / step | 0.006 ± 0.001 (0.005..0.006) | 0.009 ± 0.001 (0.008..0.010) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) |

## History (after 300 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.70 | -0.08 | 0.71 | 0.30 | 0.54 | 0.62 | 1.3 | 5.8 | ok | 34 | 29 |
| 2 | 3.35 | -0.24 | 0.62 | 0.09 | 0.67 | 0.78 | 1.0 | 5.1 | ok | 30 | 33 |
| **mean** | 3.02 | -0.16 | 0.67 | 0.19 | 0.61 | 0.70 | 1.1 | 5.4 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | 0.10 (300 Myr) | – |
| 2 | 0.05 (300 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.86 | 0.74 |
| 100 | 0.67 | 0.61 |
| 150 | 0.47 | 0.46 |
| 200 | 0.32 | 0.31 |
| 250 | 0.19 | 0.17 |
| 300 | 0.09 | 0.07 |

## Final region sizes (% of surface, largest first)

- seed 1: 26.7, 1.8, 0.5, 0.4, 0.1, 0.1, 0.1, 0.1, 0.1, 0.0, 0.0, 0.0, … (14 regions)
- seed 2: 21.1, 0.2, 0.1
