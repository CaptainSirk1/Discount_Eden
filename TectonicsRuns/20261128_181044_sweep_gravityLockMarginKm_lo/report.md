# Tectonics batch: sweep_gravityLockMarginKm_lo

- Date: 2026-11-28 18:12
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 27.0 ± 0.8 (26.4..27.5) | 27.2 ± 3.0 (25.1..29.3) | 27.8 ± 2.0 (26.4..29.2) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.1 ± 0.1 (0.0..0.1) | 0.0 ± 0.0 (0.0..0.0) |
| continents | 1.5 ± 0.7 (1.0..2.0) | 1.5 ± 0.7 (1.0..2.0) | 2.0 ± 0.0 (2.0..2.0) |
| fragments | 5.0 ± 5.7 (1.0..9.0) | 6.0 ± 0.0 (6.0..6.0) | 0.5 ± 0.7 (0.0..1.0) |
| largest region % of surface | 21.9 ± 6.6 (17.3..26.6) | 24.8 ± 1.1 (24.0..25.6) | 25.6 ± 1.7 (24.3..26.8) |
| largest share of continental % | 81 ± 22 (65..97) | 92 ± 6 (87..96) | 92 ± 0 (92..92) |
| aggregation | 0.52 ± 0.08 (0.46..0.58) | 0.64 ± 0.10 (0.57..0.71) | 0.59 ± 0.03 (0.57..0.61) |
| continental thickness km | 41.9 ± 8.2 (36.1..47.7) | 46.2 ± 1.5 (45.1..47.2) | 48.1 ± 1.8 (46.9..49.4) |
| oceanic thickness km | 9.4 ± 1.0 (8.6..10.1) | 7.2 ± 1.4 (6.2..8.2) | 6.3 ± 0.4 (6.0..6.5) |
| elevation contrast km | 6.08 ± 1.27 (5.19..6.98) | 7.13 ± 0.67 (6.66..7.61) | 7.76 ± 0.28 (7.57..7.96) |
| continental age Myr | 478 ± 1 (478..479) | 875 ± 27 (856..894) | 1247 ± 1 (1246..1247) |
| oceanic age Myr | 263 ± 10 (255..270) | 322 ± 85 (262..382) | 270 ± 38 (243..297) |
| continental speed / velRef | 1.17 ± 0.57 (0.76..1.57) | 0.80 ± 0.64 (0.35..1.26) | 0.20 ± 0.13 (0.11..0.29) |
| |ledger residual| | 6.7E-009 ± 5.6E-010 (6.3E-009..7.1E-009) | 4.0E-009 ± 9.0E-010 (3.4E-009..4.7E-009) | 5.0E-009 ± 6.3E-009 (5.6E-010..9.5E-009) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.005 ± 0.000 (0.005..0.005) | 0.008 ± 0.000 (0.008..0.008) | 0.007 ± 0.000 (0.007..0.008) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 3.09 | -0.20 | 0.73 | 0.25 | -0.27 | 0.58 | 0.63 | 1.8 | 3.8 | ok | 41 | 36 |
| 2 | 2.96 | 0.23 | 0.69 | 0.35 | -0.01 | 0.59 | 0.71 | 1.7 | 6.0 | ok | 41 | 37 |
| **mean** | 3.03 | 0.01 | 0.71 | 0.30 | -0.14 | 0.59 | 0.67 | 1.7 | 4.9 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | 0.06 (450 Myr) | – |
| 2 | -0.18 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.88 | 0.70 |
| 100 | 0.71 | 0.50 |
| 150 | 0.56 | 0.37 |
| 200 | 0.43 | 0.26 |
| 250 | 0.30 | 0.18 |
| 300 | 0.18 | 0.11 |
| 350 | 0.07 | 0.04 |
| 400 | -0.02 | -0.02 |
| 450 | -0.09 | -0.06 |

## Final region sizes (% of surface, largest first)

- seed 1: 26.8, 2.1, 0.3
- seed 2: 24.3, 1.9
