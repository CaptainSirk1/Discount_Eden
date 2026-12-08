# Tectonics batch: sweep_compressiveStressWeight_lo

- Date: 2026-11-28 18:20
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 28.1 ± 2.8 (26.1..30.0) | 27.8 ± 5.2 (24.1..31.5) | 30.3 ± 2.9 (28.2..32.4) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.1 ± 0.0 (0.0..0.1) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 2.5 ± 2.1 (1.0..4.0) | 3.0 ± 1.4 (2.0..4.0) |
| fragments | 7.0 ± 5.7 (3.0..11.0) | 5.0 ± 5.7 (1.0..9.0) | 3.0 ± 4.2 (0.0..6.0) |
| largest region % of surface | 25.8 ± 4.6 (22.6..29.1) | 23.4 ± 0.5 (23.0..23.7) | 25.4 ± 2.2 (23.8..26.9) |
| largest share of continental % | 92 ± 7 (87..97) | 86 ± 18 (73..98) | 84 ± 1 (83..84) |
| aggregation | 0.58 ± 0.02 (0.57..0.59) | 0.54 ± 0.21 (0.39..0.68) | 0.55 ± 0.01 (0.54..0.56) |
| continental thickness km | 43.1 ± 1.0 (42.4..43.8) | 46.1 ± 6.4 (41.6..50.7) | 43.7 ± 0.8 (43.2..44.3) |
| oceanic thickness km | 8.8 ± 0.2 (8.7..9.0) | 7.5 ± 1.8 (6.3..8.8) | 6.7 ± 0.1 (6.6..6.7) |
| elevation contrast km | 6.28 ± 0.34 (6.04..6.52) | 7.07 ± 1.50 (6.01..8.13) | 6.96 ± 0.08 (6.90..7.01) |
| continental age Myr | 476 ± 3 (474..478) | 885 ± 26 (866..903) | 1258 ± 28 (1238..1278) |
| oceanic age Myr | 236 ± 20 (223..250) | 323 ± 30 (302..345) | 253 ± 93 (188..319) |
| continental speed / velRef | 1.22 ± 0.76 (0.68..1.76) | 0.72 ± 0.65 (0.26..1.18) | 0.61 ± 0.10 (0.53..0.68) |
| |ledger residual| | 3.1E-009 ± 1.1E-009 (2.3E-009..3.8E-009) | 7.6E-009 ± 3.3E-009 (5.3E-009..9.9E-009) | 3.9E-009 ± 2.7E-009 (1.9E-009..5.8E-009) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.006 ± 0.001 (0.005..0.006) | 0.007 ± 0.000 (0.007..0.007) | 0.008 ± 0.001 (0.007..0.009) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 3.00 | -0.10 | 0.70 | 0.25 | -0.18 | 0.51 | 0.58 | 2.9 | 5.1 | ok | 46 | 33 |
| 2 | 3.42 | 0.15 | 0.65 | 0.32 | 0.03 | 0.58 | 0.69 | 1.6 | 5.6 | ok | 42 | 35 |
| **mean** | 3.21 | 0.02 | 0.67 | 0.29 | -0.08 | 0.54 | 0.64 | 2.2 | 5.3 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | 0.10 (450 Myr) | – |
| 2 | -0.10 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.86 | 0.71 |
| 100 | 0.67 | 0.50 |
| 150 | 0.51 | 0.32 |
| 200 | 0.39 | 0.20 |
| 250 | 0.29 | 0.11 |
| 300 | 0.20 | 0.06 |
| 350 | 0.12 | 0.02 |
| 400 | 0.05 | 0.01 |
| 450 | -0.01 | 0.00 |

## Final region sizes (% of surface, largest first)

- seed 1: 26.9, 2.3, 1.7, 1.2
- seed 2: 23.8, 2.1, 0.5, 0.3, 0.3, 0.2, 0.1, 0.1
