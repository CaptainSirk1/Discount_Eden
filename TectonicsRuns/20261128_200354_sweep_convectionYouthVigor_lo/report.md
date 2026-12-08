# Tectonics batch: sweep_convectionYouthVigor_lo

- Date: 2026-11-28 20:05
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 28.1 ± 1.5 (27.1..29.1) | 30.4 ± 1.0 (29.7..31.1) | 30.7 ± 0.5 (30.3..31.0) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| continents | 2.0 ± 0.0 (2.0..2.0) | 1.5 ± 0.7 (1.0..2.0) | 4.0 ± 0.0 (4.0..4.0) |
| fragments | 9.5 ± 3.5 (7.0..12.0) | 9.5 ± 0.7 (9.0..10.0) | 5.0 ± 5.7 (1.0..9.0) |
| largest region % of surface | 24.2 ± 0.1 (24.1..24.2) | 28.2 ± 0.0 (28.2..28.3) | 18.2 ± 5.3 (14.4..22.0) |
| largest share of continental % | 86 ± 5 (83..90) | 93 ± 3 (91..95) | 59 ± 18 (46..72) |
| aggregation | 0.45 ± 0.13 (0.36..0.54) | 0.55 ± 0.12 (0.47..0.63) | 0.41 ± 0.04 (0.38..0.44) |
| continental thickness km | 36.0 ± 1.1 (35.3..36.8) | 38.2 ± 3.4 (35.8..40.6) | 36.8 ± 0.2 (36.6..36.9) |
| oceanic thickness km | 10.8 ± 0.8 (10.2..11.3) | 7.2 ± 1.1 (6.4..8.0) | 7.4 ± 0.3 (7.2..7.7) |
| elevation contrast km | 5.15 ± 0.31 (4.93..5.37) | 6.28 ± 0.74 (5.76..6.81) | 6.05 ± 0.13 (5.96..6.14) |
| continental age Myr | 483 ± 1 (482..484) | 896 ± 60 (853..938) | 1333 ± 49 (1299..1368) |
| oceanic age Myr | 353 ± 52 (316..390) | 414 ± 185 (283..545) | 361 ± 26 (342..379) |
| continental speed / velRef | 0.84 ± 0.63 (0.40..1.28) | 0.29 ± 0.12 (0.21..0.37) | 0.47 ± 0.12 (0.39..0.56) |
| |ledger residual| | 4.8E-009 ± 5.1E-009 (1.2E-009..8.4E-009) | 1.0E-008 ± 7.4E-009 (5.1E-009..1.6E-008) | 8.7E-009 ± 2.0E-009 (7.3E-009..1.0E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.004 ± 0.000 (0.004..0.005) | 0.007 ± 0.001 (0.006..0.007) | 0.006 ± 0.001 (0.005..0.007) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.72 | 0.07 | 0.74 | 0.39 | 0.00 | 0.41 | 0.47 | 2.5 | 8.4 | ok | 40 | 37 |
| 2 | 2.96 | 0.17 | 0.63 | 0.31 | 0.01 | 0.48 | 0.64 | 2.7 | 12.4 | ok | 40 | 37 |
| **mean** | 2.84 | 0.12 | 0.69 | 0.35 | 0.00 | 0.45 | 0.55 | 2.6 | 10.4 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.02 (450 Myr) | – |
| 2 | -0.22 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.87 | 0.74 |
| 100 | 0.69 | 0.54 |
| 150 | 0.55 | 0.40 |
| 200 | 0.44 | 0.29 |
| 250 | 0.35 | 0.20 |
| 300 | 0.26 | 0.10 |
| 350 | 0.19 | 0.01 |
| 400 | 0.11 | -0.07 |
| 450 | 0.06 | -0.12 |

## Final region sizes (% of surface, largest first)

- seed 1: 14.4, 11.8, 2.8, 1.4, 0.1
- seed 2: 22.0, 3.3, 1.6, 1.2, 0.6, 0.3, 0.2, 0.1, 0.1, 0.1, 0.1, 0.0, … (13 regions)
