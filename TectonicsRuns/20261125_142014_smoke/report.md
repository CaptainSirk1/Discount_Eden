# Tectonics batch: smoke

- Date: 2026-11-25 14:21
- Seeds: 1, 2
- Settings: scene PlanetTectonicsMesh; ~5000 target vertices, 1000 Myr, 12 convection cells, radius 10 km
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr |
|---|---|---|
| continental area % | 32.5 ± 0.2 (32.4..32.7) | 34.2 ± 1.8 (32.9..35.4) |
| felsic area % | 0.0 ± 0.0 (0.0..0.0) | 0.0 ± 0.0 (0.0..0.0) |
| continents | 2.0 ± 1.4 (1.0..3.0) | 3.5 ± 0.7 (3.0..4.0) |
| fragments | 15.5 ± 3.5 (13.0..18.0) | 6.5 ± 0.7 (6.0..7.0) |
| largest region % of surface | 24.2 ± 6.5 (19.6..28.8) | 27.4 ± 0.7 (26.9..27.9) |
| largest share of continental % | 75 ± 20 (60..89) | 80 ± 2 (79..82) |
| aggregation | 0.44 ± 0.19 (0.31..0.58) | 0.48 ± 0.06 (0.44..0.52) |
| continental thickness km | 38.1 ± 3.0 (36.0..40.3) | 39.4 ± 0.6 (39.0..39.8) |
| oceanic thickness km | 9.1 ± 1.5 (8.1..10.2) | 8.2 ± 0.1 (8.2..8.3) |
| elevation contrast km | 5.37 ± 0.70 (4.87..5.86) | 5.72 ± 0.11 (5.64..5.80) |
| continental age Myr | 458 ± 12 (450..466) | 817 ± 41 (788..846) |
| oceanic age Myr | 164 ± 57 (124..205) | 149 ± 5 (145..152) |
| continental speed / velRef | 1.48 ± 0.12 (1.39..1.57) | 1.68 ± 0.05 (1.65..1.72) |
| |ledger residual| | 7.0E-009 ± 7.8E-009 (1.4E-009..1.3E-008) | 6.5E-010 ± 5.9E-010 (2.3E-010..1.1E-009) |

## History (after 300 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 300 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 3.12 | 0.17 | 0.28 | -0.26 | 0.15 | 0.38 | 0.47 | 3.4 | 14.3 | ok | 28 | 36 |
| 2 | 3.44 | 0.22 | 0.24 | -0.30 | -0.10 | 0.47 | 0.62 | 2.7 | 16.9 | ok | 27 | 37 |
| **mean** | 3.28 | 0.20 | 0.26 | -0.28 | 0.03 | 0.42 | 0.54 | 3.1 | 15.6 | | | |

## Final region sizes (% of surface, largest first)

- seed 1: 27.9, 2.3, 1.5, 1.2, 0.5, 0.3, 0.2, 0.1, 0.1, 0.1
- seed 2: 26.9, 1.3, 1.1, 1.0, 0.8, 0.3, 0.2, 0.1, 0.1, 0.1
