# Discount Eden — CLAUDE.md

Project-wide principles and orientation. System-specific requirements, designs, and tuning belong in documents under `Docs/` (see [Documentation](#documentation)).

Status labels used here and in all design docs: **Confirmed** (a requirement), **Decided** (an architectural choice made), **Experimental** (implemented but not yet committed to), **Open** (unresolved; do not decide it silently).

## Project Vision

Discount Eden is a planetary terraforming and engineering sandbox. Its goal is to make realistic scientific and engineering principles accessible through enjoyable gameplay.

- Prefer physically meaningful systems over arbitrary rules where they give meaningful gameplay, educational value, or emergent behavior.
- Simplify real-world processes where necessary for performance, accessibility, and enjoyment.

## Current Development Phase

- Tectonics is the first substantially developed planetary system.
- Immediate priorities: geological data export, historical preview selection, accessible generation settings, and natural planetary visualization.
- Future systems should inform architectural constraints. Do not implement them early.

## Gameplay

- Complexity belongs mainly in engineering and industrial processes, not in individual item logistics.
- Prefer global resource storage and aggregate mathematical factory simulation.
- Keep visual representations of industrial activity separate from continuous simulation wherever practical.
- Players progress from manual construction toward automated, parametric engineering systems.
- Players keep meaningful freedom to excavate and construct manually.
- Realism should provide educational value and encourage emergent behavior and architecture.

## Planetary Scale

- Planets must support realistic physical dimensions. Design for planetary scale even when testing at smaller scales.
- Do not assume the whole planet can be represented at interactive resolution.
- Spatial systems must account for numerical precision at planetary distances.

## Procedural Generation and LOD

- Generation is hierarchical and spatially consistent. Lower levels elaborate on higher-level data; they do not contradict or independently replace it.
- Geological data from tectonics must remain useful to later generation systems and to increasingly detailed LODs.
- Unmodified regions should be reconstructible from deterministic generation data wherever practical.
- LOD transitions should preserve meaningful geographical features.

## World Interaction and Persistence

- Players must be able to excavate terrain, place structures, and meaningfully modify the environment.
- Store compact representations of player modifications, not copies of procedural terrain.
- Separate authoritative world state from derived geometry, visualizations, and caches.
- Avoid storing the same information permanently across multiple LODs.
- Favor parametric structures, reusable blueprints, and procedural infrastructure where they meaningfully help scalability.
- Do not assume a chunk, voxel, or mesh architecture until the relevant system has been evaluated.

## Technical Conventions

- **Units:** make units explicit and document them. Prefer SI units at system boundaries. Normalized or scaled internal representations are allowed. (Tectonics currently uses km, Myr, radians, and unit-sphere positions internally.)
- **Precision:** realistic planetary dimensions and precise local interaction are Confirmed requirements. The coordinate precision architecture is **Open**.
- **Reproducibility:** procedural generation must be reproducible under compatible generation conditions and independent of region loading order. Cross-platform determinism and seed derivation conventions are **Open**.
- **Versioning:** consider generation versioning when designing persistent world data.
- **Tech stack:** Burst, Jobs, compute shaders, and DOTS are permitted where justified. None is a universal architecture.
- **Boundaries:** prefer meaningful assembly and namespace boundaries.
- **Multiplayer:** **Open**. Do not design around it or rule it out without discussion.

## Simulation and Performance

- Distinguish generation-time costs from continuous gameplay costs. Expensive generation is acceptable when it does not impose equivalent runtime costs.
- Prefer aggregate mathematical simulation over individual entity simulation at large scales.
- Generate detailed geometry and visual activity only where needed.
- Continuous simulation and memory costs must not scale with the whole planet at interactive resolution.

Provisional targets (Experimental, may be revised):
- Ordinary consumer desktop PCs, not workstation-class hardware. 16 GB RAM baseline. 60 FPS during gameplay.
- Several minutes of initial planetary generation may be acceptable. Loading an existing world should not repeat expensive generation.

## System Architecture

- Keep clear boundaries between independent systems. Communicate through documented, stable data contracts.
- Avoid depending on another system's internal implementation.
- Keep implementations modular and understandable to a solo developer.
- Preserve working systems unless a redesign is explicitly requested or shown to be necessary.

## Decision Authority

Proceed independently with:
- agreed features, localized bug fixes, tests, and internal optimizations.

Ask for approval before:
- significant architectural changes,
- new external dependencies,
- changes to public data contracts or persistent world formats,
- removing existing functionality.

Always:
- Identify conflicts with these principles before implementing.
- Name unresolved design questions explicitly instead of deciding them silently.
- When realism, performance, and accessibility conflict, preserve meaningful cause-and-effect relationships wherever practical, and present significant tradeoffs for discussion.

## Repository Orientation

- **Engine:** Unity 6000.4.1f1, URP 17.4. Burst, Collections, Mathematics, Input System, and Test Framework are installed (`Packages/manifest.json`).
- **Active code:** `Assets/_Project/`
  - `Scripts/Tectonics/`: assembly `DiscountEden.Tectonics` (runtime) and `Scripts/Tectonics/Editor/` → `DiscountEden.Tectonics.Editor`. Code namespaces are `PlanetGen.Tectonics` / `PlanetGen.Tectonics.MeshSim`, which don't match the assembly names (naming convention **Open**).
  - `PlanetTectonicsMesh.cs`: the MonoBehaviour entry point. Simulation steps are Burst jobs in `Mesh*Job(s).cs` and `MeshStep.cs`. Shared data types are in `TectonicTypes.cs`.
  - `Scripts/Surface/`: assembly `DiscountEden.Surface` (namespace `PlanetGen.Surface`): planetary composition and environment settings (`PlanetEnvironment`) and the realism ("Natural") view. It only reads tectonics, through `PlanetTectonicsMesh.PreviewUploaded` / `TryGetSurfaceView` (see `Docs/Surface/SURFACE_COMPOSITION.md`).
  - `Scripts/World/`: assembly `DiscountEden.World` (namespace `PlanetGen.World`): saved worlds and "Proceed with this
    Planet" (finalise, save, load). It references Tectonics and Surface; neither references it. Its editor assembly
    adds the controls to the planet inspector (see `Docs/Tectonics/GEOLOGICAL_OUTPUT.md` §5.3).
  - `Shaders/Tectonics/`: preview and wireframe shaders. `Shaders/Surface/`: the Natural view shader and the atmosphere shell (`Docs/Surface/ATMOSPHERE_VIEW.md`).
  - `Scenes/TectonicsSandbox.unity`: the working scene (a `Planet` object, camera, light).
  - `Settings/`: URP assets.
- **`Archive/`** (repo root, outside `Assets/`, not compiled): `Gen_Test_1`, an earlier prototype. Use it for reference only and don't modify or revive it unless asked.
- **`Docs/`**: design documentation (see below).
- **Unity MCP:** configured in `.mcp.json` (`http://127.0.0.1:8080/mcp`). It is available only while the Unity Editor is open with the MCP bridge running.

## Verification

Keep these four separate and report each one honestly: **compiles**, **runs in Unity**, **simulation is correct**, **performance measured**. State what was actually tested and at what scale (e.g. vertex count, simulated Myr).

Current procedure (no automated tests exist yet; Test Framework is installed but there are no test assemblies):
1. After code changes, check that it compiles with no errors in the Unity console (via MCP `read_console` when available).
2. Integration-test in the actual Unity environment: open `TectonicsSandbox`, select `Planet`, and use the `PlanetTectonicsMesh` inspector controls.
3. Use the existing diagnostics below to judge correctness. For changes that affect simulation behaviour, compare a multi-seed batch (Batch Runner) against the previous baseline, and run the determinism check. If Unity can't be reached, say what remains unverified.

## Existing Debug and Visualization Tools (preserve these)

All are on `PlanetTectonicsMesh` and its custom inspector (`PlanetTectonicsMeshEditor.cs`):
- **Simulation controls:** Animate/Restart, Pause/Resume, Step, Finish, Generate (instant), Validate, Clear. There is also a progress bar and live tuning of parameters mid-run.
- **Timeline:** a visual replay of every step plus simulation checkpoints. Scrub, step, and play at 1×/2×/4× from the inspector, and rewind the simulation to any shown frame (`PlanetReplay.cs`, `MeshCheckpoints.cs`, see `Docs/Tectonics/TECTONICS.md`).
- **Topology validator:** the `Validate` button, plus `validateEveryBatch`, which pauses on the first error. Results are logged with the `[TectonicsMesh]` prefix.
- **Inspector diagnostics:** vertex/triangle counts, capacity, split/collapse/flip rates, edge-length range, inverted triangles, capacity hits, and global thermal age.
- **Material ledger:** crust volume vs. expected volume, with a numerical residual (highlighted when it exceeds 1e-4) and source/sink breakdown.
- **Mechanics readouts and trend graphs over geological time.**
- **`debugView` preview modes** (`MeshDebugView` in `MeshPreviewJobs.cs`): Elevation, Thickness, Age, FaultType, Orogeny, Hotspot, Velocity, EdgeLength, Valence, TopologyEvents, Thermal, Damage, Stress, Extension, Magmatism, Felsic, Blocks, OrogenyAge.
- **Gizmos:** convection cells, fault directions, stride/backside culling; preview mesh and wireframe toggles.
- **Flat map overlay** (Scene view, *Tectonics Map*, top right): equirectangular map of the current `debugView` with convection cells; resizable and collapsible (`Editor/TectonicsMapOverlay.cs`). Other systems add views through `TectonicsMapOverlay.RegisterView`; a final planet shows the Surface system's geography maps (Relief, Temperature) and terrain descriptors (Terrain style, Relief amplitude, Grain, Plates & features), the formation climate (Formation temperature, Warmest month, Coldest month, Precipitation, Wind & ice), the hydrology (Drainage basins, Rivers & lakes, Runoff; `Surface/Editor/HydrologyMapViews.cs`) and the elevation function with its differences exaggerated (Exaggerated relief: depth and height colour ramps, 500 m contours, 40× hillshade; `Surface/Editor/ReliefMapView.cs`).
- **Inspector layout:** settings and diagnostics are in collapsible sections, collapsed by default and remembered per user (`Editor/FoldoutInspector.cs`). Fields are grouped with `[InspectorGroup("…")]` instead of `[Header]`, which can't be folded; `Parent = "…"` nests groups in a parent section (planet: *Advanced simulation*, *Display, playback and debug*; environment: *Planet settings (saved with the world)*, *Display (not saved)*). The planet's control box is *Simulation* while one runs and *Final planet* after Proceed or Load. Other systems add to it through the editor hooks `PlanetTectonicsMeshEditor.DrawPlanetActions` (buttons, e.g. Proceed and Load) and `DrawViewToggles` (the one-line View row, e.g. Atmosphere and Ocean opacity). The View row, including spin, also works on a final planet.
- **Elevation agreement test** (menu *Discount Eden → Surface → Elevation Agreement Test*, `Surface/Editor/ElevationAgreementTest.cs`): compares the shared elevation function on GPU and CPU, float and double, view and ground octaves, and land/water on a final planet (version 2 terrain: feature profiles and grain detail too; version 3: the smooth, warped base; with hydrology: against each point's lake or sea level; version 6: the whole height including valleys and the ridged and gully terms; `CloughTocherCheck` tests that the smooth base is C1) (`Docs/World/FINAL_DETAIL_PASS.md` §3.1).
- **Drainage metrics** (`Surface/Editor/DrainageMetrics.cs`, from scripts): basin-size shares, closed depressions and height by distance from the coast for any surface, climate-free, and a basin map of it (`RenderBasins`) (`Docs/World/FINAL_DETAIL_PASS.md` §4.3.3).
- **Seed survey** (menu *Discount Eden → World → Seed Survey*, `World/Editor/SeedSurvey.cs`): runs several seeds under several environment configurations through the simulation and Proceed, saves each as a world, and writes land, climate, drainage and lake metrics and hydrology maps to `TectonicsRuns/SeedSurvey_<time>/` (`Docs/World/FINAL_DETAIL_PASS.md` §6.3). Blocks the editor for each run; 2,000 Myr is the test length. `SeedSurvey.Rehydrate` and `ClimateCheck` rerun a saved world's hydrology or climate in memory with the current code, `ClimateZonal` the shown planet's climate by latitude (temperatures, sea ice, ice edges, gyre and overturning strength, salinity and sinking by latitude; optionally maps of sea temperature with gyre streamlines, and of salinity with the sinking sites); `Redetail` reruns the whole detail pass of a list of saved worlds (one per editor tick, saves unchanged) and writes a summary and maps.
- **Terrain comparison** (`World/Editor/TerrainCompare.cs`, from scripts): renders matching 1,600 km patches of Earth's named ranges and of a generated world's terrain styles, with roughness statistics by scale (`Docs/World/FINAL_DETAIL_PASS.md` §4.4); output in `TectonicsRuns/TerrainCompare/`. `RenderRegions` hillshades chosen regions of the shown planet (base with valleys, and the whole height).
- **Erosion tools** (`World/Editor/ErosionPrototype.cs`, from scripts): the editor erosion prototype with regional renders and roughness by style (`RunVariants` for tuning), and `RebuildWorlds`, which reruns the detail pass of saved worlds at a given terrain version and saves the results under a new tag (`Docs/World/FINAL_DETAIL_PASS.md` §4.6). Version 7's grid erosion itself is `Surface/Detail/GridErosion.cs` (`Settings.Profile` times each step).
- **Earth baseline** (menu *Discount Eden → World → Build Earth (measured baseline)*, `World/Editor/EarthImport.cs`): builds the saved world "Earth (measured baseline)" from the grids `Tools/EarthImport/prepare.py` writes (datasets via `fetch.sh`, not in git); ~17 s. `EarthImport.ClimateCheck` (from scripts) scores the current climate code against 43 weather stations on it (`Docs/World/EARTH_BASELINE.md` §5).
- **Batch runner** (`Editor/TectonicsBatchRunner.cs`, menu *Discount Eden → Tectonics → Batch Runner*): headless multi-seed runs with evaluation metrics, a report, and a determinism check. Output goes to `TectonicsRuns/`. See `Docs/Tectonics/TECTONICS.md`.
- **Existing data access points:** `Points`, `ExportMesh(...)`, and `ExtractFaultSamples(...)`. These are relevant to the data export priority, but none is a stable contract yet (**Experimental**).

## Documentation

- System-specific requirements, designs, and implementation notes go in separate documents under `Docs/`, not here.
- In those docs, separate Confirmed requirements, Decided architecture, Experimental implementations, and Open questions using the status labels above.
- Don't treat a proposed implementation as a permanent requirement without justification.
- Update the relevant documentation in the same change as any significant implementation change. Record significant architectural decisions and known limitations.
- Keep CLAUDE.md to durable, project-wide principles. Link to system docs rather than duplicating them.

### Index

- `Docs/Gameplay/GAMEPLAY_VISION.md`: **draft** gameplay direction (invention over logistics, energy as the binding constraint, landing survey, cryosleep, simulation architecture, mining) and what it implies for current data contracts. Not an implementation plan.
- `Docs/Archive/Tectonics/TECTONICS_REVISION_2.md`: **archived** historical design and verification record for the current mesh tectonics simulation: material accounting, mechanics, test results, unresolved problems, and a tuning guide. Some folders it references (`HeadlessHarness/`, `results/`) were removed and exist only in git history.
- `Docs/Tectonics/TECTONICS.md`: **active** tectonics design notes: Phase 1 plan, evaluation harness and metric definitions, determinism, baselines, open questions.
- `Docs/Tectonics/GEOLOGICAL_OUTPUT.md`: geological output contract (fields, units, versioning, saved worlds). **v1 approved** 2026-12-11 and implemented (snapshot, save and load, sampler; Experimental).
- `Docs/World/FINAL_DETAIL_PASS.md`: **draft** design for the final detailing pass run by "Proceed with this Planet": shared elevation function, tectonic features, formation climate, fixed hydrology, coastlines. Open until approved.
- `Docs/World/EARTH_BASELINE.md`: **experimental** Earth baseline: a saved world built from measured Earth data (relief, sea-floor age) instead of a simulation, and the "measured planet" mode that runs the detail pass on measured heights; what Earth shows about the climate.
- `Docs/Surface/SURFACE_COMPOSITION.md`: **draft** proposal for planetary composition, environment settings and the realism ("Natural") view. Open until approved.
- `Docs/Surface/CLOUDS.md`: **draft** proposal for user-facing planet parameters (gravity, rotation, tilt, atmospheric decay; derived core and magnetic field) and the timeline-tied cloud overlay (approved; the cloud overlay was dropped, see the next entry).
- `Docs/Surface/ATMOSPHERE_VIEW.md`: **draft** ocean mist and atmospheric tint, the view used during the tectonics phase.

## Development Practices

- Prefer incremental, verifiable changes over unnecessary rewrites.
- Preserve existing debugging and visualization tools.
- Test in the actual Unity environment.
