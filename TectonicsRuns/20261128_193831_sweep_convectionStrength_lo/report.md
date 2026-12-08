# Tectonics batch: sweep_convectionStrength_lo

- Date: 2026-11-28 19:39
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 3.645 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 21.2 ± 2.5 (19.4..23.0) | 25.2 ± 3.6 (22.7..27.8) | 24.5 ± 2.2 (22.9..26.1) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| continents | 1.5 ± 0.7 (1.0..2.0) | 4.5 ± 0.7 (4.0..5.0) | 4.0 ± 0.0 (4.0..4.0) |
| fragments | 17.5 ± 12.0 (9.0..26.0) | 27.5 ± 3.5 (25.0..30.0) | 20.5 ± 10.6 (13.0..28.0) |
| largest region % of surface | 17.9 ± 4.7 (14.6..21.2) | 10.7 ± 3.6 (8.1..13.3) | 13.1 ± 4.8 (9.7..16.5) |
| largest share of continental % | 83 ± 12 (75..92) | 44 ± 21 (29..58) | 55 ± 25 (37..72) |
| aggregation | 0.61 ± 0.10 (0.55..0.68) | 0.37 ± 0.19 (0.24..0.50) | 0.44 ± 0.19 (0.31..0.57) |
| continental thickness km | 32.7 ± 2.7 (30.8..34.7) | 32.8 ± 1.2 (32.0..33.6) | 33.5 ± 0.5 (33.2..33.9) |
| oceanic thickness km | 14.4 ± 1.0 (13.7..15.1) | 10.5 ± 0.6 (10.0..10.9) | 8.2 ± 0.1 (8.1..8.3) |
| elevation contrast km | 3.98 ± 0.73 (3.47..4.50) | 4.80 ± 0.35 (4.55..5.04) | 5.40 ± 0.17 (5.28..5.52) |
| continental age Myr | 507 ± 2 (506..508) | 974 ± 1 (973..974) | 1397 ± 13 (1388..1406) |
| oceanic age Myr | 483 ± 4 (481..486) | 670 ± 201 (528..812) | 882 ± 118 (799..965) |
| continental speed / velRef | 0.40 ± 0.25 (0.22..0.58) | 0.13 ± 0.04 (0.11..0.16) | 0.29 ± 0.24 (0.12..0.47) |
| |ledger residual| | 4.4E-009 ± 4.6E-010 (4.1E-009..4.7E-009) | 3.6E-009 ± 1.3E-009 (2.7E-009..4.5E-009) | 9.1E-009 ± 1.1E-008 (1.3E-009..1.7E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.0 ± 0.0 (11.0..11.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.009 ± 0.001 (0.008..0.010) | 0.016 ± 0.001 (0.015..0.017) | 0.014 ± 0.003 (0.012..0.016) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 21 ± 1 (20..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.73 | 0.53 | 0.87 | 0.68 | 0.42 | 0.51 | 0.57 | 3.2 | 24.6 | ok | 19 | 79 |
| 2 | 3.23 | 0.32 | 0.80 | 0.49 | 0.24 | 0.30 | 0.68 | 4.7 | 21.9 | ok | 19 | 78 |
| **mean** | 2.98 | 0.42 | 0.83 | 0.59 | 0.33 | 0.40 | 0.63 | 4.0 | 23.2 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | 0.16 (450 Myr) | – |
| 2 | 0.04 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.92 | 0.76 |
| 100 | 0.83 | 0.60 |
| 150 | 0.74 | 0.47 |
| 200 | 0.65 | 0.40 |
| 250 | 0.59 | 0.31 |
| 300 | 0.53 | 0.24 |
| 350 | 0.47 | 0.19 |
| 400 | 0.42 | 0.14 |
| 450 | 0.38 | 0.10 |

## Final region sizes (% of surface, largest first)

- seed 1: 16.5, 1.9, 1.2, 1.1, 0.4, 0.2, 0.2, 0.1, 0.1, 0.1, 0.1, 0.1, … (17 regions)
- seed 2: 9.7, 3.7, 2.9, 1.8, 1.0, 0.9, 0.8, 0.7, 0.5, 0.5, 0.4, 0.3, … (32 regions)
