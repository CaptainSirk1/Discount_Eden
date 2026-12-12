# Tectonics — Active Design Notes

Living design document for the mesh tectonics simulation (`Assets/_Project/Scripts/Tectonics/`). The historical
design and verification record is [TECTONICS_REVISION_2.md](../Archive/Tectonics/TECTONICS_REVISION_2.md) (archived).
Status labels follow CLAUDE.md: **Confirmed**, **Decided**, **Experimental**, **Open**.

## Phase 1 plan

✅ done · 🔶 partly done · ⬜ not started

**Step 0: Groundwork**
- ✅ Batch runner (multi-seed headless runs, CSV and report output)
- ✅ Evaluation metrics (continents and fragments, size distribution, contrast, aggregation, repetition)
- ✅ Determinism check
- ✅ Active design doc (this file)
- ✅ Planet-scale split (`previewRadius` / `physicalRadiusKm`) and erosion re-tune (added during step 0)
- ✅ Baseline at ~5k vertices, 5 seeds, 4000 Myr
- ✅ Flat map view: Scene view overlay **Tectonics Map** (top right; toggle via the Overlays menu, `–` to minimise,
  S / M / L sizes), equirectangular, current `debugView` colours plus convection cells (see "Flat map view" below)
- ✅ Baseline at 20k (working resolution), 5 seeds, 4000 Myr
- ✅ Calibrate the repetition metrics: the velocity lag curve shows the back-and-forth clearly (~700 Myr period, see "Baseline (20k)")
- ✅ Find and fix the seed 2 ledger leak: erosion clamp, fixed with a donor flux limiter (see "Erosion flux limiter")
- ⬜ Decide whether `TectonicsRuns/` is committed or git-ignored

**Draft the geological output contract** (early, ahead of step 4)
- 🔶 Field list, units, versioning; how live tuning interacts with reproducibility. Drafted in
  [GEOLOGICAL_OUTPUT.md](GEOLOGICAL_OUTPUT.md) (2026-11-25); its open questions await the user's review.

**Step 1: Convection point lifecycle**
- ✅ Slot pool with an amplitude envelope (forming, active, declining, dormant), per-slot deterministic RNG
  (see "Convection lifecycle")
- ✅ Magma reservoir handoff from dying cells; amplitude-weighted normalisation; drift interaction
- ✅ Advanced settings for lifetime, variance, ramp time, spawn placement
- ✅ Flicker diagnostics: per-step temperature jitter and hot↔cold flip rate in snapshots and reports
- ✅ Verify: ✅ lifecycle-off regression bit-identical; ✅ flicker gone (5k, 20k); ✅ determinism; ✅ ledger and
  validator; ✅ ~700 Myr back-and-forth gone at 20k (see "Lifecycle results", item 5); ⬜ visual check in preview/map
- ✅ Slower, more aggregated regime **accepted** (user, 2026-11-27): continents move at about half the baseline
  speed and gather into fewer, larger landmasses, which the user judges more realistic. **Decided:** no
  compensating change to the drive. Run-time cost is to be addressed by faster playback (step 4), not by changing
  the model.

**Step 2: Earth-like defaults**
- ⬜ Agree numeric targets (continental coverage, size distribution, fragment counts, felsic content)
- ⬜ Tune across seeds and checkpoints; confirm at 20k
- ⬜ Erosion sub-stepping (cap binds above ~20k)
- ⏸️ **Larger default continents / supercontinent breakup** (user observation, 2026-11-25; **deferred, user
  2026-12-11**, see the last bullet): a supercontinent heated
  from below sheds many small chunks from its edges instead of splitting through the middle. Good for archipelago
  worlds, wrong for Earth-like ones. Likely cause: crust strength depends only on the crust's own thermal age and
  type (`MeshLimits.ThermalStrength` / `Stiffness`). Heat beneath doesn't weaken it, and `hotspot` is only displayed.
  The strong old interior holds while the young margins yield. Probably needs a mechanism change, not just sliders.
  **Leading candidate (to propose in step 2, not yet decided): (c) + (a) together.**
  - (c) Persistent weakness along old collision sutures decides *where* continents break. This is the Wilson-cycle
    pattern: the Atlantic reopened near the Iapetus / Appalachian–Caledonian suture, and rifts skirt cratons through
    the belts between them.
  - (a) Heat accumulated beneath a continent lowers its strength, deciding *when* it breaks. Pangaea's breakup
    coincides with large igneous provinces: CAMP, Karoo–Ferrar, Paraná–Etendeka.
  - Expected result: splits through the interior along old seams, with occasional marginal slivers
    (microcontinents such as Madagascar and Zealandia do occur, just not as the main mode of breakup).
  - Implementation notes for (c): a new per-vertex "inherited weakness" field, accumulated by collision and decaying
    very slowly or not at all, carried through topology operations like `orogeny`. It must survive damage healing.
    At 20k a suture is 1–2 vertices wide (~170 km at Earth radius). The field is also a candidate for the geological
    export (old mountain belts, fault zones).
  - (b) plume-head damage nucleation stays a fallback.
  - **User assessment (2026-12-11): largely resolved, deferred.** The convection lifecycle (step 1), together with
    fixing a bug introduced when the planet radius was changed, gave significantly bigger continents in general. The
    problem was smaller than it first looked, and the current simulation looks good. No breakup mechanism is planned.
    (c) would be added only if its field proved useful for generating more realistic terrain at higher LODs. For
    now `metamorphicGrade` (peak orogeny, never decays) and `lastOrogenyMyr` (contract v1) already mark old mountain
    belts and their age.
  Re-check after step 1, since the lifecycle changes where heat accumulates. Metrics: fragment count rises while the
  largest region's share barely falls.
- ⬜ **Late-run continents "harden"** (user observation, 2026-11-28): the scene seed (64352, 20k) looks right at
  ~300–700 Myr and too rigid afterwards. Captures in `TectonicsRuns/20261128_visual_seed64352/` (Elevation,
  Thermal, Velocity, Stress maps at 150–3000 Myr, plus `diag.csv`).
  - What changes is **shape, not motion**. Continental speed holds at 0.0021–0.0028 rad/Myr through 3000 Myr.
    Before ~1000 Myr: ragged coasts, broad shelves of intermediate-thickness crust, interior rift seams, stress
    inside continents. From ~1700 Myr: smooth rounded blobs with clean edges, little shelf, near-zero interior
    stress. Continental damage falls from 0.19 to 0.08 and the fractured fraction from 0.11 to 0.03.
  - **Planetary cooling rejected as the main cause** (one seed): `maxGlobalThermalAgeMyr` 400 instead of 1000
    (`..._maxThermal400/`) keeps young crust at 3000 Myr as weak as at 700 Myr. It only changes strength, because the
    heat fraction `exp(-t/τ)` driving vigour and magmatism doesn't depend on the max. Late continents still
    look the same.
  - Remaining candidates (untested): (1) the early look is the differentiation transient of the uniform initial
    crust. Intermediate crust is sorted into thick continent and thin ocean, and nothing regenerates it at that
    rate. (2) The crust's own age: continental interiors approach full thermal strength regardless of G. Both point
    to the step 2 breakup mechanism (inherited weakness, heat beneath continents), not to cooling settings.
  - **Thickness check (2026-11-28, `TectonicsRuns/20261128_thickness_seed64352/`):** area-weighted thickness
    histogram every 100 Myr, same seed. **Candidate (1) confirmed.** Intermediate crust (12–28 km) covers 100% at
    t = 0, 28% at 300 Myr, 13% at 700, 6% at 1300 and 2–6% from 1700 on. The distribution becomes bimodal (ocean
    2.5–7.5 km, continent 35–40 km). Until ~1300 Myr the intermediate crust's mean age equals the run time: it is
    leftover initial crust. Afterwards it is ~500–650 Myr old, i.e. regenerated, but only at a few % of the area.
    Candidate (2) also contributes: thick-crust stiffness 0.63 → 0.82 and damage 0.31 → 0.08 between 300 and
    1700 Myr, as its mean age grows ~0.7 × run time.
  - So the look the user likes at 300–700 Myr is the tail of the initial-crust transient, and the model has no
    steady-state source that keeps ~10–30% intermediate crust (thinned margins, shelves, rifted fragments).
    For scale, Earth's continental shelves and slopes are on the order of 10% of the surface. A step 2 target
    candidate (Open): a steady-state intermediate-crust fraction, alongside breakup through the interior.
    Possible sources to evaluate: margin thinning during rifting (`riftCrustThicknessKm`, extension), interior
    breakup along inherited weakness, and slower healing of stretched continental crust.
  - **Elevation relief (2026-12-07, seed 5234532, `TectonicsRuns/20261207_elevation_seed5234532/`):** elevation is
    a pure function of thickness (and ocean age). Continental elevation sd 2.1 km at 300 Myr, 1.7 at 700, 1.3 at
    1500, 0.8 at 3000. The relief is all long-wavelength (smooth domes), because the mesh spacing is ~170 km at 20k
    and erosion diffuses crust thicker than 35 km sideways (~400 km per 100 Myr) instead of removing it.
  - **User direction (2026-12-07):** the preview colours stay as they are (a rough representation). The continental
    sim stays the coarsest layer. Erosion and sub-mesh relief are to be layered on top of it (likely in the
    planet-texture shader / later LOD), not added to the continental sim. A steady-state intermediate-crust target
    is therefore **not** adopted for now.
  - **Planned layering (user, 2026-12-07; Open on details):** (1) while the sim plays: a cheap, crust-anchored
    noise base layer driven by tectonic fields, moving and deforming with the continents, never popping;
    (2) on pause or a "generate climate" action: a broad-strokes pass (main ridgelines, the largest rivers and
    drainage basins), which depends on climate (ocean layout, precipitation); (3) real erosion in the LOD tree.
    Very large basins may be stored in the planetary data.

