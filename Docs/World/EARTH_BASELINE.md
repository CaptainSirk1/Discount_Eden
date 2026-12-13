# Earth baseline (measured planet)

Status: **Experimental** (step 1 built 2026-12-13). Approved by the user: build Earth from measured data instead of a
simulation, on the same mesh as generated planets, with Earth's relief as a fine height layer; "measured planet" mode
(option A, below).

## 1. Purpose

A fixed reference planet for development:

- **Climate, rivers, lakes, sea ice:** Earth's measured rainfall, temperatures, deserts, river basins and ice are known,
  so the formation climate and hydrology can be measured against reality on real geography, separating model errors
  from "it's a different planet".
- **Level of detail:** real relief exists down to metres, so finer LODs can be checked against ground truth.
- **The fine height layer:** Earth's relief is stored as a raster beside the mesh, a working example of the provisional
  fine height layer that generated planets may later bake at Proceed (§6).

## 2. Decided

- **Same mesh as generated planets** (Confirmed by the user, 2026-12-13): the simulation's starting geodesic sphere,
  frequency 50, 25,002 vertices, ~150 km apart. Climate, currents, rivers and lakes run at the same resolution as on a
  generated planet; the detail between vertices comes from the raster ("handle as much texturally as possible").
- **Measured mode (option A):** an imported planet skips the steps that *create* terrain (erosion and margins, ocean
  depth from the ridges, feature profiles, grain detail, the continents' thermal offset) and takes its heights from the
  measurements. Everything that *reads* the terrain runs unchanged: formation climate, ocean circulation, sea ice,
  hydrology, salt flats, the Natural view. Running Earth through the generators instead (option B) would erode its
  mountains a second time and reshape its sea floor.
- **The world format is unchanged** for existing worlds. A measured world adds one file, `relief.bin`, listed in its
  `world.json`; neither `geology.bin` nor `detail.bin` changes. A world without it behaves exactly as before.

## 3. Data

Downloaded by `Tools/EarthImport/fetch.sh` into `Tools/EarthImport/data/` (not in git, ~0.5 GB), turned into simple
grids by `prepare.py` (Python venv with numpy and netCDF4, in `Tools/EarthImport/venv/`, not in git) in `out/`.

| Dataset | Use | Licence |
|---|---|---|
| NOAA ETOPO 2022, 60 arc-second surface elevation | the relief (block means over 5 arc-minutes, ~9 km, int16 m) | public domain |
| Seton et al. 2020, ocean-floor age, 6 arc-minutes (EarthByte) | which vertices are oceanic crust, and its age | CC BY 4.0: credit "Seton, M. et al. (2020), A global data set of present-day oceanic crustal age and seafloor spreading parameters, G³" |
| CRUST1.0 (Laske et al. 2013) | comparison of continental crust thickness (log only) | free for research; credit Laske, Masters, Ma and Pasyanos (2013) |

The game must credit Seton et al. 2020 if the Earth world ships.

## 4. As built (step 1)

**Importer** (`World/Editor/EarthImport.cs`, menu *Discount Eden → World → Build Earth (measured baseline)*): reads
`out/`, builds the snapshot, runs the detail pass and saves the world "Earth (measured baseline)". ~17 s.

- **Relief:** `MeasuredRelief` (Surface assembly): the raster, rows north to south, columns from 180° W, in the planet
  frame latitude = asin(y), longitude = atan2(z, x). Registered for its snapshot in a side table
  (`MeasuredRelief.For(snapshot)`); `WorldStore.Load` registers it when the folder has `relief.bin`.
- **Vertex heights:** the raster's mean over a cap of the vertex's share of the sphere (~80 km radius).
- **Crust:** oceanic where the age grid has data (7 km, the grid's age); otherwise continental, with the thickness
  that makes the game's isostasy (`TMath.ElevationKm`) give the measured height, and a placeholder age of 1,500 Myr.
  Felsic fraction from the thickness. Velocities, faults, orogeny and provenance are empty (step 2).
- **Environment:** Earth's orbit and spin (tilt 23.44°, day 23.93 h, eccentricity 0.0167), one Earth ocean of water,
  mean surface temperature fixed at 14 °C.

**Measured mode in the pipeline:**

- `ElevationInputs.Build`: the base is the vertex means; profiles and grain relief are zero; `measured` is set.
- `ElevationFunction.ElevationKm`: the raster, bilinear.
- `FinalDetailPass.Compute`: no erosion and margins.
- `Hydrology.Elevation` (the routing surface): each land vertex routes at the **lowest raster cell** of its cap (the
  valley floor), so gorges narrower than the mesh (the Yangtze's Three Gorges, the Brahmaputra) still drain their
  basins; a vertex whose cap is ≥ 30% **open sea** (raster cells below 0 m joined to the world ocean, 8-connected)
  routes at sea, so seas behind narrow straits (the Red Sea) aren't closed lakes. Closed basins below sea level (the
  Caspian, the Dead Sea) are not open sea.
- View (`SurfaceNatural.shader`, `_Measured`, `_ReliefTex`, half-float km): the pixel's height is the raster; the
  smooth base (vertex means) still gives the broad shading, and the rest is drawn as relief detail.

**Checks** (2026-12-13):

| | Earth baseline | Earth |
|---|---|---|
| Sea level from one ocean of water | −1 m | 0 |
| Land, share of vertices | 29.0% | 29% |
| Rain on land (excluding Antarctica) | 796 mm/yr | ~800 |
| Global rain | 995 mm/yr | ~1,000 |
| Runoff | 47,600 km³/yr | ~40,000 |
| Largest river discharge | 172,000 m³/s | Amazon ~209,000 |
| Continental thickness from isostasy − CRUST1.0 | mean −2.5 km, mean \|Δ\| 5.9 km | — |

The isostasy check says the game's height rule is roughly right for continents (CRUST1.0 thickness is slightly larger
than the game needs for the same height).

Not checked: the elevation agreement test (its GPU kernel doesn't know measured mode; it isn't meaningful for a
measured planet), rendering cost.

## 5. What Earth shows about the climate (2026-12-13)

**Station check** (`EarthImport.ClimateCheck`, from scripts): reruns the Earth world's formation climate with the
current code and compares 43 stations' annual mean temperature (moved to the station's height) and precipitation
(rounded climate normals, good to ~1 °C and ~15%). Scores: rms temperature error, rms log10 precipitation error
(0.3 = a factor of 2). After the first fixes (FINAL_DETAIL_PASS.md §5.1.7): **5.18 K, 0.671** (from 5.85 K, 0.677).
The Earth world's target temperature is now 15.5 °C, the mean at sea level the climate model expects.

