# Geological Output Contract

**Status: v1 approved (user, 2026-12-11): the field list and header (sections 3–4) and the decisions in section 7.**
Not implemented as a contract yet (Phase 1 step 4). The save file layout (container sections) is still Open. Under
CLAUDE.md this is a public data contract: any change to it needs the user's approval. The current access points (`Points`, `ExportMesh`, `ExtractFaultSamples`) are Experimental and
are not this contract.

Status labels follow CLAUDE.md: **Confirmed**, **Decided**, **Experimental**, **Open**. "Proposed" marks the
draft's recommendation for an Open item.

## 1. Purpose and scope

The contract is what tectonics hands to every later system: terrain and LOD generation, sea level and climate,
resources, and saved worlds. Those systems read the contract and never the tectonics internals
(`SphereMeshState`, `MeshParams`, job code).

Confirmed (from CLAUDE.md and the Phase 1 brief):
- A documented contract, stable enough for later generation and increasingly detailed LODs.
- Lower LODs elaborate on this data and do not contradict it.
- Continental crust coverage is not land coverage. Sea level is computed outside tectonics.
- Historical selection without storing every intermediate state.
- Units are explicit; SI is preferred at system boundaries.
- Generation versioning is considered for persistent data.

Out of scope for tectonics, and so not in the contract: final terrain height, sea level, exposed land, climate,
rock type at local scale, rivers.

## 2. Shape of the data

**Proposed:** one **geological snapshot** per chosen moment, made of:

1. **Header**: provenance and global values (section 4).
2. **Mesh**: unit-sphere vertex positions and counter-clockwise triangles (outward normals), compacted: no dead
   slots, indices 0..n−1. This is what `ExportMesh` already produces.
3. **Per-vertex fields**: one array per field, in vertex order (section 3). Arrays per field instead of an array of
   structs, so consumers read only what they need and fields can be added without breaking a layout.
4. **Sampler**: a small read-only API, `Sample(direction) → fields`, which finds the containing spherical triangle and
   interpolates by the rule given per field. Consumers should use the sampler, not walk the mesh, so the mesh
   resolution and layout can change without breaking them.

Why a mesh and not a grid: the simulation is already an adaptive mesh. Resampling to a grid at export would lose
narrow features (a suture or fault is 1–2 vertices wide at 20k) and add an arbitrary resolution. A grid or cube-map
bake can be a consumer-side cache.

Resolution: at the 20k working resolution, the vertex spacing is ~170 km at Earth radius. The contract describes
continent- to belt-scale structure. Finer detail is the job of later LODs, guided by these fields (section 6).

Precision: unit-sphere float32 positions resolve ~6×10⁻⁸ rad, about 0.4 m at 6371 km, which is far below the data's
own resolution. Consumers convert to their own coordinate frames. This does not decide the project-wide precision
architecture (still Open).

## 3. Per-vertex fields

Units are what the field means at the boundary. "Index" marks a dimensionless accumulator whose scale comes from
the simulation, not from physics; it is defined by its rule, and consumers must not read it as a physical amount.

Field names carry their unit (section 7, item 1). Approved for v1 (user, 2026-12-11).

### 3.1 Core physical fields (Decided: contract v1)

| Field | Type | Unit | Meaning | Interpolation |
|---|---|---|---|---|
| `position` | float3 | unit vector | vertex direction from planet centre | (mesh) |
| `crustThicknessKm` | float | km | crust column thickness | linear |
| `felsicFraction` | float | 0..1 | differentiated (granitic) share of the crust column | linear |
| `crustAgeMyr` | float | Myr | time since this crust formed (rift, ridge or initial) | linear |
| `velocityRadPerMyr` | float3 | rad/Myr, tangent | surface motion at the snapshot time; × radius in km gives km/Myr = mm/yr | linear, re-projected to tangent |

### 3.2 Structural and history fields (Decided: contract v1)

