# Tectonics batch: solverIt40_20k

- Date: 2026-12-10 13:56
- Seeds: 1, 2, 3
- Settings: scene PlanetTectonicsMesh; ~20000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 0.891 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 22.9 ± 5.2 (17.1..27.5) | 27.3 ± 2.9 (24.1..30.0) | 28.5 ± 2.6 (25.5..30.6) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.1 ± 0.1 (0.0..0.1) | 0.2 ± 0.2 (0.1..0.4) |
| continents | 2.3 ± 1.2 (1.0..3.0) | 3.0 ± 1.0 (2.0..4.0) | 2.0 ± 1.0 (1.0..3.0) |
| fragments | 25.0 ± 16.6 (13.0..44.0) | 34.3 ± 7.8 (28.0..43.0) | 14.0 ± 5.6 (9.0..20.0) |
| largest region % of surface | 18.1 ± 9.2 (7.5..23.7) | 19.0 ± 8.5 (9.2..24.3) | 22.2 ± 7.2 (15.6..29.8) |
| largest share of continental % | 76 ± 28 (44..97) | 68 ± 26 (38..87) | 77 ± 19 (61..97) |
| aggregation | 0.50 ± 0.09 (0.39..0.56) | 0.46 ± 0.12 (0.33..0.56) | 0.45 ± 0.06 (0.38..0.49) |
| continental thickness km | 41.6 ± 1.0 (40.6..42.6) | 39.3 ± 1.9 (37.1..40.6) | 41.4 ± 2.2 (39.9..43.9) |
| oceanic thickness km | 9.6 ± 1.3 (8.3..10.9) | 7.3 ± 0.3 (7.1..7.7) | 6.4 ± 0.9 (5.7..7.5) |
| elevation contrast km | 6.09 ± 0.26 (5.80..6.30) | 6.29 ± 0.29 (5.98..6.56) | 6.74 ± 0.50 (6.27..7.27) |
| continental age Myr | 488 ± 3 (487..492) | 940 ± 5 (934..945) | 1342 ± 27 (1314..1367) |
| oceanic age Myr | 385 ± 47 (342..436) | 462 ± 87 (365..532) | 292 ± 38 (261..335) |
| continental speed / velRef | 0.63 ± 0.30 (0.35..0.95) | 0.54 ± 0.16 (0.40..0.71) | 0.59 ± 0.11 (0.47..0.68) |
| |ledger residual| | 1.8E-009 ± 1.0E-009 (7.9E-010..2.8E-009) | 9.7E-009 ± 8.9E-009 (2.7E-009..2.0E-008) | 1.9E-008 ± 5.8E-009 (1.4E-008..2.5E-008) |
| live convection cells | 11.3 ± 1.2 (10.0..12.0) | 10.7 ± 0.6 (10.0..11.0) | 11.7 ± 0.6 (11.0..12.0) |
| cell temp jitter / step | 0.003 ± 0.000 (0.003..0.003) | 0.003 ± 0.000 (0.003..0.004) | 0.004 ± 0.001 (0.003..0.005) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | corr@1000 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.88 | 0.16 | 0.74 | 0.34 | 0.03 | NaN | 0.46 | 0.60 | 3.4 | 17.7 | ok | 226 | 7 |
| 2 | 2.51 | 0.31 | 0.86 | 0.58 | 0.23 | NaN | 0.39 | 0.49 | 3.0 | 35.1 | ok | 218 | 7 |
| 3 | 2.54 | 0.21 | 0.85 | 0.57 | 0.11 | NaN | 0.54 | 0.59 | 1.1 | 29.7 | ok | 223 | 7 |
| **mean** | 2.64 | 0.22 | 0.82 | 0.50 | 0.12 | NaN | 0.46 | 0.56 | 2.5 | 27.5 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.12 (450 Myr) | – |
| 2 | 0.02 (450 Myr) | – |
| 3 | 0.19 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.93 | 0.76 |
| 100 | 0.82 | 0.60 |
| 150 | 0.70 | 0.47 |
| 200 | 0.59 | 0.36 |
| 250 | 0.50 | 0.26 |
| 300 | 0.41 | 0.18 |
| 350 | 0.33 | 0.12 |
| 400 | 0.26 | 0.07 |
| 450 | 0.19 | 0.03 |

## Final region sizes (% of surface, largest first)

- seed 1: 21.3, 3.6, 3.3, 0.5, 0.2, 0.1, 0.1, 0.0, 0.0, 0.0, 0.0, 0.0
- seed 2: 15.6, 8.9, 0.2, 0.1, 0.1, 0.1, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, … (22 regions)
- seed 3: 29.8, 0.2, 0.1, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, … (14 regions)
