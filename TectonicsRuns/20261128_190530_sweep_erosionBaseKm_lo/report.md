# Tectonics batch: sweep_erosionBaseKm_lo

- Date: 2026-11-28 19:06
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 24.7 ± 3.6 (22.1..27.2) | 28.4 ± 2.4 (26.7..30.2) | 30.0 ± 4.1 (27.1..32.9) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| continents | 2.0 ± 1.4 (1.0..3.0) | 1.5 ± 0.7 (1.0..2.0) | 4.0 ± 0.0 (4.0..4.0) |
| fragments | 1.5 ± 0.7 (1.0..2.0) | 2.0 ± 2.8 (0.0..4.0) | 1.5 ± 0.7 (1.0..2.0) |
| largest region % of surface | 19.7 ± 10.6 (12.2..27.2) | 27.1 ± 0.6 (26.7..27.5) | 23.3 ± 6.1 (19.0..27.5) |
| largest share of continental % | 77 ± 32 (55..100) | 96 ± 6 (91..100) | 77 ± 10 (70..84) |
| aggregation | 0.57 ± 0.06 (0.53..0.61) | 0.60 ± 0.09 (0.53..0.66) | 0.46 ± 0.02 (0.45..0.48) |
| continental thickness km | 39.6 ± 8.2 (33.8..45.4) | 39.3 ± 2.8 (37.3..41.3) | 32.8 ± 0.7 (32.4..33.3) |
| oceanic thickness km | 11.3 ± 1.4 (10.3..12.3) | 9.6 ± 2.2 (8.0..11.1) | 10.9 ± 0.9 (10.3..11.5) |
| elevation contrast km | 5.45 ± 1.43 (4.44..6.46) | 5.88 ± 0.84 (5.29..6.48) | 4.65 ± 0.23 (4.49..4.81) |
| continental age Myr | 470 ± 12 (461..478) | 847 ± 24 (830..864) | 1268 ± 37 (1242..1295) |
| oceanic age Myr | 298 ± 12 (290..307) | 394 ± 111 (315..472) | 507 ± 116 (425..589) |
| continental speed / velRef | 0.97 ± 0.79 (0.41..1.54) | 0.47 ± 0.14 (0.38..0.57) | 0.49 ± 0.33 (0.26..0.72) |
| |ledger residual| | 1.0E-008 ± 1.8E-009 (9.0E-009..1.2E-008) | 5.5E-009 ± 2.0E-010 (5.3E-009..5.6E-009) | 9.3E-009 ± 3.8E-009 (6.6E-009..1.2E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.005 ± 0.000 (0.005..0.005) | 0.008 ± 0.000 (0.008..0.008) | 0.007 ± 0.002 (0.006..0.009) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 3.01 | -0.14 | 0.69 | 0.18 | -0.24 | 0.51 | 0.64 | 3.0 | 2.2 | ok | 41 | 37 |
| 2 | 2.84 | 0.32 | 0.65 | 0.36 | 0.14 | 0.56 | 0.73 | 2.6 | 0.6 | ok | 40 | 38 |
| **mean** | 2.92 | 0.09 | 0.67 | 0.27 | -0.05 | 0.53 | 0.68 | 2.8 | 1.4 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.07 (450 Myr) | – |
| 2 | -0.22 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.86 | 0.78 |
| 100 | 0.67 | 0.56 |
| 150 | 0.51 | 0.38 |
| 200 | 0.38 | 0.24 |
| 250 | 0.27 | 0.11 |
| 300 | 0.17 | 0.01 |
| 350 | 0.10 | -0.06 |
| 400 | 0.03 | -0.11 |
| 450 | -0.02 | -0.14 |

## Final region sizes (% of surface, largest first)

- seed 1: 27.5, 1.4, 1.1, 1.0, 1.0, 0.9
- seed 2: 19.0, 3.6, 2.1, 1.8, 0.6
