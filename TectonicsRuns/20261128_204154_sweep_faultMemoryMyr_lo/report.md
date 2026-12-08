# Tectonics batch: sweep_faultMemoryMyr_lo

- Date: 2026-11-28 20:43
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 26.7 ± 0.3 (26.4..26.9) | 28.2 ± 4.9 (24.7..31.6) | 29.7 ± 3.4 (27.3..32.1) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.1 ± 0.1 (0.0..0.2) | 0.0 ± 0.0 (0.0..0.1) |
| continents | 1.5 ± 0.7 (1.0..2.0) | 1.5 ± 0.7 (1.0..2.0) | 3.0 ± 1.4 (2.0..4.0) |
| fragments | 6.0 ± 7.1 (1.0..11.0) | 5.0 ± 1.4 (4.0..6.0) | 1.0 ± 1.4 (0.0..2.0) |
| largest region % of surface | 22.6 ± 4.8 (19.2..26.0) | 26.1 ± 3.1 (23.9..28.3) | 26.1 ± 5.4 (22.3..29.9) |
| largest share of continental % | 85 ± 17 (73..97) | 93 ± 5 (89..97) | 87 ± 8 (82..93) |
| aggregation | 0.53 ± 0.09 (0.47..0.59) | 0.59 ± 0.16 (0.47..0.71) | 0.58 ± 0.02 (0.56..0.60) |
| continental thickness km | 42.4 ± 8.9 (36.1..48.7) | 45.4 ± 3.8 (42.7..48.1) | 45.3 ± 0.7 (44.8..45.8) |
| oceanic thickness km | 9.3 ± 1.0 (8.6..10.0) | 7.3 ± 1.2 (6.4..8.2) | 6.3 ± 0.3 (6.1..6.5) |
| elevation contrast km | 6.17 ± 1.34 (5.22..7.12) | 6.98 ± 0.84 (6.39..7.57) | 7.34 ± 0.28 (7.15..7.54) |
| continental age Myr | 479 ± 0 (479..479) | 877 ± 32 (855..900) | 1256 ± 84 (1196..1315) |
| oceanic age Myr | 262 ± 16 (251..274) | 294 ± 77 (240..348) | 279 ± 38 (251..306) |
| continental speed / velRef | 1.16 ± 0.59 (0.75..1.58) | 0.92 ± 0.42 (0.62..1.22) | 0.73 ± 0.31 (0.51..0.95) |
| |ledger residual| | 8.4E-009 ± 5.9E-010 (7.9E-009..8.8E-009) | 1.6E-008 ± 5.8E-009 (1.2E-008..2.0E-008) | 2.3E-008 ± 4.0E-009 (2.1E-008..2.6E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.005 ± 0.000 (0.005..0.005) | 0.007 ± 0.000 (0.007..0.007) | 0.007 ± 0.002 (0.006..0.009) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.91 | -0.18 | 0.72 | 0.23 | -0.25 | 0.55 | 0.62 | 1.8 | 3.8 | ok | 41 | 37 |
| 2 | 3.18 | 0.18 | 0.62 | 0.26 | -0.06 | 0.57 | 0.71 | 2.9 | 5.1 | ok | 40 | 37 |
| **mean** | 3.05 | 0.00 | 0.67 | 0.25 | -0.15 | 0.56 | 0.66 | 2.3 | 4.5 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.04 (450 Myr) | – |
| 2 | -0.25 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.85 | 0.73 |
| 100 | 0.67 | 0.51 |
| 150 | 0.52 | 0.37 |
| 200 | 0.38 | 0.25 |
| 250 | 0.25 | 0.14 |
| 300 | 0.13 | 0.05 |
| 350 | 0.02 | -0.04 |
| 400 | -0.06 | -0.10 |
| 450 | -0.12 | -0.15 |

## Final region sizes (% of surface, largest first)

- seed 1: 29.9, 1.5, 0.4, 0.1
- seed 2: 22.3, 2.5, 1.3, 1.0
