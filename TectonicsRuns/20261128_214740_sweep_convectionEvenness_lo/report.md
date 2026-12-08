# Tectonics batch: sweep_convectionEvenness_lo

- Date: 2026-11-28 21:49
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 26.4 ± 7.4 (21.2..31.6) | 27.4 ± 6.4 (22.8..31.9) | 31.1 ± 4.8 (27.7..34.5) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.3 ± 0.3 (0.0..0.5) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 1.5 ± 0.7 (1.0..2.0) | 3.0 ± 0.0 (3.0..3.0) |
| fragments | 4.5 ± 4.9 (1.0..8.0) | 1.0 ± 0.0 (1.0..1.0) | 1.0 ± 1.4 (0.0..2.0) |
| largest region % of surface | 25.3 ± 6.0 (21.0..29.5) | 25.2 ± 9.1 (18.8..31.6) | 20.9 ± 1.8 (19.6..22.2) |
| largest share of continental % | 96 ± 4 (93..99) | 91 ± 12 (82..99) | 68 ± 5 (64..71) |
| aggregation | 0.61 ± 0.22 (0.46..0.77) | 0.58 ± 0.13 (0.49..0.68) | 0.42 ± 0.04 (0.38..0.45) |
| continental thickness km | 47.9 ± 9.7 (41.1..54.8) | 47.2 ± 4.5 (44.0..50.4) | 43.3 ± 2.8 (41.3..45.3) |
| oceanic thickness km | 7.4 ± 1.1 (6.6..8.1) | 7.3 ± 0.0 (7.3..7.3) | 6.9 ± 0.5 (6.5..7.2) |
| elevation contrast km | 7.16 ± 1.63 (6.01..8.31) | 7.15 ± 0.44 (6.84..7.46) | 6.78 ± 0.47 (6.44..7.12) |
| continental age Myr | 475 ± 2 (474..476) | 894 ± 13 (885..904) | 1282 ± 22 (1267..1297) |
| oceanic age Myr | 284 ± 65 (238..331) | 276 ± 21 (261..291) | 270 ± 32 (247..292) |
| continental speed / velRef | 0.85 ± 0.09 (0.79..0.92) | 0.82 ± 0.17 (0.70..0.95) | 0.83 ± 0.19 (0.69..0.97) |
| |ledger residual| | 1.6E-009 ± 2.1E-009 (1.0E-010..3.0E-009) | 7.9E-009 ± 8.5E-009 (1.9E-009..1.4E-008) | 5.5E-009 ± 4.6E-009 (2.2E-009..8.7E-009) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.006 ± 0.001 (0.006..0.007) | 0.007 ± 0.002 (0.006..0.009) | 0.006 ± 0.001 (0.006..0.007) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 3.33 | -0.11 | 0.71 | 0.20 | -0.17 | 0.62 | 0.79 | 1.8 | 1.7 | ok | 40 | 37 |
| 2 | 2.78 | 0.07 | 0.74 | 0.36 | -0.07 | 0.43 | 0.65 | 1.8 | 2.5 | ok | 40 | 37 |
| **mean** | 3.05 | -0.02 | 0.73 | 0.28 | -0.12 | 0.53 | 0.72 | 1.8 | 2.1 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.04 (450 Myr) | – |
| 2 | -0.10 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.89 | 0.79 |
| 100 | 0.73 | 0.61 |
| 150 | 0.57 | 0.48 |
| 200 | 0.42 | 0.36 |
| 250 | 0.28 | 0.24 |
| 300 | 0.16 | 0.14 |
| 350 | 0.06 | 0.05 |
| 400 | -0.02 | -0.02 |
| 450 | -0.08 | -0.07 |

## Final region sizes (% of surface, largest first)

- seed 1: 19.6, 4.7, 3.0
- seed 2: 22.2, 7.4, 4.1, 0.2, 0.2
