# Tectonics batch: sweep_riftCrustThicknessKm_lo

- Date: 2026-11-28 18:58
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 26.5 ± 1.4 (25.5..27.6) | 25.1 ± 5.1 (21.5..28.7) | 25.5 ± 2.1 (24.0..27.0) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.5 ± 0.7 (0.0..1.0) | 0.4 ± 0.2 (0.3..0.5) |
| continents | 1.5 ± 0.7 (1.0..2.0) | 1.5 ± 0.7 (1.0..2.0) | 3.0 ± 0.0 (3.0..3.0) |
| fragments | 4.0 ± 2.8 (2.0..6.0) | 8.0 ± 8.5 (2.0..14.0) | 2.0 ± 1.4 (1.0..3.0) |
| largest region % of surface | 23.0 ± 5.0 (19.4..26.5) | 22.1 ± 1.4 (21.0..23.1) | 19.5 ± 4.4 (16.4..22.6) |
| largest share of continental % | 86 ± 14 (76..96) | 89 ± 12 (81..98) | 76 ± 11 (68..84) |
| aggregation | 0.54 ± 0.07 (0.49..0.59) | 0.59 ± 0.24 (0.42..0.76) | 0.55 ± 0.11 (0.47..0.63) |
| continental thickness km | 42.0 ± 7.9 (36.4..47.6) | 46.3 ± 5.0 (42.7..49.8) | 44.8 ± 3.3 (42.5..47.1) |
| oceanic thickness km | 7.8 ± 1.0 (7.1..8.5) | 6.0 ± 1.9 (4.7..7.4) | 5.4 ± 0.7 (4.9..5.9) |
| elevation contrast km | 6.34 ± 1.16 (5.52..7.16) | 7.29 ± 1.26 (6.40..8.18) | 7.26 ± 0.79 (6.70..7.83) |
| continental age Myr | 482 ± 1 (481..482) | 908 ± 36 (882..933) | 1347 ± 11 (1339..1355) |
| oceanic age Myr | 254 ± 15 (243..264) | 291 ± 77 (236..345) | 267 ± 55 (227..306) |
| continental speed / velRef | 1.14 ± 0.59 (0.72..1.56) | 0.89 ± 0.51 (0.52..1.25) | 0.79 ± 0.40 (0.51..1.07) |
| |ledger residual| | 6.0E-009 ± 6.7E-009 (1.2E-009..1.1E-008) | 1.0E-008 ± 3.6E-009 (7.6E-009..1.3E-008) | 1.4E-008 ± 5.4E-009 (9.8E-009..1.7E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.005 ± 0.000 (0.005..0.005) | 0.007 ± 0.001 (0.007..0.008) | 0.007 ± 0.001 (0.006..0.008) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 3.24 | -0.13 | 0.70 | 0.18 | -0.19 | 0.54 | 0.63 | 2.1 | 3.8 | ok | 42 | 36 |
| 2 | 3.65 | 0.08 | 0.64 | 0.32 | 0.04 | 0.63 | 0.77 | 1.7 | 4.9 | ok | 40 | 37 |
| **mean** | 3.45 | -0.02 | 0.67 | 0.25 | -0.08 | 0.59 | 0.70 | 1.9 | 4.4 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.02 (450 Myr) | – |
| 2 | -0.17 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.86 | 0.78 |
| 100 | 0.67 | 0.61 |
| 150 | 0.51 | 0.47 |
| 200 | 0.37 | 0.33 |
| 250 | 0.25 | 0.22 |
| 300 | 0.15 | 0.11 |
| 350 | 0.07 | 0.03 |
| 400 | 0.01 | -0.05 |
| 450 | -0.04 | -0.10 |

## Final region sizes (% of surface, largest first)

- seed 1: 22.6, 2.7, 1.4, 0.1
- seed 2: 16.4, 3.4, 3.4, 0.1, 0.1, 0.1
