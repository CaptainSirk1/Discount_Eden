# Tectonics batch: sweep_initialThicknessVariationKm_hi

- Date: 2026-11-28 12:44
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 27.1 ± 0.9 (26.5..27.7) | 24.1 ± 6.2 (19.7..28.5) | 26.3 ± 4.6 (23.0..29.6) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.1 ± 0.1 (0.0..0.3) |
| continents | 2.0 ± 1.4 (1.0..3.0) | 1.0 ± 0.0 (1.0..1.0) | 2.0 ± 1.4 (1.0..3.0) |
| fragments | 7.5 ± 2.1 (6.0..9.0) | 6.0 ± 7.1 (1.0..11.0) | 2.0 ± 0.0 (2.0..2.0) |
| largest region % of surface | 22.2 ± 6.4 (17.6..26.7) | 22.8 ± 5.0 (19.3..26.4) | 23.7 ± 1.9 (22.4..25.1) |
| largest share of continental % | 81 ± 21 (66..96) | 95 ± 4 (92..98) | 91 ± 9 (85..97) |
| aggregation | 0.55 ± 0.05 (0.52..0.58) | 0.67 ± 0.11 (0.59..0.75) | 0.66 ± 0.07 (0.61..0.71) |
| continental thickness km | 42.8 ± 7.0 (37.9..47.8) | 48.9 ± 3.2 (46.6..51.2) | 47.4 ± 0.2 (47.3..47.6) |
| oceanic thickness km | 8.8 ± 0.4 (8.6..9.1) | 7.4 ± 1.1 (6.6..8.2) | 6.6 ± 0.1 (6.6..6.7) |
| elevation contrast km | 6.27 ± 1.05 (5.52..7.01) | 7.39 ± 0.57 (6.99..7.79) | 7.40 ± 0.08 (7.34..7.46) |
| continental age Myr | 475 ± 5 (472..479) | 875 ± 51 (839..911) | 1266 ± 71 (1216..1317) |
| oceanic age Myr | 253 ± 2 (251..254) | 310 ± 154 (201..418) | 372 ± 154 (263..481) |
| continental speed / velRef | 1.17 ± 0.62 (0.74..1.61) | 0.73 ± 0.09 (0.67..0.80) | 0.80 ± 0.32 (0.57..1.03) |
| |ledger residual| | 8.0E-009 ± 7.8E-009 (2.5E-009..1.4E-008) | 1.1E-008 ± 1.2E-008 (2.7E-009..1.9E-008) | 9.7E-009 ± 5.7E-009 (5.6E-009..1.4E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.005 ± 0.001 (0.005..0.006) | 0.007 ± 0.000 (0.007..0.007) | 0.006 ± 0.001 (0.005..0.007) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.91 | -0.04 | 0.79 | 0.40 | -0.11 | 0.61 | 0.63 | 1.4 | 5.6 | ok | 41 | 36 |
| 2 | 3.39 | 0.32 | 0.73 | 0.45 | 0.23 | 0.67 | 0.75 | 1.6 | 3.4 | ok | 40 | 37 |
| **mean** | 3.15 | 0.14 | 0.76 | 0.42 | 0.06 | 0.64 | 0.69 | 1.5 | 4.5 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | 0.15 (450 Myr) | – |
| 2 | -0.08 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.90 | 0.79 |
| 100 | 0.76 | 0.65 |
| 150 | 0.64 | 0.53 |
| 200 | 0.53 | 0.43 |
| 250 | 0.42 | 0.33 |
| 300 | 0.33 | 0.24 |
| 350 | 0.24 | 0.16 |
| 400 | 0.17 | 0.09 |
| 450 | 0.11 | 0.03 |

## Final region sizes (% of surface, largest first)

- seed 1: 25.1, 2.2, 1.2, 0.5, 0.2
- seed 2: 22.4, 0.4, 0.0
