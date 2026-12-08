# Tectonics batch: sweep_damageHealThreshold_lo

- Date: 2026-11-28 18:45
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 24.7 ± 1.8 (23.4..26.0) | 26.0 ± 7.5 (20.7..31.3) | 27.7 ± 2.3 (26.1..29.3) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.1) | 0.1 ± 0.0 (0.0..0.1) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 1.5 ± 0.7 (1.0..2.0) | 3.5 ± 0.7 (3.0..4.0) |
| fragments | 7.0 ± 5.7 (3.0..11.0) | 5.0 ± 4.2 (2.0..8.0) | 3.5 ± 0.7 (3.0..4.0) |
| largest region % of surface | 22.9 ± 3.9 (20.1..25.6) | 23.3 ± 4.7 (20.0..26.6) | 13.6 ± 1.3 (12.7..14.5) |
| largest share of continental % | 92 ± 9 (86..98) | 91 ± 8 (85..97) | 49 ± 1 (49..50) |
| aggregation | 0.62 ± 0.03 (0.60..0.64) | 0.63 ± 0.16 (0.51..0.74) | 0.50 ± 0.11 (0.42..0.58) |
| continental thickness km | 45.5 ± 5.9 (41.4..49.7) | 47.5 ± 6.3 (43.0..52.0) | 42.0 ± 2.1 (40.5..43.5) |
| oceanic thickness km | 9.0 ± 0.3 (8.7..9.2) | 7.0 ± 1.2 (6.2..7.9) | 6.9 ± 0.6 (6.5..7.3) |
| elevation contrast km | 6.57 ± 0.90 (5.94..7.21) | 7.37 ± 1.31 (6.44..8.30) | 6.75 ± 0.34 (6.51..6.99) |
| continental age Myr | 476 ± 3 (474..479) | 880 ± 27 (861..899) | 1291 ± 65 (1246..1337) |
| oceanic age Myr | 249 ± 14 (239..259) | 321 ± 25 (303..339) | 294 ± 37 (268..320) |
| continental speed / velRef | 1.27 ± 0.75 (0.74..1.80) | 0.82 ± 0.74 (0.30..1.34) | 0.82 ± 0.21 (0.67..0.96) |
| |ledger residual| | 3.6E-009 ± 3.3E-009 (1.2E-009..6.0E-009) | 6.7E-009 ± 3.3E-009 (4.4E-009..9.1E-009) | 1.8E-008 ± 6.4E-009 (1.4E-008..2.3E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.005 ± 0.001 (0.005..0.006) | 0.008 ± 0.001 (0.007..0.009) | 0.007 ± 0.001 (0.006..0.007) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 3.07 | -0.12 | 0.73 | 0.25 | -0.20 | 0.59 | 0.65 | 2.0 | 4.8 | ok | 41 | 36 |
| 2 | 3.53 | 0.17 | 0.68 | 0.29 | -0.05 | 0.60 | 0.74 | 1.7 | 6.3 | ok | 41 | 37 |
| **mean** | 3.30 | 0.03 | 0.70 | 0.27 | -0.12 | 0.59 | 0.70 | 1.8 | 5.5 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.04 (450 Myr) | – |
| 2 | -0.12 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.87 | 0.73 |
| 100 | 0.70 | 0.55 |
| 150 | 0.54 | 0.40 |
| 200 | 0.39 | 0.29 |
| 250 | 0.27 | 0.20 |
| 300 | 0.16 | 0.11 |
| 350 | 0.07 | 0.04 |
| 400 | 0.00 | -0.03 |
| 450 | -0.07 | -0.08 |

## Final region sizes (% of surface, largest first)

- seed 1: 14.5, 12.2, 1.7, 0.2, 0.1, 0.1
- seed 2: 12.7, 6.3, 3.6, 2.6, 0.1, 0.1, 0.0, 0.0
