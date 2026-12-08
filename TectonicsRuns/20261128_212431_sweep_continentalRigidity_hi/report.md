# Tectonics batch: sweep_continentalRigidity_hi

- Date: 2026-11-28 21:25
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 26.9 ± 0.6 (26.5..27.4) | 27.9 ± 3.4 (25.5..30.3) | 30.3 ± 2.3 (28.6..31.9) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.1 (0.0..0.1) | 0.1 ± 0.0 (0.0..0.1) |
| continents | 1.5 ± 0.7 (1.0..2.0) | 1.0 ± 0.0 (1.0..1.0) | 2.5 ± 0.7 (2.0..3.0) |
| fragments | 4.5 ± 2.1 (3.0..6.0) | 6.5 ± 4.9 (3.0..10.0) | 3.5 ± 2.1 (2.0..5.0) |
| largest region % of surface | 22.6 ± 5.5 (18.7..26.5) | 26.5 ± 2.6 (24.6..28.4) | 22.5 ± 6.2 (18.1..26.9) |
| largest share of continental % | 84 ± 18 (71..97) | 95 ± 2 (94..97) | 74 ± 15 (63..84) |
| aggregation | 0.52 ± 0.09 (0.46..0.59) | 0.59 ± 0.16 (0.47..0.70) | 0.47 ± 0.13 (0.37..0.56) |
| continental thickness km | 42.0 ± 8.2 (36.2..47.8) | 45.7 ± 2.5 (43.9..47.5) | 44.1 ± 2.7 (42.2..46.0) |
| oceanic thickness km | 9.3 ± 1.0 (8.6..10.1) | 7.2 ± 1.8 (6.0..8.5) | 6.5 ± 0.3 (6.3..6.7) |
| elevation contrast km | 6.11 ± 1.26 (5.22..7.00) | 7.07 ± 0.89 (6.44..7.69) | 7.14 ± 0.48 (6.80..7.48) |
| continental age Myr | 479 ± 1 (479..480) | 870 ± 24 (853..887) | 1261 ± 4 (1258..1264) |
| oceanic age Myr | 260 ± 14 (250..270) | 316 ± 62 (272..360) | 330 ± 62 (286..374) |
| continental speed / velRef | 1.17 ± 0.60 (0.75..1.60) | 0.74 ± 0.62 (0.31..1.18) | 0.64 ± 0.03 (0.62..0.66) |
| |ledger residual| | 3.4E-009 ± 1.0E-009 (2.7E-009..4.2E-009) | 7.5E-009 ± 8.9E-009 (1.2E-009..1.4E-008) | 1.3E-008 ± 6.0E-009 (8.4E-009..1.7E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.005 ± 0.000 (0.005..0.005) | 0.007 ± 0.001 (0.007..0.008) | 0.007 ± 0.001 (0.006..0.008) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.99 | -0.13 | 0.72 | 0.20 | -0.22 | 0.53 | 0.62 | 1.5 | 5.8 | ok | 41 | 36 |
| 2 | 2.77 | 0.40 | 0.71 | 0.45 | 0.18 | 0.53 | 0.70 | 1.9 | 4.9 | ok | 40 | 37 |
| **mean** | 2.88 | 0.14 | 0.71 | 0.32 | -0.02 | 0.53 | 0.66 | 1.7 | 5.3 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.02 (450 Myr) | – |
| 2 | -0.25 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.87 | 0.77 |
| 100 | 0.71 | 0.57 |
| 150 | 0.57 | 0.41 |
| 200 | 0.44 | 0.26 |
| 250 | 0.32 | 0.12 |
| 300 | 0.22 | 0.02 |
| 350 | 0.13 | -0.04 |
| 400 | 0.07 | -0.09 |
| 450 | 0.02 | -0.14 |

## Final region sizes (% of surface, largest first)

- seed 1: 26.9, 3.0, 0.9, 0.8, 0.0, 0.0, 0.0
- seed 2: 18.1, 6.8, 3.2, 0.1, 0.1
