# Tectonics batch: sweep_convectionEvenness_hi

- Date: 2026-11-28 21:50
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 28.2 ± 2.5 (26.4..29.9) | 27.9 ± 6.2 (23.5..32.3) | 29.0 ± 7.4 (23.7..34.2) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.1 ± 0.1 (0.0..0.1) | 0.1 ± 0.0 (0.1..0.2) |
| continents | 2.5 ± 0.7 (2.0..3.0) | 2.5 ± 0.7 (2.0..3.0) | 3.0 ± 1.4 (2.0..4.0) |
| fragments | 3.5 ± 3.5 (1.0..6.0) | 5.0 ± 4.2 (2.0..8.0) | 1.5 ± 2.1 (0.0..3.0) |
| largest region % of surface | 20.8 ± 4.2 (17.9..23.8) | 22.9 ± 1.7 (21.7..24.1) | 20.4 ± 2.6 (18.6..22.3) |
| largest share of continental % | 74 ± 8 (68..80) | 83 ± 13 (74..92) | 74 ± 28 (54..94) |
| aggregation | 0.44 ± 0.02 (0.42..0.46) | 0.57 ± 0.15 (0.47..0.68) | 0.52 ± 0.25 (0.34..0.70) |
| continental thickness km | 39.7 ± 3.9 (36.9..42.5) | 46.5 ± 6.1 (42.2..50.8) | 45.8 ± 9.4 (39.1..52.4) |
| oceanic thickness km | 10.1 ± 1.7 (8.9..11.3) | 7.0 ± 0.9 (6.4..7.7) | 7.1 ± 0.8 (6.5..7.7) |
| elevation contrast km | 5.53 ± 0.76 (5.00..6.07) | 7.23 ± 0.91 (6.59..7.88) | 7.06 ± 1.21 (6.20..7.92) |
| continental age Myr | 479 ± 2 (478..480) | 913 ± 2 (912..915) | 1349 ± 33 (1326..1373) |
| oceanic age Myr | 291 ± 82 (233..348) | 326 ± 26 (307..344) | 315 ± 129 (223..406) |
| continental speed / velRef | 1.06 ± 0.32 (0.83..1.28) | 0.65 ± 0.61 (0.22..1.07) | 0.81 ± 0.32 (0.59..1.04) |
| |ledger residual| | 1.5E-010 ± 1.7E-010 (2.7E-011..2.7E-010) | 6.3E-009 ± 2.7E-009 (4.4E-009..8.2E-009) | 1.6E-008 ± 1.9E-008 (2.5E-009..3.0E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.007 ± 0.003 (0.005..0.009) | 0.007 ± 0.001 (0.007..0.008) | 0.007 ± 0.000 (0.007..0.007) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 3.54 | -0.14 | 0.69 | 0.18 | -0.26 | 0.66 | 0.70 | 1.8 | 3.3 | ok | 40 | 37 |
| 2 | 2.29 | 0.30 | 0.80 | 0.48 | 0.25 | 0.45 | 0.49 | 2.7 | 6.3 | ok | 41 | 37 |
| **mean** | 2.92 | 0.08 | 0.75 | 0.33 | -0.01 | 0.55 | 0.60 | 2.2 | 4.8 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.04 (450 Myr) | – |
| 2 | -0.22 (400 Myr) | -0.18 (450 Myr) |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.90 | 0.79 |
| 100 | 0.75 | 0.59 |
| 150 | 0.60 | 0.39 |
| 200 | 0.46 | 0.23 |
| 250 | 0.33 | 0.10 |
| 300 | 0.22 | -0.01 |
| 350 | 0.14 | -0.08 |
| 400 | 0.07 | -0.11 |
| 450 | 0.02 | -0.11 |

## Final region sizes (% of surface, largest first)

- seed 1: 22.3, 1.2
- seed 2: 18.6, 7.5, 4.7, 2.6, 0.5, 0.1, 0.0
