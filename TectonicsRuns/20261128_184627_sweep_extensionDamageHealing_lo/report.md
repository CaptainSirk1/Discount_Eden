# Tectonics batch: sweep_extensionDamageHealing_lo

- Date: 2026-11-28 18:47
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 26.3 ± 0.3 (26.1..26.5) | 30.2 ± 1.2 (29.3..31.0) | 29.6 ± 1.9 (28.2..30.9) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.1 ± 0.1 (0.0..0.1) | 0.1 ± 0.2 (0.0..0.3) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 2.0 ± 0.0 (2.0..2.0) | 1.5 ± 0.7 (1.0..2.0) |
| fragments | 5.0 ± 4.2 (2.0..8.0) | 11.0 ± 2.8 (9.0..13.0) | 2.5 ± 0.7 (2.0..3.0) |
| largest region % of surface | 24.5 ± 2.0 (23.2..25.9) | 22.0 ± 7.0 (17.1..26.9) | 28.1 ± 0.6 (27.7..28.5) |
| largest share of continental % | 93 ± 7 (89..98) | 72 ± 20 (58..87) | 95 ± 4 (92..98) |
| aggregation | 0.55 ± 0.06 (0.51..0.60) | 0.45 ± 0.13 (0.36..0.54) | 0.59 ± 0.03 (0.57..0.61) |
| continental thickness km | 42.5 ± 9.2 (36.0..49.0) | 40.3 ± 5.1 (36.7..43.9) | 42.5 ± 3.5 (40.1..45.0) |
| oceanic thickness km | 9.3 ± 0.9 (8.7..9.9) | 7.7 ± 0.2 (7.5..7.8) | 6.5 ± 0.3 (6.3..6.7) |
| elevation contrast km | 6.20 ± 1.33 (5.26..7.13) | 6.27 ± 0.41 (5.98..6.55) | 7.00 ± 0.35 (6.76..7.25) |
| continental age Myr | 479 ± 0 (478..479) | 878 ± 30 (857..899) | 1303 ± 44 (1272..1334) |
| oceanic age Myr | 269 ± 18 (257..281) | 345 ± 8 (339..350) | 366 ± 36 (340..391) |
| continental speed / velRef | 1.11 ± 0.51 (0.75..1.47) | 1.06 ± 0.39 (0.78..1.33) | 0.40 ± 0.23 (0.23..0.56) |
| |ledger residual| | 9.7E-009 ± 1.0E-008 (2.3E-009..1.7E-008) | 1.4E-008 ± 1.7E-008 (2.1E-009..2.6E-008) | 1.6E-008 ± 7.7E-009 (1.1E-008..2.2E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.005 ± 0.000 (0.005..0.005) | 0.007 ± 0.000 (0.007..0.007) | 0.007 ± 0.002 (0.006..0.008) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.85 | -0.11 | 0.75 | 0.28 | -0.18 | 0.59 | 0.64 | 1.9 | 5.5 | ok | 41 | 36 |
| 2 | 2.96 | 0.43 | 0.67 | 0.28 | -0.07 | 0.44 | 0.61 | 2.3 | 7.1 | ok | 40 | 37 |
| **mean** | 2.90 | 0.16 | 0.71 | 0.28 | -0.13 | 0.52 | 0.63 | 2.1 | 6.3 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.07 (450 Myr) | – |
| 2 | -0.08 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.88 | 0.73 |
| 100 | 0.71 | 0.53 |
| 150 | 0.55 | 0.37 |
| 200 | 0.41 | 0.26 |
| 250 | 0.28 | 0.18 |
| 300 | 0.16 | 0.11 |
| 350 | 0.06 | 0.04 |
| 400 | -0.01 | -0.02 |
| 450 | -0.08 | -0.08 |

## Final region sizes (% of surface, largest first)

- seed 1: 28.5, 1.9, 0.1, 0.1, 0.1
- seed 2: 27.7, 0.2, 0.1
