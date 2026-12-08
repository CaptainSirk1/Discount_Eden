# Tectonics batch: sweep_extensionAgeFactor_lo

- Date: 2026-11-28 18:28
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 25.5 ± 0.4 (25.2..25.9) | 29.7 ± 1.7 (28.5..30.9) | 26.5 ± 1.8 (25.2..27.8) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.1 ± 0.0 (0.0..0.1) |
| continents | 2.0 ± 0.0 (2.0..2.0) | 2.5 ± 2.1 (1.0..4.0) | 2.0 ± 0.0 (2.0..2.0) |
| fragments | 4.5 ± 4.9 (1.0..8.0) | 4.5 ± 2.1 (3.0..6.0) | 2.5 ± 0.7 (2.0..3.0) |
| largest region % of surface | 17.0 ± 7.6 (11.6..22.4) | 25.9 ± 1.5 (24.8..26.9) | 23.5 ± 1.6 (22.3..24.6) |
| largest share of continental % | 66 ± 29 (46..86) | 87 ± 10 (80..95) | 88 ± 0 (88..88) |
| aggregation | 0.54 ± 0.06 (0.50..0.58) | 0.57 ± 0.12 (0.48..0.66) | 0.59 ± 0.03 (0.56..0.61) |
| continental thickness km | 43.4 ± 8.9 (37.1..49.7) | 43.1 ± 3.4 (40.7..45.6) | 44.9 ± 1.1 (44.1..45.7) |
| oceanic thickness km | 9.5 ± 0.6 (9.0..9.9) | 7.2 ± 0.7 (6.7..7.7) | 7.3 ± 0.0 (7.3..7.3) |
| elevation contrast km | 6.17 ± 1.20 (5.32..7.03) | 6.66 ± 0.09 (6.60..6.72) | 6.94 ± 0.17 (6.82..7.06) |
| continental age Myr | 476 ± 1 (475..476) | 849 ± 32 (827..872) | 1267 ± 27 (1248..1286) |
| oceanic age Myr | 229 ± 13 (220..238) | 254 ± 29 (233..275) | 224 ± 21 (209..239) |
| continental speed / velRef | 1.06 ± 0.41 (0.77..1.35) | 0.83 ± 0.62 (0.39..1.27) | 0.80 ± 0.22 (0.65..0.95) |
| |ledger residual| | 6.4E-009 ± 5.6E-010 (6.0E-009..6.8E-009) | 1.3E-008 ± 9.0E-009 (6.9E-009..2.0E-008) | 1.7E-008 ± 9.1E-009 (1.1E-008..2.4E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.004 ± 0.001 (0.004..0.005) | 0.007 ± 0.001 (0.007..0.008) | 0.007 ± 0.001 (0.007..0.008) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 3.30 | -0.10 | 0.68 | 0.18 | -0.16 | 0.55 | 0.62 | 2.6 | 4.0 | ok | 42 | 36 |
| 2 | 3.08 | 0.24 | 0.68 | 0.33 | 0.01 | 0.58 | 0.66 | 2.0 | 7.3 | ok | 41 | 37 |
| **mean** | 3.19 | 0.07 | 0.68 | 0.26 | -0.07 | 0.56 | 0.64 | 2.3 | 5.7 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.01 (450 Myr) | – |
| 2 | -0.11 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.86 | 0.75 |
| 100 | 0.68 | 0.55 |
| 150 | 0.52 | 0.41 |
| 200 | 0.38 | 0.29 |
| 250 | 0.26 | 0.19 |
| 300 | 0.16 | 0.09 |
| 350 | 0.08 | 0.03 |
| 400 | 0.02 | -0.02 |
| 450 | -0.03 | -0.06 |

## Final region sizes (% of surface, largest first)

- seed 1: 24.6, 2.4, 0.3, 0.1
- seed 2: 22.3, 2.4, 0.2, 0.1, 0.1
