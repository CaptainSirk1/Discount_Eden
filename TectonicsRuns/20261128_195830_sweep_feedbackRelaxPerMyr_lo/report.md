# Tectonics batch: sweep_feedbackRelaxPerMyr_lo

- Date: 2026-11-28 19:59
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 26.2 ± 1.9 (24.9..27.6) | 30.6 ± 2.2 (29.1..32.2) | 30.3 ± 0.3 (30.1..30.6) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.1) | 0.0 ± 0.0 (0.0..0.0) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 1.5 ± 0.7 (1.0..2.0) | 2.0 ± 0.0 (2.0..2.0) |
| fragments | 4.5 ± 0.7 (4.0..5.0) | 6.5 ± 4.9 (3.0..10.0) | 2.5 ± 2.1 (1.0..4.0) |
| largest region % of surface | 24.5 ± 3.0 (22.4..26.6) | 28.0 ± 0.4 (27.7..28.3) | 27.4 ± 0.1 (27.3..27.5) |
| largest share of continental % | 93 ± 5 (90..97) | 92 ± 8 (86..97) | 90 ± 1 (90..91) |
| aggregation | 0.58 ± 0.06 (0.54..0.62) | 0.58 ± 0.12 (0.49..0.66) | 0.55 ± 0.01 (0.55..0.56) |
| continental thickness km | 43.2 ± 4.3 (40.2..46.3) | 42.4 ± 0.3 (42.2..42.6) | 43.3 ± 1.8 (42.0..44.5) |
| oceanic thickness km | 9.2 ± 0.3 (9.0..9.4) | 7.2 ± 0.8 (6.7..7.8) | 6.5 ± 0.5 (6.2..6.9) |
| elevation contrast km | 6.37 ± 0.54 (5.99..6.76) | 6.56 ± 0.27 (6.37..6.76) | 7.02 ± 0.00 (7.02..7.02) |
| continental age Myr | 477 ± 3 (475..480) | 875 ± 32 (852..897) | 1291 ± 81 (1233..1348) |
| oceanic age Myr | 289 ± 34 (265..313) | 266 ± 52 (230..303) | 277 ± 14 (267..287) |
| continental speed / velRef | 0.89 ± 0.40 (0.61..1.18) | 0.87 ± 0.40 (0.58..1.16) | 0.64 ± 0.41 (0.34..0.93) |
| |ledger residual| | 3.8E-009 ± 1.9E-009 (2.4E-009..5.1E-009) | 1.4E-008 ± 5.4E-009 (1.0E-008..1.8E-008) | 1.7E-009 ± 2.2E-010 (1.5E-009..1.8E-009) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.005 ± 0.000 (0.005..0.005) | 0.007 ± 0.001 (0.006..0.008) | 0.006 ± 0.001 (0.006..0.007) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.95 | -0.12 | 0.72 | 0.21 | -0.20 | 0.54 | 0.60 | 2.1 | 5.6 | ok | 41 | 36 |
| 2 | 3.39 | 0.21 | 0.57 | 0.05 | -0.16 | 0.53 | 0.68 | 1.9 | 5.8 | ok | 41 | 37 |
| **mean** | 3.17 | 0.04 | 0.64 | 0.13 | -0.18 | 0.53 | 0.64 | 2.0 | 5.7 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.05 (450 Myr) | – |
| 2 | -0.22 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.85 | 0.76 |
| 100 | 0.64 | 0.57 |
| 150 | 0.45 | 0.40 |
| 200 | 0.28 | 0.26 |
| 250 | 0.13 | 0.14 |
| 300 | 0.02 | 0.04 |
| 350 | -0.06 | -0.05 |
| 400 | -0.12 | -0.10 |
| 450 | -0.15 | -0.14 |

## Final region sizes (% of surface, largest first)

- seed 1: 27.5, 2.6, 0.1
- seed 2: 27.3, 1.9, 0.3, 0.2, 0.1, 0.0
