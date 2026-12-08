# Tectonics batch: sweep_gravitySpreading_hi

- Date: 2026-11-28 18:07
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 26.1 ± 2.4 (24.5..27.8) | 26.9 ± 5.9 (22.7..31.1) | 30.7 ± 2.7 (28.8..32.6) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.1) | 0.1 ± 0.0 (0.1..0.1) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 1.5 ± 0.7 (1.0..2.0) | 2.0 ± 0.0 (2.0..2.0) |
| fragments | 5.0 ± 2.8 (3.0..7.0) | 6.0 ± 2.8 (4.0..8.0) | 4.0 ± 2.8 (2.0..6.0) |
| largest region % of surface | 24.1 ± 3.8 (21.4..26.8) | 24.3 ± 3.2 (22.1..26.6) | 22.2 ± 7.7 (16.7..27.7) |
| largest share of continental % | 92 ± 6 (88..96) | 91 ± 8 (85..97) | 72 ± 19 (58..85) |
| aggregation | 0.61 ± 0.02 (0.59..0.62) | 0.56 ± 0.22 (0.41..0.71) | 0.49 ± 0.03 (0.47..0.51) |
| continental thickness km | 45.2 ± 3.6 (42.7..47.8) | 46.9 ± 6.3 (42.4..51.3) | 41.8 ± 1.2 (40.9..42.6) |
| oceanic thickness km | 8.8 ± 0.5 (8.5..9.1) | 7.4 ± 1.9 (6.1..8.8) | 7.2 ± 0.2 (7.0..7.4) |
| elevation contrast km | 6.57 ± 0.67 (6.10..7.05) | 7.22 ± 1.47 (6.18..8.26) | 6.57 ± 0.20 (6.42..6.71) |
| continental age Myr | 475 ± 4 (472..478) | 875 ± 17 (863..887) | 1240 ± 42 (1210..1270) |
| oceanic age Myr | 243 ± 19 (230..257) | 322 ± 33 (299..346) | 271 ± 92 (206..337) |
| continental speed / velRef | 1.27 ± 0.73 (0.76..1.79) | 0.69 ± 0.65 (0.23..1.15) | 0.80 ± 0.26 (0.61..0.98) |
| |ledger residual| | 8.2E-009 ± 5.6E-010 (7.8E-009..8.6E-009) | 1.1E-008 ± 4.3E-010 (1.1E-008..1.1E-008) | 2.0E-008 ± 2.2E-009 (1.9E-008..2.2E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.006 ± 0.001 (0.005..0.006) | 0.008 ± 0.001 (0.007..0.008) | 0.007 ± 0.001 (0.006..0.007) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.91 | -0.16 | 0.73 | 0.24 | -0.26 | 0.50 | 0.62 | 1.7 | 6.4 | ok | 41 | 37 |
| 2 | 3.07 | 0.30 | 0.67 | 0.35 | 0.13 | 0.59 | 0.72 | 1.4 | 4.8 | ok | 40 | 37 |
| **mean** | 2.99 | 0.07 | 0.70 | 0.29 | -0.06 | 0.55 | 0.67 | 1.5 | 5.6 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.06 (450 Myr) | – |
| 2 | -0.22 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.87 | 0.72 |
| 100 | 0.70 | 0.54 |
| 150 | 0.54 | 0.39 |
| 200 | 0.40 | 0.26 |
| 250 | 0.29 | 0.15 |
| 300 | 0.19 | 0.05 |
| 350 | 0.11 | -0.04 |
| 400 | 0.04 | -0.10 |
| 450 | -0.01 | -0.14 |

## Final region sizes (% of surface, largest first)

- seed 1: 27.7, 2.2, 0.9, 0.7, 0.4, 0.2, 0.2, 0.1
- seed 2: 16.7, 11.1, 0.3, 0.1
