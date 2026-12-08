# Tectonics batch: sweep_insulationOnset_lo

- Date: 2026-11-28 21:38
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 28.7 ± 3.6 (26.2..31.2) | 25.7 ± 10.7 (18.1..33.3) | 27.5 ± 9.9 (20.5..34.5) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.1 ± 0.2 (0.0..0.2) |
| continents | 1.0 ± 0.0 (1.0..1.0) | 1.0 ± 0.0 (1.0..1.0) | 1.5 ± 0.7 (1.0..2.0) |
| fragments | 6.5 ± 7.8 (1.0..12.0) | 5.0 ± 2.8 (3.0..7.0) | 0.5 ± 0.7 (0.0..1.0) |
| largest region % of surface | 26.7 ± 2.3 (25.1..28.4) | 23.8 ± 11.7 (15.5..32.1) | 24.1 ± 5.9 (19.9..28.3) |
| largest share of continental % | 93 ± 3 (91..96) | 91 ± 8 (85..96) | 90 ± 11 (82..97) |
| aggregation | 0.46 ± 0.22 (0.31..0.62) | 0.62 ± 0.09 (0.55..0.68) | 0.58 ± 0.22 (0.43..0.74) |
| continental thickness km | 38.7 ± 1.7 (37.5..40.0) | 45.0 ± 9.8 (38.1..51.9) | 44.1 ± 10.0 (37.0..51.1) |
| oceanic thickness km | 9.2 ± 1.3 (8.3..10.1) | 7.1 ± 0.3 (6.9..7.3) | 6.6 ± 0.8 (6.0..7.2) |
| elevation contrast km | 5.80 ± 0.51 (5.44..6.15) | 7.03 ± 0.96 (6.34..7.71) | 7.07 ± 1.30 (6.15..7.99) |
| continental age Myr | 476 ± 6 (472..481) | 891 ± 53 (854..929) | 1295 ± 143 (1194..1397) |
| oceanic age Myr | 319 ± 16 (307..330) | 353 ± 232 (189..517) | 338 ± 99 (268..408) |
| continental speed / velRef | 0.85 ± 0.64 (0.40..1.30) | 0.54 ± 0.16 (0.43..0.65) | 0.92 ± 0.44 (0.61..1.22) |
| |ledger residual| | 2.4E-009 ± 3.3E-009 (4.4E-011..4.8E-009) | 2.2E-009 ± 1.8E-009 (8.7E-010..3.5E-009) | 1.3E-008 ± 1.7E-008 (1.0E-009..2.6E-008) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.006 ± 0.000 (0.005..0.006) | 0.007 ± 0.001 (0.007..0.008) | 0.008 ± 0.003 (0.005..0.010) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.04 | 0.35 | 0.86 | 0.61 | 0.29 | 0.48 | 0.56 | 1.6 | 4.4 | ok | 40 | 37 |
| 2 | 3.26 | 0.21 | 0.72 | 0.41 | 0.16 | 0.63 | 0.74 | 1.4 | 4.4 | ok | 40 | 37 |
| **mean** | 2.65 | 0.28 | 0.79 | 0.51 | 0.23 | 0.55 | 0.65 | 1.5 | 4.4 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | -0.10 (450 Myr) | – |
| 2 | -0.13 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.91 | 0.75 |
| 100 | 0.79 | 0.56 |
| 150 | 0.68 | 0.42 |
| 200 | 0.59 | 0.30 |
| 250 | 0.51 | 0.21 |
| 300 | 0.44 | 0.13 |
| 350 | 0.38 | 0.06 |
| 400 | 0.32 | -0.02 |
| 450 | 0.27 | -0.12 |

## Final region sizes (% of surface, largest first)

- seed 1: 28.3, 6.1
- seed 2: 19.9, 0.5
