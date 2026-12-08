# Tectonics batch: sweep_temperatureNoise_null

- Date: 2026-11-28 10:58
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 26.8 ± 0.4 (26.5..27.1) | 27.8 ± 5.3 (24.0..31.5) | 30.2 ± 1.9 (28.9..31.5) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.1 (0.0..0.1) | 0.1 ± 0.1 (0.0..0.2) |
| continents | 1.5 ± 0.7 (1.0..2.0) | 1.0 ± 0.0 (1.0..1.0) | 2.5 ± 0.7 (2.0..3.0) |
| fragments | 4.0 ± 4.2 (1.0..7.0) | 4.5 ± 2.1 (3.0..6.0) | 1.5 ± 0.7 (1.0..2.0) |
| largest region % of surface | 19.4 ± 9.6 (12.7..26.2) | 26.3 ± 4.4 (23.2..29.4) | 24.8 ± 5.5 (21.0..28.7) |
| largest share of continental % | 72 ± 35 (48..97) | 95 ± 2 (93..96) | 82 ± 13 (73..91) |
| aggregation | 0.54 ± 0.09 (0.48..0.60) | 0.59 ± 0.19 (0.46..0.72) | 0.47 ± 0.10 (0.40..0.54) |
| continental thickness km | 42.2 ± 8.8 (36.0..48.5) | 46.0 ± 5.0 (42.5..49.5) | 44.2 ± 0.9 (43.5..44.8) |
| oceanic thickness km | 9.3 ± 1.1 (8.6..10.1) | 7.2 ± 1.4 (6.2..8.2) | 7.1 ± 0.7 (6.6..7.6) |
| elevation contrast km | 6.14 ± 1.33 (5.20..7.08) | 7.06 ± 1.06 (6.30..7.81) | 6.96 ± 0.46 (6.63..7.29) |
| continental age Myr | 479 ± 0 (479..479) | 871 ± 25 (854..888) | 1250 ± 66 (1203..1296) |
| oceanic age Myr | 265 ± 14 (255..275) | 297 ± 52 (261..334) | 284 ± 172 (163..406) |
| continental speed / velRef | 1.16 ± 0.56 (0.77..1.56) | 0.92 ± 0.38 (0.65..1.19) | 0.44 ± 0.35 (0.19..0.69) |
| |ledger residual| | 6.7E-009 ± 1.7E-009 (5.5E-009..7.9E-009) | 7.3E-009 ± 1.1E-009 (6.6E-009..8.1E-009) | 5.4E-009 ± 4.4E-009 (2.3E-009..8.5E-009) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.005 ± 0.000 (0.005..0.005) | 0.009 ± 0.001 (0.008..0.009) | 0.008 ± 0.001 (0.007..0.008) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.82 | -0.08 | 0.76 | 0.33 | -0.16 | 0.53 | 0.63 | 1.9 | 5.0 | ok | 42 | 36 |
| 2 | 3.21 | 0.23 | 0.65 | 0.38 | 0.14 | 0.57 | 0.72 | 1.6 | 5.0 | ok | 40 | 37 |
| **mean** | 3.02 | 0.08 | 0.71 | 0.35 | -0.01 | 0.55 | 0.67 | 1.7 | 5.0 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.04 (450 Myr) | – |
| 2 | -0.18 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.88 | 0.73 |
| 100 | 0.71 | 0.50 |
| 150 | 0.57 | 0.33 |
| 200 | 0.46 | 0.20 |
| 250 | 0.35 | 0.11 |
| 300 | 0.26 | 0.03 |
| 350 | 0.17 | -0.03 |
| 400 | 0.10 | -0.08 |
| 450 | 0.04 | -0.11 |

## Final region sizes (% of surface, largest first)

- seed 1: 28.7, 1.8, 0.7, 0.1
- seed 2: 21.0, 5.6, 1.8, 0.1