**Step 3: Basic and advanced generation settings**
- 🔶 **Parameter audit** (user request, 2026-11-27): find advanced parameters with virtually no effect on the result
  and propose them for removal or hard-coding, without losing anything that shapes the look. Static pass done;
  one-at-a-time sensitivity sweep done (2026-11-28) with removal proposals awaiting the user; 20k confirmation of
  the low-effect candidates not yet run (see "Parameter audit")
- ⬜ Basic controls → advanced parameter mapping (separate, testable)
- ⬜ Decide how basic and advanced settings interact (sticky overrides vs "Custom")
- ⬜ Calibrate each control so it moves its metric in one direction across seeds

**Step 4: Geological output contract and historical selection**
- ✅ Implement the contract (2026-12-11, Experimental): snapshot, file, loading and the sampler (`GeologySampler`)
- ✅ Timeline (2026-12-08/09, Experimental): a compressed visual replay of every step, full-state checkpoints every
  50 Myr, and a per-step settings log. Rewinding to any shown frame re-simulates from the nearest checkpoint and is
  bit-exact, also across live-tuning changes. See "Timeline: visual replay and checkpoints".
- ⬜ Save the chosen planet's state outright. **Decided (user, 2026-12-09):** only when the player chooses to save,
  never automatically.
- ⬜ **"Proceed with this Planet"** (Decided, user 2026-12-11): a prominent button that asks the user to confirm.
  It is one-way: tectonics ends and never resumes from a saved world. It then:
  1. runs a final detailing pass that fully establishes what the planet looks like;
  2. saves the parts of the finalised world state that later systems need, with the geological snapshot as the
     authoritative geology (`GEOLOGICAL_OUTPUT.md` §5.3). The save holds no checkpoint or timeline.
  Exploring alternatives before proceeding stays with the timeline's rewind. **Open:** what the detailing pass
  contains.
  - ✅ **Implemented 2026-12-11 (Experimental):** the button, the save (layout approved) and loading, with the
    detailing pass as an empty step. Afterwards the planet shows the final planet as read back from disk, in the
    Natural view. See `GEOLOGICAL_OUTPUT.md` §5.3 for the layout, the code and the verification.
- 🔶 **Fast playback and timestamp selection** (user priority, 2026-11-27):
  - ✅ The strength solve is faster, with identical results: steps ~158 → 100–118 ms at 24k.
  - ✅ With `runAhead`, Animate simulates at full speed while the view plays the replay.
  - ✅ Replay at 1×/2×/4× of the simulation's own rate, with scrubbing and stepping.
  - ✅ Rewind to the chosen frame. User-tested in the inspector (2026-12-09).
  - ⬜ The simulation itself is still the limit (~6–8 Myr/s at 24k), so Generate still takes about a minute per
    500 Myr. It is not instant.
  - ⬜ Step 3's player-facing UI.

**Phase 2 (informs design only, not implemented now):** environment boundaries, sea level, realistic visualisation.
(Sea level and the realistic "Natural" view have since been built as the separate Surface system, Experimental,
2026-12-07: see `Docs/Surface/SURFACE_COMPOSITION.md`.)

## Confirmed requirements (from the Phase 1 brief)

- Convection points form, persist for variable periods, decline and disappear; new ones form elsewhere. Transitions
  are gradual, configurable, deterministic, and preserve material conservation.
- Defaults produce broadly Earth-like planets, judged across several seeds and stages, not a single seed.
- Continental crust coverage is not exposed land coverage; sea level is computed outside tectonics.
- Basic, player-facing controls map onto combinations of advanced parameters; advanced parameters stay accessible.
- A documented geological output contract; historical selection without storing every intermediate state.

---

## Evaluation harness (Experimental)

### Purpose

An objective, repeatable way to compare seeds, settings and code changes. Tuning (step 2), calibration of the
basic controls (step 3) and the lifecycle work (step 1) are all judged with it.

### Files

- `MeshMetrics.cs` (runtime assembly): `MeshMetrics.Compute` (one `MeshSnapshot` per state),
  `MeshMetrics.StateHash`, `MeshHistorySummary` (whole-run repetition measures). Read-only; nothing feeds back into
  the simulation. **Not** a downstream data contract.
- `Editor/TectonicsBatchRunner.cs`: `TectonicsBatch` (runner, scriptable) and `TectonicsBatchWindow`
  (menu **Discount Eden → Tectonics → Batch Runner**).

### How it runs

- Uses `MeshRun` directly: the same Burst job pipeline as the `PlanetTectonicsMesh` component, without the preview
  mesh. It runs a slice (~60 ms) of simulation per editor update, so the editor stays responsive. Runs are serial.
- The reported wall time and Myr/s include idle time between editor updates, and Unity throttles updates while
  the editor window is unfocused. They measure batch throughput, **not** simulation cost. Measure performance
  separately (profiler or a focused, blocking run).
- Settings come from the `PlanetTectonicsMesh` in the open scene (live values, including unsaved edits) or from
  `MeshSettings.D`. Seed, vertex count and total time can be overridden per batch.
- Samples every `sampleIntervalMyr` (default 50 Myr). The samples nearest the checkpoints (default 500, 1000, 2000,
  3000, 4000 Myr), plus the last one, also run the full topology validator.
- From code (e.g. Unity MCP `execute_code`):
  `TectonicsBatch.StartBatch(new TectonicsBatchConfig { label = "x", firstSeed = 1, seedCount = 5, targetVertexCount = 5000 })`.

### Output

`<project>/TectonicsRuns/<yyyyMMdd_HHmmss>_<label>/` (outside `Assets/`, not imported by Unity):

| File | Content |
|---|---|
| `samples.csv` | one row per seed per sample: every `MeshSnapshot` field, state hash, validator result |
| `summary.csv` | one row per seed: history metrics, wall time, Myr/s, step count, dt |
| `settings.json` | the `MeshSettings` actually used |
| `report.md` | checkpoint table (mean ± sd, min..max over seeds), history table, final region sizes |
| `determinism.md` | determinism check only: hash per sample for both runs |

Whether `TectonicsRuns/` is committed (as baselines) or git-ignored is **Open**.

### Metrics (definitions)

Units: area fractions of the planet surface, km, Myr, rad/Myr.

- **Continental** = thickness > 0.75 × `continentThicknessKm`, the same threshold as `MeshDiagnostics` and the
  convection feedback. Felsic area (felsic share ≥ 0.5) and buoyant area (crust type ≥ 0.5) are reported alongside.
