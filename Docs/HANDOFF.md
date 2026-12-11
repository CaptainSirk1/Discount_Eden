# Handoff — 2026-12-10

A temporary note for the next chat; overwrite it at the next handoff. Read `CLAUDE.md` and the system docs first:
`Docs/Tectonics/TECTONICS.md`, `Docs/Surface/SURFACE_COMPOSITION.md`, `Docs/Surface/CLOUDS.md` and
`Docs/Surface/ATMOSPHERE_VIEW.md` hold the durable decisions and results. This note covers only the work since the
last handoff (2026-12-09), the current state, and what is waiting on the user.

## State

- Branch `main`. Last commit `d8765a6` ("Geography map on demand instead of recorded over the run"). The working tree
  is clean apart from this file.
- The Planet in `TectonicsSandbox.unity` has the atmosphere view on: strength 0.7, height exaggeration 1, steam over
  the basins 1, mist 1. The `PlanetClouds` component is gone.
- Commit only when the user asks.

## Done since 2026-12-09

1. **Timeline, checkpoints, rewind and the faster strength solve.** Committed (`bd9af8b`), as asked in the last
   handoff.
2. **Performance** (TECTONICS.md):
   - Step profile: the strength solve is ~2/3 of the step time at 20k vertices.
   - Solver iteration sweep: fewer than 40 iterations softens the plates.
   - `strengthSolveWarmStart`: ~1.7× faster at 20 iterations, but visibly lower damage. Opt-in, off by default
     (`ceef4e9`).
   - Topology: repeat flip/split sweeps visit only the triangles changed in the previous sweep. Bit-identical;
     23.7 → 12.0 ms per step at ~25k vertices (`89fe32e`).
3. **Planet parameters** (CLOUDS.md steps 1–2, `61ce5f1`):
   - Settings: surface gravity (with a plausible range from the radius and water inventory), day length, axial tilt,
     atmosphere loss (stored only).
   - Derived readouts: mass, density, core and water fractions, escape velocity, scale height.
   - Gravity feeds the climate.
   - A real-time visual spin (viewport only) and seasons.
   - Fixed: "JobTempAlloc" leak warnings during animation.
4. **Cloud overlay: built, then dropped** (user decision 2026-12-10).
   - CLOUDS.md steps 3–5: a geography track, GPU circulation and moisture fields, a flow-map cloud shell.
   - The user's verdict: awkward seams, and it "doesn't really serve the scene at this stage". The code was removed
     in `cdce337`; the last version is in `a029d8f`.
   - The user's direction for later (Open, after tectonics): a more sophisticated climate/weather simulation run in
     the background once the player has chosen the final planet, perhaps with generated weather saved and replayed.
     Unsolved: making replayed weather seamless, and adapting it as terraforming changes the climate. My suggestion,
     not decided: short looping weather loops per climate state, blended as the climate moves.
5. **Atmosphere view** (ATMOSPHERE_VIEW.md, `a029d8f`). Experimental; the user is happy with it ("looks incredible").
   - A tint from composition, pressure and gravity: Rayleigh scattering, plus sulfate, organic and steam hazes. The
     displayed optical depth is softly capped, so a thick atmosphere stays a tinted veil. The shell is at true scale
     by default.
   - A steam blanket over the whole future ocean basin. It forms before the basins reach boiling, so the oceans no
     longer pop in. It clears from the margins as the oceans fill. The user likes that the planet is all white for a
     while before the continents emerge.
   - Patchy drifting mist on top.
   - The "Atmosphere" toggle sits in the planet inspector's View row
     (`PlanetTectonicsMeshEditor.DrawViewToggles` hook; was `DrawViewControls` until 2026-12-11).
6. **Geography map on demand** (`d8765a6`; CLOUDS.md step 3, "Superseded").
   - `PlanetEnvironment.TryBuildGeography(out map, out timeMyr)` builds a 128×64 map (elevation, water depth,
     temperature) of the current simulation state, for a later climate/weather system.
   - It works only while the simulation is paused, finished or stepped. While a run animates, tectonic jobs are always
     in flight and it returns false.

## Waiting on the user

