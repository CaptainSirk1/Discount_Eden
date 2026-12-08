# Tectonics batch: sweep_initialThicknessVariationKm_lo

- Date: 2026-11-28 12:42
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 27.1 ± 3.4 (24.7..29.5) | 31.1 ± 3.3 (28.7..33.4) | 31.8 ± 4.1 (28.9..34.7) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.1 ± 0.1 (0.0..0.2) |
| continents | 1.5 ± 0.7 (1.0..2.0) | 1.5 ± 0.7 (1.0..2.0) | 1.0 ± 0.0 (1.0..1.0) |
| fragments | 3.5 ± 4.9 (0.0..7.0) | 3.5 ± 2.1 (2.0..5.0) | 3.5 ± 0.7 (3.0..4.0) |
| largest region % of surface | 24.7 ± 6.1 (20.4..29.0) | 28.0 ± 0.3 (27.8..28.2) | 31.2 ± 4.1 (28.3..34.1) |
| largest share of continental % | 91 ± 11 (83..98) | 91 ± 11 (83..98) | 98 ± 0 (98..98) |
| aggregation | 0.55 ± 0.10 (0.48..0.62) | 0.44 ± 0.31 (0.22..0.66) | 0.40 ± 0.14 (0.30..0.49) |
| continental thickness km | 42.0 ± 3.2 (39.7..44.2) | 41.1 ± 1.6 (40.0..42.3) | 40.4 ± 2.1 (39.0..41.9) |
| oceanic thickness km | 8.9 ± 0.8 (8.3..9.4) | 6.9 ± 0.8 (6.3..7.5) | 6.7 ± 0.6 (6.3..7.1) |
| elevation contrast km | 6.36 ± 0.58 (5.95..6.77) | 6.64 ± 0.44 (6.33..6.96) | 6.65 ± 0.41 (6.36..6.94) |
| continental age Myr | 478 ± 1 (477..479) | 892 ± 54 (854..930) | 1307 ± 85 (1247..1366) |
| oceanic age Myr | 305 ± 15 (295..316) | 304 ± 79 (248..360) | 330 ± 72 (280..381) |
| continental speed / velRef | 0.70 ± 0.77 (0.16..1.25) | 0.61 ± 0.10 (0.54..0.68) | 0.28 ± 0.02 (0.27..0.30) |
| |ledger residual| | 7.0E-009 ± 5.2E-010 (6.7E-009..7.4E-009) | 5.5E-009 ± 5.2E-009 (1.8E-009..9.2E-009) | 6.8E-009 ± 4.0E-010 (6.5E-009..7.1E-009) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.006 ± 0.000 (0.006..0.006) | 0.008 ± 0.000 (0.008..0.009) | 0.008 ± 0.000 (0.008..0.009) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.22 | 0.21 | 0.80 | 0.46 | 0.15 | 0.28 | 0.48 | 2.0 | 4.1 | ok | 5820 | 0 |
| 2 | 3.40 | 0.03 | 0.54 | 0.09 | -0.18 | 0.48 | 0.66 | 2.3 | 4.0 | ok | 40 | 38 |
| **mean** | 2.81 | 0.12 | 0.67 | 0.28 | -0.02 | 0.38 | 0.57 | 2.1 | 4.1 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.17 (450 Myr) | – |
| 2 | -0.17 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.86 | 0.72 |
| 100 | 0.67 | 0.54 |
| 150 | 0.51 | 0.38 |
| 200 | 0.38 | 0.25 |
| 250 | 0.28 | 0.13 |
| 300 | 0.19 | 0.02 |
| 350 | 0.12 | -0.07 |
| 400 | 0.06 | -0.14 |
| 450 | 0.02 | -0.17 |

## Final region sizes (% of surface, largest first)

- seed 1: 34.1, 0.1, 0.1, 0.1, 0.1
- seed 2: 28.3, 0.2, 0.1, 0.0
