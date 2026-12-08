# Tectonics batch: sweep_strengthSolveIterations_lo

- Date: 2026-11-28 21:54
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 25.1 ± 3.1 (22.8..27.3) | 27.5 ± 7.8 (22.0..33.0) | 31.0 ± 3.8 (28.3..33.7) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.1 ± 0.1 (0.0..0.2) | 0.1 ± 0.0 (0.1..0.1) |
| continents | 1.5 ± 0.7 (1.0..2.0) | 1.5 ± 0.7 (1.0..2.0) | 1.5 ± 0.7 (1.0..2.0) |
| fragments | 9.0 ± 5.7 (5.0..13.0) | 6.0 ± 2.8 (4.0..8.0) | 2.0 ± 2.8 (0.0..4.0) |
| largest region % of surface | 21.4 ± 4.8 (18.0..24.8) | 24.2 ± 4.1 (21.3..27.2) | 28.4 ± 4.2 (25.5..31.4) |
| largest share of continental % | 85 ± 8 (79..91) | 90 ± 10 (82..97) | 92 ± 2 (90..93) |
| aggregation | 0.61 ± 0.01 (0.61..0.62) | 0.60 ± 0.16 (0.48..0.71) | 0.49 ± 0.02 (0.48..0.50) |
| continental thickness km | 44.7 ± 4.0 (41.8..47.6) | 45.6 ± 7.9 (40.0..51.3) | 41.5 ± 0.8 (41.0..42.1) |
| oceanic thickness km | 9.0 ± 0.4 (8.7..9.3) | 7.6 ± 1.8 (6.3..8.9) | 7.2 ± 0.0 (7.1..7.2) |
| elevation contrast km | 6.42 ± 0.73 (5.90..6.94) | 6.98 ± 1.61 (5.84..8.12) | 6.58 ± 0.10 (6.51..6.65) |
| continental age Myr | 476 ± 4 (473..479) | 879 ± 31 (858..901) | 1260 ± 57 (1219..1300) |
| oceanic age Myr | 246 ± 10 (239..253) | 312 ± 35 (287..337) | 264 ± 85 (204..324) |
| continental speed / velRef | 1.22 ± 0.70 (0.73..1.72) | 0.73 ± 0.46 (0.40..1.06) | 0.50 ± 0.12 (0.42..0.59) |
| |ledger residual| | 8.9E-009 ± 8.5E-009 (2.9E-009..1.5E-008) | 2.8E-009 ± 3.3E-009 (4.8E-010..5.2E-009) | 8.3E-009 ± 6.2E-009 (3.9E-009..1.3E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.006 ± 0.001 (0.005..0.006) | 0.007 ± 0.000 (0.007..0.007) | 0.008 ± 0.001 (0.007..0.008) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.77 | -0.07 | 0.75 | 0.30 | -0.13 | 0.51 | 0.62 | 2.0 | 5.6 | ok | 29 | 52 |
| 2 | 3.75 | 0.10 | 0.64 | 0.28 | -0.01 | 0.57 | 0.72 | 1.8 | 5.8 | ok | 27 | 56 |
| **mean** | 3.26 | 0.02 | 0.69 | 0.29 | -0.07 | 0.54 | 0.67 | 1.9 | 5.7 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.02 (450 Myr) | – |
| 2 | -0.07 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.88 | 0.74 |
| 100 | 0.69 | 0.56 |
| 150 | 0.53 | 0.41 |
| 200 | 0.40 | 0.28 |
| 250 | 0.29 | 0.18 |
| 300 | 0.19 | 0.10 |
| 350 | 0.11 | 0.03 |
| 400 | 0.05 | -0.01 |
| 450 | -0.02 | -0.05 |

## Final region sizes (% of surface, largest first)

- seed 1: 31.4, 0.8, 0.7, 0.2, 0.2
- seed 2: 25.5, 2.5
