# Tectonics batch: sweep_subductThicknessDiffKm_lo

- Date: 2026-11-28 20:29
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 25.9 ± 2.4 (24.1..27.6) | 27.3 ± 3.8 (24.7..30.0) | 27.6 ± 2.7 (25.7..29.5) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.1 ± 0.2 (0.0..0.2) | 0.1 ± 0.1 (0.0..0.2) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 2.0 ± 1.4 (1.0..3.0) | 2.0 ± 0.0 (2.0..2.0) |
| fragments | 1.5 ± 0.7 (1.0..2.0) | 3.0 ± 2.8 (1.0..5.0) | 4.0 ± 1.4 (3.0..5.0) |
| largest region % of surface | 25.1 ± 2.9 (23.1..27.1) | 21.5 ± 4.0 (18.7..24.4) | 21.9 ± 0.7 (21.4..22.3) |
| largest share of continental % | 97 ± 2 (96..98) | 81 ± 26 (62..99) | 79 ± 5 (76..83) |
| aggregation | 0.64 ± 0.04 (0.62..0.67) | 0.48 ± 0.33 (0.24..0.71) | 0.60 ± 0.05 (0.57..0.63) |
| continental thickness km | 44.4 ± 4.5 (41.2..47.5) | 45.3 ± 1.2 (44.4..46.1) | 45.0 ± 2.1 (43.5..46.4) |
| oceanic thickness km | 8.3 ± 0.5 (7.9..8.6) | 6.8 ± 1.4 (5.8..7.7) | 7.0 ± 0.7 (6.5..7.4) |
| elevation contrast km | 6.77 ± 0.62 (6.33..7.20) | 7.10 ± 0.75 (6.57..7.63) | 7.02 ± 0.60 (6.59..7.44) |
| continental age Myr | 478 ± 0 (477..478) | 882 ± 47 (849..916) | 1301 ± 16 (1290..1312) |
| oceanic age Myr | 278 ± 12 (269..286) | 263 ± 21 (248..278) | 276 ± 57 (236..316) |
| continental speed / velRef | 0.92 ± 0.46 (0.60..1.24) | 0.76 ± 0.20 (0.62..0.90) | 0.76 ± 0.58 (0.35..1.17) |
| |ledger residual| | 1.3E-008 ± 1.2E-009 (1.2E-008..1.4E-008) | 1.6E-008 ± 1.4E-008 (6.3E-009..2.5E-008) | 6.4E-009 ± 2.2E-009 (4.8E-009..7.9E-009) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.005 ± 0.000 (0.005..0.005) | 0.008 ± 0.001 (0.007..0.008) | 0.007 ± 0.000 (0.006..0.007) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 3.06 | -0.07 | 0.77 | 0.33 | -0.16 | 0.45 | 0.63 | 2.1 | 3.7 | ok | 41 | 36 |
| 2 | 3.56 | 0.09 | 0.65 | 0.30 | -0.04 | 0.63 | 0.73 | 1.4 | 4.0 | ok | 40 | 37 |
| **mean** | 3.31 | 0.01 | 0.71 | 0.31 | -0.10 | 0.54 | 0.68 | 1.8 | 3.8 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | 0.13 (450 Myr) | – |
| 2 | -0.09 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.87 | 0.75 |
| 100 | 0.71 | 0.58 |
| 150 | 0.57 | 0.46 |
| 200 | 0.44 | 0.36 |
| 250 | 0.31 | 0.29 |
| 300 | 0.20 | 0.21 |
| 350 | 0.10 | 0.14 |
| 400 | 0.02 | 0.08 |
| 450 | -0.05 | 0.02 |

## Final region sizes (% of surface, largest first)

- seed 1: 22.3, 6.2, 0.4, 0.3, 0.0
- seed 2: 21.4, 3.2, 0.3, 0.1, 0.1, 0.1, 0.1
