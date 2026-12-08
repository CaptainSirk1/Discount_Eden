# Tectonics batch: sweep_fracturedCrustResistance_lo

- Date: 2026-11-28 18:34
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 27.2 ± 1.2 (26.4..28.1) | 27.8 ± 3.6 (25.2..30.4) | 30.6 ± 1.2 (29.8..31.5) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.1) | 0.1 ± 0.2 (0.0..0.3) |
| continents | 2.0 ± 1.4 (1.0..3.0) | 1.5 ± 0.7 (1.0..2.0) | 2.5 ± 0.7 (2.0..3.0) |
| fragments | 5.0 ± 1.4 (4.0..6.0) | 6.0 ± 4.2 (3.0..9.0) | 3.0 ± 0.0 (3.0..3.0) |
| largest region % of surface | 19.1 ± 11.3 (11.2..27.1) | 25.6 ± 1.6 (24.5..26.7) | 25.3 ± 2.6 (23.5..27.2) |
| largest share of continental % | 69 ± 38 (42..96) | 92 ± 6 (88..97) | 83 ± 5 (79..86) |
| aggregation | 0.50 ± 0.09 (0.44..0.56) | 0.60 ± 0.15 (0.49..0.71) | 0.49 ± 0.09 (0.42..0.55) |
| continental thickness km | 41.4 ± 7.3 (36.2..46.5) | 45.8 ± 1.9 (44.4..47.1) | 42.3 ± 2.8 (40.4..44.3) |
| oceanic thickness km | 9.6 ± 0.8 (9.0..10.1) | 6.9 ± 0.9 (6.3..7.6) | 7.4 ± 0.1 (7.3..7.4) |
| elevation contrast km | 5.98 ± 1.21 (5.13..6.83) | 7.11 ± 0.68 (6.63..7.59) | 6.56 ± 0.43 (6.26..6.87) |
| continental age Myr | 477 ± 3 (475..479) | 869 ± 5 (866..873) | 1272 ± 13 (1263..1281) |
| oceanic age Myr | 258 ± 3 (256..260) | 286 ± 23 (270..302) | 306 ± 62 (262..350) |
| continental speed / velRef | 1.06 ± 0.81 (0.49..1.63) | 0.65 ± 0.45 (0.34..0.97) | 0.77 ± 0.09 (0.71..0.83) |
| |ledger residual| | 6.5E-009 ± 4.2E-009 (3.6E-009..9.5E-009) | 1.2E-008 ± 1.4E-008 (1.9E-009..2.2E-008) | 1.6E-008 ± 1.7E-008 (3.5E-009..2.7E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.005 ± 0.000 (0.005..0.005) | 0.009 ± 0.001 (0.008..0.009) | 0.008 ± 0.000 (0.008..0.008) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.83 | -0.04 | 0.72 | 0.24 | -0.07 | 0.52 | 0.58 | 1.9 | 5.9 | ok | 41 | 36 |
| 2 | 2.94 | 0.26 | 0.69 | 0.46 | 0.20 | 0.58 | 0.71 | 1.9 | 5.4 | ok | 41 | 37 |
| **mean** | 2.88 | 0.11 | 0.70 | 0.35 | 0.06 | 0.55 | 0.65 | 1.9 | 5.6 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.18 (450 Myr) | – |
| 2 | -0.05 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.86 | 0.77 |
| 100 | 0.70 | 0.59 |
| 150 | 0.57 | 0.44 |
| 200 | 0.45 | 0.31 |
| 250 | 0.35 | 0.19 |
| 300 | 0.27 | 0.09 |
| 350 | 0.20 | 0.01 |
| 400 | 0.15 | -0.06 |
| 450 | 0.10 | -0.11 |

## Final region sizes (% of surface, largest first)

- seed 1: 27.2, 2.2, 1.1, 0.3, 0.1, 0.1
- seed 2: 23.5, 4.6, 0.6, 0.3, 0.1
