# Handoff — 2026-12-12

A temporary note for the next chat; overwrite it at the next handoff. Read `CLAUDE.md` first, then
`Docs/World/FINAL_DETAIL_PASS.md` (the active work), `Docs/Tectonics/GEOLOGICAL_OUTPUT.md` (contract, saves) and
`Docs/Tectonics/TECTONICS.md`. Those hold the durable decisions and results; this note covers the state, what comes
next, and practical notes.

## State

- Branch `main`, last commit `a7bea53` ("Detail pass: surface look, margin-aware erosion and shelves, snow and ice
  fixes"). Commit only when the user asks; never commit `Assets/_Project/Scenes/TectonicsSandbox.unity` or
  `Discount_Eden.slnx` unless told to.
- **Uncommitted scene changes** are showcase settings I wrote, waiting on the user (keep or restore):

  | Setting | Before | Now |
  |---|---|---|
  | seed | 86472 | 31415 |
  | targetVertexCount | 18386 | 23000 |
  | animMyrPerSecond | 100 | 1000 |
  | axialTiltDeg | 78.2 | 23.44 |
  | overrideEquilibrium / equilibriumSurfaceTemperatureC | off / 15 | on / 14 |
  | eccentricity | 0.0167 | 0 |

- **Elevation function version 4** is current: new planets get erosion and margins. Saved worlds keep their version.
- **Saved worlds** (`Application.persistentDataPath/Worlds`): "Showcase 31415 (Earth-like)" is the test planet
  (25,794 vertices, 4000 Myr, saved at version 3, before the erosion and snow fixes, so it shows the old icy
  climate). Four older version 2 test worlds are also there; the user may delete them.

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

1. **Hydrology** (FINAL_DETAIL_PASS.md §6; the user's decisions are in §6.1–6.2). The design is Proposed, not
   approved: present a concrete plan before building. Fixed requirements from the user:
   - rivers stay where they are whatever the gameplay climate does; climate changes only discharge and water level;
   - no new lakes appear from a wetter climate, but generation does create lakes, including terminal lakes, wherever
     downhill flow is interrupted;
   - finer LODs add tributaries as river splines nested in the coarse network (core tributaries high up, erosion
     texture at the bottom); every decision may use only coarser-level data, so separately generated regions agree;
     an impact crater holding a terminal lake is the rare fallback for a genuine conflict;
   - the largest rivers mainly define macro basins; their exact path is worked out at finer LODs;
   - routes extend across the continental shelf (sea level can fall).

   Building blocks already there: the priority flood and downhill routing in `MarginErosion.cs` (to be replaced by
   the hydrology's own receivers, catchment and basin ids); the formation climate's precipitation; the shared
   elevation function. Design questions to raise: the stored fields and their format (a new `detail.bin` section,
   contract 0.6.0, and probably elevation function version 5 if valleys are carved); whether valley carving uses a
   stream-power rule on the mesh (§6 step 4, which named a field `erosionAdjustKm`; margins now store
   `margins.crustChangeKm`, so decide whether to extend that or add a separate field); how trunks are stored as
   corridors; lake extents and whether a terminal lake may rise to a stored maximum (§9 question 3); and whether the
   mesh needs refining first (§9 question 6). Hydrology should then feed the sediment routing (deltas at real
   mouths).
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

1. **Land area and freeboard** (§9 question 10). With erosion, the showcase planet's land is Earth-like in height but
   covers ~20% of the surface (Earth ~29%), and the low sea level forces heavy crustal thinning (921 vertices at the
   25 km floor). Options: more water by default, more continental crust from tectonics (needs the batch comparison),
   or accept it. Measure several seeds first.
2. **The scene's showcase settings:** keep or restore (table above).
3. **Hydrology plan approval** before building (item 1 above).
4. **Carried over:** timeline budgets (`replayBudgetMB` 768, `checkpointBudgetMB` 512); approval of
   `SURFACE_COMPOSITION.md` and `ATMOSPHERE_VIEW.md`; parameter audit proposals A, C/C′ and D; whether
   `TectonicsRuns/` is committed; the old flicker trigger.

## Notes

- **Testing the detail pass without a new simulation:** load a save, raise its terrain version in memory, recompute:
  ```
  var p = Object.FindAnyObjectByType<PlanetTectonicsMesh>();
  PlanetFinalizer.Load(p, Path.Combine(WorldStore.Root, "Showcase 31415 (Earth-like)"));
  var env = p.GetComponent<PlanetEnvironment>();
  var t = env.Terrain; t.version = 4; env.LockTerrain(t);
  var d = FinalDetailPass.Compute(p.FinalSnapshot, env);   // ~12 s at 25k vertices
  env.SetFinalDetail(d);                                     // shown from the next editor tick
  ```
  Load the save again to show it as saved. Pressing Proceed on a fresh simulation hasn't been retested since
  version 4 (it runs the same `FinalDetailPass.Compute`).
- **`execute_code` times out** somewhere above ~25 s: one detail pass per call. A failed call with no message means
  Unity is still busy; wait, then retry `read_console`.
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
- **detail.bin contract:** 0.5.0 (margins); 0.4.0 files are still read. An unreadable older one is recomputed on load
  (~10 s) and not written back.
- Still valid from the last handoff:
  - A domain reload discards the simulation, replay and checkpoints (a final planet reloads from disk).
  - Use reflection for private members; hash a simulation state with `MeshMetrics.StateHash(state)`.
  - "[WebSocket] Unexpected receive error" warnings come from the MCP bridge and are unrelated.
  - After script edits: `refresh_unity` (force, compile request), then `read_console`.
