# Tectonics batch: sweep_erosionDiffusivityKm2PerMyr_lo

- Date: 2026-11-28 19:04
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 800 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 24.9 ± 2.6 (23.0..26.7) | 25.6 ± 5.5 (21.7..29.5) | 28.1 ± 2.6 (26.3..29.9) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.3 ± 0.0 (0.2..0.3) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 1.5 ± 0.7 (1.0..2.0) | 1.0 ± 0.0 (1.0..1.0) |
| fragments | 6.5 ± 6.4 (2.0..11.0) | 6.5 ± 4.9 (3.0..10.0) | 4.0 ± 1.4 (3.0..5.0) |
| largest region % of surface | 22.9 ± 4.7 (19.6..26.2) | 22.6 ± 1.9 (21.2..23.9) | 26.9 ± 2.6 (25.0..28.7) |
| largest share of continental % | 92 ± 9 (85..98) | 90 ± 12 (81..98) | 96 ± 1 (95..96) |
| aggregation | 0.61 ± 0.03 (0.59..0.64) | 0.63 ± 0.12 (0.54..0.72) | 0.52 ± 0.08 (0.46..0.58) |
| continental thickness km | 45.8 ± 4.0 (43.0..48.6) | 48.7 ± 5.7 (44.7..52.7) | 45.2 ± 2.2 (43.7..46.8) |
| oceanic thickness km | 8.9 ± 0.2 (8.7..9.1) | 7.0 ± 1.5 (5.9..8.1) | 6.9 ± 0.1 (6.8..7.0) |
| elevation contrast km | 6.60 ± 0.67 (6.12..7.07) | 7.47 ± 1.18 (6.64..8.31) | 7.04 ± 0.14 (6.94..7.14) |
| continental age Myr | 479 ± 1 (478..480) | 895 ± 32 (873..917) | 1294 ± 61 (1251..1338) |
| oceanic age Myr | 246 ± 14 (236..256) | 329 ± 77 (274..384) | 243 ± 62 (199..287) |
| continental speed / velRef | 1.27 ± 0.73 (0.76..1.78) | 0.98 ± 0.52 (0.62..1.35) | 0.56 ± 0.14 (0.45..0.66) |
| |ledger residual| | 3.2E-009 ± 1.5E-009 (2.1E-009..4.3E-009) | 4.5E-009 ± 6.0E-010 (4.1E-009..5.0E-009) | 5.6E-009 ± 6.8E-009 (8.5E-010..1.0E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.005 ± 0.001 (0.005..0.006) | 0.007 ± 0.000 (0.007..0.008) | 0.008 ± 0.001 (0.007..0.009) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.96 | -0.08 | 0.74 | 0.29 | -0.16 | 0.58 | 0.64 | 1.9 | 4.7 | ok | 41 | 36 |
| 2 | 3.82 | 0.11 | 0.65 | 0.29 | 0.02 | 0.59 | 0.72 | 1.2 | 5.6 | ok | 40 | 38 |
| **mean** | 3.39 | 0.01 | 0.70 | 0.29 | -0.07 | 0.58 | 0.68 | 1.6 | 5.1 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.02 (450 Myr) | – |
| 2 | -0.06 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.88 | 0.77 |
| 100 | 0.70 | 0.60 |
| 150 | 0.53 | 0.45 |
| 200 | 0.40 | 0.31 |
| 250 | 0.29 | 0.20 |
| 300 | 0.20 | 0.11 |
| 350 | 0.13 | 0.04 |
| 400 | 0.06 | -0.01 |
| 450 | 0.00 | -0.04 |

## Final region sizes (% of surface, largest first)

- seed 1: 28.7, 0.7, 0.2, 0.1, 0.0, 0.0
- seed 2: 25.0, 0.4, 0.1, 0.1