| Field | Type | Unit | Meaning | Interpolation |
|---|---|---|---|---|
| `faultType` | enum byte | `FaultType` | dominant (possibly fossil) boundary behaviour: none, divergent, subduction, collision, transform | from the vertex with the highest `faultActivity` in the triangle |
| `faultActivity` | float | index, 0..~1+ | how recently and strongly the boundary was active; decays over `faultMemory` | linear |
| `faultStrike` | float3 | unit tangent | direction **along** the boundary (`faultDir` today); sign is arbitrary | sign-aligned average, re-projected |
| `damage` | float | 0..1 | fracture damage (active or recent faulting) | linear |
| `orogeny` | float | index | decaying accumulated compression (mountain building) | linear |
| `extension` | float | index | accumulated continental stretching | linear |
| `arcVolcanism` | float | index | decaying subduction-arc magmatism | linear |
| `shear` | float | index | decaying accumulated transform shear | linear |
| `plumeExposure` | float | index | accumulated hotspot exposure (`hotspot` today) | linear |
| `materialCoord` | float3 | unit vector | material coordinate fixed to the crust (position when it formed); index procedural detail with it (`Docs/Surface/SURFACE_COMPOSITION.md` §3.1) | normalised lerp |
| `provenance` | float4 | fractions, sum 1 | column origin: primary / arc magmatic / sedimentary-accreted / plume (reserved, 0) | linear, renormalise |
| `metamorphicGrade` | float | orogeny index | peak orogeny the material has experienced; never decays | linear |

The last three were added 2026-12-07 (Experimental, passive: they do not affect the trajectory).

`lastOrogenyMyr` (Decided for v1, 2026-12-11; implementation Experimental, 2026-12-11):

| Field | Type | Unit | Meaning | Interpolation |
|---|---|---|---|---|
| `lastOrogenyMyr` | float | Myr (simulation time), −1 = never | time of the column's last active mountain building | linear between recorded vertices; −1 if most of the weight is unrecorded |

- **State:** `SphereMeshState.orogAge`, Myr since the last active orogeny, with a "never" sentinel. The helper
  `OrogenyRecord` (`TectonicTypes.cs`) holds the rules and converts it to the contract value. It is already in
  `PlanetPoint.lastOrogenyMyr`, and there is a debug view, `OrogenyAge`.
- **Active:** a recorded orogeny rate of ≥ 1e-4 per Myr, where the rate is
  `(crumple + overThick × over × cfrac) × orogenyGain`. It is the orogeny index's own gain, except that
  overriding-plate thickening counts only as far as the crust is continental (`cfrac`). So collisions and Andean-type
  margins are recorded, and intra-oceanic island arcs are not; `arcVolcanism` marks those. The rule is a rate, so it
  doesn't depend on `orogenyDecayMyr`. The orogeny index itself is unchanged.
- **A record of the column, not of its material:** it follows the crust (Lagrangian mesh) but is not diluted by
  erosion, deposition or magma. Seeded crust and rift or ridge crust start at "never". Splits blend the donors by
  volume, merges by received volume; a record is not spread onto crust that is mostly without one.
- **Passive:** verified 2026-12-11 that the trajectory is unchanged. Scene settings, 200 Myr (step 225): state hash
  `8A2F0EA48A03E8F1` before and after the change.
- **Observed (seed 52341, ~23k vertices, 1000 Myr), before and after the `cfrac` weighting:**

  | | Unweighted (first version) | Weighted by `cfrac` (current) |
  |---|---|---|
  | Surface with a record | 51% | 36.5% |
  | Crust < 25 km thick with a record (share of the surface) | ~19% | 4.7% |
  | Crust > 25 km thick with a record | 98.5% | 98.4% |
  | Active at that moment | 5.3% | 1.4% |

  - Unweighted, 97% of the activity on thin crust came from the overriding-plate term at intra-oceanic subduction.
    It left scattered speckle across the ocean floor, which a terrain pass would have read as mountain belts.
  - Weighted: continental interiors date from the early differentiation (~800–900 Myr ago) and their margins are
    younger. The remaining thin-crust records are mostly thinned continental margins and old fragments.
