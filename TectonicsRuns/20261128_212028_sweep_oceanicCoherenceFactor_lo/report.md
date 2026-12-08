# Tectonics batch: sweep_oceanicCoherenceFactor_lo

- Date: 2026-11-28 21:21
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 27.8 ± 1.6 (26.6..29.0) | 28.8 ± 5.9 (24.6..33.0) | 31.2 ± 5.8 (27.1..35.4) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.2 ± 0.3 (0.0..0.4) | 0.2 ± 0.1 (0.1..0.3) |
| continents | 2.0 ± 1.4 (1.0..3.0) | 2.0 ± 1.4 (1.0..3.0) | 2.0 ± 1.4 (1.0..3.0) |
| fragments | 3.5 ± 3.5 (1.0..6.0) | 4.0 ± 1.4 (3.0..5.0) | 3.5 ± 2.1 (2.0..5.0) |
| largest region % of surface | 23.6 ± 7.2 (18.4..28.7) | 26.3 ± 3.1 (24.1..28.5) | 27.1 ± 2.4 (25.4..28.8) |
| largest share of continental % | 84 ± 21 (69..99) | 92 ± 8 (86..98) | 87 ± 9 (81..94) |
| aggregation | 0.55 ± 0.06 (0.51..0.59) | 0.55 ± 0.25 (0.37..0.72) | 0.57 ± 0.15 (0.46..0.67) |
| continental thickness km | 42.0 ± 6.7 (37.3..46.8) | 46.0 ± 4.3 (43.0..49.0) | 43.4 ± 2.2 (41.9..44.9) |
| oceanic thickness km | 9.4 ± 0.8 (8.8..9.9) | 7.6 ± 1.2 (6.8..8.4) | 7.6 ± 1.1 (6.8..8.4) |
| elevation contrast km | 6.07 ± 1.01 (5.35..6.78) | 6.95 ± 1.07 (6.19..7.70) | 6.75 ± 0.14 (6.65..6.85) |
| continental age Myr | 477 ± 0 (477..477) | 852 ± 23 (836..869) | 1230 ± 32 (1207..1253) |
| oceanic age Myr | 222 ± 13 (213..232) | 223 ± 2 (222..224) | 316 ± 118 (233..399) |
| continental speed / velRef | 1.05 ± 0.63 (0.61..1.50) | 0.72 ± 0.31 (0.50..0.94) | 0.31 ± 0.13 (0.22..0.40) |
| |ledger residual| | 2.2E-009 ± 1.1E-010 (2.1E-009..2.3E-009) | 6.3E-009 ± 1.2E-009 (5.5E-009..7.1E-009) | 4.9E-009 ± 6.0E-009 (6.9E-010..9.2E-009) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.005 ± 0.000 (0.005..0.005) | 0.008 ± 0.000 (0.008..0.009) | 0.007 ± 0.000 (0.007..0.008) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.67 | -0.05 | 0.77 | 0.32 | -0.14 | 0.47 | 0.60 | 2.5 | 3.4 | ok | 42 | 36 |
| 2 | 3.05 | 0.14 | 0.70 | 0.42 | 0.09 | 0.63 | 0.73 | 1.5 | 5.5 | ok | 41 | 36 |
| **mean** | 2.86 | 0.05 | 0.73 | 0.37 | -0.03 | 0.55 | 0.66 | 2.0 | 4.4 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.13 (450 Myr) | – |
| 2 | -0.12 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.89 | 0.76 |
| 100 | 0.73 | 0.58 |
| 150 | 0.60 | 0.43 |
| 200 | 0.48 | 0.30 |
| 250 | 0.37 | 0.16 |
| 300 | 0.27 | 0.07 |
| 350 | 0.19 | -0.01 |
| 400 | 0.11 | -0.07 |
| 450 | 0.04 | -0.12 |

## Final region sizes (% of surface, largest first)

- seed 1: 28.8, 4.6, 1.8, 0.0, 0.0
- seed 2: 25.4, 0.7, 0.4, 0.1, 0.1, 0.0
