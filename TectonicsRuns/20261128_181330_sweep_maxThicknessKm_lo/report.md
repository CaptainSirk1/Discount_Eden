# Tectonics batch: sweep_maxThicknessKm_lo

- Date: 2026-11-28 18:14
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 21.6 ± 6.8 (16.7..26.4) | 18.3 ± 5.9 (14.2..22.5) | 17.3 ± 5.0 (13.8..20.8) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.1 ± 0.1 (0.0..0.2) | 0.3 ± 0.3 (0.1..0.5) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 1.0 ± 0.0 (1.0..1.0) | 1.5 ± 0.7 (1.0..2.0) |
| fragments | 6.0 ± 5.7 (2.0..10.0) | 5.0 ± 2.8 (3.0..7.0) | 3.0 ± 1.4 (2.0..4.0) |
| largest region % of surface | 19.6 ± 8.8 (13.4..25.9) | 16.6 ± 4.6 (13.3..19.9) | 13.3 ± 8.2 (7.5..19.1) |
| largest share of continental % | 89 ± 13 (80..98) | 91 ± 4 (88..94) | 73 ± 27 (54..92) |
| aggregation | 0.64 ± 0.04 (0.60..0.67) | 0.67 ± 0.19 (0.54..0.81) | 0.71 ± 0.00 (0.71..0.71) |
| continental thickness km | 35.9 ± 2.0 (34.5..37.3) | 36.2 ± 0.8 (35.6..36.8) | 35.7 ± 1.1 (34.9..36.5) |
| oceanic thickness km | 9.0 ± 0.6 (8.6..9.5) | 7.0 ± 1.6 (5.9..8.2) | 6.1 ± 1.0 (5.4..6.9) |
| elevation contrast km | 5.35 ± 0.53 (4.97..5.73) | 5.96 ± 0.70 (5.47..6.46) | 6.17 ± 0.39 (5.89..6.45) |
| continental age Myr | 479 ± 1 (479..480) | 897 ± 2 (895..898) | 1331 ± 41 (1302..1360) |
| oceanic age Myr | 252 ± 2 (250..253) | 331 ± 78 (276..386) | 356 ± 29 (336..377) |
| continental speed / velRef | 1.28 ± 0.70 (0.78..1.77) | 0.84 ± 0.50 (0.49..1.20) | 0.32 ± 0.25 (0.14..0.50) |
| |ledger residual| | 8.9E-009 ± 5.6E-009 (4.9E-009..1.3E-008) | 1.2E-008 ± 1.5E-008 (1.8E-009..2.3E-008) | 1.3E-008 ± 1.1E-008 (5.1E-009..2.1E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.006 ± 0.001 (0.005..0.006) | 0.008 ± 0.000 (0.008..0.008) | 0.007 ± 0.002 (0.006..0.008) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 3.74 | -0.20 | 0.68 | 0.19 | -0.26 | 0.62 | 0.71 | 1.3 | 3.9 | ok | 41 | 36 |
| 2 | 2.96 | 0.57 | 0.73 | 0.43 | 0.27 | 0.76 | 0.81 | 1.1 | 5.0 | ok | 41 | 36 |
| **mean** | 3.35 | 0.19 | 0.71 | 0.31 | 0.01 | 0.69 | 0.76 | 1.2 | 4.5 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | 0.10 (450 Myr) | – |
| 2 | -0.25 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.88 | 0.73 |
| 100 | 0.71 | 0.55 |
| 150 | 0.56 | 0.40 |
| 200 | 0.42 | 0.28 |
| 250 | 0.31 | 0.18 |
| 300 | 0.21 | 0.09 |
| 350 | 0.13 | 0.01 |
| 400 | 0.07 | -0.04 |
| 450 | 0.03 | -0.07 |

## Final region sizes (% of surface, largest first)

- seed 1: 19.1, 1.0, 0.6
- seed 2: 7.5, 5.0, 0.9, 0.1, 0.1, 0.0
