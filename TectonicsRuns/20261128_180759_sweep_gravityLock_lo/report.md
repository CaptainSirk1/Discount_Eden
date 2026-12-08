# Tectonics batch: sweep_gravityLock_lo

- Date: 2026-11-28 18:09
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 25.6 ± 3.0 (23.4..27.7) | 27.3 ± 5.8 (23.2..31.4) | 30.4 ± 3.1 (28.2..32.6) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.1 (0.0..0.1) | 0.0 ± 0.1 (0.0..0.1) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 2.0 ± 1.4 (1.0..3.0) | 3.0 ± 1.4 (2.0..4.0) |
| fragments | 5.0 ± 4.2 (2.0..8.0) | 1.5 ± 0.7 (1.0..2.0) | 1.0 ± 0.0 (1.0..1.0) |
| largest region % of surface | 23.6 ± 4.5 (20.4..26.8) | 22.7 ± 0.5 (22.3..23.0) | 25.3 ± 7.2 (20.2..30.4) |
| largest share of continental % | 92 ± 7 (87..97) | 85 ± 20 (71..99) | 83 ± 15 (72..93) |
| aggregation | 0.61 ± 0.05 (0.58..0.64) | 0.56 ± 0.16 (0.45..0.68) | 0.50 ± 0.07 (0.45..0.55) |
| continental thickness km | 45.1 ± 3.1 (42.9..47.4) | 47.2 ± 5.6 (43.3..51.2) | 43.8 ± 1.5 (42.8..44.9) |
| oceanic thickness km | 8.8 ± 0.3 (8.6..9.0) | 7.1 ± 1.5 (6.0..8.1) | 6.9 ± 0.3 (6.7..7.1) |
| elevation contrast km | 6.56 ± 0.56 (6.17..6.96) | 7.23 ± 1.16 (6.41..8.05) | 6.95 ± 0.12 (6.87..7.03) |
| continental age Myr | 479 ± 0 (479..479) | 874 ± 23 (857..890) | 1264 ± 43 (1234..1294) |
| oceanic age Myr | 248 ± 14 (238..259) | 296 ± 58 (255..337) | 247 ± 46 (214..280) |
| continental speed / velRef | 1.25 ± 0.73 (0.73..1.77) | 0.92 ± 0.37 (0.66..1.19) | 0.71 ± 0.38 (0.44..0.98) |
| |ledger residual| | 6.5E-009 ± 3.9E-009 (3.7E-009..9.3E-009) | 9.9E-009 ± 8.3E-009 (4.1E-009..1.6E-008) | 5.2E-009 ± 2.8E-009 (3.2E-009..7.3E-009) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.005 ± 0.001 (0.005..0.006) | 0.008 ± 0.001 (0.007..0.009) | 0.008 ± 0.001 (0.007..0.009) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 3.05 | -0.18 | 0.72 | 0.23 | -0.27 | 0.53 | 0.61 | 1.9 | 3.1 | ok | 42 | 36 |
| 2 | 3.38 | 0.12 | 0.60 | 0.21 | 0.02 | 0.53 | 0.69 | 2.1 | 3.6 | ok | 41 | 37 |
| **mean** | 3.21 | -0.03 | 0.66 | 0.22 | -0.12 | 0.53 | 0.65 | 2.0 | 3.4 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | 0.00 (450 Myr) | – |
| 2 | -0.21 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.86 | 0.76 |
| 100 | 0.66 | 0.57 |
| 150 | 0.48 | 0.41 |
| 200 | 0.33 | 0.26 |
| 250 | 0.22 | 0.14 |
| 300 | 0.13 | 0.04 |
| 350 | 0.05 | -0.03 |
| 400 | -0.01 | -0.08 |
| 450 | -0.07 | -0.11 |

## Final region sizes (% of surface, largest first)

- seed 1: 30.4, 1.8, 0.0
- seed 2: 20.2, 3.3, 2.7, 1.2, 0.0
