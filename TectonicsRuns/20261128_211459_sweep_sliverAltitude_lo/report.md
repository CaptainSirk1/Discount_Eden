# Tectonics batch: sweep_sliverAltitude_lo

- Date: 2026-11-28 21:16
- Seeds: 1, 2
- Settings: MeshSettings.D; ~5000 target vertices, 1500 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 1500 Myr |
|---|---|---|---|
| continental area % | 27.1 ± 0.5 (26.8..27.4) | 28.7 ± 3.5 (26.2..31.2) | 29.5 ± 2.5 (27.8..31.3) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.1 ± 0.0 (0.0..0.1) |
| continents | 1.5 ± 0.7 (1.0..2.0) | 1.5 ± 0.7 (1.0..2.0) | 2.5 ± 2.1 (1.0..4.0) |
| fragments | 5.5 ± 0.7 (5.0..6.0) | 6.0 ± 2.8 (4.0..8.0) | 1.5 ± 0.7 (1.0..2.0) |
| largest region % of surface | 24.7 ± 2.4 (23.0..26.4) | 26.1 ± 1.6 (24.9..27.3) | 23.6 ± 5.7 (19.5..27.6) |
| largest share of continental % | 91 ± 7 (86..96) | 91 ± 5 (87..95) | 81 ± 26 (62..99) |
| aggregation | 0.53 ± 0.09 (0.47..0.59) | 0.56 ± 0.17 (0.44..0.68) | 0.47 ± 0.26 (0.29..0.66) |
| continental thickness km | 41.9 ± 8.6 (35.8..48.0) | 44.6 ± 2.1 (43.1..46.1) | 46.5 ± 9.8 (39.5..53.4) |
| oceanic thickness km | 9.4 ± 1.0 (8.6..10.1) | 7.4 ± 1.5 (6.3..8.5) | 6.7 ± 1.5 (5.6..7.8) |
| elevation contrast km | 6.10 ± 1.31 (5.18..7.03) | 6.84 ± 0.75 (6.31..7.37) | 7.37 ± 1.55 (6.27..8.46) |
| continental age Myr | 478 ± 1 (477..479) | 874 ± 22 (859..890) | 1269 ± 10 (1262..1276) |
| oceanic age Myr | 267 ± 11 (259..274) | 304 ± 57 (264..344) | 234 ± 50 (199..269) |
| continental speed / velRef | 1.16 ± 0.57 (0.76..1.57) | 0.90 ± 0.40 (0.62..1.18) | 0.52 ± 0.11 (0.44..0.59) |
| |ledger residual| | 9.7E-009 ± 1.3E-009 (8.8E-009..1.1E-008) | 4.4E-009 ± 3.6E-009 (1.9E-009..7.0E-009) | 1.9E-009 ± 1.7E-009 (6.9E-010..3.1E-009) |
| live convection cells | 11.0 ± 1.4 (10.0..12.0) | 11.5 ± 0.7 (11.0..12.0) | 12.0 ± 0.0 (12.0..12.0) |
| cell temp jitter / step | 0.005 ± 0.000 (0.005..0.005) | 0.008 ± 0.002 (0.007..0.009) | 0.008 ± 0.000 (0.007..0.008) |
| cell hot↔cold flips / cell / Gyr | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| cell births (cumulative) | 11 ± 1 (10..12) | 20 ± 1 (19..21) | 29 ± 0 (29..29) |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 3.26 | -0.17 | 0.69 | 0.15 | -0.25 | 0.55 | 0.66 | 2.0 | 4.3 | ok | 42 | 36 |
| 2 | 3.00 | 0.31 | 0.64 | 0.35 | 0.10 | 0.49 | 0.69 | 2.4 | 5.0 | ok | 40 | 37 |
| **mean** | 3.13 | 0.07 | 0.67 | 0.25 | -0.07 | 0.52 | 0.67 | 2.2 | 4.6 | | | |

## Lag curves (mean over seeds)

occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). Back-and-forth motion: velocity negative at half the period and positive again at the full period. Steady reorganisation: both decay toward 0 and stay there.

| seed | velocity min (lag) | velocity max after min (lag) |
|---|---|---|
| 1 | 0.00 (450 Myr) | – |
| 2 | -0.15 (450 Myr) | – |

| lag Myr | occupancy | velocity |
|---|---|---|
| 50 | 0.86 | 0.72 |
| 100 | 0.67 | 0.50 |
| 150 | 0.51 | 0.35 |
| 200 | 0.37 | 0.24 |
| 250 | 0.25 | 0.17 |
| 300 | 0.16 | 0.09 |
| 350 | 0.08 | 0.04 |
| 400 | 0.02 | -0.02 |
| 450 | -0.03 | -0.07 |

## Final region sizes (% of surface, largest first)

- seed 1: 27.6, 0.2
- seed 2: 19.5, 6.3, 2.3, 1.7, 0.5, 0.1
