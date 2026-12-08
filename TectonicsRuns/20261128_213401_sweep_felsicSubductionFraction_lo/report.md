# Tectonics batch: sweep_felsicSubductionFraction_lo

- Date: 2026-11-28 21:35
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 25.7 ± 2.4 (24.0..27.4) | 27.2 ± 5.2 (23.6..30.9) | 29.1 ± 3.6 (26.5..31.6) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.1 ± 0.2 (0.0..0.2) | 0.1 ± 0.0 (0.1..0.2) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 1.5 ± 0.7 (1.0..2.0) | 2.0 ± 0.0 (2.0..2.0) |
| fragments | 7.0 ± 7.1 (2.0..12.0) | 6.5 ± 6.4 (2.0..11.0) | 5.5 ± 0.7 (5.0..6.0) |
| largest region % of surface | 23.5 ± 4.1 (20.6..26.4) | 24.6 ± 2.4 (22.9..26.3) | 23.7 ± 7.4 (18.5..29.0) |
| largest share of continental % | 91 ± 7 (86..96) | 91 ± 9 (85..97) | 81 ± 15 (70..92) |
| aggregation | 0.61 ± 0.02 (0.59..0.62) | 0.61 ± 0.13 (0.51..0.70) | 0.55 ± 0.04 (0.52..0.58) |
| continental thickness km | 44.7 ± 4.3 (41.6..47.8) | 46.9 ± 4.6 (43.6..50.1) | 44.8 ± 0.4 (44.6..45.1) |
| oceanic thickness km | 9.0 ± 0.4 (8.7..9.3) | 7.0 ± 1.7 (5.8..8.3) | 6.8 ± 0.8 (6.3..7.4) |
| elevation contrast km | 6.45 ± 0.75 (5.92..6.98) | 7.30 ± 1.21 (6.45..8.16) | 7.04 ± 0.31 (6.82..7.26) |
| continental age Myr | 475 ± 4 (472..478) | 868 ± 17 (856..880) | 1285 ± 6 (1281..1289) |
| oceanic age Myr | 245 ± 16 (234..256) | 333 ± 33 (309..356) | 280 ± 99 (210..350) |
| continental speed / velRef | 1.27 ± 0.73 (0.75..1.79) | 0.77 ± 0.59 (0.35..1.19) | 0.94 ± 0.15 (0.84..1.05) |
| |ledger residual| | 5.6E-009 ± 6.3E-009 (1.1E-009..1.0E-008) | 1.1E-008 ± 8.3E-010 (1.1E-008..1.2E-008) | 6.6E-009 ± 8.4E-009 (5.9E-010..1.3E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.006 ± 0.001 (0.005..0.006) | 0.008 ± 0.000 (0.008..0.008) | 0.007 ± 0.001 (0.006..0.008) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 3.08 | -0.27 | 0.72 | 0.19 | -0.33 | 0.55 | 0.63 | 2.0 | 5.9 | ok | 42 | 36 |
| 2 | 3.29 | 0.21 | 0.71 | 0.42 | 0.13 | 0.63 | 0.71 | 1.1 | 4.7 | ok | 40 | 38 |
| **mean** | 3.19 | -0.03 | 0.72 | 0.30 | -0.10 | 0.59 | 0.67 | 1.5 | 5.3 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.03 (450 Myr) | – |
| 2 | -0.05 (300 Myr) | 0.05 (450 Myr) |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.88 | 0.74 |
| 100 | 0.72 | 0.54 |
| 150 | 0.56 | 0.37 |
| 200 | 0.42 | 0.25 |
| 250 | 0.30 | 0.15 |
| 300 | 0.20 | 0.09 |
| 350 | 0.11 | 0.05 |
| 400 | 0.03 | 0.03 |
| 450 | -0.04 | 0.01 |

## Final region sizes (% of surface, largest first)

- seed 1: 29.0, 1.8, 0.3, 0.1, 0.1, 0.1, 0.1, 0.1
- seed 2: 18.5, 6.5, 0.3, 0.2, 0.2, 0.2, 0.0
