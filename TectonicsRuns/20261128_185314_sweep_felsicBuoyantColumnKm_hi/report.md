# Tectonics batch: sweep_felsicBuoyantColumnKm_hi

- Date: 2026-11-28 18:54
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 26.8 ± 0.7 (26.3..27.3) | 28.1 ± 2.3 (26.5..29.7) | 30.6 ± 1.4 (29.7..31.6) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.1 ± 0.1 (0.0..0.2) | 0.1 ± 0.0 (0.1..0.1) |
| continents | 1.5 ± 0.7 (1.0..2.0) | 1.5 ± 0.7 (1.0..2.0) | 2.5 ± 0.7 (2.0..3.0) |
| fragments | 5.0 ± 4.2 (2.0..8.0) | 8.0 ± 8.5 (2.0..14.0) | 3.0 ± 4.2 (0.0..6.0) |
| largest region % of surface | 21.8 ± 6.6 (17.1..26.5) | 25.1 ± 0.8 (24.5..25.7) | 25.9 ± 5.5 (22.0..29.8) |
| largest share of continental % | 81 ± 23 (65..97) | 90 ± 10 (82..97) | 84 ± 14 (74..94) |
| aggregation | 0.53 ± 0.08 (0.48..0.59) | 0.58 ± 0.15 (0.47..0.68) | 0.51 ± 0.07 (0.46..0.56) |
| continental thickness km | 42.0 ± 8.3 (36.1..47.9) | 44.4 ± 0.6 (44.0..44.8) | 43.1 ± 1.3 (42.2..44.0) |
| oceanic thickness km | 9.4 ± 0.9 (8.7..10.0) | 7.5 ± 1.3 (6.6..8.5) | 7.1 ± 0.5 (6.7..7.4) |
| elevation contrast km | 6.10 ± 1.23 (5.22..6.97) | 6.80 ± 0.50 (6.45..7.15) | 6.75 ± 0.06 (6.71..6.79) |
| continental age Myr | 480 ± 1 (479..481) | 873 ± 18 (860..886) | 1261 ± 21 (1246..1276) |
| oceanic age Myr | 262 ± 17 (250..274) | 301 ± 75 (249..354) | 284 ± 55 (245..322) |
| continental speed / velRef | 1.16 ± 0.56 (0.76..1.55) | 0.92 ± 0.33 (0.69..1.15) | 0.62 ± 0.14 (0.52..0.72) |
| |ledger residual| | 9.3E-010 ± 2.8E-010 (7.3E-010..1.1E-009) | 2.9E-009 ± 1.2E-009 (2.1E-009..3.8E-009) | 6.5E-009 ± 1.1E-009 (5.8E-009..7.3E-009) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.005 ± 0.000 (0.005..0.005) | 0.007 ± 0.000 (0.007..0.007) | 0.007 ± 0.000 (0.007..0.007) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.88 | -0.09 | 0.72 | 0.25 | -0.14 | 0.52 | 0.63 | 2.2 | 7.0 | ok | 42 | 36 |
| 2 | 3.14 | 0.16 | 0.65 | 0.30 | 0.04 | 0.54 | 0.70 | 2.0 | 4.6 | ok | 40 | 37 |
| **mean** | 3.01 | 0.04 | 0.69 | 0.27 | -0.05 | 0.53 | 0.66 | 2.1 | 5.8 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.07 (450 Myr) | – |
| 2 | -0.20 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.87 | 0.76 |
| 100 | 0.69 | 0.56 |
| 150 | 0.53 | 0.41 |
| 200 | 0.39 | 0.28 |
| 250 | 0.27 | 0.17 |
| 300 | 0.17 | 0.07 |
| 350 | 0.10 | -0.03 |
| 400 | 0.04 | -0.09 |
| 450 | -0.01 | -0.14 |

## Final region sizes (% of surface, largest first)

- seed 1: 29.8, 1.0, 0.2, 0.1, 0.1, 0.1, 0.0, 0.0
- seed 2: 22.0, 5.5, 1.8
