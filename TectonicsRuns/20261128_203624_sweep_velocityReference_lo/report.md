# Tectonics batch: sweep_velocityReference_lo

- Date: 2026-11-28 20:37
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 25.8 ± 2.6 (23.9..27.6) | 32.3 ± 2.0 (30.9..33.7) | 32.4 ± 2.3 (30.8..34.1) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| continents | 1.5 ± 0.7 (1.0..2.0) | 1.5 ± 0.7 (1.0..2.0) | 4.0 ± 0.0 (4.0..4.0) |
| fragments | 8.5 ± 0.7 (8.0..9.0) | 14.5 ± 10.6 (7.0..22.0) | 5.0 ± 0.0 (5.0..5.0) |
| largest region % of surface | 20.6 ± 0.5 (20.3..21.0) | 26.7 ± 3.8 (23.9..29.4) | 21.9 ± 1.5 (20.9..23.0) |
| largest share of continental % | 81 ± 10 (74..88) | 83 ± 17 (71..95) | 68 ± 0 (67..68) |
| aggregation | 0.55 ± 0.09 (0.48..0.61) | 0.49 ± 0.18 (0.36..0.61) | 0.34 ± 0.06 (0.30..0.38) |
| continental thickness km | 43.4 ± 4.4 (40.3..46.6) | 42.1 ± 1.2 (41.3..43.0) | 44.6 ± 2.4 (43.0..46.3) |
| oceanic thickness km | 10.5 ± 0.1 (10.5..10.6) | 8.8 ± 0.9 (8.2..9.5) | 8.1 ± 0.2 (8.0..8.2) |
| elevation contrast km | 5.90 ± 0.37 (5.64..6.17) | 6.10 ± 0.04 (6.07..6.12) | 6.50 ± 0.17 (6.38..6.63) |
| continental age Myr | 473 ± 4 (470..475) | 849 ± 54 (811..887) | 1203 ± 3 (1201..1205) |
| oceanic age Myr | 214 ± 39 (186..242) | 210 ± 74 (157..262) | 152 ± 23 (136..168) |
| continental speed / velRef | 1.82 ± 0.66 (1.35..2.28) | 1.74 ± 0.54 (1.36..2.12) | 1.72 ± 0.03 (1.70..1.74) |
| |ledger residual| | 6.9E-009 ± 3.6E-009 (4.4E-009..9.4E-009) | 3.4E-009 ± 2.7E-009 (1.4E-009..5.3E-009) | 1.4E-008 ± 1.2E-008 (6.2E-009..2.3E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.005 ± 0.000 (0.005..0.006) | 0.007 ± 0.000 (0.007..0.007) | 0.008 ± 0.001 (0.007..0.009) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.96 | -0.15 | 0.62 | 0.14 | -0.18 | 0.35 | 0.48 | 2.4 | 12.7 | ok | 41 | 37 |
| 2 | 3.16 | 0.11 | 0.53 | 0.11 | -0.13 | 0.46 | 0.65 | 2.9 | 9.0 | ok | 40 | 37 |
| **mean** | 3.06 | -0.02 | 0.57 | 0.12 | -0.16 | 0.41 | 0.56 | 2.6 | 10.9 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.30 (450 Myr) | – |
| 2 | -0.24 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.81 | 0.72 |
| 100 | 0.57 | 0.53 |
| 150 | 0.40 | 0.35 |
| 200 | 0.25 | 0.20 |
| 250 | 0.12 | 0.05 |
| 300 | 0.03 | -0.08 |
| 350 | -0.05 | -0.18 |
| 400 | -0.10 | -0.24 |
| 450 | -0.14 | -0.27 |

## Final region sizes (% of surface, largest first)

- seed 1: 23.0, 4.5, 3.2, 1.1, 0.8, 0.2, 0.1, 0.1, 0.0
- seed 2: 20.9, 3.5, 2.2, 1.0, 0.9, 0.6, 0.2, 0.1, 0.1
