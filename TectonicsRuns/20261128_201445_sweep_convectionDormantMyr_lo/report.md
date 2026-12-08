# Tectonics batch: sweep_convectionDormantMyr_lo

- Date: 2026-11-28 20:16
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 24.8 ± 2.0 (23.4..26.2) | 25.9 ± 5.9 (21.8..30.1) | 28.1 ± 3.5 (25.6..30.6) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.1 (0.0..0.1) | 0.1 ± 0.1 (0.0..0.1) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 1.0 ± 0.0 (1.0..1.0) | 2.0 ± 1.4 (1.0..3.0) |
| fragments | 7.0 ± 5.7 (3.0..11.0) | 4.5 ± 0.7 (4.0..5.0) | 6.5 ± 4.9 (3.0..10.0) |
| largest region % of surface | 22.7 ± 3.7 (20.1..25.3) | 24.8 ± 5.3 (21.0..28.6) | 23.6 ± 8.2 (17.8..29.4) |
| largest share of continental % | 91 ± 8 (86..96) | 96 ± 1 (95..96) | 83 ± 19 (69..96) |
| aggregation | 0.64 ± 0.03 (0.61..0.66) | 0.60 ± 0.17 (0.48..0.72) | 0.46 ± 0.13 (0.37..0.54) |
| continental thickness km | 46.8 ± 4.1 (43.9..49.7) | 48.5 ± 5.6 (44.5..52.5) | 43.7 ± 2.2 (42.1..45.3) |
| oceanic thickness km | 8.7 ± 0.2 (8.5..8.9) | 7.0 ± 1.5 (5.9..8.0) | 7.5 ± 1.2 (6.7..8.3) |
| elevation contrast km | 6.76 ± 0.73 (6.24..7.27) | 7.48 ± 1.32 (6.55..8.41) | 6.81 ± 0.74 (6.29..7.34) |
| continental age Myr | 474 ± 6 (469..478) | 870 ± 7 (865..874) | 1273 ± 6 (1269..1278) |
| oceanic age Myr | 237 ± 28 (217..257) | 318 ± 22 (303..334) | 319 ± 104 (246..393) |
| continental speed / velRef | 1.22 ± 0.68 (0.74..1.70) | 0.68 ± 0.71 (0.17..1.18) | 0.75 ± 0.77 (0.21..1.29) |
| |ledger residual| | 2.2E-008 ± 1.9E-008 (8.2E-009..3.5E-008) | 1.8E-008 ± 1.7E-008 (6.1E-009..3.0E-008) | 2.3E-008 ± 9.8E-009 (1.6E-008..3.0E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.0 ± 0.0 (11.0..11.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.005 ± 0.001 (0.004..0.005) | 0.008 ± 0.001 (0.008..0.009) | 0.006 ± 0.002 (0.004..0.007) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 21 ± 1 (20..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.85 | -0.04 | 0.75 | 0.33 | -0.13 | 0.54 | 0.63 | 1.5 | 5.1 | ok | 41 | 36 |
| 2 | 3.09 | 0.33 | 0.73 | 0.43 | 0.19 | 0.61 | 0.72 | 1.6 | 6.4 | ok | 40 | 37 |
| **mean** | 2.97 | 0.15 | 0.74 | 0.38 | 0.03 | 0.58 | 0.68 | 1.6 | 5.8 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.02 (450 Myr) | – |
| 2 | -0.07 (250 Myr) | 0.04 (400 Myr) |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.89 | 0.66 |
| 100 | 0.74 | 0.40 |
| 150 | 0.60 | 0.19 |
| 200 | 0.48 | 0.09 |
| 250 | 0.38 | 0.04 |
| 300 | 0.30 | 0.03 |
| 350 | 0.23 | 0.03 |
| 400 | 0.16 | 0.02 |
| 450 | 0.10 | 0.00 |

## Final region sizes (% of surface, largest first)

- seed 1: 29.4, 0.8, 0.1, 0.1
- seed 2: 17.8, 3.3, 1.9, 0.4, 0.4, 0.3, 0.1, 0.1, 0.1, 0.1, 0.1, 0.1, … (13 regions)
