# Tectonics batch: sweep_subductionCool_hi

- Date: 2026-11-28 19:58
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 25.2 ± 2.5 (23.4..26.9) | 23.7 ± 7.8 (18.2..29.2) | 25.8 ± 4.9 (22.3..29.3) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.1 ± 0.1 (0.0..0.1) | 0.1 ± 0.0 (0.1..0.2) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 1.5 ± 0.7 (1.0..2.0) | 1.5 ± 0.7 (1.0..2.0) |
| fragments | 7.0 ± 1.4 (6.0..8.0) | 4.5 ± 0.7 (4.0..5.0) | 0.0 ± 0.0 (0.0..0.0) |
| largest region % of surface | 23.2 ± 4.0 (20.4..26.0) | 21.9 ± 6.4 (17.4..26.5) | 25.0 ± 3.8 (22.3..27.7) |
| largest share of continental % | 92 ± 7 (87..97) | 93 ± 3 (91..95) | 97 ± 4 (94..100) |
| aggregation | 0.63 ± 0.05 (0.59..0.66) | 0.68 ± 0.12 (0.59..0.76) | 0.68 ± 0.10 (0.61..0.75) |
| continental thickness km | 46.1 ± 3.6 (43.6..48.6) | 51.7 ± 8.1 (46.0..57.5) | 48.8 ± 0.4 (48.5..49.0) |
| oceanic thickness km | 8.8 ± 0.1 (8.7..8.8) | 6.9 ± 1.2 (6.0..7.7) | 5.7 ± 0.2 (5.6..5.8) |
| elevation contrast km | 6.66 ± 0.51 (6.30..7.02) | 7.90 ± 1.29 (6.99..8.81) | 7.88 ± 0.12 (7.79..7.96) |
| continental age Myr | 475 ± 5 (472..478) | 861 ± 26 (843..879) | 1257 ± 47 (1223..1290) |
| oceanic age Myr | 241 ± 0 (241..241) | 317 ± 106 (242..392) | 371 ± 99 (300..441) |
| continental speed / velRef | 1.27 ± 0.63 (0.83..1.72) | 0.84 ± 0.05 (0.81..0.88) | 0.53 ± 0.06 (0.49..0.58) |
| |ledger residual| | 1.6E-009 ± 6.8E-010 (1.1E-009..2.1E-009) | 1.1E-008 ± 1.1E-008 (3.7E-009..1.9E-008) | 2.3E-008 ± 2.2E-008 (7.4E-009..3.9E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.004 ± 0.000 (0.004..0.004) | 0.008 ± 0.000 (0.007..0.008) | 0.007 ± 0.000 (0.007..0.008) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 3.24 | -0.30 | 0.71 | 0.14 | -0.35 | 0.59 | 0.64 | 1.7 | 6.2 | ok | 41 | 37 |
| 2 | 2.73 | 0.62 | 0.74 | 0.35 | 0.10 | 0.74 | 0.78 | 1.0 | 3.3 | ok | 40 | 38 |
| **mean** | 2.98 | 0.16 | 0.73 | 0.25 | -0.13 | 0.66 | 0.71 | 1.3 | 4.8 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.01 (450 Myr) | – |
| 2 | -0.26 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.90 | 0.76 |
| 100 | 0.73 | 0.55 |
| 150 | 0.56 | 0.40 |
| 200 | 0.40 | 0.28 |
| 250 | 0.25 | 0.18 |
| 300 | 0.11 | 0.09 |
| 350 | 0.00 | 0.01 |
| 400 | -0.07 | -0.07 |
| 450 | -0.11 | -0.13 |

## Final region sizes (% of surface, largest first)

- seed 1: 27.7, 1.5
- seed 2: 22.3
