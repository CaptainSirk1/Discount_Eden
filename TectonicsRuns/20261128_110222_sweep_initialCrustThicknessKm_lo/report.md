# Tectonics batch: sweep_initialCrustThicknessKm_lo

- Date: 2026-11-28 11:03
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 5.3 ± 2.1 (3.8..6.8) | 7.8 ± 1.7 (6.6..9.0) | 9.4 ± 2.0 (7.9..10.8) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 1.1 ± 0.4 (0.8..1.4) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 1.0 ± 0.0 (1.0..1.0) | 1.5 ± 0.7 (1.0..2.0) |
| fragments | 2.5 ± 3.5 (0.0..5.0) | 4.0 ± 1.4 (3.0..5.0) | 1.5 ± 0.7 (1.0..2.0) |
| largest region % of surface | 4.9 ± 2.7 (3.0..6.8) | 6.7 ± 1.7 (5.4..7.9) | 8.6 ± 2.9 (6.6..10.7) |
| largest share of continental % | 89 ± 15 (79..100) | 85 ± 3 (83..87) | 91 ± 11 (83..99) |
| aggregation | 0.81 ± 0.17 (0.69..0.93) | 0.77 ± 0.11 (0.69..0.85) | 0.79 ± 0.11 (0.72..0.87) |
| continental thickness km | 41.4 ± 9.3 (34.8..47.9) | 39.5 ± 2.1 (38.1..41.0) | 39.8 ± 3.3 (37.5..42.1) |
| oceanic thickness km | 7.0 ± 0.3 (6.8..7.2) | 6.1 ± 0.6 (5.6..6.5) | 5.7 ± 0.1 (5.6..5.7) |
| elevation contrast km | 6.71 ± 1.33 (5.77..7.65) | 6.73 ± 0.13 (6.63..6.83) | 6.90 ± 0.39 (6.62..7.18) |
| continental age Myr | 439 ± 21 (424..454) | 838 ± 64 (793..883) | 1202 ± 21 (1187..1217) |
| oceanic age Myr | 317 ± 34 (293..342) | 452 ± 33 (429..475) | 478 ± 17 (466..491) |
| continental speed / velRef | 0.69 ± 0.15 (0.58..0.79) | 0.67 ± 0.23 (0.51..0.83) | 0.55 ± 0.02 (0.53..0.56) |
| |ledger residual| | 9.5E-009 ± 1.6E-009 (8.3E-009..1.1E-008) | 1.1E-008 ± 6.7E-009 (6.0E-009..1.5E-008) | 5.1E-009 ± 7.0E-010 (4.6E-009..5.6E-009) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.006 ± 0.000 (0.005..0.006) | 0.008 ± 0.001 (0.007..0.009) | 0.007 ± 0.001 (0.006..0.007) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 4.50 | 0.00 | 0.76 | 0.30 | -0.03 | 0.67 | 0.72 | 1.3 | 3.9 | ok | 40 | 38 |
| 2 | 3.67 | 0.03 | 0.77 | 0.39 | -0.02 | 0.87 | 0.92 | 1.0 | 2.4 | ok | 40 | 38 |
| **mean** | 4.08 | 0.01 | 0.77 | 0.34 | -0.03 | 0.77 | 0.82 | 1.2 | 3.1 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | 0.05 (450 Myr) | – |
| 2 | 0.00 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.91 | 0.68 |
| 100 | 0.77 | 0.47 |
| 150 | 0.62 | 0.34 |
| 200 | 0.48 | 0.25 |
| 250 | 0.34 | 0.17 |
| 300 | 0.23 | 0.11 |
| 350 | 0.14 | 0.06 |
| 400 | 0.07 | 0.04 |
| 450 | 0.01 | 0.02 |

## Final region sizes (% of surface, largest first)

- seed 1: 6.6, 1.1, 0.1
- seed 2: 10.7, 0.0, 0.0
