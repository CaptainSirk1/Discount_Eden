# Tectonics batch: sweep_plateCoherenceRad_lo

- Date: 2026-11-28 18:17
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 25.1 ± 5.0 (21.5..28.6) | 29.2 ± 2.9 (27.1..31.2) | 28.1 ± 1.1 (27.3..28.8) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.3 ± 0.1 (0.2..0.3) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 1.5 ± 0.7 (1.0..2.0) | 1.5 ± 0.7 (1.0..2.0) |
| fragments | 3.0 ± 2.8 (1.0..5.0) | 11.0 ± 7.1 (6.0..16.0) | 2.5 ± 0.7 (2.0..3.0) |
| largest region % of surface | 24.2 ± 5.0 (20.6..27.7) | 25.7 ± 0.1 (25.6..25.7) | 25.5 ± 1.7 (24.3..26.7) |
| largest share of continental % | 96 ± 1 (96..97) | 88 ± 9 (82..94) | 91 ± 9 (84..98) |
| aggregation | 0.62 ± 0.15 (0.51..0.72) | 0.52 ± 0.05 (0.48..0.55) | 0.58 ± 0.01 (0.57..0.58) |
| continental thickness km | 44.5 ± 1.0 (43.7..45.2) | 40.4 ± 1.3 (39.5..41.3) | 43.2 ± 6.8 (38.4..48.0) |
| oceanic thickness km | 9.1 ± 0.5 (8.8..9.5) | 7.9 ± 1.1 (7.1..8.7) | 5.9 ± 0.1 (5.8..6.0) |
| elevation contrast km | 6.55 ± 0.13 (6.46..6.64) | 6.20 ± 0.31 (5.99..6.42) | 7.16 ± 0.76 (6.62..7.70) |
| continental age Myr | 478 ± 8 (472..484) | 862 ± 53 (824..900) | 1248 ± 4 (1245..1250) |
| oceanic age Myr | 289 ± 62 (246..333) | 296 ± 58 (255..338) | 352 ± 84 (293..412) |
| continental speed / velRef | 0.64 ± 0.05 (0.60..0.67) | 0.68 ± 0.60 (0.25..1.11) | 0.42 ± 0.40 (0.14..0.71) |
| |ledger residual| | 4.9E-009 ± 1.8E-009 (3.6E-009..6.2E-009) | 7.9E-009 ± 2.3E-009 (6.3E-009..9.6E-009) | 9.1E-009 ± 5.9E-009 (4.9E-009..1.3E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.005 ± 0.001 (0.005..0.006) | 0.007 ± 0.001 (0.006..0.007) | 0.007 ± 0.002 (0.005..0.009) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.88 | -0.11 | 0.77 | 0.32 | -0.18 | 0.53 | 0.57 | 1.5 | 6.7 | ok | 43 | 35 |
| 2 | 3.45 | 0.20 | 0.64 | 0.39 | 0.14 | 0.51 | 0.61 | 1.4 | 5.7 | ok | 41 | 37 |
| **mean** | 3.16 | 0.04 | 0.70 | 0.36 | -0.02 | 0.52 | 0.59 | 1.5 | 6.2 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | 0.14 (450 Myr) | – |
| 2 | -0.06 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.87 | 0.75 |
| 100 | 0.70 | 0.58 |
| 150 | 0.57 | 0.44 |
| 200 | 0.46 | 0.33 |
| 250 | 0.36 | 0.25 |
| 300 | 0.26 | 0.18 |
| 350 | 0.18 | 0.12 |
| 400 | 0.10 | 0.07 |
| 450 | 0.03 | 0.04 |

## Final region sizes (% of surface, largest first)

- seed 1: 24.3, 3.5, 0.5, 0.2, 0.2
- seed 2: 26.7, 0.4, 0.0
