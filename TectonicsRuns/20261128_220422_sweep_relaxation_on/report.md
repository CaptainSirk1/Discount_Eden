# Tectonics batch: sweep_relaxation_on

- Date: 2026-11-28 22:05
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 24.5 ± 1.7 (23.3..25.7) | 28.9 ± 4.5 (25.7..32.2) | 28.7 ± 0.7 (28.2..29.3) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.1 (0.0..0.1) |
| continents | 2.0 ± 0.0 (2.0..2.0) | 1.0 ± 0.0 (1.0..1.0) | 2.5 ± 0.7 (2.0..3.0) |
| fragments | 13.0 ± 1.4 (12.0..14.0) | 6.5 ± 0.7 (6.0..7.0) | 9.0 ± 5.7 (5.0..13.0) |
| largest region % of surface | 19.8 ± 1.7 (18.6..21.0) | 27.9 ± 4.8 (24.5..31.2) | 21.7 ± 3.4 (19.3..24.1) |
| largest share of continental % | 81 ± 2 (80..82) | 96 ± 1 (95..97) | 76 ± 14 (66..85) |
| aggregation | 0.54 ± 0.10 (0.47..0.61) | 0.60 ± 0.09 (0.53..0.66) | 0.44 ± 0.03 (0.42..0.46) |
| continental thickness km | 39.4 ± 0.4 (39.1..39.7) | 42.6 ± 6.1 (38.3..46.9) | 37.7 ± 1.8 (36.4..39.0) |
| oceanic thickness km | 10.7 ± 0.4 (10.4..11.0) | 6.9 ± 0.7 (6.4..7.4) | 8.6 ± 0.7 (8.1..9.1) |
| elevation contrast km | 5.64 ± 0.10 (5.57..5.71) | 6.97 ± 0.88 (6.34..7.59) | 5.79 ± 0.40 (5.51..6.08) |
| continental age Myr | 482 ± 1 (482..483) | 928 ± 29 (908..949) | 1414 ± 13 (1405..1424) |
| oceanic age Myr | 382 ± 52 (346..419) | 520 ± 189 (386..654) | 598 ± 28 (578..617) |
| continental speed / velRef | 0.88 ± 0.63 (0.43..1.33) | 0.32 ± 0.15 (0.22..0.43) | 0.68 ± 0.21 (0.54..0.83) |
| |ledger residual| | 1.3E-008 ± 1.2E-008 (4.9E-009..2.2E-008) | 9.2E-009 ± 1.1E-008 (1.2E-009..1.7E-008) | 1.3E-008 ± 3.9E-009 (9.9E-009..1.5E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.006 ± 0.000 (0.006..0.006) | 0.008 ± 0.001 (0.007..0.009) | 0.007 ± 0.001 (0.007..0.008) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.25 | 0.23 | 0.80 | 0.48 | 0.17 | 0.47 | 0.53 | 1.8 | 5.2 | ok | 39 | 38 |
| 2 | 2.43 | 0.59 | 0.83 | 0.68 | 0.56 | 0.61 | 0.70 | 1.7 | 10.5 | ok | 40 | 38 |
| **mean** | 2.34 | 0.41 | 0.82 | 0.58 | 0.36 | 0.54 | 0.62 | 1.8 | 7.9 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | 0.12 (450 Myr) | – |
| 2 | -0.10 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.92 | 0.73 |
| 100 | 0.82 | 0.49 |
| 150 | 0.72 | 0.33 |
| 200 | 0.65 | 0.26 |
| 250 | 0.58 | 0.20 |
| 300 | 0.53 | 0.15 |
| 350 | 0.49 | 0.11 |
| 400 | 0.45 | 0.07 |
| 450 | 0.41 | 0.01 |

## Final region sizes (% of surface, largest first)

- seed 1: 24.1, 3.4, 0.1, 0.1, 0.0, 0.0, 0.0
- seed 2: 19.3, 4.8, 1.7, 0.8, 0.4, 0.2, 0.2, 0.1, 0.1, 0.1, 0.1, 0.1, … (16 regions)
