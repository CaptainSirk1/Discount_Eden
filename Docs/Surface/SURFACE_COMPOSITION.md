# Planetary Composition and Realism View — Design Proposal (DRAFT)

Status labels follow CLAUDE.md: **Confirmed** (a requirement), **Decided**, **Experimental**, **Open**. Everything
architectural here is **Proposed** until the user approves it. The source brief is the user's "Planetary
Composition and Realism Shader" note (2026-12-07). Its requirements are listed in section 1. This document answers
the brief's first step ("inspect the existing tectonics data") and its closing request ("explain the proposed
approach, its computational implications, and how it will support downstream terrain generation").

## 1. Requirements from the brief (Confirmed)

- A new realistic view of the planet as it forms and cools, built **on top of** the tectonics sim. Existing
  debug views are preserved.
- Planetary/environment settings, separate from tectonics settings: water inventory, initial atmosphere
  composition and temperature (cooling over time, affecting sea level), global crustal composition, plus whatever
  else cooling and alteration need. Set before the run, and **still adjustable after it**.
- Planetary water inventory is distinct from regional moisture (a later climate system). No atmosphere shader or
  climate sim yet.
- Crustal composition as bulk percentages of major mineral groups, not percentages of visible surface. Chosen for
  geological and visual diversity, not completeness.
- Every surface point has a determinable composition, derived from global composition, mafic/felsic data, age and
  history, tectonic and volcanic activity, coherent noise, and alteration. Material keeps its identity as it moves
  and deforms. A separate system consumes tectonic data; the mechanical sim does not get substantially more complex.
  Global targets constrain the result but exact conservation is not required.
- Thermal emission separate from reflected colour. Mantle temperature does not drive visible glow. Rock-type
  differences are subtle at planetary scale. Not a heatmap.
- Sea level from liquid water volume and basin capacity, not a coverage percentage. Liquid fraction limited by
  temperature early on. Depth-dependent ocean colour. Water is a layer over geology, never a replacement for it.
- Topography conveyed by lighting (normals from elevation) without deforming the mesh. No self-shadowing.
- Composition is not shader-only: the shader visualises authoritative or deterministically reconstructible data
  that the LOD terrain will elaborate, with stable planet-relative coordinates. No permanent high-resolution maps.

## 2. What tectonics already provides (inventory, 2026-12-07)

Per vertex (`SphereMesh` state; vertices are **Lagrangian**: they move with the crust, `MeshTectonicJobs.cs` ~line 428):

| Have | Use for composition / realism |
|---|---|
| `thickness`, `volume`, `area` | crust type, elevation (`TMath.ElevationKm`: thickness + ocean-floor age) |
| `felsic` (km³, carried as a volume through split/collapse) | mafic ↔ felsic mix: the main composition axis |
| `age` (since formation) | exposure and weathering time; ocean-floor depth; glow of fresh crust |
| `arc`, `hotspot`, `orogeny`, `extension`, `shear`, `faultType/Activity`, `damage` | **recent** activity. These fields decay (~100 Myr), so they describe what is happening, not what the rock is |
| volume sources: `srcFloor` (new floor crust), magmatic return, `accrete` (relamination), erosion transfers | the events that create or move material, i.e. the hooks for provenance |
| global: `globalHeat`, `globalThermal`, convection cells | interior state. **Not** surface temperature: `globalThermal` is a strength knob (TECTONICS.md, cooling test) |

Missing:
- A **material coordinate**: where this crust "is" in its own frame, for noise that moves and deforms with it.
- **Provenance**: what kind of process made this rock. Today's activity fields decay, so a 1 Gyr-old arc terrane is
  indistinguishable from ordinary crust.
- Any surface temperature, water or atmosphere state.

The topology job carries every field through splits (lerp) and collapses (weighted merge) in one regular pattern
(`MeshTopologyJob.cs` ~496–504, ~584–658). Adding passive channels is therefore mechanical.

## 3. Proposed architecture

