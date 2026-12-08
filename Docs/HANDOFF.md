# Handoff — 2026-11-28

Transient note for the next chat. Overwrite it at the next handoff. Durable decisions and results are in
`CLAUDE.md` and `Docs/Tectonics/TECTONICS.md`; read those first. This note covers only in-flight state and what is
waiting on the user.

## State

- Branch `main`. Last commit `4d6a93e` ("Convection decay implemented") includes all earlier work and
  `TectonicsRuns/`. Uncommitted since then: TECTONICS.md updates, `sweep_analyze.py` fix (`lagCorr_250` column),
  new `TectonicsRuns/_sweep/sweep_rank.py` and outputs, and new run folders (below). No code changes.
- **Parameter audit sweep finished** (183 batches, all valid). Results and proposals: TECTONICS.md "Parameter
  audit", classes A–D.
- **Late-run hardening investigated** (TECTONICS.md step 2, "Late-run continents harden"): not planetary cooling.
  The look the user likes at 300–700 Myr is the tail of the initial uniform-crust transient. Intermediate crust
  (12–28 km) falls from 28% at 300 Myr to 2–6% after 1700 Myr, and nothing regenerates it. Runs:
  `20261128_visual_seed64352`, `..._maxThermal400`, `20261128_thickness_seed64352`.

## Waiting on the user

1. Parameter audit proposals (TECTONICS.md table):
   - A: keep or drop the strength-solve-off fallback mode, which is the only user of `extensionStiffness` and
     `plateCoupling`; hard-code `convectionSpreadFloor`.
   - C / C′: approve a 20k confirmation (all candidates at ×0.5 together, at ×2 together, vs reference; ~3 seeds,
     4000 Myr, ~2 h). Then decide what to hard-code.
   - D: whether to put numerical knobs in a separate "solver" group.
2. Step 2: whether "steady-state intermediate-crust fraction" becomes a target alongside interior breakup.
3. Still open from before: geological output contract decisions (`GEOLOGICAL_OUTPUT.md`); the old flicker trigger
   (low priority).

## Notes

- Capturing maps and stats at checkpoints works without code changes: an `execute_code` snippet registers an
  `EditorApplication.update` callback that pauses `PlanetTectonicsMesh` at set times, switches `debugView`, reads
  `MapTexture` into PNGs, and logs `Diagnostics` / `ExportMesh` stats. See this session's runs for the output
  layout.
- PC sleep only pauses batches; results are unaffected (fixed steps), only `wallSeconds` inflates.
- Unity MCP gotchas:
  - Use fully qualified names in `execute_code`.
  - After script edits, run `refresh_unity` (compile request, scope scripts), then `read_console`.
  - A recompile or entering Play mode stops a running batch; partial output is written.
  - Offline compile: `dotnet build DiscountEden.Tectonics.Editor.csproj -o <scratchpad>/build`.