- **Regions**: connected continental vertices, found by flood fill over mesh edges.
  - continent: region ≥ 1% of the surface (Earth's smallest continent, Australia, is ~1.5%);
  - fragment: smaller region with ≥ 3 vertices;
  - speck: < 3 vertices (mesh noise, reported but not counted).
- **largestShare**: share of all continental area in the largest region (≈ 1 for a supercontinent).
- **aggregation**: |area-weighted mean position| of continental crust. 1 = all in one spot, ~0 = spread evenly.
- **Contrast**: area-weighted mean thickness, `TMath.ElevationKm` elevation and age, continental vs oceanic.
- **Ledger**: relative residual of the crust and felsic ledgers.

Repetition metrics (`MeshHistorySummary`). Continental occupancy is binned on a 16 × 32 equal-area grid (uniform
bands in z, equal longitude sectors: 512 bins, ~1000 km across on an Earth-sized planet). Samples before
`spinUpMyr` (default 500) are ignored.

- **turnover** = (share of bins that were ever mostly continental) / (mean share that is). 1 = continents never moved;
  higher = they have visited more of the planet.
- **recurrence** = mean, over samples, of the best occupancy correlation with any sample at least
  `recurrenceGapMyr` (default 400) earlier. High = the planet keeps returning to earlier arrangements (static or
  oscillating).
- **lag correlation** at 100 / 250 / 500 / 1000 Myr = mean occupancy correlation of samples that far apart.
  Healthy reorganisation decays toward 0 with lag; back-and-forth motion dips and rises again.

- **Full lag curves** (`lagcurve.csv`, report section "Lag curves"), at every multiple of the sample interval up to
  half the analysed span:
  - occupancy correlation, as above;
  - **velocity correlation**: cosine similarity of the binned, area-weighted continental velocity (per bin, a
    tangent 3-vector; 0 where there is no continent). +1 = same motion, −1 = reversed.
  - Back-and-forth motion shows as velocity negative at half the period and positive again at the full period.
    Steady reorganisation decays toward 0. Occupancy alone cannot tell oscillation from drift; velocity can.

The thresholds are heuristics chosen for continent-scale features. They may be refined as they are used.
The repetition metrics in particular still need calibrating against runs that visibly do and don't repeat.

### Determinism (Decided for the harness; cross-platform is Open)

`MeshMetrics.StateHash` is an FNV-1a hash over the bit patterns of the authoritative state: live vertex slots with
position, velocity, volume, felsic, age and damage; live triangles; convection cells and reservoirs; the ledger.
The determinism check runs one seed twice, with 1 step per batch and 37 steps per batch, and compares hashes at
every sample.

Code review findings: every parallel job writes only its own index, and every reduction (spring solver, budget) is
a serial `IJob`. So results do not depend on thread scheduling.

Known ways to lose determinism, which matter for step 4 (historical reconstruction):
- **Live tuning**: changing inspector values mid-run changes the trajectory, and nothing records it.
- Burst float behaviour across CPUs and compiler versions (not tested; cross-platform determinism is **Open**).
- A change to the code or the generation version.

### Verification record

| Date | Test | Scale | Result |
|---|---|---|---|
| 2026-11-25 | Compiles | — | no errors or warnings |
| 2026-11-25 | Determinism check, seed 1 | ~5k verts, 500 Myr, 12 samples | identical hashes (1-step vs 37-step batches) |
| 2026-11-25 | Batch smoke test, seeds 1–2 | ~5k verts, 1000 Myr | runs; validator ok at checkpoints; residual ~1e-9 |
| 2026-11-25 | Planet-scale split compiles; scene migrated | 20k | erosionK at 20k is 0.983× the value before the split |
| 2026-11-25 | Determinism check, seed 3 | ~20k verts, 200 Myr, 6 samples | identical hashes |
| 2026-11-25 | Baseline, seeds 1–5 | ~5k verts, 4000 Myr | see "Baseline" below; seed 1 hash identical across two batches |
| 2026-11-25 | Baseline, seeds 1–5 | ~20k verts, 4000 Myr | see "Baseline (20k)"; validator ok, residual ≤ 3e-8 |
| 2026-11-26 | Lifecycle compiles (Unity, Burst) | — | no errors |
| 2026-11-26 | Lifecycle off regression, seeds 1–5 | ~5k verts, 4000 Myr | all 415 sample hashes identical to the limiter baseline |
| 2026-11-26 | Lifecycle on, scene settings, seeds 1–5 | ~5k verts, 4000 Myr | flicker gone; validator ok; residual ≤ 7.6e-8 |
| 2026-11-26 | Determinism check, lifecycle on, seed 2 | ~5k verts, 1000 Myr, 22 samples | identical hashes |
| 2026-11-27 | Lifecycle on, baseline settings, seeds 1–5 | ~20k verts, 4000 Myr | ~700 Myr oscillation gone; 0 flips; validator ok; residual ≤ 3e-8; see "Lifecycle results" item 5 |
| 2026-11-25 | Erosion limiter re-run, seeds 1–5 | ~5k verts, 4000 Myr | final hashes of seeds 1, 3, 4, 5 identical to the pre-fix baseline (limiter never bound there); seed 2 differs from step 1036 as expected, max relative residual 2.5e-8 (was 2.7e-5) |

### Baseline (after the planet-scale split, scene settings, before any step 1 change)

Run `TectonicsRuns/20261125_143541_baseline_5k`: seeds 1–5, ~5k vertices (4842 at start), 4000 Myr, dt 1.822 Myr,
scene settings (12 convection cells), physical radius 6371 km, erosion 1600 km²/Myr. Validator ok at every
checkpoint for every seed. Seed 1 reproduced the same final state hash in a separate batch.

| metric (mean over 5 seeds) | 500 Myr | 1000 | 2000 | 3000 | 4000 |
|---|---|---|---|---|---|
| continental area % | 30.2 | 31.3 | 33.3 | 35.3 | 36.1 |
| felsic area % | 0.0 | 0.0 | 0.2 | 1.9 | 7.7 |
| continents (≥ 1% of surface) | 3.2 | 3.6 | 3.8 | 4.4 | 3.6 |
| fragments | 15.4 | 11.2 | 5.8 | 5.6 | 2.6 |
| largest region, % of surface | 20.9 | 21.4 | 26.1 | 23.9 | 25.8 |
| largest share of continental % | 69 | 68 | 78 | 68 | 71 |
| elevation contrast km | 5.40 | 5.87 | 5.96 | 5.68 | 5.74 |
| continental / oceanic thickness km | 38.4 / 9.6 | 40.7 / 8.3 | 41.0 / 8.3 | 39.2 / 8.5 | 38.7 / 8.2 |

History, mean over seeds (spread between seeds is small): turnover 3.07, recurrence 0.43, lag correlation
+0.34 @ 100 Myr, −0.21 @ 250, −0.18 @ 500, −0.19 @ 1000. Mean aggregation 0.40, max 0.56.

Observations, to be judged in steps 1–2 rather than here:
- **One dominant landmass**: the largest region holds ~70% of all continental crust; few mid-sized continents.
  Final region sizes, e.g. seed 1: 33.1, 4.4, 0.3 % of surface; seed 3 (most dispersed): 17.7, 3.6, 2.9, 2.7, 2.5, 1.3 %.
- **Fragments are absorbed over time** (15 → 2.6).
- **Felsic crust is nearly absent** until ~3 Gyr. Continents are mostly thick mafic crust.
- **Repetition metrics show no long-lag rise** at the lags sampled. The persistent slightly negative correlation
  (≈ −0.2) at every lag ≥ 250 Myr means continents sit where they were not, rather than returning; the metric has not
  yet been calibrated against a run that visibly repeats (see Open questions).
- **Ledger leak, pre-existing (fixed, see "Erosion flux limiter")**: seed 2 shows a single unbooked volume change of ~2.6×10⁵ km³ (relative 2.7e-5)
  between 1870 and 1919 Myr. Below the 1e-4 warning threshold, but a real accounting gap. Reproducible: seed 2, 5k,
  scene settings.
- Batch throughput ~88 Myr/s at 5k with Unity focused (not a performance measurement, see above).

### Baseline (20k): the reference for Phase 1

Run `TectonicsRuns/20261125_161118_baseline_20k`: seeds 1–5, ~20k vertices, 4000 Myr, dt 0.891 Myr, same settings as
the 5k baseline. Validator ok everywhere; ledger residual ≤ 3e-8 throughout (no leak events). This run used the code
before the erosion flux limiter; the limiter is bit-identical wherever it does not bind.

| metric (mean over 5 seeds) | 500 Myr | 1000 | 2000 | 3000 | 4000 |
|---|---|---|---|---|---|
| continental area % | 22.3 | 25.9 | 27.0 | 28.2 | 30.4 |
| felsic area % | 0.0 | 0.0 | 0.3 | 1.9 | 3.3 |
| continents (≥ 1% of surface) | 1.6 | 5.0 | 5.4 | 8.0 | 7.4 |
| fragments | 88 | 40 | 15 | 6.0 | 7.2 |
| largest region, % of surface | 15.4 | 11.9 | 14.9 | 13.3 | 13.2 |
| largest share of continental % | 70 | 47 | 55 | 46 | 42 |
| elevation contrast km | 5.28 | 5.72 | 6.04 | 6.11 | 6.02 |
| continental / oceanic thickness km | 37.5 / 10.5 | 37.0 / 7.4 | 38.1 / 6.9 | 38.3 / 6.7 | 37.9 / 7.0 |

History, mean over seeds: turnover 3.89, recurrence 0.33, mean aggregation 0.36 (max 0.61).

**Repetition, calibrated (the key result).** The velocity lag curve oscillates with a ~700 Myr period in all five
seeds. Continental motion reverses at ~350 Myr (mean velocity correlation −0.42) and returns at ~700 Myr (+0.52),
then again at ~1400 Myr (+0.40). Per seed: minimum −0.40 to −0.45 at 300–350 Myr; following maximum +0.39 to
+0.63 at 650–750 Myr. Occupancy correlation follows the same rhythm but more weakly (−0.18 / +0.25), which is why
occupancy-only metrics missed it at 5k. This matches the reported "back and forth along consistent paths".

**Step 1 target:** the velocity lag curve should decay toward 0 and stay there (no positive peak at the
~700 Myr period), while the ledger and validator stay clean.

Likely mechanism (hypothesis, to check in step 1): the convection feedback acts as a thermal oscillator. Continents
insulate the cell beneath them (`insulationHeat`); it heats, becomes an upwelling and pushes them away; exposed
and subducting areas cool (`surfaceCooling`, `subductionCool`) and pull them back. Cells live forever in fixed
places, so the cycle repeats. The period should scale with the heating/cooling/relaxation rates.

**5k vs 20k (resolution sensitivity, archived doc §6.2):** at 20k, continental coverage is lower (30% vs 36% at
4 Gyr), there are more continents (7.4 vs 3.6) and more fragments, and the largest region holds less of the
continental crust (42% vs 71%). Tuning must be done, or at least confirmed, at 20k.

Batch throughput at 20k: ~5 Myr/s (about 13 min per seed per 4 Gyr).

---

## Convection lifecycle (Experimental, Phase 1 step 1, 2026-11-26)

Status: implemented; compiles in Unity (Burst) with no errors. Verified at 5k and 20k (see "Lifecycle results").
A visual check in the preview and map is still to do.

### Model

The `convectionPointCount` cells are a fixed pool of slots. Each slot cycles through
**Forming → Active → Declining → Dormant → (respawn elsewhere) Forming** (`ConvPhase`, `Convection.phase`).

- **Amplitude envelope** (`Convection.amplitude`, 0..1): smoothstep ramp up over Forming, 1 while Active, ramp
  down over Declining, 0 while Dormant. Measured against each phase's stored start and end, so live edits only
  affect later phases. The drive uses `temp`, which already includes the amplitude, so a cell's push fades in and
  out instead of switching.
- **Durations**: Active is uniform in `convectionLifetimeMyr × (1 ± convectionLifetimeVariance)` (default 400 Myr
  ± 50%); Forming and Declining last `convectionRampMyr` each (100); Dormant `convectionDormantMyr` (30).
  At t = 0 every slot is Active and a random 5–100% of the way through its first lifetime, so deaths are staggered.
- **Intrinsic strength** (`Convection.strength`): drawn at each birth, ±[0.3, 1]. `baseTemp` now mean-reverts toward
  it instead of toward 0. This gives every lifetime a lasting character (upwelling or downwelling) that the
  feedback modulates but cannot erase, and keeps the cells' temperatures spread apart (see "Flicker").
- **Respawn** (`MeshBudgetJob.Respawn`): the slot's magma and relamination reservoirs pass to the nearest existing
  cell, so material stays in transit and the ledger is untouched. The new position is the best of
  `convectionEvenness` random candidates, scored by angular distance to the existing cells. With
  `convectionSpawnInsulationBias` > 0, new upwellings favour insulated (continental) crust: the
  supercontinent-insulation-plume idea, off by default. Feedback restarts at 0.
- **Normalisation** (vigour): mean and rms are amplitude-weighted, so cells count only as far as they exist. The rms
  divisor is bounded below by `convectionSpreadFloor` (default 0.05; was a fixed 1e-3).
- **Drift** is scaled by amplitude; dormant slots don't drift, and they neither push nor are pushed by the
  minimum-separation rule. They still own their nearest-cell partition, so magma assignment stays continuous.
- **Determinism**: every lifecycle draw comes from a per-slot generator seeded by (planet seed, slot, generation,
  purpose) (`ConvLife.SlotRng`). Transitions use absolute time `step × dt` only, so they are independent of batch
  size. The shared crust-init RNG is not touched, so initial crust is unchanged.
- **Lifecycle off** (`enableConvectionLifecycle = false`): every slot is Active with amplitude 1 and strength 0 (the
  original immortal cells). Switching it on mid-run gives every cell a staggered remaining lifetime.

`StateHash` mixes the lifecycle fields only once they differ from the immortal defaults. So with the lifecycle off
and `convectionSpreadFloor = 0.001`, the code is meant to reproduce pre-lifecycle runs **bit for bit**. That is the
first verification step.

### Flicker (user report, 2026-11-26): confirmed, see "Lifecycle results"

Observed: cells flicker between hot and cold more and more as a run goes on, and stop moving continents
effectively. The cause as derived from the code (the measured jitter matches the estimate; the trigger turned out
to be the recent scene settings, see results):

- Surface cooling is proportional to each cell's **normalised** temperature (`saturate((temp + 1) / 2)`). That is a
  restoring force on every cell's deviation from the mean, so it steadily removes the spread between the cells'
  raw values.
- The vigour normalisation divides by that spread (`vigor / rms`, floor 1e-3). As the spread shrinks, the gain grows.
- The per-step noise in `baseTemp` (std ≈ 0.0027 per step at 20k) is amplified with it. A rough steady-state
  estimate puts the raw spread near 0.003 and the gain near 150, i.e. temperature jumps of ~0.4 per step: white
  noise in sign.
- The spread erodes gradually, so the flicker grows over the run. The scene's lower `insulationHeat` (0.002 vs
  0.012 default) removes one of the terms that keep cells apart.

