# Tectonics batch: sweep_ageResistance_hi

- Date: 2026-11-28 20:20
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 28.5 ± 1.8 (27.3..29.7) | 32.1 ± 0.1 (32.0..32.2) | 32.9 ± 1.4 (31.8..33.9) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.1 ± 0.1 (0.0..0.1) | 0.3 ± 0.4 (0.1..0.6) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 2.0 ± 1.4 (1.0..3.0) | 2.5 ± 2.1 (1.0..4.0) |
| fragments | 1.5 ± 0.7 (1.0..2.0) | 7.0 ± 5.7 (3.0..11.0) | 5.0 ± 5.7 (1.0..9.0) |
| largest region % of surface | 27.5 ± 2.4 (25.8..29.2) | 28.3 ± 4.6 (25.1..31.6) | 29.1 ± 6.4 (24.6..33.6) |
| largest share of continental % | 96 ± 3 (95..98) | 88 ± 15 (78..99) | 88 ± 15 (77..99) |
| aggregation | 0.54 ± 0.04 (0.51..0.57) | 0.43 ± 0.23 (0.27..0.59) | 0.47 ± 0.13 (0.38..0.56) |
| continental thickness km | 39.0 ± 3.5 (36.5..41.5) | 38.2 ± 0.6 (37.8..38.6) | 38.3 ± 2.4 (36.6..40.0) |
| oceanic thickness km | 10.0 ± 0.5 (9.7..10.4) | 8.4 ± 2.0 (7.0..9.9) | 6.9 ± 1.7 (5.7..8.1) |
| elevation contrast km | 5.65 ± 0.63 (5.21..6.10) | 5.88 ± 0.68 (5.40..6.36) | 6.31 ± 0.69 (5.82..6.79) |
| continental age Myr | 480 ± 3 (478..482) | 883 ± 55 (843..922) | 1278 ± 42 (1248..1308) |
| oceanic age Myr | 285 ± 2 (284..286) | 329 ± 103 (256..402) | 385 ± 121 (300..470) |
| continental speed / velRef | 0.70 ± 0.59 (0.28..1.12) | 0.50 ± 0.45 (0.19..0.82) | 0.30 ± 0.03 (0.28..0.32) |
| |ledger residual| | 2.8E-009 ± 1.2E-009 (2.0E-009..3.7E-009) | 2.2E-009 ± 3.0E-009 (6.2E-011..4.4E-009) | 9.6E-009 ± 3.3E-010 (9.4E-009..9.8E-009) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.005 ± 0.000 (0.005..0.005) | 0.007 ± 0.001 (0.007..0.008) | 0.009 ± 0.001 (0.008..0.009) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.50 | -0.06 | 0.80 | 0.39 | -0.16 | 0.45 | 0.56 | 1.6 | 5.1 | ok | 41 | 37 |
| 2 | 3.01 | 0.17 | 0.58 | 0.19 | -0.09 | 0.42 | 0.59 | 2.8 | 7.4 | ok | 40 | 37 |
| **mean** | 2.76 | 0.05 | 0.69 | 0.29 | -0.13 | 0.44 | 0.58 | 2.2 | 6.3 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | 0.06 (450 Myr) | – |
| 2 | -0.21 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.87 | 0.72 |
| 100 | 0.69 | 0.54 |
| 150 | 0.54 | 0.39 |
| 200 | 0.41 | 0.26 |
| 250 | 0.29 | 0.17 |
| 300 | 0.19 | 0.10 |
| 350 | 0.09 | 0.04 |
| 400 | 0.01 | -0.02 |
| 450 | -0.07 | -0.07 |

## Final region sizes (% of surface, largest first)

- seed 1: 33.6, 0.1
- seed 2: 24.6, 2.7, 1.7, 1.5, 0.2, 0.1, 0.1, 0.1, 0.1, 0.1, 0.0, 0.0, … (13 regions)
