# Tectonics batch: sweep_riftDamageThreshold_lo

- Date: 2026-11-28 18:50
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 25.6 ± 2.0 (24.2..27.0) | 26.8 ± 6.6 (22.2..31.5) | 29.4 ± 3.2 (27.1..31.7) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.1 (0.0..0.1) | 0.0 ± 0.0 (0.0..0.0) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 1.5 ± 0.7 (1.0..2.0) | 2.5 ± 0.7 (2.0..3.0) |
| fragments | 5.5 ± 6.4 (1.0..10.0) | 5.0 ± 4.2 (2.0..8.0) | 3.5 ± 0.7 (3.0..4.0) |
| largest region % of surface | 23.3 ± 4.0 (20.5..26.2) | 24.0 ± 3.4 (21.6..26.4) | 22.5 ± 6.2 (18.1..26.9) |
| largest share of continental % | 91 ± 8 (85..97) | 91 ± 10 (84..97) | 76 ± 13 (67..85) |
| aggregation | 0.61 ± 0.02 (0.59..0.62) | 0.55 ± 0.20 (0.41..0.69) | 0.40 ± 0.11 (0.32..0.48) |
| continental thickness km | 44.9 ± 4.5 (41.8..48.1) | 48.2 ± 6.8 (43.3..53.0) | 44.0 ± 1.8 (42.7..45.3) |
| oceanic thickness km | 8.9 ± 0.3 (8.7..9.1) | 7.0 ± 1.8 (5.7..8.2) | 7.3 ± 0.2 (7.2..7.5) |
| elevation contrast km | 6.49 ± 0.73 (5.98..7.01) | 7.42 ± 1.51 (6.35..8.48) | 6.84 ± 0.26 (6.66..7.02) |
| continental age Myr | 475 ± 5 (472..478) | 864 ± 18 (852..877) | 1263 ± 1 (1262..1263) |
| oceanic age Myr | 245 ± 16 (234..256) | 301 ± 21 (287..316) | 302 ± 80 (245..359) |
| continental speed / velRef | 1.29 ± 0.72 (0.77..1.80) | 0.75 ± 0.53 (0.38..1.13) | 0.68 ± 0.02 (0.67..0.69) |
| |ledger residual| | 7.6E-009 ± 7.4E-009 (2.4E-009..1.3E-008) | 1.1E-008 ± 6.2E-009 (6.9E-009..1.6E-008) | 9.3E-009 ± 5.6E-009 (5.3E-009..1.3E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.006 ± 0.001 (0.005..0.006) | 0.007 ± 0.001 (0.007..0.008) | 0.007 ± 0.000 (0.007..0.007) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.82 | 0.03 | 0.75 | 0.32 | -0.04 | 0.49 | 0.62 | 2.4 | 5.7 | ok | 42 | 36 |
| 2 | 3.14 | 0.19 | 0.72 | 0.41 | 0.11 | 0.57 | 0.70 | 1.3 | 4.2 | ok | 40 | 38 |
| **mean** | 2.98 | 0.11 | 0.74 | 0.37 | 0.04 | 0.53 | 0.66 | 1.9 | 4.9 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.08 (400 Myr) | -0.07 (450 Myr) |
| 2 | -0.14 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.89 | 0.74 |
| 100 | 0.74 | 0.53 |
| 150 | 0.59 | 0.36 |
| 200 | 0.47 | 0.22 |
| 250 | 0.37 | 0.11 |
| 300 | 0.29 | 0.02 |
| 350 | 0.22 | -0.04 |
| 400 | 0.16 | -0.08 |
| 450 | 0.10 | -0.10 |

## Final region sizes (% of surface, largest first)

- seed 1: 26.9, 3.1, 1.1, 0.1, 0.0, 0.0, 0.0
- seed 2: 18.1, 6.7, 0.7, 0.6, 0.0