What addresses it: the intrinsic per-lifetime strength (a persistent spread source) and `convectionSpreadFloor`
(caps the gain at vigor / 0.05 ≈ 12). Measured with the new diagnostics (`convDiag`, measurement only): mean
|Δtemp| per live cell per step (`convJitter`) and hot↔cold sign flips with |temp| ≥ 0.1 on both sides, per cell
per Gyr (`convFlipsPerCellGyr`). Both are in `samples.csv` and the report's checkpoint table.

Also noted: the scene's `convectionDrift` is 0.01 rad/Myr, 50× the default. Hot cells chasing continents at that
speed could itself be oscillatory. To be checked once the flicker is measured.

### Verification plan

1. Compile in Unity (Burst) with no console errors.
2. **Regression**: lifecycle off, `convectionSpreadFloor = 0.001`, seeds 1–5 at 5k, 4000 Myr, same settings as
   `20261125_172544_baseline_5k_limiter`. Final state hashes must match.
3. **Flicker on the old model**: the run from step 2 gives jitter and flip rate per checkpoint. Confirm or reject
   the hypothesis: does jitter grow over the run?
4. **Lifecycle**: defaults on, seeds 1–5 at 20k, 4000 Myr. Compare with `20261125_161118_baseline_20k`. Targets: the
   velocity lag curve decays with no ~700 Myr rebound; flicker low; validator ok; residual ≤ 1e-7.
5. Determinism check (1 vs 37 steps per batch) with the lifecycle on, over at least one respawn (≥ 600 Myr).
6. Visual check in the preview and map: cells fade in and out, dormant slots grey, no flicker.

### Lifecycle results (2026-11-26)

All at ~5k vertices, seeds 1–5, 4000 Myr unless noted. "Scene settings" = the scene as of 2026-11-26, which differs
from the 2026-11-25 baselines in `convectionPointCount` 8 (was 12) and `barrierStiffness` 80 (was 10).

1. **Regression, bit-identical.** Lifecycle off, `convectionSpreadFloor` 0.001, baseline settings pinned
   (`20261126_145414_regression_lifecycle_off_5k_pinned`): all 415 sample state hashes equal
   `20261125_172544_baseline_5k_limiter`.
2. **Flicker reproduced on the old model** with scene settings (`20261126_144437_regression_lifecycle_off_5k`):

   | old model, scene settings | 500 Myr | 1000 | 2000 | 3000 | 4000 |
   |---|---|---|---|---|---|
   | temp jitter per step | 0.034 | 0.038 | 0.215 | 0.451 | 0.395 |
   | hot↔cold flips / cell / Gyr | 0 | 1 | 54 | 151 | 122 |
   | continental speed / velRef | 0.89 | 1.25 | 0.73 | 0.26 | 0.26 |

   On the baseline settings (run 1) the old model does **not** flicker (0 flips, jitter ~0.01). So the flicker is
   triggered by the 8-cell / barrier-80 settings acting through the unbounded normalisation gain. Which of the two
   triggers it was not isolated.
