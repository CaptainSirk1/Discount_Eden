# Tectonics batch: sweep_velocityInertiaMyr_lo

- Date: 2026-11-28 20:24
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 26.9 ± 1.4 (25.9..27.9) | 28.8 ± 2.3 (27.2..30.5) | 31.9 ± 2.5 (30.1..33.6) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.1 ± 0.1 (0.0..0.2) | 0.3 ± 0.1 (0.2..0.4) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 2.0 ± 1.4 (1.0..3.0) | 1.5 ± 0.7 (1.0..2.0) |
| fragments | 3.5 ± 4.9 (0.0..7.0) | 9.5 ± 6.4 (5.0..14.0) | 3.5 ± 3.5 (1.0..6.0) |
| largest region % of surface | 25.8 ± 1.3 (24.9..26.7) | 24.5 ± 2.3 (22.8..26.1) | 28.3 ± 7.1 (23.3..33.4) |
| largest share of continental % | 96 ± 0 (95..96) | 86 ± 15 (75..96) | 88 ± 15 (77..99) |
| aggregation | 0.60 ± 0.02 (0.58..0.61) | 0.58 ± 0.17 (0.46..0.69) | 0.54 ± 0.04 (0.51..0.57) |
| continental thickness km | 42.6 ± 5.2 (38.9..46.3) | 43.7 ± 1.3 (42.8..44.7) | 41.6 ± 1.7 (40.4..42.8) |
| oceanic thickness km | 9.4 ± 0.5 (9.1..9.8) | 7.9 ± 1.3 (7.0..8.8) | 7.1 ± 0.7 (6.6..7.6) |
| elevation contrast km | 6.23 ± 0.69 (5.74..6.72) | 6.60 ± 0.63 (6.16..7.05) | 6.62 ± 0.60 (6.20..7.04) |
| continental age Myr | 480 ± 2 (478..481) | 877 ± 21 (862..892) | 1272 ± 22 (1257..1288) |
| oceanic age Myr | 258 ± 22 (242..274) | 294 ± 74 (242..347) | 246 ± 74 (193..298) |
| continental speed / velRef | 1.09 ± 0.57 (0.68..1.49) | 0.83 ± 0.42 (0.53..1.13) | 0.70 ± 0.49 (0.35..1.04) |
| |ledger residual| | 3.2E-009 ± 2.7E-009 (1.3E-009..5.2E-009) | 5.8E-009 ± 3.9E-009 (3.0E-009..8.5E-009) | 1.9E-008 ± 1.6E-008 (7.9E-009..3.0E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.005 ± 0.001 (0.005..0.006) | 0.007 ± 0.000 (0.007..0.007) | 0.008 ± 0.001 (0.007..0.009) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.88 | -0.06 | 0.71 | 0.25 | -0.15 | 0.53 | 0.61 | 2.1 | 5.9 | ok | 42 | 36 |
| 2 | 3.28 | 0.09 | 0.60 | 0.23 | -0.10 | 0.55 | 0.69 | 2.1 | 7.5 | ok | 41 | 37 |
| **mean** | 3.08 | 0.01 | 0.65 | 0.24 | -0.12 | 0.54 | 0.65 | 2.1 | 6.7 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.08 (450 Myr) | – |
| 2 | -0.18 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.85 | 0.73 |
| 100 | 0.65 | 0.55 |
| 150 | 0.49 | 0.41 |
| 200 | 0.35 | 0.29 |
| 250 | 0.24 | 0.18 |
| 300 | 0.14 | 0.08 |
| 350 | 0.06 | -0.01 |
| 400 | -0.01 | -0.08 |
| 450 | -0.07 | -0.13 |

## Final region sizes (% of surface, largest first)

- seed 1: 33.4, 0.0
- seed 2: 23.3, 5.8, 0.1, 0.1, 0.1, 0.1, 0.1, 0.0