1. **The next step.** Candidates from the `CLAUDE.md` priorities. The Natural visualization is now largely in place:
   - **Historical preview selection** (my recommendation). The timeline already replays and rewinds. What's missing
     is choosing a frame as the final planet: rewind to it, then freeze the simulation state as the selected planet.
     That is also the hook for `TryBuildGeography` and the later climate/weather simulation. Design questions to
     raise first:
     - what "selected" means for persistence (it touches the manual save format, item 3);
     - whether selection ends the simulation or allows branching.
   - **Geological data export:** done 2026-12-11, including the sampler (`GeologySampler`; see item 3).
   - **Accessible generation settings:** a user-facing settings layer over the tectonics and planet parameters.
2. **Timeline budgets** (Open, carried over): `replayBudgetMB` 768 and `checkpointBudgetMB` 512. Are these right for
   the 16 GB target?
3. **Save format: decided and implemented 2026-12-11** (uncommitted). "Proceed with this Planet" (inspector, with a
   confirmation) saves a world folder (`world.json`, `geology.bin`, `environment.json`) and shows the planet read
   back from disk; "Load saved planet…" loads one. Verified by script; the user has not tried the button yet. Still
   Open: what the final detailing pass contains (empty step for now). Details: `GEOLOGICAL_OUTPUT.md` §5.3.
   Also new this session: `lastOrogenyMyr` (contract v1, passive, debug view `OrogenyAge`); contract v1 approved.
4. **Approval of the draft docs:** `SURFACE_COMPOSITION.md` (architecture approved
   2026-12-07, still marked DRAFT), `ATMOSPHERE_VIEW.md`.
5. **Carried over; the docs record no decision on these:**
   - Parameter audit proposals A, C/C′ and D (TECTONICS.md, "Parameter audit").
   - Whether `TectonicsRuns/` is committed or git-ignored. In practice the runs are being committed.
   - The old flicker trigger (low priority).
6. **Atmosphere view, not yet checked:**
   - other presets (Venus-, Mars- and methane-rich), so the haze colours are unseen;
   - the view from inside the shell at close zoom;
   - the separate GPU cost of the steam blanket.

## Notes

- **A domain reload discards the simulation, the replay and the checkpoints.** Regenerate after a recompile:
  `p.totalTimeMyr = 100; p.Generate(); p.totalTimeMyr = 4000;`. To get replay frames, use
  `p.StartAnimation()` instead (then `Pause()` / `Resume()`). Shader-only changes don't reload; reimport them with
  `AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate)`.
- **Driving the timeline from `execute_code`:**
  - `SeekReplay(float timeMyr)` moves the displayed time at once (`DisplayTimeMyr`); `SeekReplay(1e6f)` goes to the
    end.
  - The Natural view's material floats are recorded per replay frame, so a sought frame shows its own mist and steam.
  - The atmosphere shell follows `DisplayTimeMyr`. After a seek from code, call `PlanetEnvironment.UpdateAtmosphere`
    by reflection before rendering.
  - To watch a long run, register an `EditorApplication.update` callback that appends to a file in the scratchpad.
    Wait on the file with a background `until` loop. This avoids long `execute_code` calls that time out.
- **Renders for checking visuals:** a temporary `Camera` that renders into a `RenderTexture` and writes a PNG
  (outside `Assets`), then is destroyed. A distance of ~4 planet radii at FOV 40 frames the whole planet.
- **The visual spin is real-time and viewport only** (the scene value is 0.039). Purity checks (seek away and back,
  compare renders) need the spin at 0.
- **Ocean timing in the test run** (seed 5423, ~25k vertices, Early Earth preset): the liquid ocean appears in one
  redraw at ~312–317 Myr (0 → 54% of the area); the steam has cleared by ~435 Myr. A useful reference when changing
  the climate or the view.
- Still valid from the last handoff:
  - Burst safety checks can make simple loops ~20× slower in the editor; the replay codec jobs disable them.
  - Use reflection for private members (`_run`, `Tick`, `CompleteJobs`, `Settings`); hash a state with
    `MeshMetrics.StateHash(state)`; to drive a rewind from code, call `Tick` until `!IsRewinding`, then
    `CompleteJobs`.
  - "NoSubscription … generators.ai.unity.com" console errors come from Unity's AI generator package, and the
    "[WebSocket] Unexpected receive error" warnings from the MCP bridge. Both are unrelated to the project.
  - After script edits: `refresh_unity` (force, compile request), then `read_console`.
  - A recompile or entering Play mode stops a running batch, with partial output written.
  - Offline compile: `dotnet build DiscountEden.Tectonics.Editor.csproj -o <scratchpad>/build`.
