# Tectonics batch: sweep_continentThicknessKm_hi

- Date: 2026-11-28 12:49
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 5.2 ± 1.7 (4.0..6.4) | 6.0 ± 2.2 (4.5..7.5) | 4.5 ± 4.0 (1.7..7.3) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.6 ± 0.1 (0.6..0.7) | 1.3 ± 0.0 (1.3..1.4) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 1.0 ± 0.0 (1.0..1.0) | 0.5 ± 0.7 (0.0..1.0) |
| fragments | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 1.5 ± 2.1 (0.0..3.0) |
| largest region % of surface | 5.2 ± 1.7 (4.0..6.4) | 6.0 ± 2.2 (4.4..7.5) | 4.1 ± 4.5 (0.9..7.3) |
| largest share of continental % | 100 ± 0 (99..100) | 100 ± 0 (100..100) | 77 ± 32 (55..100) |
| aggregation | 0.94 ± 0.01 (0.93..0.94) | 0.93 ± 0.01 (0.92..0.94) | 0.78 ± 0.21 (0.63..0.92) |
| continental thickness km | 66.3 ± 2.2 (64.7..67.8) | 69.4 ± 0.2 (69.3..69.5) | 61.5 ± 6.5 (56.9..66.1) |
| oceanic thickness km | 10.6 ± 2.0 (9.2..12.1) | 7.5 ± 1.1 (6.7..8.2) | 7.8 ± 2.6 (5.9..9.6) |
| elevation contrast km | 9.06 ± 0.70 (8.57..9.55) | 9.97 ± 0.13 (9.88..10.06) | 8.76 ± 1.51 (7.70..9.83) |
| continental age Myr | 458 ± 11 (450..466) | 867 ± 30 (846..888) | 1342 ± 4 (1340..1345) |
| oceanic age Myr | 332 ± 34 (307..356) | 438 ± 132 (344..531) | 596 ± 1 (595..597) |
| continental speed / velRef | 0.78 ± 0.06 (0.74..0.82) | 0.32 ± 0.04 (0.29..0.35) | 0.48 ± 0.37 (0.23..0.74) |
| |ledger residual| | 9.5E-009 ± 1.1E-009 (8.7E-009..1.0E-008) | 7.3E-009 ± 9.8E-009 (4.2E-010..1.4E-008) | 5.9E-009 ± 1.9E-009 (4.6E-009..7.3E-009) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.006 ± 0.001 (0.005..0.006) | 0.008 ± 0.002 (0.007..0.009) | 0.007 ± 0.002 (0.006..0.008) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 4.09 | -0.01 | 0.74 | 0.31 | -0.02 | 0.86 | 0.95 | 0.9 | 1.2 | ok | 40 | 38 |
| 2 | 3.62 | 0.30 | 0.70 | 0.32 | 0.14 | 0.93 | 0.94 | 1.0 | 0.0 | ok | 39 | 38 |
| **mean** | 3.86 | 0.15 | 0.72 | 0.31 | 0.06 | 0.89 | 0.94 | 1.0 | 0.6 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.01 (450 Myr) | – |
| 2 | -0.19 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.89 | 0.77 |
| 100 | 0.72 | 0.53 |
| 150 | 0.56 | 0.36 |
| 200 | 0.42 | 0.21 |
| 250 | 0.31 | 0.09 |
| 300 | 0.23 | 0.00 |
| 350 | 0.16 | -0.05 |
| 400 | 0.11 | -0.09 |
| 450 | 0.08 | -0.10 |

## Final region sizes (% of surface, largest first)

- seed 1: 0.9, 0.6, 0.1
- seed 2: 7.3
