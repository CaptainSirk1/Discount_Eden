# Tectonics batch: sweep_temperatureNoise_ref

- Date: 2026-11-27 12:37
- Seeds: 1, 2
- Settings: scene PlanetTectonicsMesh; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 25.5 ± 2.2 (24.0..27.1) | 26.4 ± 6.6 (21.7..31.0) | 27.5 ± 6.8 (22.6..32.3) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.1 ± 0.1 (0.0..0.2) | 0.1 ± 0.0 (0.1..0.1) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 1.5 ± 0.7 (1.0..2.0) | 1.5 ± 0.7 (1.0..2.0) |
| fragments | 6.0 ± 7.1 (1.0..11.0) | 6.0 ± 4.2 (3.0..9.0) | 3.5 ± 0.7 (3.0..4.0) |
| largest region % of surface | 23.2 ± 4.3 (20.2..26.2) | 23.8 ± 3.9 (21.1..26.6) | 25.7 ± 8.1 (20.0..31.4) |
| largest share of continental % | 90 ± 9 (84..97) | 91 ± 8 (86..97) | 93 ± 6 (88..97) |
| aggregation | 0.61 ± 0.02 (0.59..0.62) | 0.56 ± 0.21 (0.42..0.71) | 0.59 ± 0.12 (0.50..0.68) |
| continental thickness km | 45.0 ± 4.4 (41.9..48.0) | 47.7 ± 6.8 (42.9..52.5) | 46.2 ± 4.3 (43.2..49.2) |
| oceanic thickness km | 8.9 ± 0.3 (8.7..9.2) | 7.2 ± 1.9 (5.8..8.5) | 7.2 ± 0.4 (6.9..7.5) |
| elevation contrast km | 6.50 ± 0.71 (6.00..7.00) | 7.34 ± 1.53 (6.26..8.43) | 7.15 ± 0.32 (6.92..7.38) |
| continental age Myr | 475 ± 5 (472..478) | 872 ± 16 (861..883) | 1272 ± 7 (1267..1277) |
| oceanic age Myr | 246 ± 13 (237..256) | 313 ± 31 (291..335) | 316 ± 124 (229..403) |
| continental speed / velRef | 1.29 ± 0.73 (0.77..1.81) | 0.76 ± 0.57 (0.35..1.16) | 0.74 ± 0.29 (0.54..0.95) |
| |ledger residual| | 1.6E-008 ± 1.9E-008 (2.2E-009..2.9E-008) | 1.4E-008 ± 1.5E-008 (3.3E-009..2.4E-008) | 1.2E-008 ± 1.2E-008 (3.5E-009..2.0E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.006 ± 0.001 (0.005..0.006) | 0.008 ± 0.000 (0.008..0.008) | 0.008 ± 0.001 (0.007..0.008) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.82 | -0.05 | 0.75 | 0.30 | -0.12 | 0.50 | 0.62 | 1.6 | 5.7 | ok | 45 | 34 |
| 2 | 3.34 | 0.17 | 0.74 | 0.42 | 0.08 | 0.67 | 0.71 | 1.1 | 4.0 | ok | 42 | 35 |
| **mean** | 3.08 | 0.06 | 0.74 | 0.36 | -0.02 | 0.59 | 0.66 | 1.4 | 4.9 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.10 (450 Myr) | – |
| 2 | -0.04 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.90 | 0.73 |
| 100 | 0.74 | 0.55 |
| 150 | 0.60 | 0.38 |
| 200 | 0.47 | 0.24 |
| 250 | 0.36 | 0.13 |
| 300 | 0.26 | 0.05 |
| 350 | 0.18 | 0.00 |
| 400 | 0.11 | -0.05 |
| 450 | 0.05 | -0.07 |

## Final region sizes (% of surface, largest first)

- seed 1: 31.4, 0.2, 0.2, 0.1, 0.0
- seed 2: 20.0, 1.7, 0.3, 0.1, 0.0