- **Ocean ridges are not in this record.** They are thermal and extensional, not orogenic. A terrain pass builds
  them from the divergent `faultType`, `faultStrike`, `crustAgeMyr` (age–depth subsidence) and the spreading rate
  from `velocityRadPerMyr` (fast: smooth rise; slow: rugged rift valley). Ridge and rift crust start at "never".
- `inheritedWeakness`: deferred (section 7, item 5).
- **Decided (2026-12-11), was Open:** whether to replace the indices with physically meaningful quantities, e.g. orogeny → crustal shortening
  or uplift in km, arc → added magmatic volume in km³/km². This would mean more educational value and fewer
  arbitrary rules, at some simulation cost. Indices stay in v1, with documented rules; revisit per field
  once a consumer needs it.

### 3.3 Derived values: not in the contract (Decided, 2026-12-11)

These are recomputed from core fields, or are internal working values:
- `density`, `stiffness`: simulation internals that may change with tuning.
- `elevationKm` (`TMath.ElevationKm`): a rough isostatic estimate. **Proposed:** keep it out of the contract and
  ship the formula as a separate, versioned helper (`IsostaticBaseline(thickness, felsic, age)`). Elevation belongs
  to the terrain and sea-level systems, and fixing it in the contract would let tectonics "own" topography.
- `crowding`: always 1 in the mesh simulation; drop it.
- The preview radius (`previewRadius`): a viewport setting, not part of the planet.

**Surface on load** (section 7, item 8): the Surface system reads every value it uses from the snapshot. Today it
reads the live simulation through `TectonicSurfaceView`, so loading a saved world needs an adapter that fills that
view (or its successor) from the snapshot. It needs thickness, felsic fraction, crust age, orogeny, arc volcanism,
material coordinate, provenance, metamorphic grade, the time, the radius, and the reference thicknesses for
elevation. All of these are in v1.

## 4. Header (global values; Decided: contract v1)

`convectionCells` is kept (user, 2026-12-11): at most ~127 entries, a possible input to later volcanism or geothermal
resources.

| Field | Unit | Note |
|---|---|---|
| `contractVersion` | semver | major = breaking field or semantics change; minor = added field |
| `generationVersion` | integer | bumped whenever a code change alters the trajectory for a fixed seed and settings (section 5) |
| `seed`, `settings` | — | the full `MeshSettings` used, plus `settingsHash` |
| `tuningLog` | — | settings changes made during the run (section 5.2); empty for clean runs |
| `timeMyr`, `stepIndex`, `dtMyr` | Myr, —, Myr | the snapshot moment |
| `physicalRadiusKm` | km | the only physical scale; positions are unit vectors |
| `oceanicThicknessKm`, `continentalThicknessKm` | km | reference thicknesses, so consumers can classify crust the same way tectonics does |
| `continentalThreshold` | km | the "continental" cutoff used by metrics (0.75 × continental reference today) |
| `globalThermalAgeMyr`, `globalHeat` | Myr, 0..1 | planet thermal state |
| `convectionCells` | list | position, temperature sign/strength, and (after step 1) lifecycle phase: where upwellings, downwellings and plumes are |
| `ledger` | km³ | crust and felsic totals, residual |
| `stateHash` | — | `MeshMetrics.StateHash`, to verify a replay reached the same state |
| `vertexCount`, `triangleCount` | — | |

## 5. Versioning and reproducibility

### 5.1 Versions

- `contractVersion` describes the data format and semantics, and is independent of the simulation.
- `generationVersion` describes the simulation's behaviour. **Proposed rule:** bump it whenever a reference
  determinism run (one fixed seed and settings, ~500 Myr at 5k) changes its final `stateHash`. The batch runner
  already produces that hash, so the check can be mechanical. A change that is bit-identical wherever it does not
  engage (like the erosion flux limiter) still bumps the version if it engages on the reference run.

### 5.2 Live tuning vs reproducibility (Open, the main decision for this draft)

Fact (verified in code): live inspector edits replace `MeshRun.Settings` between job batches, so a change always
takes effect at a step boundary. Which step that is depends on frame timing (the batch size adapts to frame
time), so a run with live edits cannot be reproduced today.

