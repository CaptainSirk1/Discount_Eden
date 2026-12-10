# Tectonics batch: solverIt10_20k

- Date: 2026-12-10 13:45
- Seeds: 1, 2, 3
- Settings: scene PlanetTectonicsMesh; ~20000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 0.891 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 18.3 ± 5.1 (13.5..23.6) | 22.6 ± 5.0 (18.3..28.1) | 24.4 ± 8.0 (16.2..32.2) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.2 ± 0.1 (0.1..0.3) | 0.8 ± 0.4 (0.5..1.3) |
| continents | 2.3 ± 1.2 (1.0..3.0) | 2.3 ± 1.5 (1.0..4.0) | 3.7 ± 1.5 (2.0..5.0) |
| fragments | 41.3 ± 12.5 (29.0..54.0) | 13.0 ± 2.6 (11.0..16.0) | 10.7 ± 6.8 (3.0..16.0) |
| largest region % of surface | 9.3 ± 4.9 (4.6..14.4) | 16.5 ± 3.8 (12.3..19.8) | 15.6 ± 3.9 (11.4..19.1) |
| largest share of continental % | 51 ± 26 (34..81) | 74 ± 16 (62..92) | 66 ± 14 (51..77) |
| aggregation | 0.36 ± 0.32 (0.08..0.70) | 0.43 ± 0.21 (0.23..0.65) | 0.42 ± 0.15 (0.27..0.57) |
| continental thickness km | 44.2 ± 3.3 (40.4..46.6) | 44.7 ± 1.2 (43.4..45.8) | 44.7 ± 4.3 (40.5..49.0) |
| oceanic thickness km | 9.0 ± 0.6 (8.4..9.6) | 6.7 ± 0.3 (6.4..7.0) | 6.4 ± 1.0 (5.3..7.1) |
| elevation contrast km | 6.36 ± 0.35 (5.95..6.56) | 7.03 ± 0.13 (6.90..7.16) | 7.11 ± 0.74 (6.53..7.95) |
| continental age Myr | 473 ± 6 (469..479) | 816 ± 31 (789..850) | 1127 ± 90 (1054..1227) |
| oceanic age Myr | 308 ± 69 (245..381) | 257 ± 18 (242..277) | 252 ± 39 (210..286) |
| continental speed / velRef | 0.33 ± 0.05 (0.28..0.39) | 0.28 ± 0.07 (0.21..0.35) | 0.26 ± 0.09 (0.17..0.35) |
| |ledger residual| | 3.7E-009 ± 2.0E-009 (1.8E-009..5.7E-009) | 5.4E-009 ± 3.9E-009 (8.0E-010..7.7E-009) | 8.0E-009 ± 8.2E-009 (3.7E-010..1.7E-008) |
| live convection cells | 11.3 ± 1.2 (10.0..12.0) | 10.7 ± 0.6 (10.0..11.0) | 11.7 ± 0.6 (11.0..12.0) |
| cell temp jitter / step | 0.003 ± 0.000 (0.002..0.003) | 0.003 ± 0.000 (0.003..0.004) | 0.004 ± 0.001 (0.003..0.004) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | corr@1000 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.21 | 0.63 | 0.91 | 0.77 | 0.59 | NaN | 0.59 | 0.70 | 1.5 | 13.6 | ok | 137 | 11 |
| 2 | 2.80 | 0.43 | 0.82 | 0.53 | 0.36 | NaN | 0.42 | 0.57 | 4.3 | 16.6 | ok | 130 | 12 |
| 3 | 1.86 | 0.70 | 0.94 | 0.82 | 0.68 | NaN | 0.22 | 0.27 | 2.8 | 14.7 | ok | 137 | 11 |
| **mean** | 2.29 | 0.59 | 0.89 | 0.71 | 0.54 | NaN | 0.41 | 0.52 | 2.9 | 15.0 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | 0.05 (450 Myr) | – |
| 2 | 0.20 (450 Myr) | – |
| 3 | 0.02 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.96 | 0.64 |
| 100 | 0.89 | 0.51 |
| 150 | 0.82 | 0.41 |
| 200 | 0.76 | 0.33 |
| 250 | 0.71 | 0.27 |
| 300 | 0.67 | 0.21 |
| 350 | 0.63 | 0.16 |
| 400 | 0.59 | 0.12 |
| 450 | 0.57 | 0.09 |

## Final region sizes (% of surface, largest first)

- seed 1: 19.1, 4.3, 0.4, 0.2, 0.1, 0.1, 0.1, 0.1, 0.1, 0.1, 0.0, 0.0, … (15 regions)
- seed 2: 11.4, 1.2, 1.2, 1.2, 0.8, 0.4, 0.0
- seed 3: 16.3, 9.0, 2.2, 1.3, 1.1, 0.7, 0.7, 0.3, 0.1, 0.0, 0.0, 0.0, … (21 regions)