3. **Lifecycle on, scene settings** (`20261126_151839_lifecycle_on_scene_5k`): flicker gone at every checkpoint
   (0 flips, jitter 0.005–0.008). 6–8 of 8 cells live, ~13 births per Gyr per run. Validator ok; residual ≤ 7.6e-8.
   The velocity lag curve decays from 0.77 (50 Myr) through 0 at ~380 Myr to a shallow minimum of −0.12 at
   600–700 Myr, then +0.09 at ~1650 Myr. No ~700 Myr rebound. Occupancy correlation reaches 0 at ~1000 Myr.
   History: recurrence 0.40 (old model on scene settings: 0.58), corr@1000 0.01 (0.27).
   - **New observation, for step 2:** with the lifecycle, continental crust gathers into one dominant landmass. The
     largest region holds 70–95% of continental area and there are 1–3 continents, against 15% / ~10 on the
     flickering old model. Continental speed is 0.4–0.8 velRef. Plausibly the flicker had been fragmenting
     continents. This bears directly on the step 2 targets (larger continents, breakup through the middle).
4. **Determinism, lifecycle on** (`20261126_152826_determinism`): seed 2, 5k, 1000 Myr (~13 respawns), 1 vs 37 steps
   per batch: identical at all 22 samples.
5. **20k comparison** (2026-11-27, `20261127_112120_lifecycle_on_20k_baselineSettings`): lifecycle defaults on,
   `convectionPointCount` 12 and `barrierStiffness` 10 pinned via `cfg.adjust` so the settings match
   `20261125_161118_baseline_20k`. ~20k vertices, seeds 1–5, 4000 Myr.

   | velocity lag correlation | 100 Myr | 350 | 700 | 1050 | 1400 |
   |---|---|---|---|---|---|
   | baseline (immortal cells) | 0.37 | −0.42 | **+0.52** | −0.33 | **+0.40** |
   | lifecycle | 0.59 | 0.09 | −0.10 | −0.11 | −0.02 |

   - **Target met:** the back-and-forth is gone. The curve decays through 0 at ~450 Myr to a shallow minimum
     of −0.12 at 850–900 Myr and returns to ≈0 by 1400 Myr. No seed has a positive rebound above +0.08 (baseline
     per-seed maxima +0.39..+0.63 at 650–750 Myr). Occupancy lag correlation decays to ≈0 by 750 Myr and stays
     within ±0.05.
   - Flicker: 0 flips at every checkpoint; jitter 0.003 per step. 8–12 of 12 cells live (mean 11.4), mean
     amplitude 0.80, ~19 births per Gyr per run.
   - Validator ok on all seeds; |residual| ≤ 3.0e-8. Throughput unchanged (~5 Myr/s, ~13 min per seed).
   - History: turnover 3.91 (baseline 3.89), recurrence 0.32 (0.33), corr@1000 −0.05 (−0.12). corr@100 is 0.80
     against 0.27: the baseline's low short-lag value was the reversal itself, not faster reorganisation.
   - **Side effects (Open, for discussion):**

     | at 4000 Myr unless noted (mean of seeds) | baseline | lifecycle |
     |---|---|---|
     | continental speed / velRef (1000 / 4000 Myr) | 1.58 / 1.14 | 0.81 / 0.45 |
     | continents (mean over history) | 6.2 | 2.3 |
     | largest share of continental % | 42 | 64 (91 at 3000) |
     | continental age Myr | 2133 | 3006 |
     | oceanic age Myr | 218 | 430 |
     | felsic area % | 3.3 | 1.1 |

     Continents move at roughly half the baseline speed, recycle less (older crust on both sides, less felsic
     differentiation) and gather into 1–3 dominant landmasses. This matches the 5k observation (item 3). Likely
     contributors, none isolated: mean amplitude 0.8 (forming and declining cells drive weakly), drift scaled
     by amplitude, and the old reversals themselves generating a lot of motion. This is a tuning question for
     step 2, not a correctness fault. Options: raise the drive to compensate, shorten the ramps, or accept the
     slower, more aggregated regime and use step 2's breakup mechanism to split supercontinents.

---

## Parameter audit (Open, started 2026-11-27; sweep done 2026-11-28)

Goal (user): drop advanced parameters that have virtually no effect on the result, without losing anything that
shapes the look. Nothing is removed until the user has seen the list (removing settings needs approval).

**Static pass (done):**
- Every `MeshSettings` field reaches code the jobs read; no inspector field is disconnected.
- Dead code: 20 `TectonicParams` fields left over from the point-cloud prototype are never read and no setting feeds
  them (`spacing`, `interactR`, `minDist`, `collDist`, `gapDist`, `holeClear`, `sepStrength`, `capacity`, `subductRate`,
  `openThreshold`, `riftStiffness`, `riftBlend`, `thinRate`, `crumpleThick`, `erosion`, `consumeDist`,
  `expectNeighbors`, `voidFill`, `voidBias`, `invSpawnCell`). Safe internal cleanup.
- Output-only parameters: `orogenyGain`, `orogenyDecayMyr`, `overridingThickening`, `arcGain`, `arcDecayMyr`,
  `plumeThreshold`, `plumeRadius`, `eventFlashMyr`. The fields they shape (orogeny, arc, shear, extension, hotspot)
  never feed back into the motion, but they drive the debug views and are planned export fields. A dynamics-only
  test would wrongly rate them as useless. The two gains probably only set units and are the likeliest to be redundant.
- `continentCoverage` and `continentNoiseScale` are used only when `uniformInitialCrust` is off (testing mode).

**Sensitivity sweep (done 2026-11-28):** each parameter at ×0.5 and ×2 (fractions halfway to 0 and to 1; zero-default
parameters one "on" value), 2 seeds, ~5k vertices, 1500 Myr, against four 0.1% nudges of the reference as the
chaos-noise floor. Effect = time-mean (≥ 500 Myr) of the snapshot metrics, including new output-field columns
(`meanOrogeny` … `meanDamage`, `elevationSdKm`). 183 batches, ~80 s each.
- Files in `TectonicsRuns/_sweep/`: `reference_settings.json` (scene settings frozen 2026-11-27, so later scene
  edits do not move the reference), `param_sweep.cs.txt` (paste into the Unity MCP `execute_code` to start or
  resume; batches with a complete report are skipped), `sweep_analyze.py` (first ranking, all metrics),
  `sweep_rank.py` (final ranking: dynamic vs output-field z, state-hash identity with the reference). Outputs in
  `*_output.txt`.
- All 183 batches complete; validator ok everywhere; |relResidual| ≤ 8.3e-8.
- **How to read z:** noise sd comes from only 5 null batches, and each parameter's dynZ is the maximum over 15
  metrics × 2 settings. So dynZ below ~3–4 is indistinguishable from chaos noise at this sample size.
  `felsicAreaFrac` is ≈ 0.0003 at 1500 Myr, so its z and % are inflated and are not used for conclusions.

**Results** (5k / 1500 Myr screen; proposals only, nothing removed):

| class | parameters | evidence | proposal (needs approval) |
|---|---|---|---|
| A. No effect at all | `extensionStiffness`, `plateCoupling` | state hashes bit-identical to the reference at both values. Used only when the strength solve is off (`springOn` false: `MeshTectonicJobs.cs` couple/extension fallback) | decide whether the strength-solve-off fallback mode stays. If it goes, these two and its branch go with it; if it stays, move them under that mode |
| A. No effect at all | `convectionSpreadFloor` | bit-identical. The floor binds only when the cells' temperature spread collapses, which the lifecycle's intrinsic strengths prevent | hard-code (0.05) as a safeguard |
| B. Output-field only | `orogenyGain`, `orogenyDecayMyr`, `overridingThickening`, `arcGain`, `arcDecayMyr`, `plumeThreshold`, `plumeRadius` | dynamics bit-identical; output fields change strongly (outZ 9–68) | keep for now: they shape debug views and planned export fields. Revisit the two gains (pure scale) with the export units |
| C. Within noise (dynZ ≤ 3) | `gravitySpreading`, `temperatureNoise`, `faultMemoryMyr`, `magmaReleaseMyr`, `gravityLockMarginKm`, `strengthSolveIterations`, `felsicBuoyantColumnKm`, `damageNucleation` | no detectable effect at ×0.5 / ×2 | candidates for hard-coding, after the 20k confirmation. **`strengthSolveIterations` failed it** (2026-12-10): at 20k, ≤ 20 iterations halves continental speed (see "Step profile and solver iteration sweep") |
| C′. Borderline (dynZ 3–4) | `delaminationRatePerMyr`, `insulationOnset`, `insulationHeat`, `compressiveStressWeight`, `felsicSubductionFraction`, `barrierAgeFactor` | weak, possibly real effects (`insulationOnset` outZ 7: hotspot field) | include in the 20k confirmation; decide per parameter |
| D. Numerical knobs with real effect | `meshJitter`, `maxStepFraction`, `compressionMergeLength`, `strengthSolveTolerance`, `constraintPasses`, `sliverAltitude` (hi only) | dynZ 6–18, mostly aggregation, fragment count, continental speed: results are not numerically converged in these at 5k | not removal candidates. Consider a separate "solver" group hidden from normal advanced settings; re-check sensitivity at 20k |

