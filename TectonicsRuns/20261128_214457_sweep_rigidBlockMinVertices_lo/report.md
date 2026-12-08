# Tectonics batch: sweep_rigidBlockMinVertices_lo

- Date: 2026-11-28 21:46
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 26.0 ± 3.0 (23.9..28.1) | 25.4 ± 5.3 (21.7..29.2) | 28.6 ± 2.4 (26.9..30.3) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.1) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 1.0 ± 0.0 (1.0..1.0) | 1.5 ± 0.7 (1.0..2.0) |
| fragments | 8.0 ± 4.2 (5.0..11.0) | 6.5 ± 2.1 (5.0..8.0) | 2.5 ± 2.1 (1.0..4.0) |
| largest region % of surface | 23.9 ± 4.5 (20.7..27.0) | 23.9 ± 3.9 (21.2..26.6) | 26.8 ± 3.9 (24.0..29.5) |
| largest share of continental % | 91 ± 7 (86..96) | 94 ± 4 (91..97) | 93 ± 6 (89..98) |
| aggregation | 0.59 ± 0.05 (0.55..0.63) | 0.62 ± 0.15 (0.52..0.73) | 0.58 ± 0.03 (0.56..0.60) |
| continental thickness km | 44.1 ± 3.0 (42.0..46.3) | 49.1 ± 4.9 (45.7..52.6) | 43.9 ± 0.1 (43.9..44.0) |
| oceanic thickness km | 9.1 ± 0.2 (9.0..9.2) | 6.7 ± 1.1 (5.9..7.6) | 7.0 ± 1.2 (6.2..7.9) |
| elevation contrast km | 6.39 ± 0.57 (5.99..6.80) | 7.61 ± 1.17 (6.78..8.44) | 6.99 ± 0.32 (6.77..7.22) |
| continental age Myr | 477 ± 5 (473..480) | 869 ± 7 (863..874) | 1253 ± 48 (1219..1287) |
| oceanic age Myr | 250 ± 18 (237..262) | 301 ± 3 (299..303) | 334 ± 42 (304..363) |
| continental speed / velRef | 1.13 ± 0.92 (0.48..1.79) | 0.62 ± 0.61 (0.19..1.05) | 0.48 ± 0.23 (0.32..0.64) |
| |ledger residual| | 4.4E-009 ± 4.0E-009 (1.5E-009..7.2E-009) | 6.7E-009 ± 6.5E-009 (2.1E-009..1.1E-008) | 1.3E-008 ± 2.3E-009 (1.1E-008..1.5E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.006 ± 0.001 (0.005..0.006) | 0.008 ± 0.002 (0.007..0.010) | 0.008 ± 0.001 (0.008..0.009) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.89 | -0.04 | 0.72 | 0.26 | -0.08 | 0.54 | 0.63 | 1.3 | 4.6 | ok | 42 | 36 |
| 2 | 3.55 | 0.07 | 0.70 | 0.32 | 0.00 | 0.62 | 0.74 | 1.6 | 5.4 | ok | 40 | 38 |
| **mean** | 3.22 | 0.01 | 0.71 | 0.29 | -0.04 | 0.58 | 0.68 | 1.5 | 5.0 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.17 (450 Myr) | – |
| 2 | -0.11 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.88 | 0.73 |
| 100 | 0.71 | 0.54 |
| 150 | 0.55 | 0.39 |
| 200 | 0.40 | 0.25 |
| 250 | 0.29 | 0.13 |
| 300 | 0.20 | 0.03 |
| 350 | 0.12 | -0.04 |
| 400 | 0.06 | -0.10 |
| 450 | 0.00 | -0.14 |

## Final region sizes (% of surface, largest first)

- seed 1: 29.5, 0.2, 0.1, 0.1, 0.0
- seed 2: 24.0, 2.3, 0.1
