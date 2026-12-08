# Tectonics batch: sweep_gravitySpreading_lo

- Date: 2026-11-28 18:06
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 25.2 ± 2.4 (23.5..26.9) | 26.4 ± 5.7 (22.3..30.4) | 27.1 ± 2.0 (25.7..28.6) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.1 ± 0.2 (0.0..0.2) | 0.0 ± 0.0 (0.0..0.0) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 1.5 ± 0.7 (1.0..2.0) | 2.0 ± 0.0 (2.0..2.0) |
| fragments | 7.0 ± 4.2 (4.0..10.0) | 5.0 ± 2.8 (3.0..7.0) | 2.0 ± 0.0 (2.0..2.0) |
| largest region % of surface | 23.0 ± 4.0 (20.2..25.9) | 24.2 ± 3.8 (21.5..26.8) | 24.2 ± 3.0 (22.1..26.3) |
| largest share of continental % | 91 ± 7 (86..96) | 92 ± 6 (88..96) | 89 ± 4 (86..92) |
| aggregation | 0.61 ± 0.03 (0.59..0.63) | 0.57 ± 0.16 (0.45..0.68) | 0.58 ± 0.01 (0.57..0.59) |
| continental thickness km | 45.0 ± 4.5 (41.8..48.2) | 47.8 ± 5.8 (43.6..51.9) | 47.1 ± 1.6 (45.9..48.2) |
| oceanic thickness km | 9.0 ± 0.4 (8.8..9.3) | 7.1 ± 1.8 (5.9..8.4) | 7.0 ± 0.3 (6.8..7.2) |
| elevation contrast km | 6.48 ± 0.76 (5.94..7.02) | 7.37 ± 1.34 (6.42..8.32) | 7.29 ± 0.18 (7.16..7.42) |
| continental age Myr | 474 ± 7 (469..479) | 875 ± 24 (858..893) | 1262 ± 69 (1213..1311) |
| oceanic age Myr | 245 ± 12 (237..253) | 320 ± 45 (288..351) | 232 ± 44 (201..263) |
| continental speed / velRef | 1.26 ± 0.74 (0.73..1.78) | 0.83 ± 0.57 (0.43..1.23) | 0.89 ± 0.05 (0.86..0.93) |
| |ledger residual| | 5.0E-009 ± 5.4E-009 (1.2E-009..8.8E-009) | 9.3E-009 ± 3.4E-009 (6.9E-009..1.2E-008) | 1.7E-009 ± 1.0E-009 (1.0E-009..2.4E-009) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.006 ± 0.001 (0.005..0.006) | 0.007 ± 0.001 (0.007..0.008) | 0.007 ± 0.002 (0.006..0.008) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 3.12 | -0.15 | 0.71 | 0.24 | -0.22 | 0.55 | 0.62 | 1.6 | 5.5 | ok | 42 | 36 |
| 2 | 4.03 | 0.00 | 0.62 | 0.23 | -0.12 | 0.59 | 0.69 | 1.5 | 5.5 | ok | 40 | 37 |
| **mean** | 3.57 | -0.08 | 0.67 | 0.23 | -0.17 | 0.57 | 0.66 | 1.5 | 5.5 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.01 (450 Myr) | – |
| 2 | -0.09 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.86 | 0.75 |
| 100 | 0.67 | 0.59 |
| 150 | 0.49 | 0.44 |
| 200 | 0.34 | 0.31 |
| 250 | 0.23 | 0.21 |
| 300 | 0.13 | 0.13 |
| 350 | 0.04 | 0.06 |
| 400 | -0.04 | 0.00 |
| 450 | -0.11 | -0.05 |

## Final region sizes (% of surface, largest first)

- seed 1: 26.3, 1.8, 0.2, 0.0
- seed 2: 22.1, 2.9, 0.2, 0.2