Options:
- **(a) Record a tuning log.** Each change is stored as (stepIndex, changed fields, new values), and replay applies
  it at the same step. The run is reproducible, edits stay available, and the cost is small. Structural settings
  (seed, vertex count, cell count) already need a restart and don't enter the log.
- **(b) Mark the run "tainted".** Live edits are allowed, but the snapshot is flagged non-reproducible and
  historical replay is limited to stored keyframes.
- **(c) Disallow live edits** during generation, except in a developer mode.

**Proposed: (a).** It keeps the cause-and-effect workflow the user relies on for tuning and costs almost nothing.
Player-facing generation (step 3) would normally have an empty log anyway. (b) remains the fallback if logging
proves fiddly.

### 5.3 Saved worlds (Decided, user 2026-12-11; format details Open)

**Decided (user, 2026-12-11):**
- The stored snapshot is the authoritative geology of a saved world. The world is not regenerated from the seed.
- Tectonics never continues after the final planet is chosen. The save holds no simulation resume state: no
  checkpoint dump, no `SphereMeshState` internals, and no timeline.
- The player finalises the planet with a "Proceed with this Planet" button, which asks for confirmation. It then
  runs a final detailing pass and saves the finalised world state that later systems need (see
  `TECTONICS.md`, step 4).
- **Confirmed (user, 2026-12-13):** a planet can be finalised only from 500 Myr (`PlanetFinalizer.MinimumAgeMyr`; the
  button is disabled before that). Younger surfaces are still primordial, which the detailing pass and the planned
  LOD system are not built for, at least in the initial release.

Still **Open**: what the detailing pass produces and saves.

**File layout (Decided, user 2026-12-11; implementation Experimental, 2026-12-11):**
- One folder per finalised planet under `Application.persistentDataPath/Worlds/<name>/`:
  - `world.json`: readable manifest (name, creation time, format, contract and generation versions, seed, time,
    files). Written last, so a folder without it is an incomplete save.
  - `geology.bin`: the geological snapshot. Written once, never changed.
  - `environment.json`: the Surface system's physical settings (`EnvironmentSettings`, version 2 since 2026-12-11: orbit and spin settings added, older files migrate on load); view-only settings are not
    saved.
  - `detail.bin` (added 2026-12-11, Experimental): the final detailing pass's terrain descriptors, fitted plates and feature polylines, (contract 0.4.0) the formation climate (yearly mean, warmest and coldest month, seasonal precipitation, wind, ice), and (contract 0.5.0, version 4 worlds) erosion and margins: crust thickness change, sediment (marine deposits and, from terrain version 5, the fill of closed depressions on land), margin type; and (contract 0.6.0, version 4 worlds finalised from 2026-12-12) hydrology: receiver and depression per vertex, and a depression table (outlet, spill level, lake level, kind); catchment and discharge are derived (§6.3). From contract 0.7.0 (2026-12-13) the climate adds the yearly mean sea-surface temperature (K) and the share of the year under sea ice for ocean vertices (`climate.seaSurfaceK`, `climate.seaIceFraction`, header `hasSeaSurface`; 0 on land); 0.4.0–0.6.0 files still load without them. Consumers that need the surface as shown must add `margins.crustChangeKm` to this contract's crust thickness (which stays as tectonics left it), in the same
    section container (`SectionWriter`, magic `DEDETAIL`). See `Docs/World/FINAL_DETAIL_PASS.md` §4.2.1–4.2.2.
  - `terrain.json` (added 2026-12-11): the Surface system's terrain settings (`TerrainSettings`), which fix the shared
    elevation function and so the coastlines; its version selects the function (2 since 2026-12-11, needs detail.bin; 3 for planets finalised after 2026-12-11, smooth warped base, needs detail.bin; 4 since 2026-12-12, adds erosion and margins; 5 since 2026-12-12, fixed erosion clock, long-wavelength erosion and the continents' thermal offset, FINAL_DETAIL_PASS.md §4.3.1–4.3.3). See `Docs/World/FINAL_DETAIL_PASS.md` §3.1, §3.2, §4.2.3.
  - Later systems (player modifications and so on) add their own files, so frequent saves never rewrite the geology.
- `geology.bin`: magic `DEGEOLOG`, format version, a table of contents (name, element type, count, offset, stored
  and raw length, CRC-32), then the sections, each Deflate-compressed (`System.IO.Compression`). Sections:
  `header` (JSON), `mesh.position`, `mesh.triangles`, and one per field named as in section 3. Readers look sections
  up by name and ignore unknown ones; a field from a later minor version is null in an older file.

**Implementation (Experimental, 2026-12-11):**
- Tectonics (`DiscountEden.Tectonics`): `GeologicalSnapshot` and `GeologicalHeader` (`GeologicalSnapshot.cs`),
  `GeologyFile` (read and write), `PlanetTectonicsMesh.TryBuildGeologicalSnapshot`, and a final-planet mode:
  `ShowFinalized(snapshot)`, `IsFinalized`, `HasSurfaceData`. `FinalizedSurfaceView` serves the Surface system's
  `TectonicSurfaceView` from a snapshot, rebuilding volume as thickness × dual area with the simulation's area rule.
- World (`DiscountEden.World`, new assembly; namespace `PlanetGen.World`): `WorldStore` (folder, manifest),
  `PlanetFinalizer` (Proceed and Load) and an empty `FinalDetailPass`. Its editor assembly adds the "Proceed with this
  Planet" button (with a confirmation) and "Load saved planet…" to the planet inspector's control box (hook
  `PlanetTectonicsMeshEditor.DrawPlanetActions`). A final planet gets its own *Final planet* box instead of the
  simulation controls: the saved world's name and summary, Show saved files, Load, Start a new planet, Clear.
