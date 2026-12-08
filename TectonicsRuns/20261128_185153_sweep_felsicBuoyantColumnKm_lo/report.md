# Tectonics batch: sweep_felsicBuoyantColumnKm_lo

- Date: 2026-11-28 18:53
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 25.4 ± 2.9 (23.4..27.4) | 26.4 ± 6.9 (21.5..31.2) | 28.6 ± 2.1 (27.1..30.1) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.1 (0.0..0.1) | 0.0 ± 0.0 (0.0..0.0) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 1.5 ± 0.7 (1.0..2.0) | 2.5 ± 0.7 (2.0..3.0) |
| fragments | 5.5 ± 2.1 (4.0..7.0) | 4.0 ± 4.2 (1.0..7.0) | 2.5 ± 2.1 (1.0..4.0) |
| largest region % of surface | 23.4 ± 4.2 (20.5..26.4) | 24.1 ± 4.3 (21.1..27.2) | 21.1 ± 9.7 (14.3..28.0) |
| largest share of continental % | 92 ± 6 (88..96) | 93 ± 8 (87..98) | 73 ± 29 (53..93) |
| aggregation | 0.61 ± 0.04 (0.59..0.64) | 0.62 ± 0.16 (0.51..0.73) | 0.49 ± 0.15 (0.39..0.59) |
| continental thickness km | 45.0 ± 3.7 (42.4..47.6) | 48.0 ± 6.9 (43.0..52.9) | 43.7 ± 3.1 (41.5..45.9) |
| oceanic thickness km | 9.0 ± 0.4 (8.7..9.2) | 6.9 ± 1.7 (5.7..8.1) | 7.3 ± 0.6 (6.8..7.7) |
| elevation contrast km | 6.51 ± 0.64 (6.05..6.96) | 7.42 ± 1.47 (6.38..8.46) | 6.86 ± 0.69 (6.37..7.35) |
| continental age Myr | 476 ± 4 (474..479) | 874 ± 23 (857..890) | 1289 ± 43 (1258..1320) |
| oceanic age Myr | 247 ± 16 (236..259) | 328 ± 42 (298..358) | 274 ± 94 (207..340) |
| continental speed / velRef | 1.27 ± 0.74 (0.75..1.80) | 0.81 ± 0.67 (0.34..1.28) | 0.65 ± 0.12 (0.57..0.73) |
| |ledger residual| | 3.7E-009 ± 4.6E-009 (4.7E-010..7.0E-009) | 5.2E-010 ± 4.9E-010 (1.8E-010..8.7E-010) | 2.4E-009 ± 1.1E-009 (1.6E-009..3.2E-009) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.006 ± 0.001 (0.005..0.006) | 0.008 ± 0.001 (0.007..0.008) | 0.007 ± 0.001 (0.006..0.008) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.85 | -0.14 | 0.75 | 0.26 | -0.21 | 0.58 | 0.63 | 1.7 | 4.8 | ok | 41 | 36 |
| 2 | 3.43 | 0.19 | 0.70 | 0.39 | 0.11 | 0.61 | 0.73 | 1.3 | 4.0 | ok | 40 | 38 |
| **mean** | 3.14 | 0.02 | 0.72 | 0.33 | -0.05 | 0.59 | 0.68 | 1.5 | 4.4 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.01 (450 Myr) | – |
| 2 | -0.06 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.89 | 0.72 |
| 100 | 0.72 | 0.54 |
| 150 | 0.57 | 0.40 |
| 200 | 0.44 | 0.28 |
| 250 | 0.33 | 0.19 |
| 300 | 0.24 | 0.12 |
| 350 | 0.16 | 0.07 |
| 400 | 0.08 | 0.02 |
| 450 | 0.02 | -0.03 |

## Final region sizes (% of surface, largest first)

- seed 1: 28.0, 1.7, 0.1, 0.1, 0.1, 0.0
- seed 2: 14.3, 8.1, 3.9, 0.1
