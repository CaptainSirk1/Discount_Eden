# Tectonics batch: sweep_continentalRigidity_lo

- Date: 2026-11-28 21:24
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 27.6 ± 2.8 (25.7..29.6) | 31.1 ± 7.5 (25.8..36.4) | 32.5 ± 5.7 (28.5..36.5) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.2 ± 0.0 (0.1..0.2) |
| continents | 2.0 ± 1.4 (1.0..3.0) | 1.0 ± 0.0 (1.0..1.0) | 1.5 ± 0.7 (1.0..2.0) |
| fragments | 5.0 ± 5.7 (1.0..9.0) | 1.5 ± 0.7 (1.0..2.0) | 3.5 ± 0.7 (3.0..4.0) |
| largest region % of surface | 20.4 ± 12.3 (11.7..29.1) | 30.4 ± 7.6 (25.0..35.8) | 30.7 ± 7.5 (25.4..36.0) |
| largest share of continental % | 72 ± 37 (46..98) | 98 ± 1 (97..98) | 94 ± 7 (89..99) |
| aggregation | 0.47 ± 0.00 (0.47..0.47) | 0.42 ± 0.38 (0.15..0.69) | 0.43 ± 0.17 (0.31..0.55) |
| continental thickness km | 40.4 ± 5.5 (36.5..44.3) | 42.3 ± 6.3 (37.8..46.7) | 40.4 ± 3.5 (37.9..42.8) |
| oceanic thickness km | 9.3 ± 1.4 (8.3..10.3) | 6.7 ± 0.9 (6.1..7.3) | 6.7 ± 0.1 (6.7..6.8) |
| elevation contrast km | 6.00 ± 1.09 (5.23..6.77) | 6.82 ± 1.01 (6.11..7.53) | 6.71 ± 0.47 (6.38..7.04) |
| continental age Myr | 477 ± 3 (475..479) | 896 ± 61 (853..939) | 1320 ± 109 (1243..1397) |
| oceanic age Myr | 283 ± 17 (271..295) | 323 ± 84 (264..383) | 336 ± 100 (265..406) |
| continental speed / velRef | 0.87 ± 1.00 (0.17..1.58) | 0.78 ± 0.06 (0.74..0.83) | 0.31 ± 0.01 (0.30..0.31) |
| |ledger residual| | 8.2E-010 ± 5.1E-010 (4.6E-010..1.2E-009) | 1.0E-008 ± 1.4E-008 (3.9E-010..2.0E-008) | 2.2E-008 ± 1.8E-010 (2.2E-008..2.2E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.005 ± 0.001 (0.005..0.006) | 0.008 ± 0.001 (0.008..0.009) | 0.009 ± 0.000 (0.008..0.009) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.21 | 0.14 | 0.83 | 0.49 | 0.06 | 0.29 | 0.47 | 1.3 | 2.4 | ok | 41 | 37 |
| 2 | 3.14 | 0.23 | 0.65 | 0.34 | -0.02 | 0.56 | 0.70 | 1.8 | 4.7 | ok | 40 | 37 |
| **mean** | 2.67 | 0.19 | 0.74 | 0.42 | 0.02 | 0.42 | 0.58 | 1.5 | 3.5 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.17 (450 Myr) | – |
| 2 | -0.14 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.89 | 0.74 |
| 100 | 0.74 | 0.54 |
| 150 | 0.62 | 0.39 |
| 200 | 0.51 | 0.26 |
| 250 | 0.42 | 0.14 |
| 300 | 0.32 | 0.04 |
| 350 | 0.24 | -0.05 |
| 400 | 0.16 | -0.12 |
| 450 | 0.09 | -0.15 |

## Final region sizes (% of surface, largest first)

- seed 1: 36.0, 0.1, 0.1, 0.0
- seed 2: 25.4, 2.3, 0.4, 0.1, 0.1, 0.0