- **Sampler** (section 2, item 4; Experimental, 2026-12-11): `GeologySampler` (`GeologySampler.cs`).
  `Sample(direction)` returns a `GeologicalSample` with every field, by the rules in section 3.
  - Point location: a latitude–longitude grid (~4 vertices per cell) gives a start vertex, then a walk across
    triangle edges. If the walk fails it falls back to a search of all triangles.
  - Weights: central projection onto the triangle's plane, so values are continuous across edges.
  - Managed code with no shared mutable state, so it is safe to call from several threads. A Burst version can
    follow when an LOD system needs one.
  - Verified on the 450 Myr test planet (23,717 vertices):
    - Build: 21 ms.
    - 200,000 random directions: ~2.9 µs per sample. Every value lies within its triangle's corner values; weights,
      provenance, material coordinate, strike and tangent velocity all pass their checks.
    - 3,000 points: the walk finds the same triangle as an exhaustive search every time.
    - At the vertices themselves the sample equals the vertex value to within float precision: at most 4.3 m on
      crust tens of km thick, which is about 1e-4 relative.
- Not implemented yet: a mechanical `generationVersion` reference run (section 5.1).
- **Verified 2026-12-11** (seed 52341, scene settings, ~24k vertices):
  - Round trip: all 19 arrays byte-identical after write and read, header identical. `geology.bin` 2.2–2.3 MB.
    Build 62 ms, write 210 ms, read 29 ms (300 Myr state).
  - Proceed at 450 Myr (400 ms in all): the Natural view drawn from the saved files is pixel-identical to the live
    simulation's (640×640 render, 0 pixels differ); sea level −1.4290 km, ocean 71.861% and the bulk composition
    are equal.
  - Load after a domain reload: equal numbers and a pixel-identical render; load and redraw 165 ms. No console
    errors or native-leak warnings.
  - Not yet tested by hand: the inspector button and dialogs.
- Known limitations: enums in the JSON files are stored as numbers (`JsonUtility`). Loading a world sets the planet's
  `physicalRadiusKm` to the saved value.

The options that were weighed:

