# Handoff — 2026-12-09

Transient note for the next chat; overwrite it at the next handoff. Read `CLAUDE.md` and
`Docs/Tectonics/TECTONICS.md` first: they hold the durable decisions and results. This note covers only work since
the last handoff (2026-11-28), the current state, and what is waiting on the user.

## State

- Branch `main`, last commit `d9b7b84` ("Real Planet Texture"). That commit contains the Surface system and the
  Natural view.
- Uncommitted: the strength-solver speedup and the timeline (replay, checkpoints, rewind), plus docs.
  - Modified: `MeshSolverJobs.cs`, `SphereMesh.cs`, `PlanetTectonicsMesh.cs`, `Editor/PlanetTectonicsMeshEditor.cs`,
    `Surface/PlanetEnvironment.cs`, `TectonicsSandbox.unity` (saved by the user with the new timeline settings),
    `CLAUDE.md`, `Docs/Tectonics/TECTONICS.md`, this file.
  - New: `PlanetReplay.cs`, `MeshCheckpoints.cs` (+ `.meta`).
  - New runs: four `TectonicsRuns/20261208_*` folders (solver regression and determinism).
- Commit only when the user asks.

## Done since 2026-11-28

1. **Surface system / Natural view** (committed; `d9b7b84` adds the Surface assembly).
   - Planetary composition, environment settings, climate stand-in, water and sea level, weathering, thermal
     emission, elevation lighting and sub-vertex detail. Also a crack-width revision.
   - Assembly `DiscountEden.Surface`. It reads tectonics only through `PreviewUploaded` / `TryGetSurfaceView`.
   - Design: `Docs/Surface/SURFACE_COMPOSITION.md`. Its architecture was approved on 2026-12-07, and the document
     is still marked DRAFT.
2. **Strength-solver speedup** (Decided).
   - Each CG iteration is now one parallel sweep plus one serial job, with an early-out `Done` flag.
   - Steps went from ~158 ms to 100–118 ms at 24k vertices.
   - Bit-identical regression and passing determinism check: TECTONICS.md, "Strength solve".
3. **Timeline** (Experimental). TECTONICS.md, "Timeline: visual replay and checkpoints", has the design, the costs
   and the verification.
   - Visual replay of every step: the drawn mesh plus material properties, delta-encoded and Deflate-compressed,
     ~200 KB per frame.
   - Playback at 1×/2×/4× of the simulation's own rate. Next frame ~3 ms; seek 34–172 ms.
   - Full-state checkpoints every 50 Myr (~5 MB each).
   - A per-step settings log of live-tuning changes.
   - `RewindToShownFrame`: restores the nearest checkpoint and re-simulates to that exact step.
   - The replay is visual only. Other debug views of a past stage need a rewind.
   - Verified by state hash:
     - checkpoint resume;
     - rewind against an independent run;
     - rewind across a live-tuning change (`barrierStiffness` doubled at 60.6 Myr, rewound to 79.3 Myr, then
       finished again: identical end state, and the controls differ).
   - User-tested in the inspector: the timeline controls, and rewind followed by a settings change (the run branches).
4. **Decided (user, 2026-12-09):** permanent world saves happen only when the player chooses to save. The format is
   still Open.

## Waiting on the user

1. Commit the uncommitted work above.
2. Timeline budgets (Open): `replayBudgetMB` 768 and `checkpointBudgetMB` 512. Are these right for the 16 GB target?
3. A manual save format (Open; needs approval as a persistent world format): whether it builds on checkpoints, and
   how it relates to `GEOLOGICAL_OUTPUT.md`.
4. Approval of the draft docs `GEOLOGICAL_OUTPUT.md` and `SURFACE_COMPOSITION.md`.
5. Carried over from 2026-11-28; the docs record no decision on these:
   - Parameter audit proposals A, C/C′ and D (TECTONICS.md, "Parameter audit").
   - Whether `TectonicsRuns/` is committed or git-ignored.
   - The old flicker trigger (low priority).
   
   The intermediate-crust target was settled on 2026-12-07: not adopted.
6. Next priority from `CLAUDE.md`: geological data export (finalise the contract) or accessible generation settings
   (step 3).

## Notes

- **A domain reload discards the simulation, the replay and the checkpoints.** Regenerate after a recompile:
  `p.totalTimeMyr = 100; p.Generate(); p.totalTimeMyr = 4000;`.
- **Burst safety checks.** Editor safety checks can make simple Burst loops ~20× slower. The replay codec jobs use
  `[BurstCompile(DisableSafetyChecks = true)]`.
  - Toggling `BurstCompiler.Options.EnableBurstCompilation` at runtime gave misleading on/off timings. A
    `[BurstDiscard]` probe is the reliable test of whether a job runs as managed code.
- **Testing via `execute_code`:**
  - Use reflection for private members: `_run`, `Tick`, `CompleteJobs`, `Settings`.
  - `MeshRun.StepIndex` and `State` are fields.
  - `ReplaySpeed` is a top-level enum in `PlanetGen.Tectonics.MeshSim`.
  - Hash a state with `MeshMetrics.StateHash(state)`.
  - Long scripts can time out with an empty reply; the Unity side still runs. Split them, and keep values between
    calls with `AppDomain.CurrentDomain.SetData`.
  - Driving a rewind from code: call `Tick` until `!IsRewinding`, then `CompleteJobs`.
- **Unrelated console errors.** "NoSubscription … generators.ai.unity.com" comes from Unity's AI generator package.
- Screenshots go in `Temp/Screens`, never in `Assets`.
- Still valid from the last handoff:
  - After script edits: `refresh_unity` (compile request, scope scripts), then `read_console`.
  - A recompile or entering Play mode stops a running batch, with partial output written.
  - Offline compile: `dotnet build DiscountEden.Tectonics.Editor.csproj -o <scratchpad>/build`.