```
 Tectonics (existing assembly)                     Surface (new assembly, consumes tectonics only)
 ┌─────────────────────────────────┐               ┌──────────────────────────────────────────────┐
 │ mechanics (unchanged)           │  snapshot of  │ PlanetEnvironment settings (water, atmosphere,│
 │ + passive channels:             │  per-vertex   │   temperature, bulk composition)              │
 │   materialCoord (float3)        │ ────────────► │ Composition model  (pure, deterministic)      │
 │   provenance volumes (4 floats) │   fields      │ Surface state: temperature, sea level, liquid │
 │ never read by mechanics         │               │ Realism view: per-vertex attributes + shader  │
 └─────────────────────────────────┘               └──────────────────────────────────────────────┘
```

**Coupling is one-way (Proposed).** Environment and composition read tectonics; nothing feeds back. This is
what makes the brief's "adjustable after the run" cheap: changing water, atmosphere or composition settings only
re-evaluates derived data, without re-running tectonics. Physical simplification to document: on Earth, water
weakens the lithosphere and helps subduction, and sediments load margins. Neither effect is modelled.

### 3.1 Additions inside tectonics (small; needs approval: tectonic state and the output contract change)

- `materialCoord` (float3, unit vector): set to the vertex position when crust forms (initial crust, new ocean
  floor). Carried like other fields: lerp + renormalise on split, weighted merge on collapse. Fresh ocean floor gets
  its formation position, so new crust gets new, never-reused noise.
- `provenance` (4 volume channels, km³, carried exactly like `felsic`):
  1. **primary mafic**: ridge / floor crust and initial crust (`srcFloor`, initial fill)
  2. **arc magmatic**: magmatic return in arc settings (andesite → granodiorite)
  3. **plume / large igneous province**: magmatic return under hotspots (flood basalt)
  4. **reworked**: material moved by collision thickening or erosion transfer (metamorphic / sedimentary precursor)
- These are **passive**: no mechanical job reads them. Acceptance test: with the channels on, all `StateHash`
  values are bit-identical to a run without them (the same regression used for the convection lifecycle).
- Cost: ~28 bytes per vertex (~0.6 MB at 20k with capacity), one extra copy in topology. The expected step-time
  increase is a few % at most, to be measured.
- Contract: both become proposed fields in `GEOLOGICAL_OUTPUT.md` §3.2 (history fields).

### 3.2 Surface assembly (new: `DiscountEden.Surface`, namespace `PlanetGen.Surface`)

- **`PlanetEnvironment`** component next to `PlanetTectonicsMesh` (settings in section 4). Separate from tectonics
  settings, as the brief asks.
- **Composition model**: a pure function
  `Composition(provenance, felsicFrac, age, activity fields, materialCoord, bulk settings, environment state)
  → mineral-group weights + derived rock class`.
  Implemented once in Burst C#. It is **authoritative**: computed per tectonic vertex on the CPU and passed to the
  GPU as vertex attributes.
- **Surface state** (per preview update): surface temperature, liquid water fraction, sea level (section 6).
- **Realism view**: a new `MeshDebugView` entry ("Natural") with its own material and shader. Existing views and
  `TectonicPreview.shader` stay untouched.

### 3.3 What lives in the shader

Only cosmetic sub-vertex detail and lighting. Colour blending between neighbouring compositions, noise detail
indexed by `materialCoord`, blackbody emission, ocean depth colour, normal-based lighting. The shader never
decides composition. This is how "red from orbit" stays explainable at ground level: the LOD terrain reads the same
per-vertex composition (interpolated) and adds detail with **the same noise definition** in C#.

## 4. Settings (Proposed)

### 4.1 Bulk crust composition (percent, sums to 100)

Defaults are close to Earth's average crust (Ronov & Yaroshevsky, approximate):

