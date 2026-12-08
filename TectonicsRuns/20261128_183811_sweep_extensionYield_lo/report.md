# Tectonics batch: sweep_extensionYield_lo

- Date: 2026-11-28 18:39
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 23.9 ± 0.2 (23.8..24.1) | 23.8 ± 5.0 (20.2..27.3) | 24.9 ± 4.0 (22.1..27.7) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| continents | 2.0 ± 0.0 (2.0..2.0) | 1.5 ± 0.7 (1.0..2.0) | 2.0 ± 0.0 (2.0..2.0) |
| fragments | 7.0 ± 4.2 (4.0..10.0) | 8.5 ± 0.7 (8.0..9.0) | 10.5 ± 2.1 (9.0..12.0) |
| largest region % of surface | 16.0 ± 7.0 (11.1..21.0) | 20.5 ± 1.6 (19.4..21.6) | 18.6 ± 2.4 (16.9..20.3) |
| largest share of continental % | 67 ± 30 (46..88) | 87 ± 12 (79..96) | 75 ± 2 (73..76) |
| aggregation | 0.54 ± 0.10 (0.47..0.61) | 0.67 ± 0.13 (0.57..0.76) | 0.53 ± 0.05 (0.49..0.57) |
| continental thickness km | 43.5 ± 11.2 (35.6..51.4) | 47.5 ± 6.4 (42.9..52.0) | 45.3 ± 1.3 (44.4..46.2) |
| oceanic thickness km | 9.7 ± 0.8 (9.1..10.3) | 7.1 ± 1.5 (6.0..8.2) | 7.0 ± 0.2 (6.9..7.1) |
| elevation contrast km | 6.17 ± 1.52 (5.09..7.24) | 7.39 ± 1.22 (6.52..8.25) | 7.12 ± 0.03 (7.10..7.14) |
| continental age Myr | 476 ± 0 (476..476) | 854 ± 42 (824..884) | 1212 ± 39 (1185..1240) |
| oceanic age Myr | 256 ± 12 (248..265) | 344 ± 109 (267..421) | 317 ± 76 (264..371) |
| continental speed / velRef | 1.21 ± 0.53 (0.83..1.58) | 0.61 ± 0.40 (0.33..0.90) | 0.59 ± 0.20 (0.46..0.73) |
| |ledger residual| | 4.3E-009 ± 4.4E-009 (1.2E-009..7.4E-009) | 8.6E-009 ± 9.5E-010 (8.0E-009..9.3E-009) | 4.4E-009 ± 4.3E-009 (1.4E-009..7.5E-009) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.005 ± 0.000 (0.005..0.005) | 0.008 ± 0.001 (0.008..0.008) | 0.008 ± 0.002 (0.007..0.009) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 3.17 | -0.08 | 0.68 | 0.24 | -0.16 | 0.55 | 0.67 | 2.4 | 9.4 | ok | 41 | 37 |
| 2 | 3.83 | 0.21 | 0.57 | 0.21 | -0.08 | 0.57 | 0.76 | 1.7 | 11.1 | ok | 41 | 36 |
| **mean** | 3.50 | 0.06 | 0.63 | 0.23 | -0.12 | 0.56 | 0.72 | 2.0 | 10.3 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.15 (450 Myr) | – |
| 2 | -0.18 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.83 | 0.70 |
| 100 | 0.63 | 0.47 |
| 150 | 0.47 | 0.30 |
| 200 | 0.34 | 0.20 |
| 250 | 0.23 | 0.11 |
| 300 | 0.12 | 0.02 |
| 350 | 0.03 | -0.04 |
| 400 | -0.04 | -0.11 |
| 450 | -0.09 | -0.17 |

## Final region sizes (% of surface, largest first)

- seed 1: 20.3, 4.5, 0.9, 0.6, 0.5, 0.1, 0.1, 0.1, 0.1, 0.1, 0.0
- seed 2: 16.9, 2.2, 0.6, 0.5, 0.2, 0.2, 0.2, 0.2, 0.1, 0.1, 0.1, 0.1, … (14 regions)
