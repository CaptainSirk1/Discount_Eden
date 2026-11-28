# Tectonics batch: baseline_5k (PARTIAL, cancelled)

- Date: 2026-11-25 14:35
- Seeds: 1
- Settings: scene PlanetTectonicsMesh; ~5000 target vertices, 4000 Myr, 12 convection cells, physical radius 6371 km, erosion 1600 km²/Myr
- Step: 1.822 Myr; sample interval 50 Myr
- Continent = continental region >= 1.0% of the surface; fragment = smaller, >= 3 vertices

## Checkpoints (mean ± sd, min..max over seeds)

| metric | 500 Myr | 1000 Myr | 2000 Myr | 3000 Myr | 4000 Myr |
|---|---|---|---|---|---|
| continental area % | 31.3 | 32.6 | 35.1 | 37.8 | 38.6 |
| felsic area % | 0.0 | 0.0 | 0.5 | 1.6 | 6.4 |
| continents | 5.0 | 2.0 | 3.0 | 5.0 | 2.0 |
| fragments | 14.0 | 3.0 | 3.0 | 6.0 | 3.0 |
| largest region % of surface | 18.8 | 28.1 | 29.3 | 26.7 | 33.1 |
| largest share of continental % | 60 | 86 | 83 | 71 | 86 |
| aggregation | 0.34 | 0.51 | 0.40 | 0.31 | 0.33 |
| continental thickness km | 36.4 | 43.5 | 41.9 | 39.4 | 38.6 |
| oceanic thickness km | 10.3 | 7.6 | 8.3 | 8.8 | 8.5 |
| elevation contrast km | 4.90 | 6.35 | 6.09 | 5.67 | 5.65 |
| continental age Myr | 468 | 856 | 1451 | 1905 | 2282 |
| oceanic age Myr | 216 | 130 | 174 | 214 | 272 |
| continental speed / velRef | 1.41 | 1.54 | 1.22 | 1.32 | 1.10 |
| |ledger residual| | 1.1E-008 | 5.4E-009 | 5.0E-009 | 1.4E-008 | 2.1E-008 |

## History (after 500 Myr spin-up)

turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ 400 Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.

| seed | turnover | recurrence | corr@100 | corr@250 | corr@500 | corr@1000 | mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.85 | 0.42 | 0.36 | -0.21 | -0.18 | -0.20 | 0.39 | 0.51 | 3.7 | 4.9 | ok | 136 | 30 |

## Final region sizes (% of surface, largest first)

- seed 1: 33.1, 4.4, 0.3, 0.1, 0.1
