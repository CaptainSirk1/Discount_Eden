# Tectonics batch: sweep_meshJitter_lo

- Date: 2026-11-28 21:10
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 27.1 ± 3.4 (24.7..29.5) | 30.5 ± 2.6 (28.6..32.3) | 31.6 ± 3.2 (29.3..33.9) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.1) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 3.0 ± 0.0 (3.0..3.0) | 2.5 ± 0.7 (2.0..3.0) |
| fragments | 1.5 ± 0.7 (1.0..2.0) | 6.5 ± 2.1 (5.0..8.0) | 3.5 ± 0.7 (3.0..4.0) |
| largest region % of surface | 26.4 ± 4.0 (23.5..29.2) | 22.1 ± 7.3 (16.9..27.3) | 17.4 ± 2.2 (15.8..19.0) |
| largest share of continental % | 97 ± 3 (95..99) | 72 ± 18 (59..84) | 55 ± 1 (54..56) |
| aggregation | 0.55 ± 0.11 (0.48..0.63) | 0.25 ± 0.06 (0.21..0.29) | 0.31 ± 0.11 (0.23..0.39) |
| continental thickness km | 41.9 ± 2.9 (39.9..44.0) | 38.8 ± 3.2 (36.5..41.1) | 37.6 ± 1.5 (36.6..38.7) |
| oceanic thickness km | 8.8 ± 0.6 (8.3..9.2) | 7.5 ± 0.5 (7.2..7.9) | 7.3 ± 0.3 (7.1..7.5) |
| elevation contrast km | 6.41 ± 0.45 (6.09..6.74) | 6.26 ± 0.47 (5.92..6.59) | 6.10 ± 0.17 (5.98..6.22) |
| continental age Myr | 478 ± 3 (476..480) | 906 ± 39 (878..933) | 1340 ± 45 (1308..1371) |
| oceanic age Myr | 317 ± 20 (303..331) | 394 ± 28 (374..413) | 387 ± 34 (363..411) |
| continental speed / velRef | 0.54 ± 0.54 (0.16..0.92) | 0.36 ± 0.02 (0.35..0.37) | 0.44 ± 0.16 (0.32..0.55) |
| |ledger residual| | 8.2E-009 ± 1.2E-009 (7.4E-009..9.0E-009) | 8.4E-009 ± 4.4E-009 (5.3E-009..1.2E-008) | 7.0E-009 ± 9.1E-009 (6.2E-010..1.3E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.006 ± 0.000 (0.006..0.006) | 0.008 ± 0.002 (0.006..0.009) | 0.008 ± 0.000 (0.008..0.008) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.28 | 0.25 | 0.78 | 0.44 | 0.21 | 0.27 | 0.47 | 2.7 | 3.9 | ok | 42 | 36 |
| 2 | 2.73 | 0.23 | 0.72 | 0.33 | 0.08 | 0.23 | 0.51 | 2.2 | 7.2 | ok | 42 | 36 |
| **mean** | 2.50 | 0.24 | 0.75 | 0.39 | 0.15 | 0.25 | 0.49 | 2.5 | 5.5 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.23 (450 Myr) | – |
| 2 | -0.19 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.90 | 0.73 |
| 100 | 0.75 | 0.48 |
| 150 | 0.61 | 0.30 |
| 200 | 0.49 | 0.17 |
| 250 | 0.39 | 0.06 |
| 300 | 0.31 | -0.03 |
| 350 | 0.25 | -0.12 |
| 400 | 0.20 | -0.17 |
| 450 | 0.17 | -0.21 |

## Final region sizes (% of surface, largest first)

- seed 1: 19.0, 14.5, 0.1, 0.1, 0.1
- seed 2: 15.8, 6.5, 6.4, 0.1, 0.1, 0.1, 0.0
