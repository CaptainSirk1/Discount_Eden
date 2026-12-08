# Tectonics batch: sweep_oceanThicknessKm_lo

- Date: 2026-11-28 12:45
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 27.2 ± 6.4 (22.7..31.7) | 32.7 ± 4.4 (29.6..35.8) | 32.7 ± 0.8 (32.2..33.3) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| continents | 1.5 ± 0.7 (1.0..2.0) | 2.5 ± 0.7 (2.0..3.0) | 2.5 ± 0.7 (2.0..3.0) |
| fragments | 3.0 ± 1.4 (2.0..4.0) | 7.5 ± 3.5 (5.0..10.0) | 3.0 ± 1.4 (2.0..4.0) |
| largest region % of surface | 21.3 ± 1.1 (20.5..22.1) | 25.6 ± 2.0 (24.2..27.0) | 28.0 ± 2.2 (26.4..29.6) |
| largest share of continental % | 81 ± 23 (65..97) | 79 ± 4 (75..82) | 86 ± 9 (79..92) |
| aggregation | 0.58 ± 0.21 (0.43..0.72) | 0.42 ± 0.14 (0.32..0.52) | 0.47 ± 0.11 (0.40..0.55) |
| continental thickness km | 44.9 ± 3.8 (42.2..47.6) | 40.5 ± 1.6 (39.3..41.6) | 41.3 ± 1.2 (40.4..42.1) |
| oceanic thickness km | 9.0 ± 0.2 (8.9..9.1) | 7.7 ± 0.5 (7.3..8.0) | 7.0 ± 0.3 (6.8..7.2) |
| elevation contrast km | 6.47 ± 0.35 (6.23..6.72) | 6.30 ± 0.11 (6.22..6.37) | 6.50 ± 0.19 (6.37..6.64) |
| continental age Myr | 480 ± 5 (477..484) | 911 ± 42 (881..940) | 1331 ± 42 (1301..1361) |
| oceanic age Myr | 313 ± 20 (299..327) | 367 ± 138 (270..465) | 390 ± 23 (374..406) |
| continental speed / velRef | 0.57 ± 0.51 (0.21..0.93) | 0.31 ± 0.16 (0.19..0.42) | 0.51 ± 0.04 (0.48..0.54) |
| |ledger residual| | 1.4E-008 ± 1.6E-009 (1.3E-008..1.5E-008) | 1.3E-008 ± 6.5E-011 (1.2E-008..1.3E-008) | 1.3E-008 ± 1.6E-008 (1.9E-009..2.5E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.007 ± 0.002 (0.006..0.008) | 0.008 ± 0.001 (0.007..0.009) | 0.009 ± 0.001 (0.008..0.009) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.39 | 0.04 | 0.74 | 0.32 | 0.01 | 0.34 | 0.42 | 3.1 | 5.3 | ok | 41 | 37 |
| 2 | 2.78 | 0.15 | 0.76 | 0.42 | 0.09 | 0.57 | 0.69 | 1.7 | 7.4 | ok | 40 | 37 |
| **mean** | 2.59 | 0.10 | 0.75 | 0.37 | 0.05 | 0.45 | 0.56 | 2.4 | 6.4 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.20 (450 Myr) | – |
| 2 | 0.02 (400 Myr) | 0.03 (450 Myr) |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.90 | 0.75 |
| 100 | 0.75 | 0.53 |
| 150 | 0.61 | 0.38 |
| 200 | 0.48 | 0.26 |
| 250 | 0.37 | 0.16 |
| 300 | 0.28 | 0.07 |
| 350 | 0.21 | 0.00 |
| 400 | 0.15 | -0.05 |
| 450 | 0.10 | -0.09 |

## Final region sizes (% of surface, largest first)

- seed 1: 26.4, 3.9, 2.3, 0.3, 0.1
- seed 2: 29.6, 1.2, 0.4, 0.2, 0.1, 0.1
