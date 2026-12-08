# Tectonics batch: sweep_faultThreshold_hi

- Date: 2026-11-28 20:41
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 26.5 ± 0.7 (26.0..27.0) | 27.0 ± 3.0 (24.9..29.2) | 28.7 ± 2.5 (27.0..30.5) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.1 ± 0.1 (0.0..0.2) | 0.1 ± 0.0 (0.1..0.1) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 1.5 ± 0.7 (1.0..2.0) | 1.5 ± 0.7 (1.0..2.0) |
| fragments | 5.0 ± 2.8 (3.0..7.0) | 7.0 ± 4.2 (4.0..10.0) | 2.0 ± 1.4 (1.0..3.0) |
| largest region % of surface | 24.3 ± 2.4 (22.6..26.0) | 25.2 ± 1.5 (24.2..26.3) | 26.8 ± 3.0 (24.8..28.9) |
| largest share of continental % | 92 ± 7 (87..96) | 94 ± 5 (90..97) | 93 ± 2 (92..95) |
| aggregation | 0.53 ± 0.08 (0.48..0.59) | 0.62 ± 0.12 (0.54..0.71) | 0.61 ± 0.02 (0.59..0.63) |
| continental thickness km | 42.3 ± 8.8 (36.1..48.5) | 46.1 ± 1.6 (45.0..47.3) | 45.4 ± 1.3 (44.5..46.3) |
| oceanic thickness km | 9.3 ± 1.0 (8.5..10.0) | 7.0 ± 1.5 (6.0..8.1) | 6.0 ± 0.2 (5.8..6.1) |
| elevation contrast km | 6.18 ± 1.31 (5.25..7.11) | 7.15 ± 0.70 (6.66..7.65) | 7.48 ± 0.18 (7.35..7.60) |
| continental age Myr | 479 ± 0 (478..479) | 875 ± 22 (859..890) | 1258 ± 45 (1226..1290) |
| oceanic age Myr | 265 ± 15 (254..276) | 321 ± 66 (274..367) | 292 ± 85 (232..352) |
| continental speed / velRef | 1.16 ± 0.57 (0.76..1.56) | 0.82 ± 0.52 (0.45..1.19) | 0.46 ± 0.02 (0.44..0.48) |
| |ledger residual| | 8.0E-009 ± 8.7E-009 (1.9E-009..1.4E-008) | 4.0E-009 ± 5.7E-010 (3.6E-009..4.4E-009) | 5.9E-009 ± 2.4E-009 (4.2E-009..7.6E-009) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.005 ± 0.000 (0.005..0.005) | 0.008 ± 0.000 (0.008..0.008) | 0.007 ± 0.001 (0.006..0.008) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 3.13 | -0.24 | 0.74 | 0.21 | -0.31 | 0.58 | 0.63 | 1.3 | 5.3 | ok | 42 | 36 |
| 2 | 3.20 | 0.27 | 0.63 | 0.29 | -0.07 | 0.59 | 0.71 | 1.7 | 5.0 | ok | 40 | 37 |
| **mean** | 3.16 | 0.01 | 0.69 | 0.25 | -0.19 | 0.58 | 0.67 | 1.5 | 5.2 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | 0.02 (450 Myr) | – |
| 2 | -0.19 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.87 | 0.77 |
| 100 | 0.69 | 0.58 |
| 150 | 0.53 | 0.44 |
| 200 | 0.39 | 0.33 |
| 250 | 0.25 | 0.23 |
| 300 | 0.12 | 0.14 |
| 350 | 0.01 | 0.06 |
| 400 | -0.07 | -0.03 |
| 450 | -0.14 | -0.08 |

## Final region sizes (% of surface, largest first)

- seed 1: 28.9, 0.9, 0.3, 0.2
- seed 2: 24.8, 1.3, 0.5
