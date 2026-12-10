# Tectonics batch: solverIt20_20k

- Date: 2026-12-10 13:38
- Seeds: 1, 2, 3
- Settings: scene PlanetTectonicsMesh; ~20000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 0.891 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 22.1 ± 5.5 (15.8..25.4) | 25.6 ± 2.4 (22.9..27.4) | 28.3 ± 3.1 (24.7..30.3) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.2 ± 0.2 (0.0..0.4) | 0.3 ± 0.2 (0.1..0.6) |
| continents | 2.0 ± 1.0 (1.0..3.0) | 3.3 ± 1.5 (2.0..5.0) | 3.3 ± 0.6 (3.0..4.0) |
| fragments | 25.3 ± 2.5 (23.0..28.0) | 21.3 ± 9.6 (11.0..30.0) | 11.0 ± 3.6 (7.0..14.0) |
| largest region % of surface | 16.5 ± 9.0 (6.1..22.5) | 16.9 ± 6.7 (11.1..24.2) | 19.7 ± 5.0 (15.7..25.3) |
| largest share of continental % | 70 ± 27 (39..90) | 65 ± 23 (48..92) | 70 ± 17 (52..85) |
| aggregation | 0.43 ± 0.15 (0.31..0.60) | 0.51 ± 0.05 (0.47..0.56) | 0.38 ± 0.11 (0.26..0.46) |
| continental thickness km | 41.7 ± 0.7 (41.0..42.4) | 42.7 ± 3.7 (38.8..46.2) | 42.9 ± 2.3 (40.3..44.7) |
| oceanic thickness km | 9.5 ± 0.8 (8.6..10.1) | 6.9 ± 0.6 (6.4..7.6) | 7.2 ± 0.7 (6.4..7.7) |
| elevation contrast km | 6.08 ± 0.15 (5.92..6.20) | 6.75 ± 0.54 (6.33..7.36) | 6.64 ± 0.03 (6.62..6.68) |
| continental age Myr | 486 ± 3 (482..489) | 915 ± 7 (908..923) | 1266 ± 28 (1235..1290) |
| oceanic age Myr | 365 ± 59 (313..429) | 351 ± 45 (318..402) | 223 ± 85 (173..322) |
| continental speed / velRef | 0.40 ± 0.08 (0.31..0.46) | 0.23 ± 0.10 (0.12..0.30) | 0.30 ± 0.06 (0.24..0.37) |
| |ledger residual| | 2.1E-009 ± 1.0E-009 (9.6E-010..2.9E-009) | 1.7E-009 ± 1.4E-009 (9.2E-011..2.9E-009) | 4.9E-009 ± 3.8E-009 (1.1E-009..8.7E-009) |
| live convection cells | 11.3 ± 1.2 (10.0..12.0) | 10.7 ± 0.6 (10.0..11.0) | 11.7 ± 0.6 (11.0..12.0) |
| cell temp jitter / step | 0.003 ± 0.000 (0.003..0.003) | 0.003 ± 0.001 (0.002..0.004) | 0.004 ± 0.000 (0.004..0.004) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | corr@1000 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 1.96 | 0.62 | 0.92 | 0.78 | 0.58 | NaN | 0.54 | 0.59 | 2.2 | 14.1 | ok | 171 | 9 |
| 2 | 2.08 | 0.65 | 0.94 | 0.80 | 0.61 | NaN | 0.46 | 0.50 | 3.2 | 32.4 | ok | 164 | 9 |
| 3 | 2.16 | 0.50 | 0.91 | 0.72 | 0.44 | NaN | 0.40 | 0.47 | 3.4 | 22.1 | ok | 169 | 9 |
| **mean** | 2.07 | 0.59 | 0.92 | 0.77 | 0.55 | NaN | 0.46 | 0.52 | 2.9 | 22.9 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | 0.07 (450 Myr) | – |
| 2 | 0.12 (450 Myr) | – |
| 3 | 0.11 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.97 | 0.64 |
| 100 | 0.92 | 0.51 |
| 150 | 0.87 | 0.42 |
| 200 | 0.82 | 0.34 |
| 250 | 0.77 | 0.26 |
| 300 | 0.72 | 0.21 |
| 350 | 0.67 | 0.16 |
| 400 | 0.63 | 0.13 |
| 450 | 0.59 | 0.10 |

## Final region sizes (% of surface, largest first)

- seed 1: 25.3, 1.8, 1.3, 1.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, … (15 regions)
- seed 2: 18.2, 3.0, 2.8, 0.1, 0.1, 0.1, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, … (17 regions)
- seed 3: 15.7, 6.7, 5.5, 2.1, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0
