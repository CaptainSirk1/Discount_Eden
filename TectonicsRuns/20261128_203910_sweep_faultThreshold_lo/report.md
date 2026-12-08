# Tectonics batch: sweep_faultThreshold_lo

- Date: 2026-11-28 20:40
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 26.8 ± 1.9 (25.5..28.2) | 32.2 ± 1.6 (31.1..33.3) | 35.5 ± 2.5 (33.7..37.3) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.1 (0.0..0.1) | 0.1 ± 0.1 (0.0..0.2) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 2.0 ± 1.4 (1.0..3.0) | 4.0 ± 0.0 (4.0..4.0) |
| fragments | 6.0 ± 2.8 (4.0..8.0) | 2.0 ± 2.8 (0.0..4.0) | 4.0 ± 0.0 (4.0..4.0) |
| largest region % of surface | 25.0 ± 2.7 (23.1..26.9) | 28.1 ± 3.7 (25.4..30.7) | 21.5 ± 2.6 (19.6..23.4) |
| largest share of continental % | 93 ± 3 (91..95) | 88 ± 16 (76..99) | 61 ± 12 (53..69) |
| aggregation | 0.61 ± 0.02 (0.59..0.62) | 0.51 ± 0.14 (0.40..0.61) | 0.31 ± 0.01 (0.30..0.31) |
| continental thickness km | 44.7 ± 5.0 (41.1..48.2) | 42.4 ± 1.1 (41.7..43.2) | 39.1 ± 2.1 (37.6..40.5) |
| oceanic thickness km | 9.5 ± 0.2 (9.4..9.7) | 8.0 ± 1.0 (7.3..8.8) | 8.4 ± 0.2 (8.3..8.6) |
| elevation contrast km | 6.45 ± 0.52 (6.08..6.82) | 6.34 ± 0.21 (6.19..6.50) | 5.91 ± 0.23 (5.75..6.07) |
| continental age Myr | 477 ± 0 (477..477) | 862 ± 15 (851..873) | 1259 ± 0 (1259..1259) |
| oceanic age Myr | 258 ± 46 (225..291) | 233 ± 48 (199..266) | 274 ± 39 (246..301) |
| continental speed / velRef | 0.91 ± 0.23 (0.75..1.07) | 0.88 ± 0.34 (0.64..1.12) | 0.71 ± 0.32 (0.48..0.94) |
| |ledger residual| | 2.4E-009 ± 1.2E-009 (1.5E-009..3.3E-009) | 4.1E-009 ± 2.8E-009 (2.2E-009..6.1E-009) | 1.1E-008 ± 1.1E-008 (2.6E-009..1.8E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.005 ± 0.000 (0.005..0.005) | 0.007 ± 0.000 (0.007..0.007) | 0.007 ± 0.002 (0.006..0.008) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.77 | 0.03 | 0.69 | 0.26 | 0.00 | 0.45 | 0.61 | 2.9 | 5.0 | ok | 41 | 36 |
| 2 | 3.04 | 0.10 | 0.60 | 0.14 | -0.08 | 0.45 | 0.61 | 2.9 | 3.6 | ok | 41 | 37 |
| **mean** | 2.90 | 0.07 | 0.65 | 0.20 | -0.04 | 0.45 | 0.61 | 2.9 | 4.3 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.26 (450 Myr) | – |
| 2 | -0.21 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.86 | 0.74 |
| 100 | 0.65 | 0.53 |
| 150 | 0.46 | 0.35 |
| 200 | 0.31 | 0.20 |
| 250 | 0.20 | 0.07 |
| 300 | 0.11 | -0.05 |
| 350 | 0.05 | -0.14 |
| 400 | 0.01 | -0.20 |
| 450 | -0.02 | -0.23 |

## Final region sizes (% of surface, largest first)

- seed 1: 19.6, 8.5, 6.3, 1.5, 0.4, 0.2, 0.1, 0.0
- seed 2: 23.4, 5.1, 1.6, 1.3, 0.7, 0.5, 0.3, 0.0