The table below is from before those fixes.

Global totals match; the regional pattern doesn't. Formation climate at sample points:

| Place | Model | Earth |
|---|---|---|
| Sahara (23° N, 10° E) | 19 °C, 358 mm | ~30 °C, ~20 mm |
| Arabia (22° N, 47° E) | 19 °C, 630 mm | ~70 mm |
| Atacama | 210 mm | ~5 mm |
| Central Australia | 487 mm | ~250 mm |
| Sahel, Lake Chad | 813 mm | ~300 mm |
| North India (26° N, 80° E) | 64 mm | ~1,000 mm (monsoon) |
| Amazon | 27.7 °C, 2,215 mm | 27 °C, ~2,300 mm |
| Congo | 1,606 mm | ~1,800 mm |
| London | 4.1 °C, 714 mm | 11 °C, ~650 mm |
| Moscow | −3.0 °C, 403 mm | 6 °C, ~700 mm |
| Siberia (60° N, 100° E) | −7.8 °C, 126 mm | −7 °C, ~400 mm |
| Greenland summit area | −30 °C, 32 mm | −28 °C, ~200 mm |

So, on real geography:

1. **Subtropical deserts are far too wet and too cool** (Sahara, Arabia, Atacama, Australia): the missing dry belt and
   continental contrast found on the survey planets (FINAL_DETAIL_PASS.md §6.3, arid land) is confirmed. It shows as
   false lakes in the Sahara and Iran's Lut desert and a Lake Chad of ~440,000 km² (Mega-Chad size).
2. **No monsoon:** North India gets 64 mm instead of ~1,000.
3. **High latitudes too dry** (Siberia, Greenland), confirming the missing storm-belt rain.
4. **Western Europe far too cold** (London 4 °C, Moscow −3 °C): the North Atlantic's heat transport (Gulf Stream and
   westerlies from a warm ocean) is too weak.
5. The wet tropics (Amazon, Congo) are right.

Hydrology (same date): 7 lakes, mostly real places: the Great Lakes (level 12 m, real ~180 m), Baikal (level −433 m,
real 456 m), Lake Chad (too large), and false lakes in the Sahara (two) and the Lut, from item 1; one in the Gobi.
Routing at the valley floors makes lake levels and areas less accurate (they come from vertex floors, not the
measured lake surfaces); acceptable for now. The Caspian is counted as sea (a large basin below sea level), as on
generated planets.

## 6. Open

- **Step 2:** plates, faults and velocities (PB2002 / MORVEL), orogeny ages and provinces (Hasterok et al. 2022),
  hotspots; continental crust ages. Needs new datasets (approval).
- **Step 3:** a measured climate comparison tool (gridded climatology, e.g. CRU or WorldClim) instead of sample points.
- **Fine height layer for generated planets:** whether Proceed should bake a raster like `relief.bin` from the
  procedural detail (plus erosion on that grid), and whether it becomes part of the saved world format. Proposal to
  come after the Earth comparison; needs approval (format change).
- **Lakes on measured planets:** real lake surfaces (ETOPO includes the Great Lakes' and Baikal's floors) could come
  from a lake dataset instead of the water balance.
- **Vegetation** is visible from orbit (Earth's land is largely green) and not modelled at all; Earth makes this obvious.
- The relief is 5 arc-minutes (~9 km). Finer (1 arc-minute) is available for LOD work; ~370 MB as int16.