| Group | Earth ≈ | Visual role |
|---|---|---|
| Plagioclase feldspar | 39% | grey/white; dominant in basalt and andesite |
| Alkali (K) feldspar | 12% | pink-salmon granites |
| Quartz | 12% | pale, bright; sandstones, chert |
| Pyroxene + amphibole | 16% | dark green-black; basalt, gabbro |
| Olivine | ~2% (crust) | olive green; ultramafic, komatiite (common on a young hot planet) |
| Micas | 5% | sparkle and dark flecks; schists |
| Fe–Ti oxides | ~3% | **the iron budget**: black when fresh, the red/ochre source when oxidised |
| Sulfides & minor ores | <1% | gossans (rusty-yellow caps), the future resource hooks |

**Primary vs secondary minerals (Proposed, important).** Carbonates, clays, iron oxides (hematite, goethite) and
evaporites (halite, gypsum) are **not** sliders. They form at the surface from primary minerals plus water and
atmosphere over time. On a fresh planet there is no limestone. Limestone needs CO₂, liquid water and time. Red
deserts need iron plus oxygen. Letting these emerge keeps cause and effect, which fits a terraforming game: change
the atmosphere and the weathering products change. The sliders set the primary inventory; the environment decides
what it turns into.

How the bulk mix maps onto the sim's mafic/felsic axis: the groups are partitioned into a mafic end-member (olivine,
pyroxene, Fe–Ti oxides, calcic plagioclase) and a felsic end-member (quartz, K-feldspar, micas, sodic plagioclase).
The sim's `felsic` fraction mixes the two. A global normalisation then nudges the end-members so the area-weighted
surface average approaches the bulk target, without exact conservation (allowed by the brief).

### 4.2 Environment

| Setting | Unit (internal) | Note |
|---|---|---|
| Water inventory | km³ liquid equivalent; UI in "Earth oceans" (1 = 1.335e9 km³) | total, any phase |
| Surface pressure | bar | sets the boiling point, so how much water can be liquid |
| Atmosphere composition | mole fractions: N₂, CO₂, H₂O, O₂, CH₄, SO₂ | O₂ → oxidation (reds); CO₂ → carbonate weathering; SO₂ → sulfate/acid alteration |
| Initial surface temperature | K | e.g. 1800 K (molten surface) |
| Equilibrium surface temperature | K | where cooling ends (stand-in for star, albedo, greenhouse until a climate sim exists) |
| Surface cooling timescale | Myr | see Open question 3 |

All of these stay editable after the run. Changes re-evaluate surface state only.

## 5. Temperature and thermal emission (Proposed)

- Surface temperature = global term (initial → equilibrium, exponential in time) + local terms that fade with
  age: fresh crust at ridges and rifts, plus arc and hotspot activity (`arc`, `hotspot` above a threshold = lava).
  Mantle temperature and convection cells do not enter, as the brief requires.
- Emission is a blackbody colour (Planck → RGB, a precomputed ramp) times an emissivity, added on top of reflected
  light. Visible glow starts around 800 K (Draper point). Molten basalt is ~1400 K, an orange-white glow.
- Reflected colour is darkened and smoothed while the surface is molten (glassy and featureless). Composition
  colour appears as it solidifies.

## 6. Water and sea level (Proposed)

- Liquid volume = inventory × liquid fraction(T, pressure). Below the boiling point at that pressure everything
  is liquid; above the critical point (647 K) none is. Smooth between. The rest is vapour; it is counted for the
  later atmosphere sphere but not rendered now.
- Sea level by bisection: find `SL` with Σ area × max(0, SL − elevation) = liquid volume. About 30 iterations over
  20k vertices is ~1 ms in Burst, run once per preview update. Basins below sea level that are not connected to
  the ocean are also flooded in this version. Separating them needs a flood fill; it belongs with climate (endorheic
  basins).
- Simplifications to document: no water-load isostasy (real basins deepen ~30% under water), and elevation is the
  sim's rough isostatic estimate (`TMath.ElevationKm`), so absolute depths are approximate.
- Colour: depth-based absorption (shallow turquoise over light floors, deep navy) over the unchanged geology.
  Composition under water stays queryable, as the brief requires.