The options that were weighed:
- **Regenerate** from seed + settings + tuning log + target time. The save is tiny, but it needs a matching
  `generationVersion` and minutes of compute, and replays are exact only on compatible hardware (cross-platform
  determinism is Open).
- **Store the snapshot** (the brief already says "save the chosen planet's state outright"). At 20k vertices, the v1
  fields come to ~1.6 MB uncompressed (~81 bytes per vertex), and the triangles add ~0.5 MB.

**Proposed:** the stored snapshot is the authoritative geology of a saved world. Seed, settings, tuning log and
versions are kept with it as provenance, not as the source. This follows CLAUDE.md's guidance that loading should
not repeat expensive generation, and it survives simulation changes. Later LODs then derive deterministically from
the snapshot plus their own seeds, so unmodified regions stay reconstructible.

## 6. How consumers are expected to use it (informative)

- **Terrain LOD:** sample core fields for the isostatic base and the continental/oceanic split; use the structural
  fields as guidance for higher-resolution detail: mountain belt location and strike from `orogeny` +
  `faultStrike`, rift valleys from `extension`, island arcs and trenches from subduction faults and
  `arcVolcanism`. The rule is to elaborate, not contradict: detail adds variance within what the snapshot implies.
- **Sea level / hydrology:** computes its own level from crust volume and the isostatic helper; tectonics only
  supplies the crust.
- **Resources:** felsic fraction, arc volcanism, crust age and (later) sutures as ore-province proxies.
- **Interpolation caveat:** fields are piecewise-linear at ~170 km spacing. Consumers must not treat vertex
  positions as features; narrow features (faults, sutures) need their own reconstruction at finer LODs, e.g.
  turning `faultType` + `faultStrike` across a triangle into a line.

## 7. Open questions (summary)

Reviewed with the user on 2026-12-11.

1. **Decided (2026-12-11):** units at the boundary stay geological (km, Myr, rad/Myr), the simulation's native
   units, instead of SI (ages would be ~10¹⁶ s). The unit is part of each field name, e.g. `crustThicknessKm`,
   `crustAgeMyr`, `velocityRadPerMyr`. Section 3's tables still use the short names and are to be renamed when the
   contract is implemented.
2. **Decided (2026-12-11):** live tuning uses the tuning log, option (a). The timeline's per-step settings log
   (`MeshSettingsLog`) already implements it. In a saved world it is provenance only (section 5.3).
3. **Decided (2026-12-11):** the snapshot is authoritative, with no resume state (section 5.3).
4. **Decided (2026-12-11):** the structural fields stay indices in v1, each documented by its rule. A field is
   converted to a physical quantity only when a consumer needs it.
5. **Decided (2026-12-11):** history fields.
   - `lastOrogenyMyr` is added to contract v1. It is a passive per-vertex record of when the material last had
     active mountain building (like `metamorphicGrade`, it does not affect the trajectory). It lets terrain tell
     young, sharp mountains from old, eroded ones. Implemented 2026-12-11 (Experimental, section 3.2).
   - `inheritedWeakness` is deferred (user, 2026-12-11). The breakup problem it was meant to fix turned out smaller
     than it looked (`TECTONICS.md`, step 2). It would be added only if it proves useful for higher-LOD terrain,
     as a minor contract version. `metamorphicGrade` plus `lastOrogenyMyr` already mark old belts and their age.
   - Anything richer waits for a consumer. Saved planets are frozen, so a planet saved before a field exists never
     has it, and consumers must tolerate a missing minor-version field.
6. **Decided (2026-12-11):** the save file is a container of numbered sections, each Deflate-compressed
   (`System.IO.Compression`, no new dependency). Section contents are still to be specified.
7. **Decided (2026-12-11):** the mechanical rule in section 5.1. Saved worlds are never regenerated, so
   `generationVersion` is provenance only.
8. **Decided (user, 2026-12-11): Surface results are recomputed on load, not saved.** Elevation, sea level, water
   depth, rock composition and temperatures are derived by the Surface system from the snapshot plus the
   environment settings, which the save stores. Accepted consequence: a saved planet can look different after the
   Surface code changes.
