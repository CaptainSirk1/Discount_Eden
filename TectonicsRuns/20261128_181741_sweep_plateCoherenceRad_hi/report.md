# Tectonics batch: sweep_plateCoherenceRad_hi

- Date: 2026-11-28 18:19
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 25.5 ± 0.7 (25.0..25.9) | 23.9 ± 3.3 (21.6..26.2) | 23.9 ± 6.0 (19.7..28.2) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| continents | 2.0 ± 0.0 (2.0..2.0) | 1.5 ± 0.7 (1.0..2.0) | 2.5 ± 0.7 (2.0..3.0) |
| fragments | 8.0 ± 4.2 (5.0..11.0) | 4.0 ± 2.8 (2.0..6.0) | 4.5 ± 0.7 (4.0..5.0) |
| largest region % of surface | 21.0 ± 2.8 (19.0..23.0) | 21.8 ± 1.0 (21.1..22.6) | 18.7 ± 4.0 (15.8..21.5) |
| largest share of continental % | 82 ± 9 (76..89) | 92 ± 8 (86..97) | 78 ± 3 (76..81) |
| aggregation | 0.57 ± 0.07 (0.52..0.62) | 0.69 ± 0.08 (0.63..0.74) | 0.54 ± 0.02 (0.53..0.55) |
| continental thickness km | 42.4 ± 9.0 (36.1..48.8) | 47.9 ± 3.6 (45.4..50.5) | 46.8 ± 3.9 (44.1..49.6) |
| oceanic thickness km | 8.9 ± 1.3 (7.9..9.8) | 6.5 ± 1.1 (5.7..7.3) | 6.0 ± 0.4 (5.7..6.4) |
| elevation contrast km | 6.35 ± 1.40 (5.36..7.34) | 7.61 ± 0.72 (7.10..8.12) | 7.48 ± 0.68 (6.99..7.96) |
| continental age Myr | 479 ± 1 (478..480) | 895 ± 53 (858..933) | 1294 ± 68 (1247..1342) |
| oceanic age Myr | 310 ± 2 (309..312) | 415 ± 171 (294..536) | 280 ± 19 (266..293) |
| continental speed / velRef | 1.16 ± 0.51 (0.80..1.52) | 0.27 ± 0.12 (0.18..0.36) | 0.68 ± 0.30 (0.47..0.89) |
| |ledger residual| | 4.9E-009 ± 5.6E-010 (4.5E-009..5.3E-009) | 6.3E-009 ± 7.4E-010 (5.8E-009..6.9E-009) | 1.8E-008 ± 1.8E-008 (5.4E-009..3.1E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.005 ± 0.000 (0.005..0.005) | 0.008 ± 0.000 (0.008..0.008) | 0.007 ± 0.002 (0.006..0.008) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.76 | 0.28 | 0.77 | 0.49 | 0.22 | 0.59 | 0.68 | 2.7 | 7.1 | ok | 42 | 36 |
| 2 | 3.72 | 0.10 | 0.57 | 0.17 | -0.10 | 0.56 | 0.75 | 1.7 | 7.9 | ok | 41 | 36 |
| **mean** | 3.24 | 0.19 | 0.67 | 0.33 | 0.06 | 0.58 | 0.71 | 2.2 | 7.5 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | 0.07 (450 Myr) | – |
| 2 | -0.19 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.85 | 0.73 |
| 100 | 0.67 | 0.55 |
| 150 | 0.53 | 0.40 |
| 200 | 0.42 | 0.27 |
| 250 | 0.33 | 0.16 |
| 300 | 0.26 | 0.07 |
| 350 | 0.21 | 0.01 |
| 400 | 0.16 | -0.04 |
| 450 | 0.11 | -0.06 |

## Final region sizes (% of surface, largest first)

- seed 1: 21.5, 3.6, 1.6, 0.6, 0.3, 0.1, 0.1, 0.0
- seed 2: 15.8, 2.2, 0.3, 0.3, 0.2, 0.1
