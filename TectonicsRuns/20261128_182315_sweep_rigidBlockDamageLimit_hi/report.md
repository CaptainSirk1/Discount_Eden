# Tectonics batch: sweep_rigidBlockDamageLimit_hi

- Date: 2026-11-28 18:24
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 26.3 ± 4.5 (23.2..29.5) | 27.7 ± 5.8 (23.5..31.8) | 29.4 ± 3.9 (26.7..32.2) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.1 ± 0.1 (0.0..0.2) | 0.1 ± 0.1 (0.0..0.1) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 2.0 ± 1.4 (1.0..3.0) | 2.0 ± 1.4 (1.0..3.0) |
| fragments | 6.5 ± 2.1 (5.0..8.0) | 8.5 ± 6.4 (4.0..13.0) | 2.5 ± 0.7 (2.0..3.0) |
| largest region % of surface | 24.3 ± 6.3 (19.8..28.7) | 23.5 ± 7.8 (18.0..29.0) | 26.5 ± 6.7 (21.8..31.3) |
| largest share of continental % | 91 ± 8 (86..97) | 84 ± 10 (76..91) | 90 ± 11 (82..97) |
| aggregation | 0.57 ± 0.08 (0.51..0.63) | 0.49 ± 0.05 (0.46..0.53) | 0.52 ± 0.05 (0.48..0.56) |
| continental thickness km | 43.7 ± 0.7 (43.2..44.2) | 45.3 ± 5.4 (41.5..49.1) | 42.8 ± 0.1 (42.7..42.8) |
| oceanic thickness km | 8.9 ± 0.2 (8.7..9.0) | 7.5 ± 1.4 (6.5..8.5) | 7.2 ± 0.9 (6.6..7.9) |
| elevation contrast km | 6.41 ± 0.17 (6.29..6.53) | 6.92 ± 1.18 (6.08..7.76) | 6.67 ± 0.33 (6.44..6.90) |
| continental age Myr | 475 ± 2 (473..476) | 856 ± 43 (826..887) | 1242 ± 44 (1211..1273) |
| oceanic age Myr | 255 ± 12 (247..263) | 301 ± 47 (267..334) | 302 ± 98 (233..371) |
| continental speed / velRef | 0.99 ± 0.47 (0.66..1.32) | 0.81 ± 0.47 (0.47..1.14) | 0.80 ± 0.38 (0.53..1.07) |
| |ledger residual| | 3.5E-009 ± 3.8E-009 (8.3E-010..6.2E-009) | 1.5E-009 ± 9.7E-011 (1.4E-009..1.5E-009) | 1.2E-008 ± 8.5E-009 (6.0E-009..1.8E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.005 ± 0.001 (0.005..0.006) | 0.007 ± 0.000 (0.007..0.007) | 0.007 ± 0.001 (0.007..0.008) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.76 | -0.09 | 0.74 | 0.31 | -0.16 | 0.51 | 0.56 | 1.9 | 7.9 | ok | 41 | 36 |
| 2 | 3.43 | 0.13 | 0.65 | 0.34 | 0.06 | 0.53 | 0.61 | 2.5 | 5.3 | ok | 41 | 37 |
| **mean** | 3.10 | 0.02 | 0.70 | 0.32 | -0.05 | 0.52 | 0.58 | 2.2 | 6.6 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.04 (450 Myr) | – |
| 2 | -0.06 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.87 | 0.75 |
| 100 | 0.70 | 0.55 |
| 150 | 0.55 | 0.39 |
| 200 | 0.43 | 0.26 |
| 250 | 0.32 | 0.15 |
| 300 | 0.23 | 0.07 |
| 350 | 0.15 | 0.00 |
| 400 | 0.07 | -0.03 |
| 450 | 0.01 | -0.05 |

## Final region sizes (% of surface, largest first)

- seed 1: 31.3, 0.4, 0.1, 0.0
- seed 2: 21.8, 2.7, 1.4, 0.1, 0.0
