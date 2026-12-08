# Tectonics batch: sweep_erosionRecycleFraction_on

- Date: 2026-11-28 22:02
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 25.3 ± 2.8 (23.4..27.3) | 24.3 ± 5.4 (20.4..28.1) | 25.6 ± 2.0 (24.2..27.1) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.1) | 0.3 ± 0.2 (0.2..0.4) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 1.0 ± 0.0 (1.0..1.0) | 2.5 ± 0.7 (2.0..3.0) |
| fragments | 8.0 ± 4.2 (5.0..11.0) | 5.5 ± 6.4 (1.0..10.0) | 2.5 ± 3.5 (0.0..5.0) |
| largest region % of surface | 23.1 ± 4.5 (20.0..26.3) | 22.5 ± 3.8 (19.8..25.2) | 19.0 ± 8.4 (13.0..24.9) |
| largest share of continental % | 91 ± 8 (86..96) | 93 ± 5 (90..97) | 73 ± 27 (54..92) |
| aggregation | 0.61 ± 0.02 (0.59..0.62) | 0.61 ± 0.16 (0.50..0.72) | 0.44 ± 0.27 (0.25..0.62) |
| continental thickness km | 44.7 ± 3.9 (42.0..47.5) | 48.9 ± 5.4 (45.1..52.7) | 45.7 ± 3.9 (43.0..48.5) |
| oceanic thickness km | 8.9 ± 0.4 (8.6..9.1) | 7.3 ± 1.4 (6.2..8.3) | 6.4 ± 0.8 (5.9..7.0) |
| elevation contrast km | 6.49 ± 0.66 (6.02..6.96) | 7.34 ± 1.07 (6.58..8.10) | 7.30 ± 0.63 (6.85..7.75) |
| continental age Myr | 477 ± 3 (475..479) | 891 ± 25 (873..908) | 1287 ± 8 (1281..1292) |
| oceanic age Myr | 245 ± 12 (237..254) | 299 ± 87 (238..360) | 288 ± 29 (267..309) |
| continental speed / velRef | 1.27 ± 0.73 (0.76..1.79) | 1.02 ± 0.27 (0.83..1.21) | 0.38 ± 0.13 (0.29..0.47) |
| |ledger residual| | 4.7E-009 ± 6.0E-009 (4.4E-010..8.9E-009) | 1.6E-009 ± 1.0E-009 (8.4E-010..2.3E-009) | 9.9E-009 ± 5.3E-009 (6.1E-009..1.4E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.006 ± 0.001 (0.005..0.006) | 0.007 ± 0.001 (0.006..0.007) | 0.008 ± 0.002 (0.006..0.009) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 3.31 | -0.22 | 0.71 | 0.18 | -0.26 | 0.57 | 0.64 | 1.5 | 4.3 | ok | 41 | 36 |
| 2 | 3.04 | 0.22 | 0.69 | 0.33 | 0.15 | 0.57 | 0.72 | 1.6 | 3.9 | ok | 42 | 36 |
| **mean** | 3.17 | 0.00 | 0.70 | 0.25 | -0.05 | 0.57 | 0.68 | 1.5 | 4.1 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | 0.05 (450 Myr) | – |
| 2 | -0.24 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.88 | 0.76 |
| 100 | 0.70 | 0.60 |
| 150 | 0.53 | 0.46 |
| 200 | 0.38 | 0.32 |
| 250 | 0.25 | 0.20 |
| 300 | 0.15 | 0.10 |
| 350 | 0.06 | 0.01 |
| 400 | -0.01 | -0.05 |
| 450 | -0.04 | -0.10 |

## Final region sizes (% of surface, largest first)

- seed 1: 24.9, 2.1
- seed 2: 13.0, 8.9, 1.5, 0.1, 0.1, 0.0, 0.0, 0.0