Everything else (dynZ ≥ 4) shapes the result and stays.

- A 5k / 1500 Myr screen can miss slow effects: confirm classes C and C′ at 20k against the reference before
  removing anything. Hard-coding at the current value reproduces the reference by construction, so the useful
  test is whether their *combined* range is visible: all C/C′ at ×0.5 together, and all at ×2, vs the reference.
- Batch runner support: `TectonicsBatch.StartQueue` runs batches back to back with reloads locked between them.

## Flat map view (Experimental)

- Files: `MeshMapJob` (`MeshPreviewJobs.cs`), `PlanetTectonicsMesh.UpdateMap` / `RequestMap` / `MapTexture`,
  `Shaders/Tectonics/TectonicMap.shader`, `Editor/TectonicsMapOverlay.cs`.
- Projection: equirectangular. Longitude = atan2(z, x), latitude = asin(y), in the planet's local frame. East is to
  the right, matching the globe seen from outside.
- Each live triangle is unwrapped to map space. Triangles crossing the 180° seam are drawn twice, once shifted
  by a map width, so both edges are filled. The result is rendered into a 1024 × 512 render texture with the
  preview's vertex colours, so every `debugView` works on the map.
- The map updates only when the preview updates, and only while the overlay has asked for it in the last 2 s.
  When hidden it costs nothing. It needs **Show Preview Mesh** on.
- Display only; reads the preview, writes nothing back.
- Known artefact: triangles touching the poles stretch across the full width (thin bands at the top and bottom
  edges). This is inherent to the projection.
- Verified 2026-11-25 at ~20k vertices: map pixels match preview vertex colours (mean RGB error 0.013 vs 0.52 for
  a vertically flipped map); seam columns fully filled; view switching redraws while paused.

## Animation speed and timeline playback (Experimental, 2026-12-08)

### Where the time goes

Measured in the editor on 2026-12-08 at ~23,900 vertices, 300–600 Myr, dt 0.89 Myr, with editor safety checks on unless stated.

| Cost | Time | When |
|---|---|---|
| Simulation step, before the solver change | ~158 ms (~118 ms with safety checks off) | every step |
| Simulation step, after the solver change | ~100–118 ms | every step |
| Strength solve, before (40 vs 0 iterations) | ~60 ms of the step | every step |
| Tectonics preview + upload | ~3 ms | per batch |
| Natural view (Surface handler) | ~9 ms | per batch |
| Diagnostics | ~3 ms | every 10 batches |

The simulation is the limit, not rendering. Live animation reaches ~6–8 Myr/s at this size, whatever
`animMyrPerSecond` asks for.

### Strength solve (Decided, results unchanged)

- Before: every CG iteration scheduled six jobs (one parallel sweep, three serial reductions, two small updates), and
  all `strengthSolveIterations` were scheduled even after convergence. Converged iterations did no work, but each
  still cost its scheduling and wake-up time.
- Now: one parallel sweep (`MeshSpringApplyJob`) plus one serial job (`MeshSpringIterateJob`) per iteration. Once
  converged, a `Done` flag makes the remaining iterations return at once. The solve converges in about 26–55 of the
  60 allowed iterations at 24k.
- Same arithmetic in the same order. A first, fully serial version was slower at 24k (170–200 ms per step), so the
  sweep stays parallel.
- Verified: the 2-seed regression with the settings of `20261207_214640_regression_provenance_after` gives
  bit-identical `samples.csv` and `lagcurve.csv` (`20261208_125323_regression_solver_hybrid_matched`). The
  determinism check passed (`20261208_125737_determinism`: identical at 1 and 37 steps per batch, 1000 Myr).

### Step profile and solver iteration sweep (2026-12-10, branch `perf-solver-sweep`)

**Profile.** Measured in the editor, safety checks probably on (not confirmed). Settings: scene, seed 7856, 24.5k live
vertices, 300–320 Myr. Each stage was completed separately over 10 steps. The stage times add up to 153 ms per step;
normal steps took ~155 ms.

| Stage | ms / step | Share |
|---|---|---|
| Strength solve (60 iterations) | 105.3 | 69% |
| Topology (repair, flips, collisions, collapse, split) | 20.8 | 14% |
| Couple passes (6) | 10.7 | 7% |
| Drive, velocity, blocks, move, area, integrate, erosion, sync, budget | ~16 | ~10% |

- **The solve never converges at these settings.** It hits the 60-iteration cap on every step at tolerance 0.02. The
  "26–55 iterations" noted above was measured on 2026-12-08 with different scene settings. Fixed setup and finish
  cost 5 ms; each iteration costs ~1.7 ms.
- **Topology:** running the job a second time straight after the first takes 13 ms with almost nothing left to change.
  So ~13 ms is scanning all ~81k triangle slots several times, and ~10 ms is real work (per step: ~21 splits,
  18 collapses, 88 flips).
  - Checking edges every other step, or half of them per step, would save at most ~6–7 ms (~4%). The cost is a looser
    spacing cap and more inversions, so it was not tested.

**Iteration sweep.** No code change: `strengthSolveIterations` was capped, and the scene settings were frozen at the
start. Seeds 1–3, ~20k vertices, 1500 Myr (`TectonicsRuns/20261210_*_solverIt{60,40,20,10}_20k`). Effects are
time-means at ≥ 500 Myr. z is the difference from the 60-iteration reference in units of the reference's
between-seed sd (3 seeds, so a rough noise scale).

| | 60 (ref) | 40 | 20 | 10 |
|---|---|---|---|---|
| batch throughput, Myr/s | 5.67 | 6.76 (1.19×) | 8.95 (1.58×) | 11.16 (1.97×) |
| continental speed, rad/Myr | 0.00199 | 0.00165 (z −1.2) | 0.00091 (−3.9) | 0.00091 (−3.9) |
| extension index | 0.73 | 0.86 (+1.1) | 1.23 (+4.3) | 1.74 (+8.8) |
| orogeny index | 0.0016 | 0.0016 (+0.3) | 0.0020 (+3.1) | 0.0027 (+8.4) |
| damage | 0.42 | 0.40 (−1.2) | 0.40 (−1.6) | 0.51 (+6.9) |
| continental age, Myr | 968 | 967 (−0.1) | 937 (−3.4) | 836 (−14) |
| oceanic age, Myr | 386 | 384 (0.0) | 299 (−2.9) | 243 (−4.8) |
| continental area, count, largest share, aggregation, thickness, relief | | within noise | within noise | mostly within noise (fragments −2.6) |

- Validator ok and |residual| ≤ 2.6e-8 at every cap.
- **Result:** lowering the cap is **not** free at 20k, which contradicts the 5k parameter audit (class C).
  - At 20 iterations and below, continents move at about half speed and deform internally more: more extension,
    orogeny and damage, with younger crust. Rigidity is not propagated across whole plates when the solve is cut
    off early.
  - At 40, the shifts are in the same direction but within noise, for a 1.19× gain.
- **Next candidate:** make the solve converge in fewer iterations (a warm start from the previous step's solution,
  or a better preconditioner) instead of truncating it.

### Strength-solve warm start from the previous solution (Experimental, 2026-12-10)

**Why.** The solve was warm-started from `vel`. `vel` relaxes toward the solved velocity by only ~4% per step
(`velocityInertiaMyr` 20, dt 0.89), so every step restarted far from the answer and discarded the previous step's
iterations.

**What.** `strengthSolveWarmStart` (setting, default **off**) starts the solve from `sx`, the previous step's
solution.
- A new `MeshSpringProjectXJob` re-projects `sx` onto the tangent plane at the current positions.
- `MeshTopologyJob` carries `sx` through splits (lerp) and merges (area-weighted), like `vel`.
- `sx` was already part of the checkpoint state, so rewind stays bit-exact. It is not in `StateHash`.
- Iterations now accumulate across steps while the solution changes slowly.

