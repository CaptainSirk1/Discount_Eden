# Handoff — 2026-12-13

A temporary note for the next chat; overwrite it at the next handoff. Read `CLAUDE.md` first, then
`Docs/World/FINAL_DETAIL_PASS.md` (the active work), `Docs/Tectonics/GEOLOGICAL_OUTPUT.md` (contract, saves) and
`Docs/Tectonics/TECTONICS.md`. Those hold the durable decisions and results; this note covers the state, what comes
next, and practical notes.

## State

- Branch `main`; the 2026-12-13 commit holds the hydrology and ocean work below. Commit only when the user asks;
  never commit `Assets/_Project/Scenes/TectonicsSandbox.unity` or `Discount_Eden.slnx` unless told to (both still
  uncommitted), nor `TectonicsRuns/` (open question).
- **Uncommitted scene changes** are showcase settings I wrote, waiting on the user (keep or restore):

  | Setting | Before | Now |
  |---|---|---|
  | seed | 86472 | 31415 |
  | targetVertexCount | 18386 | 23000 |
  | animMyrPerSecond | 100 | 1000 |
  | axialTiltDeg | 78.2 | 23.44 |
  | overrideEquilibrium / equilibriumSurfaceTemperatureC | off / 15 | on / 14 |
  | eccentricity | 0.0167 | 0 |

- **Elevation function version 6** is current (FINAL_DETAIL_PASS.md §4.5): a C1 Clough–Tocher base of Taubin-smoothed
  vertex heights (no triangle facets), valleys along the stored drainage (the drawn terrain depends on hydrology,
  approved), and slope-aligned gullies; style picked by the user from render sweeps, compared to Earth with
  `TerrainCompare` (§4.4). Version 5 underneath: erosion clock fixed,
  long-wavelength erosion, continental thermal offset, sediment infill of closed basins limited by aridity (§4.3).
  Saved worlds keep the version they were finalised with; the showcase save is still version 5.
- **Next climate step (agreed):** run the moisture and rain step after the ocean pass, so rain sees the cooler seas
  from upwelling (the monsoon waits on it).
- **Hydrology phase A** built (§6.3): fixed drainage, depressions, lakes, contract 0.6.0.
- **Formation climate, 2026-12-13** (§5.1.2–5.1.6): deep ocean layer, spin-dependent transport, separate sea surface
  temperature and sea ice (stored, contract 0.7.0), wind-driven gyres (`OceanGyres.cs`), salinity and thermohaline
  overturning (`Overturning.cs`). Sea ice drift and wind heat transport were tried and removed (recorded in §5.1.2–3).
  §5.1.5 records the user's requirement that the gameplay climate be a forecast from carried-forward state.
- **View** (§5.2.1): sea ice per location, snow versus bare ice, seasonal snow as terrain-following cover (no
  speckle), cold ground tone. Sharp sea-ice leads were tried and reverted (the grooves the user saw were ocean
  trenches seen through a low ocean opacity).
- **Saved worlds** (`Application.persistentDataPath/Worlds`): "Planet 31415 at 2704 Myr" is the showcase; the six
  "Survey … at 2000 Myr" worlds are the test set; "Planet 31415 at 2704 Myr (terrain v5)" (2026-12-13) is the
  showcase redone with the current detail pass (contract 0.7.0, hydrology); the old save stays as it was (Earth-like 2718/1618, Dry cold 4242/9021, Wet hot fast spin
  1337/7777). Older test worlds may be deleted by the user. Saves keep the format they were written in; rerun the
  pass in memory with `SeedSurvey.Redetail`.

## Done since 2026-12-10 (see the docs for details)

- "Proceed with this Planet", save and load, geological contract v1, `lastOrogenyMyr`, contract sampler
  (`1380c4a`, `6ebdeb1`; GEOLOGICAL_OUTPUT.md).
- Collapsible inspector, final-planet control box, geography and climate maps in the flat map overlay (`6ebdeb1`).
- Final detailing pass (FINAL_DETAIL_PASS.md):
  - shared elevation function, versions 1–4: base, feature profiles, ocean provinces, smooth warped base, erosion
    (§3, §4.2.3, §3.2, §4.3);
  - plates fitted to the final velocities, boundary features (ridges, transforms, fracture zones, trenches, arcs,
    collision crests, rifts), terrain descriptors (§4.2);
  - formation climate with orbit and spin, seasons, moisture transport and ice mass balance (§5.1), and the snow and
    ice fixes of 2026-12-12 (§5.1.1);
  - surface look from orbit: sun-angle shading, shelf tint, abiotic surface cover (§5.2);
  - erosion and continental margins (§4.3): margin types, passive-margin stretching, erosion toward sea level,
    downhill sediment routing, deposition by margin type, sea level solved with it.

## Next steps for the detail pass (suggested order)

0. **Earth baseline** (`Docs/World/EARTH_BASELINE.md`, built 2026-12-13, uncommitted): the saved world "Earth (measured
   baseline)" from ETOPO relief and Seton sea-floor ages, measured mode in the pipeline. Its climate confirms the
   items below on real geography: subtropical deserts far too wet and cool, no monsoon, high latitudes too dry,
   Western Europe ~7 °C too cold; global rain and land rain match Earth. Use it as the reference for the climate work:
   `EarthImport.ClimateCheck` scores 43 stations (now 4.92 K / 0.617 log10 P). First fixes and the diagnosis
   are in FINAL_DETAIL_PASS.md §5.1.7; the seasonal transport split and land–sea winds in §5.1.8; rain placement
   (humid-air slope rain; what was tried) in §5.1.9; wind-driven upwelling and equatorial trades in §5.1.10 (Pacific
   cold tongue and warm pool now Earth-like). Next: run the moisture step on the temperatures after the ocean, so
   rain sees the cooler seas (the monsoon waits on it). Also: hot deserts still too wet, cold far North Atlantic,
   weak coastal upwelling, orographic spikes.
