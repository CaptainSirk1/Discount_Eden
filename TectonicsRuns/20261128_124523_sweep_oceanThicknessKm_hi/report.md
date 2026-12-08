# Tectonics batch: sweep_oceanThicknessKm_hi

- Date: 2026-11-28 12:46
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 23.1 ± 2.6 (21.3..24.9) | 24.8 ± 2.9 (22.8..26.9) | 24.9 ± 1.5 (23.9..26.0) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.1 ± 0.1 (0.0..0.2) | 1.0 ± 0.6 (0.6..1.4) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 1.5 ± 0.7 (1.0..2.0) | 2.5 ± 2.1 (1.0..4.0) |
| fragments | 2.0 ± 1.4 (1.0..3.0) | 5.0 ± 4.2 (2.0..8.0) | 3.0 ± 4.2 (0.0..6.0) |
| largest region % of surface | 22.5 ± 2.8 (20.5..24.5) | 20.3 ± 3.0 (18.1..22.4) | 17.4 ± 11.8 (9.1..25.8) |
| largest share of continental % | 97 ± 1 (96..98) | 83 ± 22 (67..98) | 69 ± 43 (38..99) |
| aggregation | 0.64 ± 0.06 (0.60..0.69) | 0.46 ± 0.35 (0.21..0.71) | 0.49 ± 0.17 (0.37..0.61) |
| continental thickness km | 42.8 ± 3.0 (40.8..44.9) | 40.9 ± 2.7 (39.0..42.8) | 40.0 ± 2.3 (38.4..41.6) |
| oceanic thickness km | 8.3 ± 0.9 (7.7..8.9) | 7.4 ± 1.2 (6.6..8.3) | 6.6 ± 0.9 (6.0..7.2) |
| elevation contrast km | 6.65 ± 0.42 (6.36..6.95) | 6.56 ± 0.64 (6.11..7.02) | 6.68 ± 0.46 (6.36..7.01) |
| continental age Myr | 470 ± 0 (470..470) | 863 ± 75 (810..915) | 1260 ± 61 (1217..1303) |
| oceanic age Myr | 264 ± 18 (251..276) | 291 ± 73 (239..342) | 310 ± 21 (295..325) |
| continental speed / velRef | 0.90 ± 0.42 (0.60..1.20) | 0.55 ± 0.30 (0.34..0.76) | 0.64 ± 0.04 (0.61..0.66) |
| |ledger residual| | 1.6E-009 ± 1.5E-010 (1.5E-009..1.7E-009) | 1.4E-008 ± 6.8E-009 (8.8E-009..1.8E-008) | 2.0E-008 ± 1.3E-008 (1.2E-008..2.9E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.006 ± 0.000 (0.006..0.006) | 0.008 ± 0.000 (0.008..0.008) | 0.008 ± 0.000 (0.008..0.008) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 3.12 | -0.09 | 0.76 | 0.31 | -0.18 | 0.46 | 0.61 | 1.7 | 4.7 | ok | 42 | 36 |
| 2 | 3.74 | 0.24 | 0.53 | 0.16 | -0.05 | 0.49 | 0.71 | 2.3 | 6.5 | ok | 41 | 37 |
| **mean** | 3.43 | 0.07 | 0.64 | 0.24 | -0.11 | 0.47 | 0.66 | 2.0 | 5.6 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | 0.10 (450 Myr) | – |
| 2 | -0.19 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.85 | 0.70 |
| 100 | 0.64 | 0.47 |
| 150 | 0.48 | 0.30 |
| 200 | 0.35 | 0.19 |
| 250 | 0.24 | 0.11 |
| 300 | 0.14 | 0.05 |
| 350 | 0.06 | 0.01 |
| 400 | -0.01 | -0.02 |
| 450 | -0.06 | -0.04 |

## Final region sizes (% of surface, largest first)

- seed 1: 25.8
- seed 2: 9.1, 7.1, 4.0, 1.5, 0.5, 0.5, 0.3, 0.1, 0.1, 0.0
