# Tectonics batch: sweep_insulationHeat_lo

- Date: 2026-11-28 19:51
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 26.1 ± 2.4 (24.4..27.8) | 29.2 ± 0.3 (29.0..29.4) | 29.4 ± 2.3 (27.8..31.0) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.1) | 0.1 ± 0.1 (0.0..0.2) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 1.5 ± 0.7 (1.0..2.0) | 2.5 ± 0.7 (2.0..3.0) |
| fragments | 4.0 ± 4.2 (1.0..7.0) | 6.0 ± 2.8 (4.0..8.0) | 0.5 ± 0.7 (0.0..1.0) |
| largest region % of surface | 24.9 ± 2.7 (23.0..26.8) | 26.8 ± 1.7 (25.6..28.0) | 26.4 ± 1.2 (25.6..27.3) |
| largest share of continental % | 95 ± 2 (94..96) | 92 ± 7 (87..97) | 90 ± 3 (88..92) |
| aggregation | 0.63 ± 0.06 (0.58..0.67) | 0.57 ± 0.07 (0.52..0.62) | 0.57 ± 0.02 (0.55..0.58) |
| continental thickness km | 44.2 ± 4.3 (41.2..47.2) | 43.1 ± 3.0 (41.0..45.3) | 44.3 ± 2.0 (42.9..45.7) |
| oceanic thickness km | 8.8 ± 0.0 (8.8..8.8) | 7.1 ± 0.7 (6.6..7.6) | 6.2 ± 0.4 (5.9..6.5) |
| elevation contrast km | 6.62 ± 0.44 (6.31..6.93) | 6.70 ± 0.15 (6.60..6.80) | 7.22 ± 0.38 (6.95..7.49) |
| continental age Myr | 479 ± 0 (479..479) | 864 ± 22 (849..880) | 1276 ± 27 (1257..1295) |
| oceanic age Myr | 288 ± 50 (253..323) | 280 ± 81 (223..337) | 337 ± 83 (279..396) |
| continental speed / velRef | 0.78 ± 0.34 (0.54..1.02) | 0.82 ± 0.28 (0.62..1.02) | 0.48 ± 0.19 (0.35..0.62) |
| |ledger residual| | 5.5E-009 ± 3.0E-009 (3.4E-009..7.7E-009) | 5.0E-009 ± 4.5E-009 (1.8E-009..8.1E-009) | 9.8E-009 ± 1.1E-008 (2.1E-009..1.7E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.005 ± 0.000 (0.005..0.005) | 0.008 ± 0.002 (0.006..0.009) | 0.009 ± 0.002 (0.007..0.010) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.99 | -0.20 | 0.73 | 0.20 | -0.28 | 0.54 | 0.59 | 2.3 | 3.6 | ok | 42 | 36 |
| 2 | 3.24 | 0.15 | 0.64 | 0.18 | -0.02 | 0.54 | 0.63 | 2.1 | 5.1 | ok | 41 | 36 |
| **mean** | 3.12 | -0.03 | 0.68 | 0.19 | -0.15 | 0.54 | 0.61 | 2.2 | 4.4 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.03 (450 Myr) | – |
| 2 | -0.18 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.88 | 0.77 |
| 100 | 0.68 | 0.60 |
| 150 | 0.49 | 0.46 |
| 200 | 0.33 | 0.34 |
| 250 | 0.19 | 0.22 |
| 300 | 0.08 | 0.11 |
| 350 | 0.00 | 0.02 |
| 400 | -0.07 | -0.05 |
| 450 | -0.12 | -0.11 |

## Final region sizes (% of surface, largest first)

- seed 1: 27.3, 2.0, 1.6
- seed 2: 25.6, 1.7, 0.2
