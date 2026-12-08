# Tectonics batch: sweep_convectionStrength_hi

- Date: 2026-11-28 19:41
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 0.911 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 10.2 ± 5.9 (6.0..14.3) | 6.8 ± 2.1 (5.3..8.3) | 6.6 ± 3.9 (3.8..9.3) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.1 (0.0..0.1) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 1.0 ± 0.0 (1.0..1.0) | 1.0 ± 0.0 (1.0..1.0) |
| fragments | 0.0 ± 0.0 (0.0..0.0) | 1.5 ± 0.7 (1.0..2.0) | 1.0 ± 1.4 (0.0..2.0) |
| largest region % of surface | 9.9 ± 5.8 (5.8..14.0) | 6.5 ± 1.9 (5.2..7.8) | 6.0 ± 3.4 (3.6..8.4) |
| largest share of continental % | 97 ± 1 (96..98) | 96 ± 2 (94..97) | 92 ± 4 (90..95) |
| aggregation | 0.86 ± 0.06 (0.82..0.90) | 0.90 ± 0.05 (0.86..0.94) | 0.88 ± 0.08 (0.82..0.93) |
| continental thickness km | 69.8 ± 5.7 (65.8..73.8) | 74.3 ± 14.5 (64.0..84.5) | 59.2 ± 4.4 (56.1..62.3) |
| oceanic thickness km | 7.2 ± 0.1 (7.1..7.2) | 7.2 ± 0.1 (7.1..7.3) | 7.2 ± 0.1 (7.2..7.3) |
| elevation contrast km | 9.56 ± 0.57 (9.15..9.96) | 10.05 ± 1.57 (8.94..11.16) | 8.31 ± 0.41 (8.02..8.60) |
| continental age Myr | 393 ± 44 (361..424) | 585 ± 84 (526..645) | 555 ± 266 (367..743) |
| oceanic age Myr | 111 ± 18 (98..124) | 116 ± 25 (98..134) | 115 ± 17 (103..127) |
| continental speed / velRef | 1.31 ± 0.34 (1.07..1.55) | 1.22 ± 0.90 (0.59..1.86) | 1.17 ± 0.60 (0.74..1.59) |
| |ledger residual| | 3.9E-008 ± 4.6E-008 (6.2E-009..7.1E-008) | 3.6E-008 ± 4.6E-008 (3.5E-009..6.9E-008) | 5.9E-008 ± 2.3E-008 (4.3E-008..7.5E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 10.5 ± 0.7 (10.0..11.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.003 ± 0.001 (0.003..0.004) | 0.005 ± 0.000 (0.004..0.005) | 0.003 ± 0.001 (0.002..0.004) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 5.98 | -0.02 | 0.54 | 0.00 | -0.02 | 0.91 | 0.96 | 1.0 | 0.1 | ok | 80 | 19 |
| 2 | 5.21 | 0.07 | 0.65 | 0.33 | -0.03 | 0.87 | 0.92 | 1.0 | 1.0 | ok | 79 | 19 |
| **mean** | 5.60 | 0.03 | 0.59 | 0.17 | -0.02 | 0.89 | 0.94 | 1.0 | 0.5 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.04 (300 Myr) | 0.00 (450 Myr) |
| 2 | -0.01 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.81 | 0.58 |
| 100 | 0.59 | 0.34 |
| 150 | 0.41 | 0.21 |
| 200 | 0.27 | 0.10 |
| 250 | 0.17 | 0.04 |
| 300 | 0.10 | 0.01 |
| 350 | 0.05 | 0.01 |
| 400 | 0.01 | 0.00 |
| 450 | -0.01 | 0.00 |

## Final region sizes (% of surface, largest first)

- seed 1: 3.6
- seed 2: 8.4, 0.4, 0.4