## 7. Elevation lighting (Proposed)

- Per-vertex normals of an **exaggerated** elevation surface, computed in a Burst job (area-weighted face normals)
  and passed as vertex normals. The mesh positions stay on the sphere. Relief of ~5 km on a 6371 km radius is
  invisible unexaggerated, so the exaggeration is a view setting (default ~20–40×, to be tuned).
- Doing it per pixel from interpolated elevation (screen-space derivatives) would give faceted, flat-shaded
  triangles at 20k, so per-vertex normals plus noise detail normals in the shader are proposed instead.
- Sun direction: a scene light or a view setting, so the lighting moves as it changes. No self-shadowing.

## 8. Computational implications

| Item | When | Estimated cost |
|---|---|---|
| Passive channels in tectonics | every step | a few % of step time (to be measured); 0.6 MB |
| Composition + surface state + normals (Burst) | per preview update (already once per batch) | ~1–3 ms at 20k |
| Sea-level bisection | per preview update | ~1 ms |
| Realism shader (few noise octaves, blackbody ramp, ocean colour) | per pixel | small on any desktop GPU |
| Changing environment settings after the run | on edit | one re-evaluation, no re-simulation |

None of this scales beyond the tectonic mesh, and nothing high-resolution is stored. Generation-time costs (the
broad-strokes ridge and river pass) come later with climate.

## 9. How it supports downstream terrain (LOD)

- Stored per tectonic vertex, part of the world data: `materialCoord`, provenance, and the existing fields.
  Composition itself is **derived** (reconstructible from those plus settings), so it is cached, not stored.
- A terrain chunk at any LOD interpolates the parent vertices' data and adds detail at smaller scales with the
  same noise definition, indexed by the interpolated `materialCoord`. Parent composition bounds the child's, so
  the colour seen from orbit stays explained on the ground.
- Noise definition: integer-hash value or simplex noise implemented identically in HLSL and C#. The CPU is
  authoritative. GPU/CPU float differences only affect cosmetic detail. Seed derivation stays **Open** (CLAUDE.md).
- Precision: `materialCoord` as a float unit vector resolves ~0.5 m at Earth radius. That is enough for the
  orbital and regional layers; ground-level detail will need the (Open) local-frame precision architecture.

## 10. Proposed order (a variant of the brief's)

1. ✅ Inventory (this document).
2. Passive tectonic channels (`materialCoord`, provenance) + bit-identical regression.
3. `PlanetEnvironment` settings + Surface assembly skeleton + empty "Natural" view.
4. Composition model + composition-based colour (per vertex, no noise yet).
5. **Water and sea level.** Moved earlier than in the brief: it is cheap and the biggest visual change, and it
   makes everything else easier to judge.
6. **Elevation lighting.** Also moved earlier, for the same reason.
7. Surface temperature + thermal emission.
8. Weathering and alteration (secondary minerals from atmosphere, water and time).
9. Sub-vertex noise detail indexed by `materialCoord`.

Each step: compiles, runs in Unity, existing views unchanged; steps that touch tectonics also get the determinism
and bit-identical regression checks.

## 11. Open questions

1. **One-way coupling** (environment never feeds tectonics): approve?
2. **Primary-only sliders**, with secondary minerals emerging from the environment: approve, or do you want direct
   sliders for carbonates and the like too?
3. **Cooling timeline.** Realistically the surface solidifies within ~1–10 Myr and oceans can exist by
   ~100–200 Myr. The glowing phase would then be the first ~1–5% of a 4000 Myr run, a few seconds of playback.
   Keep it realistic, or stretch it for the formation animation (e.g. a display-time remap, keeping the physics)?
4. **Tectonics additions** (`materialCoord`, provenance) change tectonic state and the draft output contract:
   approve?
5. **New assembly / component** (`DiscountEden.Surface`, `PlanetEnvironment`): approve the boundary?
6. Units in the UI: water in "Earth oceans", temperatures in K (or °C)?
