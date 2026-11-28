# Handoff — 2026-11-27

Transient note for the next chat. Overwrite it at the next handoff. Durable decisions and results are in
`CLAUDE.md` and `Docs/Tectonics/TECTONICS.md`; read those first. This note covers only in-flight state and what is
waiting on the user.

## State

- Branch `main`. **Nothing is committed** since `342856d`. That includes all Phase 1 step 0 and step 1 work, the
  batch runner, the map overlay, the metrics, `Docs/Tectonics/` and `CLAUDE.md`.
- The step 1 convection lifecycle is done and verified at 5k and 20k (TECTONICS.md, "Lifecycle results"). One item
  is left: a visual check in the preview and the map.
- The user **accepted** the slower, more aggregated regime the lifecycle produces. Don't compensate the drive.
  Speed is to come from faster playback, not model changes (TECTONICS.md step 4, "Fast playback and timestamp
  selection").

## In progress: parameter audit (step 3)

- Goal (user): remove or hard-code advanced parameters with virtually no effect, without losing anything that
  shapes the look.
- The static pass is done; see TECTONICS.md "Parameter audit". No dead settings. There are 20 dead `TectonicParams`
  fields (a safe cleanup, not yet done), and 8 parameters affect only output fields.
- The sensitivity sweep is **paused** after the reference batch, because the user had no time for ~4.5 h of
  batches. To resume, paste `TectonicsRuns/_sweep/param_sweep.cs.txt` into Unity MCP `execute_code`. Finished
  batches are skipped.
  - Offer the cheaper variant: `seedCount = 1`, ~2.3 h, noisier.
  - Wait for the last batch, `*_sweep_plateRigidityPasses_on/report.md`, with a background Python loop: a
    backgrounded bash `sleep` loop exited at once last time.
  - Analyse with `python TectonicsRuns/_sweep/sweep_analyze.py`. It is untested on real sweep output, so check the
    summary.csv column names for `recurrence` and `corr@250`.
- Before proposing removals, confirm the combined candidate list at 20k against the reference. Removing settings
  needs the user's approval.

## Waiting on the user

1. The geological output contract decisions (`GEOLOGICAL_OUTPUT.md`): live tuning, saved worlds, units.
2. `TectonicsRuns/`: commit it or git-ignore it.
3. Whether to isolate the old flicker trigger (8 cells or barrier 80). It's low priority now that the lifecycle
   fixed the flicker.
4. Whether to commit the current work as a checkpoint.

## Notes

- Uncommitted code changes from this session, all compiling in Unity:
  - `TectonicsBatch.StartQueue` and `cfg.adjust` in the batch runner;
  - output-field columns in `MeshSnapshot` (`meanOrogeny` … `meanDamage`, `elevationSdKm`).
- The scene settings changed again (12 cells, barrier 80, drift 0.01, insulation 0.002, coherence 1.5, 60 solver
  iterations, initial crust 19 km, orogeny decay 100). The sweep reference is frozen in
  `TectonicsRuns/_sweep/reference_settings.json`.
- Unity MCP gotchas:
  - Use fully qualified names in `execute_code`.
  - After script edits, run `refresh_unity` (compile request, scope scripts), then `read_console`.
  - A recompile or entering Play mode stops a running batch; partial output is written.
  - Offline compile: `dotnet build DiscountEden.Tectonics.Editor.csproj -o <scratchpad>/build`.
