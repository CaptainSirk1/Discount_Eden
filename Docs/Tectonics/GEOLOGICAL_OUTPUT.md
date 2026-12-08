# Geological Output Contract (DRAFT)

**Status: draft proposal, Open as a whole.** Nothing here is implemented as a contract yet (implementation is
Phase 1 step 4). Under CLAUDE.md this is a public data contract, so each Open item needs the user's approval before
it becomes Decided. The current access points (`Points`, `ExportMesh`, `ExtractFaultSamples`) are Experimental and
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

### 3.1 Core physical fields (Proposed: contract v1)

| Field | Type | Unit | Meaning | Interpolation |
|---|---|---|---|---|
| `position` | float3 | unit vector | vertex direction from planet centre | (mesh) |
| `crustThickness` | float | km | crust column thickness | linear |
| `felsicFraction` | float | 0..1 | differentiated (granitic) share of the crust column | linear |
| `crustAge` | float | Myr | time since this crust formed (rift, ridge or initial) | linear |
| `velocity` | float3 | rad/Myr, tangent | surface motion at the snapshot time; × radius in km gives km/Myr = mm/yr | linear, re-projected to tangent |

### 3.2 Structural and history fields (Proposed: contract v1, semantics to be reviewed)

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

Planned additions (not in the simulation yet):
- `inheritedWeakness`: the persistent suture field proposed for step 2, which marks old collision belts. A strong
  candidate, because terrain and resources need to know where old mountain belts and fault zones are, not only
  active ones.
- **Open:** whether to replace the indices with physically meaningful quantities, e.g. orogeny → crustal shortening
  or uplift in km, arc → added magmatic volume in km³/km². This would mean more educational value and fewer
  arbitrary rules, at some simulation cost. Proposed: keep indices in v1 and document the rules; revisit per field
  once a consumer needs it.

### 3.3 Derived values: not in the contract

These are recomputed from core fields, or are internal working values:
- `density`, `stiffness`: simulation internals that may change with tuning.
- `elevationKm` (`TMath.ElevationKm`): a rough isostatic estimate. **Proposed:** keep it out of the contract and
  ship the formula as a separate, versioned helper (`IsostaticBaseline(thickness, felsic, age)`). Elevation belongs
  to the terrain and sea-level systems, and fixing it in the contract would let tectonics "own" topography.
- `crowding`: always 1 in the mesh simulation; drop it.

## 4. Header (global values)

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

### 5.3 Saved worlds (Open, related to step 4)

Two ways a saved world can hold its geology:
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

1. Units at the boundary: the draft keeps km, Myr and rad/Myr, the simulation's native units, which are standard in
   geology and documented per field. CLAUDE.md prefers SI at boundaries (m, s), which would give awkward numbers
   (ages ~10¹⁶ s). **Proposed:** keep geological units, with the unit in each field's documentation (and in field
   names if the user prefers, e.g. `crustThicknessKm`).
2. Live tuning: a tuning log (proposed), a "tainted" flag, or locking settings (section 5.2).
3. Saved worlds: the snapshot is authoritative (proposed), or regenerate from the seed (section 5.3).
4. Indices vs physical quantities for the structural fields (section 3.2).
5. Whether history beyond a single snapshot is part of the contract. For example, "time of last orogeny" or
   "maximum orogeny ever" per vertex would let terrain tell young from eroded old mountains. **Proposed:** add
   `inheritedWeakness` (step 2) and one `lastOrogenyMyr` field; anything richer waits for a consumer.
6. File format for the saved snapshot (binary blob, chunked, compressed): decide in step 4.
7. Generation version rule (section 5.1): whether a mechanical hash-based bump is acceptable.
