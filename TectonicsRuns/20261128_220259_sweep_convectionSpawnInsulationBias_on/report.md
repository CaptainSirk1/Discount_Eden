# Tectonics batch: sweep_convectionSpawnInsulationBias_on

- Date: 2026-11-28 22:04
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 26.9 ± 1.3 (26.0..27.8) | 25.0 ± 6.3 (20.6..29.5) | 29.6 ± 3.7 (27.0..32.2) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| continents | 1.5 ± 0.7 (1.0..2.0) | 2.5 ± 2.1 (1.0..4.0) | 2.5 ± 0.7 (2.0..3.0) |
| fragments | 5.5 ± 6.4 (1.0..10.0) | 7.0 ± 4.2 (4.0..10.0) | 4.5 ± 2.1 (3.0..6.0) |
| largest region % of surface | 20.6 ± 9.3 (14.0..27.2) | 17.1 ± 4.0 (14.2..20.0) | 24.6 ± 5.1 (21.0..28.2) |
| largest share of continental % | 76 ± 31 (54..98) | 73 ± 34 (48..97) | 83 ± 7 (78..88) |
| aggregation | 0.48 ± 0.02 (0.47..0.50) | 0.58 ± 0.26 (0.40..0.77) | 0.37 ± 0.18 (0.24..0.49) |
| continental thickness km | 39.7 ± 4.3 (36.7..42.8) | 47.0 ± 9.7 (40.2..53.9) | 40.1 ± 0.8 (39.5..40.7) |
| oceanic thickness km | 9.8 ± 0.2 (9.7..9.9) | 7.4 ± 2.1 (5.9..8.9) | 7.2 ± 0.5 (6.8..7.6) |
| elevation contrast km | 5.81 ± 0.79 (5.25..6.37) | 7.20 ± 1.80 (5.93..8.48) | 6.37 ± 0.24 (6.20..6.54) |
| continental age Myr | 480 ± 5 (477..484) | 871 ± 38 (844..898) | 1246 ± 77 (1192..1301) |
| oceanic age Myr | 302 ± 69 (254..351) | 330 ± 86 (269..391) | 311 ± 52 (274..348) |
| continental speed / velRef | 1.13 ± 0.87 (0.51..1.75) | 0.74 ± 0.04 (0.71..0.76) | 0.66 ± 0.67 (0.18..1.13) |
| |ledger residual| | 1.8E-008 ± 1.3E-008 (8.7E-009..2.6E-008) | 2.5E-008 ± 1.0E-008 (1.8E-008..3.3E-008) | 2.0E-008 ± 1.8E-008 (7.6E-009..3.3E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.005 ± 0.000 (0.005..0.005) | 0.008 ± 0.000 (0.007..0.008) | 0.007 ± 0.002 (0.006..0.008) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 3.09 | 0.00 | 0.67 | 0.16 | -0.16 | 0.42 | 0.51 | 2.1 | 9.2 | ok | 42 | 36 |
| 2 | 3.53 | 0.24 | 0.58 | 0.27 | 0.16 | 0.55 | 0.77 | 2.0 | 7.2 | ok | 40 | 37 |
| **mean** | 3.31 | 0.12 | 0.63 | 0.22 | 0.00 | 0.49 | 0.64 | 2.1 | 8.2 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.16 (450 Myr) | – |
| 2 | -0.19 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.84 | 0.70 |
| 100 | 0.63 | 0.50 |
| 150 | 0.45 | 0.33 |
| 200 | 0.32 | 0.18 |
| 250 | 0.22 | 0.05 |
| 300 | 0.14 | -0.05 |
| 350 | 0.08 | -0.11 |
| 400 | 0.04 | -0.15 |
| 450 | 0.02 | -0.18 |

## Final region sizes (% of surface, largest first)

- seed 1: 28.2, 2.2, 0.5, 0.4, 0.3, 0.1, 0.1, 0.0
- seed 2: 21.0, 3.6, 1.6, 0.2, 0.1, 0.0
