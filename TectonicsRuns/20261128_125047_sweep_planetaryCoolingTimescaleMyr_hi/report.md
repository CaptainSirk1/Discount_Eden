# Tectonics batch: sweep_planetaryCoolingTimescaleMyr_hi

- Date: 2026-11-28 12:52
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 26.3 ± 2.9 (24.2..28.3) | 30.1 ± 6.4 (25.6..34.7) | 32.0 ± 5.4 (28.2..35.9) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.1 ± 0.1 (0.0..0.1) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 2.0 ± 1.4 (1.0..3.0) | 3.0 ± 0.0 (3.0..3.0) |
| fragments | 3.0 ± 1.4 (2.0..4.0) | 3.0 ± 2.8 (1.0..5.0) | 5.0 ± 1.4 (4.0..6.0) |
| largest region % of surface | 25.3 ± 3.6 (22.7..27.8) | 24.3 ± 0.4 (24.0..24.6) | 19.2 ± 1.1 (18.4..20.0) |
| largest share of continental % | 96 ± 3 (94..98) | 83 ± 19 (69..96) | 61 ± 14 (51..71) |
| aggregation | 0.56 ± 0.12 (0.48..0.64) | 0.44 ± 0.33 (0.21..0.67) | 0.37 ± 0.15 (0.26..0.47) |
| continental thickness km | 43.2 ± 3.7 (40.6..45.9) | 44.1 ± 5.6 (40.1..48.0) | 41.4 ± 3.1 (39.1..43.6) |
| oceanic thickness km | 8.9 ± 0.4 (8.6..9.1) | 6.8 ± 0.9 (6.2..7.4) | 7.2 ± 0.3 (7.0..7.4) |
| elevation contrast km | 6.49 ± 0.50 (6.14..6.84) | 6.97 ± 1.04 (6.24..7.71) | 6.65 ± 0.45 (6.33..6.97) |
| continental age Myr | 475 ± 3 (473..478) | 876 ± 55 (837..915) | 1277 ± 58 (1236..1318) |
| oceanic age Myr | 287 ± 21 (272..302) | 271 ± 41 (241..300) | 319 ± 66 (273..366) |
| continental speed / velRef | 0.66 ± 0.65 (0.20..1.12) | 0.51 ± 0.34 (0.27..0.75) | 0.40 ± 0.03 (0.38..0.43) |
| |ledger residual| | 2.1E-009 ± 1.8E-009 (8.9E-010..3.4E-009) | 1.4E-008 ± 1.9E-009 (1.2E-008..1.5E-008) | 8.1E-009 ± 3.8E-009 (5.4E-009..1.1E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.006 ± 0.001 (0.005..0.007) | 0.010 ± 0.001 (0.009..0.010) | 0.009 ± 0.000 (0.009..0.009) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.35 | 0.03 | 0.75 | 0.37 | -0.03 | 0.28 | 0.48 | 2.2 | 4.0 | ok | 41 | 36 |
| 2 | 3.13 | 0.33 | 0.61 | 0.26 | 0.03 | 0.55 | 0.67 | 1.8 | 7.0 | ok | 40 | 37 |
| **mean** | 2.74 | 0.18 | 0.68 | 0.32 | 0.00 | 0.42 | 0.58 | 2.0 | 5.5 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.20 (450 Myr) | – |
| 2 | -0.13 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.87 | 0.73 |
| 100 | 0.68 | 0.50 |
| 150 | 0.53 | 0.32 |
| 200 | 0.41 | 0.18 |
| 250 | 0.32 | 0.07 |
| 300 | 0.24 | -0.01 |
| 350 | 0.17 | -0.08 |
| 400 | 0.11 | -0.13 |
| 450 | 0.05 | -0.16 |

## Final region sizes (% of surface, largest first)

- seed 1: 18.4, 11.7, 3.3, 0.9, 0.8, 0.1, 0.0
- seed 2: 20.0, 3.9, 3.1, 0.2, 0.2, 0.2, 0.1, 0.0, 0.0
