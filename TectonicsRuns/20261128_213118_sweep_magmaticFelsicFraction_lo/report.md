# Tectonics batch: sweep_magmaticFelsicFraction_lo

- Date: 2026-11-28 21:32
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 25.4 ± 2.3 (23.8..27.1) | 25.4 ± 6.1 (21.1..29.7) | 26.6 ± 2.2 (25.1..28.2) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 1.5 ± 0.7 (1.0..2.0) | 3.0 ± 0.0 (3.0..3.0) |
| fragments | 6.5 ± 3.5 (4.0..9.0) | 4.5 ± 0.7 (4.0..5.0) | 3.5 ± 3.5 (1.0..6.0) |
| largest region % of surface | 23.3 ± 4.0 (20.5..26.1) | 23.1 ± 4.0 (20.3..25.9) | 22.0 ± 3.8 (19.4..24.7) |
| largest share of continental % | 91 ± 7 (86..96) | 92 ± 7 (87..97) | 82 ± 7 (77..88) |
| aggregation | 0.61 ± 0.03 (0.59..0.63) | 0.63 ± 0.13 (0.53..0.72) | 0.54 ± 0.04 (0.51..0.58) |
| continental thickness km | 45.0 ± 4.3 (41.9..48.0) | 48.0 ± 5.7 (44.0..52.1) | 45.5 ± 4.2 (42.5..48.5) |
| oceanic thickness km | 8.9 ± 0.4 (8.7..9.2) | 6.9 ± 1.6 (5.7..8.0) | 7.2 ± 0.9 (6.6..7.8) |
| elevation contrast km | 6.49 ± 0.70 (5.99..6.99) | 7.46 ± 1.31 (6.53..8.38) | 7.08 ± 0.75 (6.55..7.61) |
| continental age Myr | 475 ± 7 (470..479) | 878 ± 29 (857..899) | 1280 ± 47 (1247..1313) |
| oceanic age Myr | 243 ± 9 (237..249) | 330 ± 36 (304..355) | 258 ± 87 (197..320) |
| continental speed / velRef | 1.28 ± 0.72 (0.77..1.79) | 0.86 ± 0.58 (0.45..1.27) | 0.62 ± 0.09 (0.55..0.68) |
| |ledger residual| | 1.3E-008 ± 3.8E-010 (1.3E-008..1.4E-008) | 9.1E-009 ± 9.4E-009 (2.5E-009..1.6E-008) | 2.0E-008 ± 1.8E-009 (1.9E-008..2.1E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.005 ± 0.001 (0.005..0.006) | 0.007 ± 0.000 (0.007..0.008) | 0.007 ± 0.000 (0.007..0.007) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 3.11 | -0.16 | 0.73 | 0.24 | -0.23 | 0.58 | 0.63 | 2.3 | 4.1 | ok | 41 | 36 |
| 2 | 3.10 | 0.41 | 0.66 | 0.26 | 0.13 | 0.64 | 0.72 | 1.3 | 5.7 | ok | 40 | 37 |
| **mean** | 3.11 | 0.13 | 0.69 | 0.25 | -0.05 | 0.61 | 0.67 | 1.8 | 4.9 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | 0.01 (450 Myr) | – |
| 2 | -0.26 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.88 | 0.76 |
| 100 | 0.69 | 0.58 |
| 150 | 0.52 | 0.42 |
| 200 | 0.37 | 0.28 |
| 250 | 0.25 | 0.15 |
| 300 | 0.16 | 0.05 |
| 350 | 0.08 | -0.03 |
| 400 | 0.02 | -0.08 |
| 450 | -0.02 | -0.13 |

## Final region sizes (% of surface, largest first)

- seed 1: 24.7, 1.7, 1.4, 0.1
- seed 2: 19.4, 3.4, 1.2, 0.2, 0.1, 0.1, 0.1, 0.1, 0.1