**Verified**
- **Compiles** with no console errors.
- **Off is bit-identical:** with the setting off, seed 1 reproduces the `solverIt60_20k` state hashes at 0–200 Myr.
- **Accuracy (seed 1, 20k, ~300 Myr, mean of 5 steps):** relative error against a 600-iteration solve, whose residual
  ratio is 4e-5. A 2400-iteration solve drifted (residual ratio 0.3, float precision), so it was not used.

  | Solve | Velocity error | Edge stretch-rate error |
  |---|---|---|
  | from `vel`, 60 iterations | 29% | 129% |
  | from `vel`, 20 iterations | 43% | 88% |
  | from `sx`, 20 iterations | 27% | 54% |
  | from `sx`, 10 iterations | 28% | 50% |

  - The 60-iteration solve from `vel` ends at residual ratio ~0.11, not the 0.02 tolerance. Reaching the tolerance
    from `vel` takes ~200–300 iterations. **The tuned look includes this truncation.**
- **Batches.** Same seeds, settings and span as the sweep above (`TectonicsRuns/20261210_*_warmIt{40,20,10}_20k`).
  z is against the 60-iteration reference.

  | | 60 from `vel` (ref) | warm 40 | warm 20 | warm 10 |
  |---|---|---|---|---|
  | step time, focused (seed 1, ~450 Myr) | 155–166 ms | 119 ms (1.35×) | 91–95 ms (**1.7×**) | 75 ms (2.1×) |
  | iterations used | 60 | 33 (often converges) | 19–20 | 10 |
  | continental speed, rad/Myr | 0.00199 | 0.00193 (−0.2) | 0.00219 (+0.7) | 0.00153 (−1.7) |
  | extension index | 0.73 | 0.79 (+0.6) | 0.83 (+0.9) | 1.05 (+2.8) |
  | orogeny index | 0.0016 | 0.0014 (−1.6) | 0.0016 (0.0) | 0.0018 (+1.3) |
  | damage | 0.42 | 0.35 (**−5.0**) | 0.38 (−2.7) | 0.37 (−3.7) |
  | continents (mean count) | 2.7 | 2.6 (−0.7) | 2.3 (−2.6) | 3.0 (+2.4) |
  | crust ages, area, largest share, aggregation, thickness, relief | | within noise | within noise | within noise |

  - Validator ok and |residual| ≤ 1.4e-8 everywhere.
  - Batch Myr/s is not used for speed here: it varied with editor focus (warm 10 batch-timed slower than warm 20).
- **Reading.**
  - Warm start removes the plate-softening that truncation caused: continental speed, extension, orogeny and ages
    stay at the reference at 20 and 40 iterations.
  - Damage is lower by 9–16% at every warm-start cap. This is consistent with the more accurate solve, which no
    longer overstates edge stretch rates (129% error at 60 from `vel`). So it is the model behaving closer to its own
    equations, not a degradation, but it is a visible change.
  - At 10 iterations, extension starts to rise again.
- **Decided (2026-12-10): warm start stays off by default; it remains an opt-in inspector toggle
  (`strengthSolveWarmStart`).** Defaults stay 60 iterations from `vel`, so fixed-seed results are unchanged.
  - Inspector review: the lower damage is visible. Warm-start runs tend to produce larger continents that break
    up in more uniform ways. Not a deal breaker, but the 1.7× speedup did not justify changing the look.
  - Implication: the current breakup character partly depends on the truncated solve's overstated stretch rates.
    If the solve is made more accurate by any route (warm start, more iterations, a better preconditioner),
    damage parameters would need retuning to keep the same fragmentation.

### Topology: marked repeat sweeps (Decided, 2026-12-10)

**Why.** Per-pass timing of the topology job (scene settings, ~24.7k live vertices, ~310 Myr), in ms per step:

| Pass | Full sweeps (before) | Marked sweeps |
|---|---|---|
| Begin, repair | 0.6 | 0.7 |
| First flip pass (~2.1 sweeps) | 4.5 | 2.4 |
| Collisions | 2.8 | 2.8 |
| Collapse | 2.1 | 2.0 |
| Split pass (~2.1 split + ~3.5 flip sweeps) | 12.1 | 2.4 |
| End (stats) | 1.7 | 1.7 |
| **Total** | **23.7** | **12.0** |

Dead triangle slots were not the cost (they are skipped by a 1-byte check). The cost was ~5.5 full flip sweeps per
step, each ~2 ms, where every sweep after the first finds a few dozen flips or confirms there are none.