1. **Hot deserts and closed basins** (§6.3, "Arid land and closed basins", measured 2026-12-13): rain on land and
   total drylands are now Earth-like, but hyper-arid and arid land is a third to a half of Earth's (half the dry land
   is polar desert), and dry land drains nowhere less often (~22 % vs ~50 %). Candidates: a stronger subtropical dry
   belt in the climate, a PET rule with radiation and humidity, and basin retention in dry terrain.
   Hydrology phases C–D (valley carving with waterfalls, sediment at river mouths) wait for the ground-LOD work.
   Phase B (lakes and salt flats in the Natural view) is built (2026-12-13).
2. **Coastlines** (§7): shelves drawn finer than the mesh (from distance to the coast, as the ocean depth comes from
   distance to the ridge), deltas, fjords where ice reached the coast, narrow rift seas. At the current mesh spacing
   the shelf is one vertex wide and barely shows from orbit.
3. **Mountain texture:** ridge-shaped noise along the orogen grain, later replaced by hydrology's valleys (a new
   elevation function version).
4. **Erosion in the tectonics preview:** the planet seen before Proceed is still uneroded, so coastlines change on
   Proceed. The step needs the plate fit (~2.5 s with the descriptors), so only when paused or finished, or in the
   background.
5. **Cleanup:** the angular patterns from version 2's stretched grain noise (§3.2); the bright ring at the poles on
   the seabed when the ocean is hidden (a view quirk, present before version 4).

## Waiting on the user

1. **Land area and freeboard** (§9 question 10): the survey's Earth-like worlds have 28–31% land, the showcase ~20%.
2. **The scene's showcase settings:** keep or restore (table above).
3. **Climate tuning still open:** ice edges ~5° too far from the poles on the showcase (its northern ocean is a ring,
   so the overturning spreads out); tropical sea surface 2–3 K warm. (Land rain is now 677–1,108 mm/yr, near Earth's ~800.)
4. **Carried over:** timeline budgets (`replayBudgetMB` 768, `checkpointBudgetMB` 512); approval of
   `SURFACE_COMPOSITION.md` and `ATMOSPHERE_VIEW.md`; parameter audit proposals A, C/C′ and D; whether
   `TectonicsRuns/` is committed; the old flicker trigger.

## Notes

- **Testing the detail pass without a new simulation:** load a save, raise its terrain version in memory, recompute:
  ```
  var p = Object.FindAnyObjectByType<PlanetTectonicsMesh>();
  PlanetFinalizer.Load(p, Path.Combine(WorldStore.Root, "Planet 31415 at 2704 Myr"));
  var env = p.GetComponent<PlanetEnvironment>();
  var t = env.Terrain; t.version = 5; env.LockTerrain(t);   // only to raise an older save's version
  var d = FinalDetailPass.Compute(p.FinalSnapshot, env);   // 20–60 s: over execute_code's limit
  env.SetFinalDetail(d);                                     // shown from the next editor tick
  ```
  Load the save again to show it as saved. Pressing Proceed on a fresh simulation hasn't been retested since
  version 4 (it runs the same `FinalDetailPass.Compute`).
- **`execute_code` times out** somewhere above ~25 s. For longer work (a climate run is ~15 s, a detail pass 20–60 s)
  hook `EditorApplication.update` once, write the result to a scratchpad file and wait for it (`delayCall` does not
  fire while the editor is unfocused). A failed call with no message means Unity is still busy.
- **Climate checks:** `SeedSurvey.ClimateZonal(png)` (zonal temperatures, sea ice, edges, gyres, overturning; maps of
  currents and salinity). East is on the left of these maps.
- **Shader edits** blank the planet view until the world is reloaded (`PlanetFinalizer.Load`).
- **Checks to rerun after elevation changes:** `PlanetGen.Surface.EditorTools.ElevationAgreementTest.Run(20000)`
  (GPU vs CPU; version 4: max 0.76 m, 0 land/water differences); determinism by computing twice and comparing the
  arrays; `DetailFile.Write`/`Read` round trip to the scratchpad.
- **Climate by latitude:** bin vertices by `asin(dot(position, orbit.SpinFrame().c1))`, land vs ocean by
  `ElevationInputs.Build(...).baseKm + vertexProfileKm` against `d.header.climateSeaLevelKm`. Reference results are
  in FINAL_DETAIL_PASS.md §5.1.1.
- **Renders:** a temporary `Camera` into a `RenderTexture`, PNG to the scratchpad, then destroyed. Set
  `p.displaySpinTurnsPerSecond = 0` first (restore 0.08 after), call `UpdateMaterial` via `SendMessage`, then
  override the material's `_SunDir` before `cam.Render()`. The planet's display rotation still varies between
  calls, so check which side is facing. A depth/height map with a fixed colour scale, evaluated through
  `ElevationFunction.ElevationKm(dir, 0)`, compares versions better than globe renders.
- **detail.bin contract:** 0.7.0 (sea surface and sea ice, 2026-12-13); 0.4.0–0.6.0 files are still read. An unreadable older one is recomputed on load
  (~10 s) and not written back.
- Still valid from the last handoff:
  - A domain reload discards the simulation, replay and checkpoints (a final planet reloads from disk).
  - Use reflection for private members; hash a simulation state with `MeshMetrics.StateHash(state)`.
  - "[WebSocket] Unexpected receive error" warnings come from the MCP bridge and are unrelated.
  - After script edits: `refresh_unity` (force, compile request), then `read_console`.
