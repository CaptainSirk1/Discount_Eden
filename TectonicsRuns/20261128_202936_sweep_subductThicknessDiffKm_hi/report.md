# Tectonics batch: sweep_subductThicknessDiffKm_hi

- Date: 2026-11-28 20:30
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 26.4 ± 2.6 (24.6..28.3) | 31.0 ± 2.3 (29.3..32.6) | 28.8 ± 6.8 (24.0..33.6) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 1.5 ± 0.7 (1.0..2.0) | 2.0 ± 0.0 (2.0..2.0) |
| fragments | 2.5 ± 0.7 (2.0..3.0) | 5.0 ± 1.4 (4.0..6.0) | 1.5 ± 0.7 (1.0..2.0) |
| largest region % of surface | 25.2 ± 3.3 (22.9..27.5) | 28.7 ± 0.2 (28.5..28.8) | 26.4 ± 6.6 (21.8..31.0) |
| largest share of continental % | 95 ± 3 (93..97) | 93 ± 8 (87..98) | 91 ± 1 (91..92) |
| aggregation | 0.60 ± 0.04 (0.57..0.63) | 0.52 ± 0.06 (0.48..0.57) | 0.58 ± 0.04 (0.55..0.61) |
| continental thickness km | 44.0 ± 5.1 (40.4..47.6) | 43.8 ± 0.9 (43.2..44.5) | 48.1 ± 2.5 (46.3..49.8) |
| oceanic thickness km | 9.3 ± 0.5 (9.0..9.6) | 7.4 ± 1.0 (6.6..8.1) | 6.1 ± 0.1 (6.0..6.2) |
| elevation contrast km | 6.43 ± 0.65 (5.97..6.88) | 6.66 ± 0.22 (6.51..6.82) | 7.67 ± 0.34 (7.43..7.91) |
| continental age Myr | 479 ± 0 (479..479) | 869 ± 16 (858..881) | 1260 ± 19 (1246..1274) |
| oceanic age Myr | 282 ± 45 (250..314) | 254 ± 61 (210..297) | 267 ± 84 (207..326) |
| continental speed / velRef | 0.89 ± 0.19 (0.75..1.02) | 0.91 ± 0.32 (0.68..1.13) | 0.75 ± 0.12 (0.67..0.84) |
| |ledger residual| | 2.3E-009 ± 2.0E-010 (2.1E-009..2.4E-009) | 1.3E-008 ± 3.0E-009 (1.1E-008..1.5E-008) | 1.8E-008 ± 1.4E-008 (7.8E-009..2.8E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.005 ± 0.000 (0.005..0.005) | 0.008 ± 0.001 (0.007..0.008) | 0.008 ± 0.002 (0.006..0.009) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 3.04 | -0.24 | 0.72 | 0.21 | -0.31 | 0.52 | 0.60 | 2.0 | 3.5 | ok | 42 | 36 |
| 2 | 3.19 | 0.13 | 0.59 | 0.15 | -0.13 | 0.50 | 0.61 | 2.1 | 5.4 | ok | 40 | 37 |
| **mean** | 3.11 | -0.06 | 0.65 | 0.18 | -0.22 | 0.51 | 0.61 | 2.1 | 4.5 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.02 (450 Myr) | – |
| 2 | -0.21 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.86 | 0.78 |
| 100 | 0.65 | 0.61 |
| 150 | 0.48 | 0.47 |
| 200 | 0.32 | 0.35 |
| 250 | 0.18 | 0.24 |
| 300 | 0.06 | 0.14 |
| 350 | -0.05 | 0.04 |
| 400 | -0.13 | -0.05 |
| 450 | -0.18 | -0.12 |

## Final region sizes (% of surface, largest first)

- seed 1: 31.0, 2.1, 0.2, 0.0
- seed 2: 21.8, 1.8, 0.2
