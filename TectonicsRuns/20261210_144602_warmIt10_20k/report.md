# Tectonics batch: warmIt10_20k

- Date: 2026-12-10 14:52
- Seeds: 1, 2, 3
- Settings: scene PlanetTectonicsMesh; ~20000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 0.891 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 22.6 ± 4.8 (17.4..26.7) | 24.4 ± 2.4 (21.8..26.2) | 27.3 ± 1.8 (26.2..29.4) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.1 (0.0..0.1) | 0.1 ± 0.0 (0.1..0.1) |
| continents | 2.0 ± 1.0 (1.0..3.0) | 3.0 ± 1.7 (2.0..5.0) | 4.3 ± 0.6 (4.0..5.0) |
| fragments | 25.3 ± 22.2 (7.0..50.0) | 31.3 ± 17.6 (17.0..51.0) | 15.0 ± 8.9 (8.0..25.0) |
| largest region % of surface | 17.6 ± 9.5 (7.2..25.7) | 15.1 ± 7.0 (7.5..21.4) | 12.0 ± 4.3 (7.7..16.2) |
| largest share of continental % | 74 ± 29 (41..96) | 62 ± 28 (30..82) | 44 ± 13 (29..55) |
| aggregation | 0.49 ± 0.09 (0.41..0.58) | 0.51 ± 0.13 (0.37..0.60) | 0.32 ± 0.02 (0.29..0.33) |
| continental thickness km | 41.9 ± 0.8 (41.0..42.5) | 43.2 ± 4.7 (37.8..46.5) | 41.7 ± 1.6 (40.6..43.6) |
| oceanic thickness km | 10.0 ± 1.1 (8.7..10.9) | 7.3 ± 0.6 (6.6..7.7) | 7.3 ± 0.7 (6.4..7.8) |
| elevation contrast km | 6.08 ± 0.19 (5.88..6.26) | 6.74 ± 0.63 (6.04..7.26) | 6.46 ± 0.13 (6.33..6.58) |
| continental age Myr | 489 ± 3 (486..492) | 940 ± 20 (921..962) | 1279 ± 42 (1235..1320) |
| oceanic age Myr | 408 ± 38 (365..436) | 404 ± 80 (336..493) | 233 ± 59 (169..286) |
| continental speed / velRef | 0.60 ± 0.19 (0.38..0.71) | 0.38 ± 0.03 (0.35..0.41) | 0.62 ± 0.16 (0.45..0.77) |
| |ledger residual| | 2.1E-009 ± 2.9E-010 (1.8E-009..2.3E-009) | 7.5E-009 ± 4.4E-009 (3.0E-009..1.2E-008) | 7.8E-009 ± 9.2E-010 (7.1E-009..8.9E-009) |
| live convection cells | 11.3 ± 1.2 (10.0..12.0) | 10.7 ± 0.6 (10.0..11.0) | 11.7 ± 0.6 (11.0..12.0) |
| cell temp jitter / step | 0.003 ± 0.000 (0.003..0.003) | 0.003 ± 0.001 (0.003..0.004) | 0.004 ± 0.000 (0.004..0.004) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | corr@1000 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.74 | 0.36 | 0.83 | 0.58 | 0.30 | NaN | 0.51 | 0.59 | 2.6 | 19.6 | ok | 141 | 11 |
| 2 | 2.54 | 0.22 | 0.86 | 0.55 | 0.14 | NaN | 0.36 | 0.48 | 3.8 | 22.9 | ok | 133 | 11 |
| 3 | 2.62 | 0.32 | 0.84 | 0.58 | 0.25 | NaN | 0.52 | 0.66 | 2.7 | 33.0 | ok | 135 | 11 |
| **mean** | 2.63 | 0.30 | 0.84 | 0.57 | 0.23 | NaN | 0.46 | 0.58 | 3.0 | 25.2 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | 0.07 (450 Myr) | – |
| 2 | 0.03 (450 Myr) | – |
| 3 | -0.05 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.94 | 0.70 |
| 100 | 0.84 | 0.56 |
| 150 | 0.74 | 0.45 |
| 200 | 0.65 | 0.35 |
| 250 | 0.57 | 0.26 |
| 300 | 0.49 | 0.18 |
| 350 | 0.42 | 0.12 |
| 400 | 0.35 | 0.06 |
| 450 | 0.29 | 0.02 |

## Final region sizes (% of surface, largest first)

- seed 1: 16.2, 6.4, 3.2, 2.0, 0.6, 0.3, 0.1, 0.0, 0.0, 0.0, 0.0, 0.0, … (16 regions)
- seed 2: 7.7, 7.4, 7.4, 3.1, 0.1, 0.1, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0
- seed 3: 12.1, 4.3, 3.7, 3.1, 1.2, 0.3, 0.2, 0.2, 0.1, 0.1, 0.1, 0.1, … (30 regions)
