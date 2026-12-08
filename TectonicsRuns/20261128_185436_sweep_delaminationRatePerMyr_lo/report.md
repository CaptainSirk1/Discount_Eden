# Tectonics batch: sweep_delaminationRatePerMyr_lo

- Date: 2026-11-28 18:55
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 25.9 ± 2.0 (24.6..27.3) | 26.4 ± 4.3 (23.4..29.4) | 30.3 ± 0.2 (30.1..30.4) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.1 ± 0.1 (0.0..0.1) | 0.2 ± 0.1 (0.1..0.3) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 1.5 ± 0.7 (1.0..2.0) | 1.5 ± 0.7 (1.0..2.0) |
| fragments | 4.5 ± 4.9 (1.0..8.0) | 6.0 ± 7.1 (1.0..11.0) | 1.0 ± 1.4 (0.0..2.0) |
| largest region % of surface | 24.0 ± 3.5 (21.6..26.5) | 23.8 ± 1.2 (23.0..24.7) | 28.8 ± 1.2 (27.9..29.7) |
| largest share of continental % | 92 ± 6 (88..97) | 91 ± 10 (84..98) | 95 ± 5 (92..98) |
| aggregation | 0.61 ± 0.04 (0.59..0.64) | 0.60 ± 0.15 (0.50..0.71) | 0.53 ± 0.08 (0.48..0.59) |
| continental thickness km | 45.3 ± 3.4 (42.9..47.7) | 48.9 ± 6.1 (44.6..53.2) | 43.9 ± 2.8 (41.9..45.9) |
| oceanic thickness km | 9.0 ± 0.3 (8.8..9.2) | 7.3 ± 1.8 (6.0..8.5) | 6.4 ± 0.0 (6.4..6.5) |
| elevation contrast km | 6.53 ± 0.59 (6.11..6.94) | 7.38 ± 1.30 (6.46..8.30) | 7.12 ± 0.32 (6.89..7.34) |
| continental age Myr | 471 ± 12 (462..479) | 867 ± 29 (847..888) | 1217 ± 59 (1176..1259) |
| oceanic age Myr | 244 ± 11 (237..252) | 306 ± 71 (255..356) | 334 ± 80 (278..391) |
| continental speed / velRef | 1.29 ± 0.73 (0.78..1.80) | 0.97 ± 0.38 (0.71..1.24) | 0.49 ± 0.35 (0.24..0.74) |
| |ledger residual| | 4.0E-009 ± 3.2E-009 (1.7E-009..6.2E-009) | 9.3E-009 ± 9.8E-009 (2.4E-009..1.6E-008) | 1.3E-008 ± 3.3E-009 (1.1E-008..1.6E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.006 ± 0.001 (0.005..0.006) | 0.007 ± 0.001 (0.007..0.008) | 0.008 ± 0.001 (0.007..0.009) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.89 | -0.04 | 0.74 | 0.31 | -0.10 | 0.56 | 0.63 | 1.7 | 4.6 | ok | 41 | 36 |
| 2 | 3.48 | 0.07 | 0.66 | 0.24 | -0.02 | 0.55 | 0.72 | 1.2 | 4.8 | ok | 40 | 38 |
| **mean** | 3.18 | 0.02 | 0.70 | 0.27 | -0.06 | 0.56 | 0.67 | 1.5 | 4.7 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.13 (450 Myr) | – |
| 2 | -0.16 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.88 | 0.75 |
| 100 | 0.70 | 0.55 |
| 150 | 0.53 | 0.38 |
| 200 | 0.39 | 0.22 |
| 250 | 0.27 | 0.09 |
| 300 | 0.18 | -0.01 |
| 350 | 0.10 | -0.08 |
| 400 | 0.04 | -0.12 |
| 450 | -0.01 | -0.15 |

## Final region sizes (% of surface, largest first)

- seed 1: 27.9, 1.1, 0.6, 0.4
- seed 2: 29.7
