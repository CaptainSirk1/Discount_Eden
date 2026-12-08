# Tectonics batch: sweep_damageNucleation_lo

- Date: 2026-11-28 18:36
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 25.8 ± 1.9 (24.4..27.1) | 25.3 ± 5.5 (21.4..29.2) | 27.7 ± 4.8 (24.3..31.0) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.2 ± 0.2 (0.0..0.4) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 2.0 ± 1.4 (1.0..3.0) | 1.5 ± 0.7 (1.0..2.0) |
| fragments | 7.5 ± 3.5 (5.0..10.0) | 8.0 ± 7.1 (3.0..13.0) | 1.0 ± 1.4 (0.0..2.0) |
| largest region % of surface | 23.2 ± 3.7 (20.6..25.9) | 21.5 ± 1.0 (20.7..22.2) | 26.5 ± 3.4 (24.1..28.9) |
| largest share of continental % | 90 ± 8 (84..95) | 86 ± 15 (76..97) | 96 ± 4 (93..99) |
| aggregation | 0.58 ± 0.02 (0.57..0.60) | 0.61 ± 0.19 (0.47..0.74) | 0.64 ± 0.10 (0.57..0.71) |
| continental thickness km | 44.0 ± 5.9 (39.8..48.2) | 49.2 ± 6.6 (44.6..53.9) | 48.5 ± 2.3 (46.8..50.1) |
| oceanic thickness km | 9.1 ± 0.6 (8.7..9.6) | 7.4 ± 1.7 (6.2..8.6) | 6.5 ± 0.5 (6.1..6.8) |
| elevation contrast km | 6.36 ± 0.96 (5.68..7.03) | 7.41 ± 1.32 (6.47..8.34) | 7.73 ± 0.13 (7.64..7.83) |
| continental age Myr | 476 ± 4 (473..478) | 871 ± 26 (853..890) | 1248 ± 15 (1238..1258) |
| oceanic age Myr | 253 ± 3 (251..255) | 304 ± 91 (239..368) | 275 ± 18 (262..287) |
| continental speed / velRef | 1.25 ± 0.67 (0.78..1.72) | 1.01 ± 0.22 (0.85..1.16) | 0.61 ± 0.03 (0.59..0.64) |
| |ledger residual| | 3.1E-009 ± 3.7E-009 (5.3E-010..5.7E-009) | 5.5E-009 ± 3.1E-009 (3.3E-009..7.7E-009) | 2.9E-009 ± 9.2E-010 (2.3E-009..3.6E-009) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.006 ± 0.001 (0.005..0.006) | 0.007 ± 0.000 (0.007..0.007) | 0.007 ± 0.002 (0.005..0.008) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 3.02 | -0.08 | 0.71 | 0.20 | -0.18 | 0.53 | 0.63 | 2.2 | 5.4 | ok | 42 | 36 |
| 2 | 3.15 | 0.25 | 0.76 | 0.50 | 0.19 | 0.69 | 0.74 | 1.1 | 4.0 | ok | 41 | 37 |
| **mean** | 3.09 | 0.09 | 0.74 | 0.35 | 0.00 | 0.61 | 0.69 | 1.7 | 4.7 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.04 (450 Myr) | – |
| 2 | 0.00 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.89 | 0.76 |
| 100 | 0.74 | 0.60 |
| 150 | 0.60 | 0.47 |
| 200 | 0.47 | 0.37 |
| 250 | 0.35 | 0.27 |
| 300 | 0.26 | 0.18 |
| 350 | 0.18 | 0.11 |
| 400 | 0.11 | 0.04 |
| 450 | 0.05 | -0.02 |

## Final region sizes (% of surface, largest first)

- seed 1: 28.9, 1.9
- seed 2: 24.1, 0.1, 0.1