**What changed.**
- `MeshTopologyJob` keeps a per-step mark byte per triangle slot (bit 0 flip, bit 1 split).
- Flip, split and collapse mark every triangle around each vertex whose ring, valence or position they changed
  (`MarkAround`: the vertex's triangles and the triangles across their outer edges).
- The first flip sweep and the first split sweep of each step still scan everything. Later sweeps visit only marked
  triangles.
- A long edge that could not be split keeps its triangle marked, so it is retried (and counted as a capacity hit)
  exactly as a full sweep would.
- `MeshStep.ScheduleTopology` allocates and frees the marks (Persistent: TempJob first logged "JobTempAlloc"
  leak warnings during animation, because a batch of steps can stay in flight for more than 4 frames; fixed
  2026-12-10). Code that builds the job with
  `MeshStep.Topology` must assign `dirty` itself.

**Why results are unchanged.** `ShouldFlip`, `CanFlip` and `EdgeLen2` read only positions (fixed between edits) and the
rings and valences of the edge's four vertices. A triangle that is unmarked would give the same "no change" answer
as last time, and evaluation order is unchanged.

**Verification.**
- Two runs (scene settings, seed 5423, 20k target) in lockstep: one with marked sweeps, one with the old full
  sweeps (`MeshStep.DiagFullTopologySweeps`, diagnostics only). State hash, all counters and the material ledger were
  identical after the initial topology pass and after every 25 steps up to step 350 (312 Myr; 8.3k splits, 3.8k
  collapses, 23.7k flips).
- Validator ok at step 370.

**Diagnostics kept.**
- `MeshTopologyJob.StageJob` runs one topology pass at a time for timing.
- `MeshStep.DiagFullTopologySweeps` restores full sweeps for A/B checks.

### Timeline: visual replay and checkpoints (Experimental)

**Added 2026-12-10:** a playback clock and a visual-only planet spin, which belong to the timeline.
- `PlaybackClock.cs` and `PlanetTectonicsMesh.PlaybackSeconds` / `DisplayRotation` / `DisplayClockChanged`.
- Inspector: "View: spin" in the View row of the planet's control box (with the Surface atmosphere toggle).
- Neither is read by the simulation; state hashes are unaffected.
- The spin is a viewport convenience on real time: it ignores pause and playback speed and does not rewind. It is
  separate from the planet's physical day length, but changing the day length sets it to match, and it turns about
  the planet's tilted axis (2026-12-11, `Docs/World/FINAL_DETAIL_PASS.md` §5.1).
- Design and verification: `Docs/Surface/CLOUDS.md` §2.4, §3.4 and step 2.

The design, as agreed with the user on 2026-12-08:
- A pure visual replay of every step.
- Simulation-state checkpoints behind it.
- Selecting a stage rewinds the simulation to it by re-simulating from a checkpoint.

**Files**
- `PlanetReplay.cs`: `PlanetReplayTrack` and its Burst codec jobs.
- `MeshCheckpoints.cs`: `MeshCheckpoint`, `MeshCheckpointStore`, `MeshSettingsLog`.
- `SphereMesh.cs`: `StateBytes`, `CopyStateTo`, `CopyStateFrom`.
- `PlanetTectonicsMesh`:
  - Timeline settings, replay head and rewind.
  - API: `SeekReplay`, `StepReplay`, `PlayReplay`, `PauseReplay`, `RewindToShownFrame` and `SetDisplayRenderer`.
- Inspector controls are under the progress bar.

**Visual replay**
- With `recordTimeline` on, the planet is recorded as drawn after every step. The recorded view is the Natural view
  when the Surface system draws it, otherwise the tectonics preview in its current `debugView`.
- What is recorded:
  - the mesh: positions, normals, colours, UV1/UV2 and indices;
  - the material's float and vector properties, applied through a `MaterialPropertyBlock` on playback.
- Encoding:
  - positions as snorm16, scaled to the frame's bounds;
  - normals octahedral snorm16;
  - colours as bytes;
  - UV components as snorm16 when |v| ≤ 1 on the key frame, otherwise as half floats.
- Compression:
  - each frame is stored as a delta from the previous one, split into byte planes and Deflate-compressed on a worker
    thread (`System.IO.Compression`, no new dependency);
  - a key frame every 16 frames, and whenever the vertex/index count or layout changes, or a value leaves its
    quantisation range.
- Budget: when the rest of the run would not fit in `replayBudgetMB` (default 768), the recording stride grows, so
  frames are kept every few steps instead of every step.
- Seeking decodes from the previous key frame and inflates frames in parallel. Inflation runs a few frames ahead for
  playback.
- Speeds: 1×, 2× and 4× of the rate the simulation actually ran at (measured wall time per simulated Myr).
- The replay is visual only:
  - debug views, the flat map, diagnostics, `Points`, `ExportMesh` and the Surface view API always describe the live
    simulation;
  - other debug views of a past stage need a rewind to it.
- While a replay frame is shown, a separate replay renderer draws it, and the live renderers (the preview and the
  Surface view) are hidden with `forceRenderingOff`.

**Checkpoints**
- A full copy of the simulation state, Deflate-compressed on a worker thread:
  - all 99 `SphereMeshState` arrays in allocation order;
  - the settings and the step index.
- Recorded at step 0, then every `checkpointIntervalMyr` (default 50).
- Past `checkpointBudgetMB` (default 512), every other checkpoint is dropped and the interval doubles.

**Settings log**
- Live tuning changes are logged per step (`MeshSettingsLog`, compared as JSON).
- A rewind re-simulates with the settings that were in effect at each step, so the result matches the original run.

**Rewind** (`RewindToShownFrame`)
1. Restores the nearest checkpoint at or before the shown frame.
2. Discards replay frames, checkpoints, settings-log entries and trend history after that frame.
3. Re-simulates to the frame's exact step, at most 16 steps per tick without redraws, with a progress bar.
4. Shows the live state. Resume continues from there with the current settings.

**Costs.** Measured in the editor on 2026-12-08 with the scene's planet. The simulation mesh had ~21,700 vertices; the
Natural-view render mesh had 40,505 vertices and 17 channels. The run was 100 Myr (114 steps).

| What | Measured |
|---|---|
| Generate 100 Myr | 12.6 s recording, 11.2 s not recording (+12%) |
| Replay frame | 2.3 MB raw, ~200 KB stored; 8 key frames in 114 |
| Checkpoint | ~5 MB stored (23.8 MB raw at capacity 40,504); restore 55 ms at 20k |
| Next frame (step/playback) | 3.1 ms average, 6 ms max: inflate wait 0, apply 1.3, dequantize 0.4, mesh upload 1.3 |
| Random seek | 34–172 ms |
| Playback at 1× / 4× | 8.1 / 32 Myr/s; at 4× every frame shown (~36 per s), ticks 2 ms average, 23 ms max |
| Rewind from 50 Myr checkpoint to 62.4 Myr (14 steps) | 1.25 s |

- The codec jobs set `DisableSafetyChecks`. With editor safety checks on, each NativeArray access was checked, which
  made them ~20× slower (dequantize 6.6 → 0.35 ms). Player builds have no safety checks either way. The decode
  jobs are `IJobParallelFor`.

**Verified, 2026-12-08**
- **Checkpoint resume.** Restoring a checkpoint and continuing gives `MeshMetrics.StateHash` values identical to the
  continuous run (5k and 20k).
- **Rewind.** At step 70 (62.4 Myr) the rewound state hash equals the hash of an independent fresh run to the same
  step (`5887AB0D6C26938F`).
- **Rendering.** A replay frame renders the Natural view correctly.
- **Console.** No console errors or job-safety errors.
- **User-tested in the inspector, 2026-12-09:** the timeline controls; rewinding, then changing settings and
  continuing (the run branches with different results, as intended).
- **Rewind across a logged settings change, 2026-12-09.**
  - Setup: `barrierStiffness` was doubled (80 → 160) at step 68 (60.6 Myr) via live tuning (`RefreshTunables`), and
    the run finished at step 113 (100 Myr).
  - The rewind went to step 89 (79.3 Myr) from the 50 Myr checkpoint, so its re-simulation crossed the change. It
    took 3.4 s for ~33 steps.
  - The rewound hash (`5B3C2ED847670B01`) equals an independent fresh run with the old settings to step 68 and the
    new ones after it.
  - Controls differ, so the change mattered: new settings throughout gave `BB0E291062450038`, and old settings
    throughout gave `54413C8456B8070F`.
  - Finishing again from the rewound point, with the changed value in the inspector, reproduced the original end
    state at step 113 (`E28CBA755CEA7209`).

**Limitations and Open items**
- In memory only. A domain reload discards the replay and the checkpoints, like the simulation itself.
- Not a save format. **Decided (user, 2026-12-09):** world states are saved permanently only when the player
  chooses to save, never automatically. **Decided (user, 2026-12-11):** the save does not build on checkpoints, and
  tectonics never resumes from it. The geological snapshot is authoritative (`GEOLOGICAL_OUTPUT.md` §5.3). The file
  layout is still **Open** and needs approval before implementation, as a persistent world format.
- Recording follows whatever view is drawn. Switching views mid-run changes what later frames show (the layout
  changes, which forces a key frame).
- Long runs, estimated from the measured sizes: at the default budgets, a 4000 Myr run (~4,500 steps) at this size
  needs a replay stride of about 2, keeping a frame every other step. Its 80 checkpoints (~400 MB) fit without
  thinning. A rewind re-simulates up to 50 Myr (~56 steps, ~6–9 s at the measured 100–160 ms per step). The default budgets are **Open**.
- Seeks far from a key frame cost up to ~170 ms at 40k render vertices.

## Erosion flux limiter (Decided, 2026-11-25)

**Bug:** `MeshErosionJob` clamped a vertex's new volume at 0. When a small cell beside larger, thinner neighbours
had more erosional outflow than volume, the clamp created the shortfall from nothing, with no ledger entry.
Found with the harness: seed 2, 5k, a single event at step 1036 (1888 Myr), +2.59×10⁵ km³ (2.7e-5 relative),
isolated stage by stage (erosion stage unbooked +2.589e5; all other stages balance to < 1 km³).

**Fix:** `MeshErosionLimitJob`, a pre-pass computing each vertex's total outflow and a factor scaling it to at most
99% of its volume (`SphereMeshState.erosionLimit`). `MeshErosionJob` scales each edge flux by its donor's factor,
so both ends of an edge still agree and erosion stays exactly conservative. Where the outflow fits, the factor is
exactly 1 and results are bit-identical. Verified: seed 2 state hash identical to the pre-fix run through step
1035; at step 1036 one vertex was limited (factor 0.874) and the residual stayed ~100 km³ (1e-8); max |residual|
to step 1100 was 135 km³.

## Planet scale (Decided, 2026-11-25)

The simulation is scale-free except for erosion: positions are on the unit sphere, speeds in rad/Myr, and only
thickness is in physical km. The single `planetRadiusKm` setting was split in two:

- `previewRadius` (component only, default 10 scene units): display size of the preview mesh and gizmos. It has
  no effect on the simulation. Migrated from the old `planetRadiusKm` field (`FormerlySerializedAs`).
- `physicalRadiusKm` (`MeshSettings`, default 6371): used by erosion (`erosionDiffusivityKm2PerMyr / R²`), km³
  readouts, and later the geological export. Hidden from players; size stays relative in presentation.

Why: when the default radius moved from 6371 to 10 (commit `60aba3f`), erosion silently jumped to its stability
cap (`0.05 L² / dt`). Erosion then ignored its setting and depended on resolution: the cap is ∝ L, so 20k had half
the erosion of 5k.

The erosion default was re-tuned from 50 to **1600 km²/Myr**, which matches the effective erosion at the 20k
working resolution before the split (measured ratio 0.983). Effect on other resolutions: at 5k erosion is now about
half of what it was before the split (there, the old cap was 2× higher).

Known limitation: the cap still binds above ~20k vertices (at 80k it is ~820 km²/Myr). Erosion therefore weakens
at higher resolution until erosion is sub-stepped (**Open**).

## Open questions
- **Resolution sensitivity** (archived doc §6.2): 20k moves ~2× faster than 5k. Baselines at 5k are quick; settings
  tuning should be confirmed at the working resolution (20k).
- Whether `TectonicsRuns/` is committed or ignored.
- **Calibrating the repetition metrics.** The reported "back and forth along consistent paths" is not yet visible in
  turnover / recurrence / lag correlation at 5k. Either it shows at other lags, at 20k, or in motion direction rather
  than occupancy. Next: a finer lag curve, and a run at 20k, checked against what the preview shows.
- ~~Domain reloads during batches~~ (resolved 2026-11-25): focusing Unity triggered domain reloads that killed runs,
  sometimes with no changed files. The runner now calls `EditorApplication.LockReloadAssemblies` while running
  (scripts still compile; the reload is applied when the batch ends or is cancelled). Entering Play mode stops the
  batch with partial output. Verified: a forced refresh and recompile during a 20k batch did not interrupt it.
