# Tectonics batch: sweep_magmaticReturnFraction_hi

- Date: 2026-11-28 21:31
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 33.4 ± 4.2 (30.4..36.4) | 47.3 ± 3.2 (45.0..49.6) | 55.3 ± 4.3 (52.2..58.3) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.3 ± 0.4 (0.0..0.6) | 1.4 ± 0.9 (0.8..2.1) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 2.5 ± 2.1 (1.0..4.0) | 1.0 ± 0.0 (1.0..1.0) |
| fragments | 8.5 ± 7.8 (3.0..14.0) | 4.5 ± 3.5 (2.0..7.0) | 1.0 ± 1.4 (0.0..2.0) |
| largest region % of surface | 31.4 ± 5.8 (27.3..35.5) | 42.9 ± 2.4 (41.2..44.6) | 54.6 ± 3.9 (51.8..57.3) |
| largest share of continental % | 94 ± 5 (90..97) | 91 ± 11 (83..99) | 99 ± 1 (98..99) |
| aggregation | 0.47 ± 0.07 (0.43..0.52) | 0.34 ± 0.23 (0.18..0.50) | 0.21 ± 0.16 (0.10..0.33) |
| continental thickness km | 43.1 ± 4.2 (40.1..46.1) | 45.6 ± 2.4 (43.9..47.2) | 47.1 ± 2.8 (45.2..49.0) |
| oceanic thickness km | 10.3 ± 0.8 (9.7..10.9) | 8.3 ± 1.5 (7.3..9.3) | 8.1 ± 0.5 (7.7..8.4) |
| elevation contrast km | 6.17 ± 0.67 (5.70..6.65) | 6.85 ± 0.75 (6.32..7.38) | 6.91 ± 0.24 (6.75..7.08) |
| continental age Myr | 446 ± 2 (445..448) | 773 ± 66 (726..820) | 1062 ± 53 (1024..1099) |
| oceanic age Myr | 267 ± 20 (253..281) | 258 ± 35 (233..282) | 225 ± 93 (159..291) |
| continental speed / velRef | 0.66 ± 0.73 (0.15..1.18) | 0.43 ± 0.04 (0.40..0.46) | 0.49 ± 0.41 (0.20..0.78) |
| |ledger residual| | 3.1E-009 ± 1.1E-009 (2.4E-009..3.9E-009) | 6.9E-010 ± 1.1E-010 (6.1E-010..7.6E-010) | 1.1E-008 ± 9.1E-009 (4.9E-009..1.8E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.006 ± 0.000 (0.006..0.006) | 0.008 ± 0.000 (0.008..0.008) | 0.009 ± 0.000 (0.009..0.009) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 1.81 | 0.22 | 0.80 | 0.46 | 0.17 | 0.20 | 0.42 | 1.9 | 4.5 | ok | 41 | 36 |
| 2 | 2.15 | 0.10 | 0.67 | 0.25 | -0.08 | 0.37 | 0.56 | 1.3 | 4.9 | ok | 41 | 37 |
| **mean** | 1.98 | 0.16 | 0.74 | 0.35 | 0.05 | 0.28 | 0.49 | 1.6 | 4.7 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.26 (450 Myr) | – |
| 2 | -0.26 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.89 | 0.77 |
| 100 | 0.74 | 0.59 |
| 150 | 0.59 | 0.43 |
| 200 | 0.46 | 0.27 |
| 250 | 0.35 | 0.12 |
| 300 | 0.27 | -0.03 |
| 350 | 0.20 | -0.15 |
| 400 | 0.13 | -0.22 |
| 450 | 0.09 | -0.26 |

## Final region sizes (% of surface, largest first)

- seed 1: 57.3, 0.5, 0.3
- seed 2: 51.8
