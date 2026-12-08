# Tectonics batch: sweep_gravityLock_hi

- Date: 2026-11-28 18:10
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 25.8 ± 2.3 (24.2..27.4) | 26.4 ± 6.5 (21.8..31.0) | 26.7 ± 3.2 (24.4..29.0) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.1 (0.0..0.1) | 0.1 ± 0.0 (0.0..0.1) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 1.5 ± 0.7 (1.0..2.0) | 1.5 ± 0.7 (1.0..2.0) |
| fragments | 6.5 ± 4.9 (3.0..10.0) | 5.0 ± 1.4 (4.0..6.0) | 2.0 ± 2.8 (0.0..4.0) |
| largest region % of surface | 23.8 ± 3.7 (21.2..26.4) | 23.7 ± 3.8 (21.0..26.4) | 24.8 ± 2.2 (23.3..26.4) |
| largest share of continental % | 92 ± 6 (88..96) | 91 ± 8 (85..96) | 93 ± 3 (91..95) |
| aggregation | 0.61 ± 0.03 (0.59..0.63) | 0.60 ± 0.17 (0.49..0.72) | 0.61 ± 0.07 (0.56..0.65) |
| continental thickness km | 44.9 ± 4.6 (41.6..48.1) | 47.2 ± 5.4 (43.4..51.1) | 48.0 ± 3.5 (45.6..50.5) |
| oceanic thickness km | 8.9 ± 0.4 (8.6..9.2) | 7.2 ± 1.5 (6.1..8.2) | 6.9 ± 1.4 (5.9..7.8) |
| elevation contrast km | 6.50 ± 0.76 (5.96..7.04) | 7.30 ± 1.27 (6.40..8.20) | 7.45 ± 0.78 (6.89..8.00) |
| continental age Myr | 476 ± 5 (472..479) | 881 ± 18 (868..894) | 1277 ± 14 (1267..1288) |
| oceanic age Myr | 245 ± 12 (237..253) | 323 ± 35 (298..347) | 255 ± 27 (236..275) |
| continental speed / velRef | 1.29 ± 0.72 (0.78..1.80) | 0.70 ± 0.68 (0.22..1.18) | 0.48 ± 0.00 (0.48..0.49) |
| |ledger residual| | 4.3E-009 ± 4.6E-009 (1.1E-009..7.5E-009) | 1.5E-008 ± 1.5E-008 (4.1E-009..2.5E-008) | 2.3E-008 ± 5.4E-009 (1.9E-008..2.6E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.006 ± 0.001 (0.005..0.006) | 0.008 ± 0.000 (0.008..0.008) | 0.008 ± 0.001 (0.007..0.008) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 3.11 | -0.21 | 0.72 | 0.18 | -0.26 | 0.54 | 0.63 | 2.0 | 4.1 | ok | 41 | 36 |
| 2 | 3.05 | 0.32 | 0.77 | 0.51 | 0.25 | 0.68 | 0.73 | 1.0 | 5.7 | ok | 41 | 36 |
| **mean** | 3.08 | 0.06 | 0.75 | 0.35 | 0.00 | 0.61 | 0.68 | 1.5 | 4.9 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | 0.01 (450 Myr) | – |
| 2 | -0.09 (350 Myr) | -0.08 (400 Myr) |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.90 | 0.75 |
| 100 | 0.75 | 0.56 |
| 150 | 0.60 | 0.39 |
| 200 | 0.47 | 0.25 |
| 250 | 0.35 | 0.15 |
| 300 | 0.25 | 0.07 |
| 350 | 0.16 | 0.02 |
| 400 | 0.09 | -0.01 |
| 450 | 0.04 | -0.03 |

## Final region sizes (% of surface, largest first)

- seed 1: 26.4, 2.5
- seed 2: 23.3, 0.4, 0.4, 0.1, 0.0
