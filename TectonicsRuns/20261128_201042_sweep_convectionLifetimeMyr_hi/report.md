# Tectonics batch: sweep_convectionLifetimeMyr_hi

- Date: 2026-11-28 20:12
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 24.4 ± 11.3 (16.4..32.4) | 24.5 ± 10.5 (17.1..31.9) | 29.1 ± 8.1 (23.3..34.8) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.1 ± 0.1 (0.0..0.1) | 0.4 ± 0.3 (0.1..0.6) |
| continents | 2.0 ± 1.4 (1.0..3.0) | 2.0 ± 1.4 (1.0..3.0) | 2.5 ± 2.1 (1.0..4.0) |
| fragments | 6.0 ± 7.1 (1.0..11.0) | 5.0 ± 7.1 (0.0..10.0) | 0.0 ± 0.0 (0.0..0.0) |
| largest region % of surface | 16.6 ± 0.8 (16.0..17.2) | 18.2 ± 1.6 (17.0..19.3) | 20.2 ± 4.4 (17.1..23.3) |
| largest share of continental % | 75 ± 31 (53..98) | 80 ± 28 (60..100) | 74 ± 36 (49..100) |
| aggregation | 0.51 ± 0.44 (0.20..0.82) | 0.59 ± 0.32 (0.37..0.82) | 0.52 ± 0.27 (0.33..0.71) |
| continental thickness km | 49.1 ± 12.9 (39.9..58.2) | 52.9 ± 13.7 (43.2..62.6) | 44.0 ± 4.1 (41.1..46.9) |
| oceanic thickness km | 8.2 ± 1.1 (7.4..9.0) | 6.8 ± 1.5 (5.8..7.9) | 6.0 ± 1.0 (5.3..6.8) |
| elevation contrast km | 7.20 ± 1.87 (5.88..8.52) | 8.02 ± 2.01 (6.60..9.44) | 7.15 ± 0.65 (6.69..7.61) |
| continental age Myr | 471 ± 9 (465..478) | 893 ± 20 (879..907) | 1277 ± 76 (1223..1332) |
| oceanic age Myr | 232 ± 75 (179..285) | 302 ± 7 (297..307) | 311 ± 32 (288..334) |
| continental speed / velRef | 0.95 ± 0.11 (0.88..1.03) | 0.66 ± 0.28 (0.46..0.86) | 0.59 ± 0.35 (0.35..0.84) |
| |ledger residual| | 1.2E-008 ± 2.2E-009 (1.0E-008..1.3E-008) | 1.7E-008 ± 3.6E-009 (1.5E-008..2.0E-008) | 2.5E-008 ± 7.3E-009 (2.0E-008..3.1E-008) |
| live convection cells | 12.0 ± 0.0 (12.0..12.0) | 12.0 ± 0.0 (12.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.009 ± 0.000 (0.009..0.009) | 0.005 ± 0.002 (0.003..0.006) | 0.006 ± 0.002 (0.005..0.007) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 7 ± 1 (6..8) | 12 ± 0 (12..12) | 18 ± 3 (16..20) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.59 | 0.05 | 0.75 | 0.31 | -0.05 | 0.32 | 0.39 | 3.2 | 6.4 | ok | 41 | 37 |
| 2 | 2.24 | 0.45 | 0.82 | 0.53 | 0.36 | 0.78 | 0.82 | 1.0 | 0.6 | ok | 40 | 37 |
| **mean** | 2.41 | 0.25 | 0.79 | 0.42 | 0.15 | 0.55 | 0.61 | 2.1 | 3.5 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.16 (450 Myr) | – |
| 2 | -0.40 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.92 | 0.79 |
| 100 | 0.79 | 0.59 |
| 150 | 0.66 | 0.42 |
| 200 | 0.54 | 0.26 |
| 250 | 0.42 | 0.13 |
| 300 | 0.33 | 0.01 |
| 350 | 0.26 | -0.10 |
| 400 | 0.21 | -0.21 |
| 450 | 0.18 | -0.28 |

## Final region sizes (% of surface, largest first)

- seed 1: 17.1, 11.3, 4.9, 1.3
- seed 2: 23.3
