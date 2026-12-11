# Planetary Composition and Realism View — Design Proposal (DRAFT)

Status labels follow CLAUDE.md: **Confirmed** (a requirement), **Decided**, **Experimental**, **Open**. The
architecture below was **approved** by the user on 2026-12-07 (section 11). Details marked Proposed may still
change during implementation. The source brief is the user's "Planetary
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

### 3.1 Additions inside tectonics (Experimental: implemented 2026-12-07)

Implemented in `SphereMeshState` as `matCoord`, `prov`, `metaGrade` and exported through `PlanetPoint` as
`materialCoord`, `provenance`, `metamorphicGrade`. All three are **passive**: no mechanical job reads them, and
they are not in `StateHash`.

- `matCoord` (float3, unit vector): the vertex position when its crust formed (initial crust, rift and ridge
  splits). Splits interpolate it (normalised lerp); a split across a crust boundary copies the source side's; merges
  keep the receiver's. Floor fill does not move it.
- `prov` (float4 **fractions** of the column, summing to 1; fractions rather than volumes so sinks need no
  bookkeeping):
  - x **primary**: initial crust, floor fill (`MeshIntegrateJob`), rift crust (topology split).
  - y **arc magmatic**: magmatic return deposited on overriding margins (`MeshBudgetJob`).
  - z **sedimentary / accreted**: net erosion deposition (`MeshErosionJob`) and relaminated slab material
    (`MeshBudgetJob`).
  - w **plume**: reserved. The model has no plume magmatism (all magmatic return goes to arcs; `hotspot` is
    display-only), so it is always 0.
  - Mixing: sinks and delamination remove the mix unchanged; additions mix by volume; splits take the
    volume-weighted mix of their donors; merges lerp by received volume.
- `metaGrade` (float): metamorphic grade = peak `orogeny` the material has experienced. It never decays, is diluted
  by new material, and lerps on merges. It is in orogeny-index units (p50 0.003, p90 0.019, max 0.07 at 2000 Myr on
  seed 5234532), so consumers normalise it.
- The design changed from the proposal in two ways. "Reworked by collision" became the `metaGrade` scalar, because
  collision thickens crust without adding material. And provenance became fractions instead of volumes.

**Verification (2026-12-07):**
- Compiles (Burst) with no errors.
- **Bit-identical:** seeds 1–2, 5k, 1000 Myr, sweep reference settings: all 44 sample state hashes equal the run
  before the change (`TectonicsRuns/*_regression_provenance_before` / `_after`). Validator ok; |relResidual| ≤ 3.1e-8.
- Sanity (`TectonicsRuns/20261207_provenance_check_seed5234532/`, scene settings, 20k): fractions sum to 1 within
  3e-6, coordinates unit length within 2e-7, no NaN at 100 / 500 / 1000 / 2000 Myr. Crust drifts a mean of 37°
  (max 117°) from where it formed by 1000 Myr.
- Step time (5k, one run per seed, so noisy): 36.1 / 38.6 s before, 37.6 / 38.9 s after, i.e. +1–4%.

**Finding for the composition model:** on continents (elevation > −1.5 km) the sedimentary share of the column
grows from 2% at 100 Myr to 31% at 1000 Myr and 50% at 2000 Myr. Erosion in this model is a lateral diffusion of
crust thicker than 35 km, which partly stands for lower-crust flow, so every net receiver counts as "deposition".
On Earth sedimentary rock is only ~8% of crustal **volume** but covers ~70% of the continental **surface** as a thin
veneer. So the composition model should read `prov.z` as a surface-cover indicator, not a volume share. Tectonics is
not changed for this.

Contract: the three fields are added to `GEOLOGICAL_OUTPUT.md` §3.2 as proposed history fields.

### 3.2 Surface assembly (`DiscountEden.Surface`, namespace `PlanetGen.Surface`; skeleton implemented 2026-12-07)

**Boundary (Experimental contract, implemented):** `DiscountEden.Surface` references `DiscountEden.Tectonics`, never
the reverse. Tectonics exposes three things on `PlanetTectonicsMesh`, and nothing else:
- `event PreviewUploaded`: raised on the main thread after each preview refresh (every played batch, and after
  anything marks the preview dirty). No tectonic jobs are in flight inside the handler.
- `TryGetSurfaceView(out TectonicSurfaceView)`: a read-only view of the per-vertex arrays (positions, triangles,
  thickness, volume, felsic, age, activity fields, `matCoord`, `prov`, `metaGrade`) plus time, radii and
  `TectonicParams`. Valid only inside the handler; consumers complete their jobs before returning.
- `hidePreviewRenderer` (runtime flag): the debug preview is still computed, so the flat map keeps working, but not
  drawn.

Files: `Scripts/Surface/` (`DiscountEden.Surface.asmdef`, `SurfaceSettings.cs`, `PlanetEnvironment.cs`,
`SurfaceViewJobs.cs`, `SurfaceComposition.cs`, `SurfaceThermal.cs`, `SurfaceWater.cs`, `ClimateHistory.cs`,
`SurfaceWeathering.cs`, `SurfaceDetail.cs`; `Editor/` holds the `DiscountEden.Surface.Editor`
assembly with `PlanetEnvironmentEditor`, which shows the derived climate values and composition diagnostics), `Shaders/Surface/SurfaceNatural.shader` with `SurfaceDetail.hlsl`, and `Scripts/Tectonics/TectonicSurfaceView.cs`.

- **`PlanetEnvironment`** component next to `PlanetTectonicsMesh` (settings in section 4). Separate from tectonics
  settings, as the brief asks. `[ExecuteAlways]`; `OnValidate` marks the preview dirty, so every setting
  re-evaluates without re-simulating.
- **Natural view (changed from the proposal):** a `showNaturalView` toggle on `PlanetEnvironment`, not a
  `MeshDebugView` entry, so tectonics never refers to the Surface system. The view is its own hidden child mesh
  (`Surface Natural View`) drawn with `PlanetGen/SurfaceNatural`. The sun is the `sun` field, else the scene's
  Lighting sun, else the first directional light. The flat map still shows the debug view (Open: a natural map).
- Lighting: Lambert from the sun plus a small ambient term (step 3). Colour comes from the composition model (step 4).
- **Composition model** (Experimental, implemented 2026-12-07 in `SurfaceComposition.cs`): a pure function of
  the tectonic fields and the settings. Burst C#, **authoritative**, computed per tectonic vertex on the CPU; the GPU
  only receives the resulting colour. See section 3.4.
- **Surface state** (per preview update): surface temperature, liquid water fraction, sea level (section 6).
- **Realism view**: a new `MeshDebugView` entry ("Natural") with its own material and shader. Existing views and
  `TectonicPreview.shader` stay untouched.

### 3.4 Composition model (Experimental, step 4)

Three Burst passes per preview update, all in `SurfaceComposition.cs`, scheduled by `PlanetEnvironment`:
1. `CompositionColumnJob` (parallel): unscaled **column** (bulk) and **surface** composition per vertex, with
   volume as the weight.
2. `CompositionConstraintJob` (single-threaded, so the summation order is fixed and the result deterministic): per
   mineral-group scale factors that bring the volume-weighted planet mean of the column to the slider targets.
   Three multiplicative iterations (renormalising each vertex couples the groups). Factors are clamped to
   [0.05, 20]. Not exact conservation (allowed by the brief).
3. `CompositionColourJob` (parallel): scaled surface minerals per vertex (`minA`/`minB`, kept for later steps) and
   the view colour.

**Rock end-members** (approximate modal %, fresh rock; plag / K-feldspar / quartz / pyx+amph / olivine / micas /
Fe–Ti oxides / sulfides):

| Rock | Composition | Used for |
|---|---|---|
| Ultramafic | 5 / 0 / 0 / 30 / 58 / 0 / 6 / 1 | early primary crust (komatiite) |
| Basalt | 50 / 2 / 1 / 38 / 4 / 0 / 4.5 / 0.5 | primary (oceanic) crust |
| Andesite | 55 / 6 / 8 / 22 / 0 / 5 / 3.5 / 0.5 | arc material (`prov.y`) |
| Granite | 28 / 32 / 30 / 3 / 0 / 6 / 1 / 0 | felsic fraction |
| Sediment | 20 / 15 / 50 / 5 / 0 / 8 / 2 / 0 | arkosic sandstone (`prov.z`) |

**Mixing rules:**
- `bedrock = lerp(lerp(lerp(basalt, ultramafic, early), andesite, arcShare), granite, felsicFrac)`.
  - `early = 0.5 · exp(−formationTime / 300 Myr)`: a hot young mantle melts deeper.
  - `arcShare = prov.y / (prov.x + prov.y + prov.w)`.
- `column = lerp(bedrock, sediment, prov.z)`. This is the bulk, and the only input to the global constraint.
- `surface = lerp(bedrock, sediment, saturate(1.5 · prov.z))`. `prov.z` is read as a surface-cover indicator (section
  3.1 finding). The gain 1.5 maps the ~50% sedimentary share of mature continents to ~75% cover, close to Earth's ~70%.
- Metamorphism is treated as isochemical: `metaGrade` does not change the minerals, only the rock class (normalised by
  0.03, ≈ p95 at 2000 Myr). Later steps use it for texture.

**Colour:**
- Mineral reflectances (approximate hand-sample colours) are mixed in **log space** (a geometric mean), so dark
  minerals dominate as in real rock.
- Unscaled end-members, linear RGB:
  - basalt 0.11 / 0.11 / 0.09;
  - granite 0.49 / 0.38 / 0.33;
  - sediment 0.42 / 0.37 / 0.33;
  - ultramafic 0.06 / 0.08 / 0.03.
- `rockContrast` (view only) pivots the log reflectance around 0.2: 1 is physical, 0 is uniform grey.
- `viewMode = RockType` shows a false colour of the rock classes so the model can be checked by eye:
  - ultramafic olive, mafic blue-grey, intermediate violet, felsic pink, sediment yellow;
  - metamorphic grade tints toward red.

**Verified (2026-12-07):**
- Compiles with no errors or warnings.
- Runs on the scene planet: seed 5234532, 20k vertices (vCap 40k), generated to 1000 Myr.
- The achieved bulk matches the targets to 0.1 percentage point after three iterations:
  - unscaled: plag 32.2, K-feldspar 6.2, quartz 14.6, pyx 25.9, olivine 14.1, micas 2.5, oxides 4.0, sulfides 0.46;
  - target: Earth-like defaults 43 / 13 / 13 / 18 / 3 / 6 / 3.5 / 0.5.
- Raising quartz from 13 to 30 moves the achieved bulk to the new normalised target (25.5 vs 25.6).
- Both view modes render.
- Cost: 3.3 ms per preview update at 20k, for all surface jobs plus mesh upload (was 2.4 ms in step 3).

**Known limitation (Open):** the constraint scales minerals globally, not rock classes.
- At 1000 Myr the model implies ~14% olivine, mostly from early ultramafic crust, against a 3% target.
- The constraint therefore cuts olivine ×~0.2 and pyroxene ×~0.7 everywhere. Basalt comes out lighter than its
  end-member, and komatiite loses its olive tint.
- Alternative: fit the rock-class weights (earliness amplitude, cover gain) to the target first, then scale minerals
  for the remainder. To decide when the view is judged with water and lighting.

### 3.3 What lives in the shader

Only cosmetic sub-vertex detail and lighting. Colour blending between neighbouring compositions, noise detail
indexed by `materialCoord`, blackbody emission, ocean depth colour, normal-based lighting. The shader never
decides composition. This is how "red from orbit" stays explainable at ground level: the LOD terrain reads the same
per-vertex composition (interpolated) and adds detail with **the same noise definition** in C#.

## 4. Settings (Proposed)

### 4.1 Bulk crust composition (percent, sums to 100)

Defaults are close to Earth's average crust (Ronov & Yaroshevsky, approximate). The implemented default
(`CrustComposition.EarthLike`) is 43 / 13 / 13 / 18 / 3 / 6 / 3.5 / 0.5, in table order, summing to 100.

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
| Atmosphere preset | Early Earth / Modern Earth / Venus-like / Mars-like / Custom | fills the dry composition and pressure; editing either turns it into Custom (implemented) |
| Surface pressure | bar, **dry** atmosphere | water vapour comes on top (derived, section 5.1); broadens greenhouse absorption |
| Atmosphere composition | dry mole fractions: N₂, CO₂, O₂, CH₄, SO₂ (H₂O derived) | O₂ → oxidation (reds); CO₂ → carbonate weathering; SO₂ → sulfate/acid alteration |
| Star flux | Earth = 1 (1361 W/m²) | implemented; the young Sun was ~0.75 |
| Planet albedo | Bond albedo, 0–0.95 | implemented; stand-in until clouds and ice exist (default 0.3) |
| Initial surface temperature | °C in UI, K internally | e.g. 1500 °C (molten surface) |
| Equilibrium surface temperature | °C in UI, K internally | **derived** from star, albedo and greenhouse (section 5.1); optional manual override |
| Surface cooling timescale | Myr | at the Early Earth greenhouse; default 100 Myr, so the surface is cooled by ~500 Myr (section 11.3). Scaled by the atmosphere (section 5.1) |

All of these stay editable after the run. Changes re-evaluate surface state only.

## 5. Temperature and thermal emission (Experimental, implemented 2026-12-07)

Files: `SurfaceThermal.cs` (`SurfaceThermalJob`), climate in `SurfaceSettings.cs` (`SimpleClimate`), shader
`SurfaceNatural.shader`.

- **Surface temperature:** exponential approach from the initial to the equilibrium temperature (section 5.1), on two
  timescales (added 2026-12-07 at the user's request):
  - **Highlands** cool on the base timescale. They solidify first, as rafts of flotation crust.
  - **Future ocean basins** cool `basinCoolingFactor` times slower (default 1.8), so they stay molten longest, fade
    through red to black, and then fill with water.
  - The basins are the area below the sea level that the whole water inventory would reach, with a 0.6 km ramp at
    the edge. Exactly the regions that later hold the oceans glow longest.
  - Steam vs liquid (section 5.1) uses the basin temperature, since water collects there.
  - Local offset (2026-12-08): crust standing high relative to the planet's elevation spread cools slightly
    faster: T = T_eq + (T − T_eq)(1 − 0.04 z), z = (elevation − mean) / sd clamped to ±2.5 (mean and sd from
    `SeaLevelJob`). So the chilled skin forms over the proto-continents first, even on the nearly flat early
    surface (section 7.1).
  - Realism: flotation crust solidifying first is real (the Moon's highlands). Basins staying molten for hundreds
    of Myr is not: a real magma ocean solidifies within ~1–100 Myr. It fits the compressed timeline (section 11.3).
  - A crust-thickness rule was tried first and rejected. At 25 Myr all crust is mid-thickness (crust fraction
    0.2–0.6), so it gave no contrast.
- **Local lava:** an exposed-lava area fraction at 1450 K (~1180 °C, erupting basalt) on top of the global
  temperature.
  - Fresh crust: 5% at age 0, e-folding over 1 Myr (rifts and ridges).
  - Arc activity: up to 2%, at `arc` ≥ 0.05 (≈ p99).
  - Plumes are **not** included: tectonics only exposes `hotspot` as accumulated exposure, which never decays, not
    current plume activity. Adding current plume activity would extend the boundary contract (**Open**).
  - Mantle temperature and convection cells do not enter, as the brief requires.
- **Per-vertex output (authoritative, recomputed every redraw):**
  - temperature in K, the power-weighted mean of lava and surface;
  - emission RGB;
  - molten fraction, ramping from the solidus at 1100 °C to the liquidus at 1300 °C.
- **Emission:** Planck spectral radiance at 610 / 550 / 465 nm, in units of the radiance of a white Lambertian
  surface lit by the star at the same wavelength. 1 means "as bright as sunlit white rock". The exposure follows the
  star flux, like an adapting eye. Physical values with a sunlit reference:

  | Surface | R | G | B | Appearance |
  |---|---|---|---|---|
  | 1500 °C | 4.5 | 1.7 | 0.26 | outshines daylight, orange |
  | 1300 °C | 0.83 | 0.26 | 0.03 | bright orange-red |
  | 1027 °C | 0.036 | 0.008 | 0 | dull red; mostly night side |
  | 827 °C | 0.001 | | | night side only |
  | below ~550 °C | | | | invisible |

- **Shader:**
  - Adds emission × `emissionExposure` to the reflected light, so the glow also shows on the night side.
  - `emissionExposure` is view only. 1 is physical; the default is 15, like a long camera exposure, so the cooling
    basins stay visible. At 1 the glow is gone by ~600 °C. Early magma is soft-clipped and stays orange either way.
  - Soft-clips by the brightest channel (hue-preserving), so overexposed magma stays orange instead of turning
    yellow-white. Per-channel clipping gave a cream-yellow planet at 1500 °C.
- **Reflected colour:** darkened toward basaltic glass (linear ~0.035) by the molten fraction. Composition colour
  appears as the surface solidifies.

**Visible sequence** (Early Earth preset, star 1, defaults incl. basin factor 1.8 and exposure 15; seed 5234532, 20k):

| Time | Highlands | Basins | Look |
|---|---|---|---|
| 0–25 Myr | 1500 → 1180 °C | 1500 → 1310 °C | uniform orange. There are no highlands yet: the early topography is so flat that the full inventory would cover everything (full-ocean level +0.79 km at 25 Myr). |
| ~60–125 Myr | 930 → 520 °C | 1150 → 790 °C | dark continental rafts in red basins as the continents emerge (highlands: 2% of the area at 60 Myr, 11% at 100 Myr). Rendered at 100 Myr. |
| ~130–270 Myr | | 780 → 370 °C | black basins, steam atmosphere (257 bar) |
| 270–500 Myr | | 370 → 136 °C | oceans fill gradually: 17% of the water liquid at 270 Myr, 55% at 300, 84% at 350, 97% at 450, 99% at 500 |

The magma surface is uniform per vertex; the chilled skin with glowing cracks needs the sub-vertex noise of step 10.

At exposure 15 the arc and fresh-crust lava (up to 2–5% of a vertex at 1450 K) also stays visible later, as glowing
volcanic arcs along continental margins (485 vertices at 320 Myr). Lower `emissionExposure` to tone it down.
Cost with two cooling curves: 7.2 ms median per redraw (9 redraws, 320 Myr; it was 6.9 ms).

Cost: 3.4 ms median per redraw at 20k (9 redraws, t = 60 Myr; composition + thermal + mesh upload). This was
3.3 ms before the thermal pass (one sample).

### 5.1 Climate stand-in (Experimental, implemented 2026-12-07; water vapour added with step 7)

A zero-dimensional model, so star, albedo, atmosphere and water have visible cause and effect until a climate
system exists (`SimpleClimate` in `SurfaceSettings.cs`):

- Radiative equilibrium without greenhouse: `T_eff = (S · 1361 · (1 − A) / 4σ)^¼`.
- Grey-atmosphere greenhouse: `T_surf = T_eff · (1 + ¾τ)^¼`.
- Optical depth: `τ = 3.44 p_CO₂^0.335 P^0.495 + min(1.5, 0.55 (p_H₂O P / 0.0102)^0.3) + 18.6 √(p_CH₄ P)`.
  - p is the partial pressure and P the total pressure (dry + vapour), in bar. The P terms stand in for pressure
    broadening.
  - This is a gameplay calibration, not radiative transfer.
  - Checks, each with the real planet's own flux and albedo: Earth 287 K (real 288), Venus 733 K (real 737, dry),
    Mars 212 K (real 210).
- **Water vapour is derived, not a setting** (changed in step 7; the composition's H₂O field is hidden and unused):
  - `p_H₂O = min(all water as vapour, RH · p_sat(T))`.
  - All water as vapour is the weight of the inventory per area: 257 bar for one Earth ocean at Earth radius.
    Gravity assumes Earth's mean density.
  - `p_sat`: Magnus formula up to 100 °C, then Clausius–Clapeyron anchored at 100 °C and at the critical point
    (374 °C, 220.6 bar).
  - RH is 0.6 below 27 °C, rising to 1 at 100 °C. Above the critical point all water is vapour.
  - So every planet starts as a steam world while its surface is hot, and the steam condenses into oceans as it
    cools. This replaces the removed Steam preset.
- **Runaway greenhouse:** above ~282 W/m² absorbed (Simpson–Nakajima limit) no water can condense at all.
  - Below the limit the water-vapour term is capped at τ = 1.5. Moist atmospheres cannot radiate less than the
    limit, so they cannot hold a steam climate.
  - Without the cap the grey model ran away to a 453 °C steam world for Early Earth at today's flux, which is an
    artefact of the grey approximation.
- **Equilibrium:** iterated up from the dry greenhouse. The iteration is monotone, so it finds the cool branch when
  one exists.
- **Cooling path:** relaxation toward the equilibrium temperature, integrated in the climate history (section 5.2)
  because the equilibrium changes as CO₂ is drawn down. The cooling timescale is the setting
  × (greenhouse factor at equilibrium / that of the default planet).
  - The physical dependence is about the 4th power. The linear form keeps the user's ~500 Myr timeline
    (section 11.3).
  - The steam blanket is not used to slow the early cooling.

Preset results (dry atmospheres; star 1, albedo 0.3, one Earth ocean, Earth radius):

| Preset | Dry P (bar) | Equilibrium | Water at equilibrium | Cooling τ |
|---|---|---|---|---|
| Early Earth (default: 1% CO₂, 0.01% CH₄) | 1 | 46 °C | liquid | 100 Myr |
| Modern Earth | 1 | 14 °C | liquid | 90 Myr |
| Venus-like | 92 | 699 °C | all steam (349 bar total) | 305 Myr |
| Mars-like | 0.006 | −13 °C | ice | 82 Myr |

Other values:
- Early Earth with a faint young Sun (star 0.75): 11 °C.
- Early Earth at star 1.15: 95 °C.
- Early Earth at star 1.3: runaway, about 500 °C, all steam.

Equilibria in the table are for the initial atmosphere. With the carbon cycle on (section 5.2) Early Earth's CO₂ is
drawn down after the oceans form and its equilibrium falls to ~19 °C by 1000 Myr.

Early Earth cooling path (seed-independent; condensation follows the basins, section 5; measured before the carbon
cycle, which changes it little before the oceans form at ~270 Myr):

| Time | Highlands | Basins | Water |
|---|---|---|---|
| 0 Myr | 1500 °C | 1500 °C | all steam (257 bar) |
| 250 Myr | 165 °C | 409 °C | all steam |
| 270 Myr | 144 °C | 370 °C | 17% liquid |
| 300 Myr | 118 °C | 321 °C | 55% liquid |
| 400 Myr | 73 °C | 204 °C | 94% liquid |
| 500 Myr | 56 °C | 136 °C | 99% liquid |

Known limitations:
- CO₂ drawdown needs liquid water (section 5.2), so a thick-CO₂ planet (tested: 10 bar CO₂) never cools enough for
  oceans and stays a steam world. Real planets would partly condense and weather; this is a limitation.
- Not modelled: clouds, hazes (methane haze cools, so there is no hazy-reducing preset), sulfate aerosols,
  ice-albedo feedback, latitude (one global temperature: a planet is all liquid or all ice).
- SO₂ is not a greenhouse term (in reality it is minor, and its aerosols cool).

The fixed equilibrium temperature is available through `overrideEquilibrium`.

### 5.2 Climate history and carbon cycle (Experimental, implemented 2026-12-07, step 9)

File: `ClimateHistory.cs` (`ClimateHistoryJob`), cached by `PlanetEnvironment.ClimateAt`.

- **Why a history:** with CO₂ drawdown the equilibrium changes with time, so temperatures cannot be closed-form.
  The job integrates from formation in fixed 2 Myr steps and stores, per step:
  - a = (highland K, basin K, p_CO₂ bar, cumulative weathering H);
  - b = (buried carbonate bar, liquid share, frozen, equilibrium K).
- It depends only on the settings, not on the tectonic state, so it is computed once per settings change
  (~3–8 ms) and sampled by linear interpolation. It covers max(t, `totalTimeMyr`, 100 Myr). Single-threaded:
  deterministic.
- **Per step:**
  1. equilibrium from the current CO₂ (section 5.1; other dry gases keep their partial pressures);
  2. highlands and basins relax toward it (basins `basinCoolingFactor` slower);
  3. steam vs liquid from the basin temperature;
  4. silicate weathering rate `r = clamp(exp(0.07 (T_highland − 288 K)), 0.01, 5)`, about a doubling per 10 K,
     only with open liquid water (> 5% liquid, not frozen);
  5. cumulative weathering `H += r · dt / weatheringTimescale` (default 150 Myr);
  6. carbon cycle (10 sub-steps): `dp_CO₂/dt = outgassing − κ r √p_CO₂`, κ = 0.002 /Myr/√bar. Outgassing is
     constant, calibrated so 0.0004 bar at 288 K is a steady state, × `outgassingRelative`. The drawdown is buried
     as carbonate (bar equivalent).
- **The cap on r** (5, reached at ~311 K): without it the hot transient right after the oceans form (highlands still
  ~150 °C) drew CO₂ down to ~1e-5 bar and weathered every surface completely within ~30 Myr.
- **Settings:** `carbonCycle` (off = static CO₂, as before step 9), `outgassingRelative`, `weatheringTimescaleMyr`.

Results (star 1, one ocean):

| Preset | 300 Myr | 350 Myr | 500 Myr | 1000 Myr | 4000 Myr |
|---|---|---|---|---|---|
| Early Earth (1% CO₂) | CO₂ 0.0016 bar, 47% liquid | CO₂ 1.6e-5 (dip) | CO₂ 7.4e-5, highlands 27 °C | CO₂ 0.00022, 19 °C | 0.17 bar buried |
| Modern Earth | | | | CO₂ 0.00044, 14 °C (steady) | 0.16 bar buried |

Venus-like and Mars-like are unchanged (no liquid water, no weathering).

Known limitations:
- **CO₂ dip after the oceans form:** the still-hot highlands weather at the capped rate and pull CO₂ to ~1.6e-5 bar
  for a few tens of Myr before outgassing restores it. The real thermostat is slower because weathering also needs
  exposed fresh rock and runoff.
- Thick-CO₂ planets never reach oceans, so they never draw down (section 5.1).
- O₂ is static (no life, no photosynthesis); SO₂ is static (no volcanic flux or rain-out).
- One global rate: no latitude, runoff or regional moisture.

### 5.3 Weathering and alteration (Experimental, implemented 2026-12-07, step 9)

File: `SurfaceWeathering.cs`, applied per vertex in `CompositionColourJob`. Secondary minerals are not settings
(decision 11.2); they follow from the primary surface minerals, the atmosphere and time.

- **Weathering degree:** `W = 0.6 (1 − exp(−ΔH)) × freshness`.
  - ΔH = H(now) − H(now − crust age): the weathering the crust has seen since it formed. Young ocean crust and
    fresh lava are unweathered; old continents are weathered.
  - freshness = 1 − 0.8 saturate(orogeny / 0.03): active mountains erode down to fresh rock.
  - The maximum 0.6 stands for erosion always exposing some fresh rock.
- **Products** (fractions of the exposed surface; total capped at 0.9):

  | Mineral | Amount | Needs |
  |---|---|---|
  | Iron oxides (hematite, goethite) | W × oxic × (Fe–Ti oxides + 0.3 (pyroxene + olivine + micas)) | O₂: oxic = saturate(O₂ / 1%) |
  | Clays (kaolinite, smectite) | W × ½ (plagioclase + K-feldspar) | water |
  | Carbonates (limestone) | sediment cover × carbonate share | buried CO₂: share = 0.5 saturate(buried / 0.3 bar) |
  | Sulfates (gypsum, jarosite) | W × acid × (0.02 + 5 × sulfides) | SO₂: acid = saturate(SO₂ / 0.5%) |

  So an anoxic Early Earth weathers to clays (buff), an oxic Modern Earth adds red–ochre iron oxides, a sulfurous
  atmosphere gives yellow sulfates, and limestone appears in sedimentary basins as carbonate accumulates.
- **Colour:** secondary minerals join the log-space reflectance mix with pigment weights (iron oxides 4, clays 1,
  carbonates 1, sulfates 1.5): a little hematite reddens a lot, as in reality.
- **View mode `Weathering`:** false colour: grey (unweathered) + red iron oxides + white clays + cyan carbonates +
  yellow sulfates.
- Not modelled: evaporites, laterite vs desert varnish (need regional moisture: climate), serpentinisation under
  water, chemical weathering of the ocean floor, O₂ from life.

Verified (seed 5234532, generated to 600 Myr, 23,816 live vertices):
- Compiles; no errors or warnings in the console.
- Early Earth (anoxic): mean clays 0.145 (max 0.21), iron oxides 0, carbonates 0.006 (max 0.056; 0.034 bar
  buried), sulfates 0.0005. Continents grey-buff, ocean ferrous green.
- Modern Earth (oxic): iron oxides 0.056 mean (max 0.091; > 5% on 67% of vertices), clays 0.140. Continents
  tan-brown.
- Cost: 9.5–10.1 ms median per redraw (7 redraws, 600 Myr, 23.8k vertices). Not directly comparable with the earlier
  7.2 ms (320 Myr, fewer vertices); the weathering adds a few per-vertex math ops and one history sample.
- Not checked: the full time sequence 270–1000 Myr visually, other seeds, sulfate-rich atmospheres.

## 6. Water and sea level (Experimental, implemented 2026-12-07)

Files: `SurfaceWater.cs` (`SurfaceElevationJob`, `SeaLevelJob`, water colours), applied in `CompositionColourJob`.

- **Liquid volume:** inventory × liquid share of the climate state (section 5.1). Ice counts as liquid volume.
  Vapour is counted in the pressure but not rendered (later: atmosphere shell).
- **Sea level, exact:**
  - Vertex areas: a third of each live triangle, on the physical radius.
  - Vertices are sorted by elevation. With A_k and S_k the summed area and area × elevation of the k lowest, the
    volume below a level L is A_k·L − S_k, so one sweep finds L.
  - Single-threaded with a fixed order, so it is deterministic.
  - It replaced a 48-step bisection, which took 7.7 ms alone; the results match (−1.365 vs −1.36 km).
- **Elevation:** the tectonic rough isostatic estimate (`TMath.ElevationKm`, read through the surface view's
  thickness, age and params).
- **Per-vertex output (authoritative):** water depth in km. The composition under water is unchanged and queryable.
- **Thermal:** lava is quenched under water (its glow fades over the first 100 m). Submarine ridges no longer glow.
- **Colour (linear, Natural mode, `showWater`; `waterOpacity` blends the water over the rock beneath, view only):**
  - Deep body colour from ocean chemistry:
    - pure water: navy (0.006, 0.020, 0.060);
    - shifted to teal-green (0.008, 0.032, 0.026) by dissolved ferrous iron: an anoxic atmosphere (O₂ < 0.2%)
      with an iron-bearing crust (Fe–Ti oxides 3.5%);
    - up to halfway to acid yellow-green (0.020, 0.030, 0.014) by SO₂ (≥ 0.5%).
  - Shallow water shows the floor with two-way absorption `exp(−2 k d)`, k = (0.35, 0.06, 0.02) /m.
  - Plus 2% Fresnel reflection of a sky colour that follows the pressure: thin is dark, ~1 bar is blue, thick is
    white.
  - Global temperature below 0 °C: sea ice (0.55, 0.60, 0.66).

**Verified (2026-12-07; seed 5234532, 20k, generated to 300 Myr, Early Earth preset):**
- Compiles with no errors or warnings.
- At 118 °C, 99.3% of the water is liquid. The ocean volume equals the target (1.3253e9 km³).
- Sea level is −1.365 km, and the oceans cover 78.4% of the surface (Earth: 71%).
- Same planet with other presets:
  - Modern Earth: navy ocean.
  - Venus-like: no ocean (349 bar of steam and CO₂).
  - A forced −30 °C (override, 10 Myr cooling): sea ice.
- Cost: 6.3 ms median per redraw at 20k (9 redraws), for composition, thermal, water and mesh upload. It was 3.4 ms
  before water. The sort is the largest new cost.

Simplifications (Open, later steps):
- Every basin below sea level is flooded, also if not connected to the ocean. This shows as speckled lowland lakes
  on the continents. Separating them needs a flood fill (climate: endorheic basins).
- No water-load isostasy (real basins deepen ~30% under water).
- Absolute depths are approximate (rough isostatic elevation).
- ~~Per-vertex water colour, so coastlines are as coarse as the mesh~~: since step 10 the water is drawn per pixel
  (section 7.1). The per-vertex water depth stays the authoritative value.
- **Depth colour:** the two-way absorption makes water depth-dependent, but only within the top tens of metres
  (blue light: 1/e at ~25 m two-way). Real deep ocean looks uniform from orbit too; the variation seen on Earth is
  continental shelves (< 200 m, plus suspended sediment). The tectonic elevation has no shelves: the margin drops from
  continent to abyss within one triangle. Per pixel (step 10) a thin shallow fringe shows at coasts; broad shelves
  need shelf topography (LOD terrain, **Open**). Turbid coastal water needs rivers (climate).
- **Ocean appearance timing (Open, user idea 2026-12-07):** the oceans still appear quickly at ~270–300 Myr,
  because the early topography is so flat that a small volume covers a large area. Proposal for the atmosphere
  rendering step: a thick cloud deck while the atmosphere is steam-dominated (a 257 bar steam atmosphere would be
  fully overcast, like Venus), thinning as the water condenses, so the oceans emerge from under clouds. Not
  implemented.

## 7. Elevation lighting (Experimental, implemented 2026-12-07)

Files: `SurfaceNormalsJob` in `SurfaceWater.cs`, shader `SurfaceNatural.shader`.

- **Relief normals:** per-vertex area-weighted face normals of the exaggerated surface `p̂ · (1 + k·h / R)`.
  - h is the elevation of the surface the light falls on: the water surface where there is water, so oceans are
    flat.
  - k is `reliefExaggeration` (view only, default 25×) and R the physical radius.
  - Single-threaded scatter over the triangles (deterministic), oriented outward.
  - The mesh positions stay on the sphere, so the silhouette is unchanged.
  - Done per vertex rather than per pixel: screen-space derivatives would give faceted, flat-shaded triangles at 20k.
- **Shader:**
  - Lambert on the relief normal × a soft day/night term of the sphere normal, so relief cannot light slopes beyond
    the terminator. Plus ambient.
  - Sun glint on open liquid water, marked by the vertex-colour alpha: normalised Blinn-Phong (shininess 300) with
    Schlick Fresnel (F0 = 0.02), on the flat water normal. Strength `waterGlint` (view only, default 1).
  - No self-shadowing.

**Verified (2026-12-07; seed 5234532, 20k, 300 Myr, Early Earth):**
- Compiles with no errors or warnings.
- Relief tilt of the land normals at 25×: median 2.2°, p90 6.3°, max 32°.
- Ocean normals are flat except at coastal vertices that share triangles with land (up to 24°). The glint uses the
  sphere normal, so it is unaffected.
- The glint is visible on the ocean.
- Relief shading is visible on the continent under a low test sun (a temporary light, removed afterwards).
- Cost: 6.9 ms median per redraw (9 redraws); it was 6.3 ms before.

Known limitations:
- At 300 Myr the continents are broad plateaus (continental elevation sd ~2 km early, falling to ~0.8 km by 3000 Myr; see the elevation-relief notes in
  TECTONICS.md), so the shading is subtle. The exaggeration slider is the knob.
- Coastal ocean vertices take some tilt from their land neighbours.
- Relief detail below the mesh spacing (~150 km at 20k) is the shader detail of section 7.1 (bump only, no
  self-shadowing).

### 7.1 Sub-vertex detail (Experimental, implemented 2026-12-07, step 10)

Files: `SurfaceDetail.cs` (C# noise definition, `SurfaceDetailJob`), `Shaders/Surface/SurfaceDetail.hlsl` (the
same definition in HLSL), `SurfaceNatural.shader`.

- **Authority:** everything per vertex stays on the CPU (composition, secondary minerals, temperature, emission,
  water depth, sea level). The shader adds cosmetic detail between vertices only, as section 3.3 requires.
- **Index:** noise is evaluated at the interpolated **material coordinate** (TEXCOORD2.xyz, renormalised), so the
  detail moves with the crust when the planet animates instead of sliding under it.
- **Noise definition** (identical in C# and HLSL):
  - pcg3d integer hash on the lattice, so lattice values are bit-exact on CPU and GPU (float interpolation can
    differ in the last bits: cosmetic);
  - value noise with quintic interpolation, range [−1, 1];
  - fbm: octaves of doubling frequency and halving amplitude with a salt per octave, normalised by the total
    amplitude (measured: mean 0.00, sd 0.23 for 7 octaves);
  - Worley F1/F2 (one feature point per cell, 27 cells).
  - The shader also fades octaves finer than ~¼ cycle per pixel (antialiasing), using the material-space pixel
    footprint. This also suppresses streaks on triangles whose vertices have very different material coordinates
    (rifts, sutures): there the footprint is large and the detail fades to smooth.
  - Seed: a fixed salt. Deriving it from the world seed is **Open** (CLAUDE.md).
- **Per-pixel coastline:** elevation = interpolated vertex elevation (TEXCOORD2.w) + `detailReliefKm` × fbm (since
  2026-12-11 the additive fbm of the shared elevation function, `Docs/World/FINAL_DETAIL_PASS.md` §3.1). Water
  wherever this is below the sea level, antialiased over one pixel. So the coastline cuts across triangles with
  fractal detail down to the finest octave (default largest wavelength 1500 km, 7 octaves → ~23 km). Water colour
  (deep colour, sky reflection, absorption, sea ice) moved from the colour job to shader uniforms; the floor seen
  through shallow water is the rock colour at that pixel.
- **Land:** bump mapping from the screen-space gradient of the same relief detail (surface-gradient method),
  scaled by `reliefExaggeration` like the vertex relief; plus a small log-reflectance texture (`detailAlbedo`).
- **Magma, chilled skin with cracks** (user request from step 6; revised 2026-12-08 at the user's request):
  - **One crack layer whose width follows the cooling** (revised 2026-12-08; replaced three fixed-width layers at
    ~300 / 100 / 30 km, whose finer layers did not read well). Crack distance = Worley F2 − F1 + 0.12 × roughness
    (`SurfaceDetail.CrackDistance`), cells of `magmaCrackCellKm` (default 300 km). Crack width
    w = 0.04 + 0.96 (1 − progress)² cell: at the start of cooling nearly everything glows, dark plates nucleate at
    the cell centres as specks, grow, and leave ever narrower glowing cracks. Mean crack area A(w) measured with the
    C# twin (20k samples) and interpolated from a 12-point table in the shader (the warp of the crack position is
    not in the measurement; it only shifts the domain).
  - **Roughness** (replaces the finer layers): fbm at 4× the cell frequency, 4 octaves, antialiased. It frays the
    crack edges, varies the glow along the cracks (±50%), and mottles the old crust.
  - **Plates**: the radiatively cooled skin is several hundred K cooler than the melt, so it emits ~0.3% of it
    (Planck at 610 nm). The weights are normalised so the mean emission per vertex is unchanged down to a crack area
    of ⅓; narrower cracks are capped at 3× the vertex mean (the melt in a crack is no hotter than before; without
    the cap, 4%-wide cracks were 8× as bright and turned yellow), so the glow fades as the cracks close.
  - **Onset in patches, then spreading:** cooling progress = (1 − molten fraction) + 1.3 × a low-frequency
    nucleation noise (cells ~2500 km), the noise acting only once the surface is below the liquidus. Per vertex,
    the thermal job lets crust that stands high relative to the planet's elevation spread cool slightly faster
    (`LocalCooling` 0.04 of the excess temperature per standard deviation, clamped at ±2.5 sd; it vanishes as the
    planet cools). Seen on seed 5234532 (after the width revision): uniform churning orange to ~15 Myr, first dark
    specks ~20 Myr, plates growing as islands in wide glowing gaps by ~32 Myr, at ~50 Myr narrow cracks on the
    cooler highlands and wide ones in the hotter basins, at ~100 Myr narrow red cracks in the basins while the
    highlands have gone dark.
  - Fully molten surfaces get a ±35% convective brightness variation instead.
  - Lava glow is quenched under per-pixel water.
- **Colour of the glow** (2026-12-08): Planck light of 950–1500 °C is orange in linear RGB (G/R 0.2–0.37), which
  looks peach after the sRGB encoding. The shader applies a film-like response to emission only (channel ratios
  to the brightest raised to 1.8; brightness unchanged), and a tone curve with logarithmic headroom (linear to
  0.6, then 0.6 → 1 over ~2 decades) so overexposed magma still dims as it cools. Result at exposure 15:
  1500 °C bright orange, 1250 °C orange-red, 1050 °C red, 950 °C deep red, 850 °C dark red. This is a
  stylisation of how eyes and film render incandescence, not radiometry.
- **Primordial seams** (2026-12-08): after the glow, the final narrow cracks (width 0.04) stay in the rock colour
  as dark glassy seams, rock × (1 − 0.85 × persistence × seam) × (1 − 0.3 × persistence × saturate(0.5 +
  roughness)); unresolved seams darken on average.
  Persistence per vertex (colour alpha, computed in `CompositionColourJob`):
  `smoothstep(900 K, 1250 K, basin temperature when the crust formed) × (1 − sediment cover) × exp(−k ΔH) ×
  (1 − metamorphic grade)`, k = 0.3 / `crackPersistence`. So only crust that solidified from the magma surface
  carries it (crust formed later at rifts and ridges does not); it fades with weathering (a dry or frozen planet
  keeps it longer), sediment cover and metamorphism. Moves with the crust (material coordinate).
- **Settings** (view only, except `detailReliefKm` and `detailWavelengthKm`, which since 2026-12-11 are saved terrain
  settings, FINAL_DETAIL_PASS.md §3.1): `detailReliefKm` (0.6), `detailWavelengthKm` (1500), `detailOctaves` (7),
  `detailAlbedo` (0.15), `magmaCrackCellKm` (300), `magmaDetail` (1), `crackPersistence` (1).
- Verified (2026-12-08; seed 5234532, Early Earth, screenshots at 3 / 10 / 20 / 32 / 50 / 100 / 300 / 600 Myr):
  compiles with no errors or warnings; sequence as described above. Seam persistence (0–255) p10/p50/p90:
  151/255/255 at 100 Myr, 103/202/204 at 300 Myr, 0/13/24 at 600 Myr. CPU cost 9.6 ms median per redraw at
  600 Myr (unchanged). Width revision: screenshots at 20 / 32 / 50 / 100 / 300 Myr; CPU 7.3 ms median at
  300 Myr. GPU cost **not measured**: one 27-cell Worley evaluation on glowing or seamed pixels (was up to
  three) plus a 4-octave roughness fbm, both only on glowing or seamed pixels.

**Verified (2026-12-07; seed 5234532, Early Earth, defaults):**
- Compiles (C# and shader, `#pragma target 4.5`) with no errors.
- 50 Myr (highlands 923 °C, basins 1144 °C): cracked chilled skin with glowing cracks over the whole planet;
  cracks fade to smooth glow toward the limb (antialiasing).
- 600 Myr (23.8k vertices): coastlines fractal and independent of the triangles; land bump-mapped; sea level
  −1.369 km, ocean 74.9% (per vertex).
- Cost: CPU 9.4 ms median per redraw (9 redraws, 600 Myr; was 9.5–10.1 ms: the colour job lost the water mix,
  the detail job is trivial). GPU cost not measured (one fbm of up to 7 octaves, one of 3, and Worley only where
  something glows).
- Not checked: other seeds, animation (detail should travel with the crust), the flat map, sea ice per pixel.

Known limitations:
- The coastline detail has one amplitude everywhere; it could follow the local relief (orogeny, age) later.
- Per-pixel water can appear on the land side of a coastal vertex and vice versa, so the per-pixel ocean area
  differs slightly from the authoritative per-vertex value (mean of the detail is 0, so on average it balances).
- Bump normals use screen-space derivatives: constant over each 2×2 pixel quad, no self-shadowing.
- The C#/HLSL parity is by construction; no automated GPU readback test yet.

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
2. ✅ Passive tectonic channels (`materialCoord`, provenance, metamorphic grade) + bit-identical regression
   (2026-12-07; +1–4% step time at 5k).
3. ✅ `PlanetEnvironment` settings + Surface assembly skeleton + placeholder Natural view (2026-12-07).
   Verified:
   - Compiles with no errors or warnings.
   - Runs in Unity on the scene planet (20k): the view draws with its own shader, and the debug preview is hidden.
   - Toggling the view off and on while playing switches between the two renderers within a few batches
     (event-driven test).
   - Surface temperature follows the cooling curve (1500 °C at 0, 1132 °C at 29 Myr).
   - Cost: 2.4 ms median per preview update at 20k (vCap 40k; jobs + mesh upload).
   - Not tested: the flat map while the preview renderer is hidden (the code path is unchanged, but not checked
     in the editor).
4. ✅ Composition model + composition-based colour (per vertex, no noise yet) (2026-12-07). See section 3.4 for
   the model, the verification and the open limitation.
5. ✅ Atmosphere presets + climate stand-in (derived equilibrium temperature, star flux, albedo, cooling scaled by
   the greenhouse) (2026-12-07). See section 5.1.
6. ✅ Surface temperature + thermal emission (the magma-ocean look) (2026-12-07). See section 5.
7. ✅ **Water and sea level**, with steam condensation and water colour from chemistry (2026-12-07). See
   section 6, and section 5.1 for the water-vapour climate.
8. ✅ **Elevation lighting** with sun glint on water (2026-12-07). See section 7.
9. ✅ **Weathering and alteration** (secondary minerals from atmosphere, water and time) and the **carbon cycle**
   (CO₂ drawdown) (2026-12-07). See sections 5.2 and 5.3.
10. ✅ **Sub-vertex detail** indexed by `materialCoord`: per-pixel coastlines, land bump and texture, chilled magma
    skin with glowing cracks (2026-12-07). See section 7.1.

Order changed 2026-12-07 by user decision: atmosphere and temperature before water, since water colour and liquid
fraction depend on them.

Each step: compiles, runs in Unity, existing views unchanged; steps that touch tectonics also get the determinism
and bit-identical regression checks.

## 11. Decisions (user, 2026-12-07)

1. **Decided:** one-way coupling. Environment and composition never feed tectonics.
2. **Decided:** primary-mineral sliders only. Secondary minerals (carbonates, clays, iron oxides, evaporites) emerge
   from the environment.
3. **Decided:** the surface reaches its cooled state by about **500 Myr of sim time**, which fits the structure of
   the tectonics run. No stretching beyond that, and perfect realism is not required.
   - The default cooling timescale is set so that ~500 Myr is effectively cooled (≈ 5 e-folds → τ ≈ 100 Myr),
     with oceans forming during that window.
   - Related (user direction, **Open**): if realism of the timeline matters, adjust the *represented* timescale
     (sim Myr → displayed years) rather than slowing the cooling. Measured for reference: continental speed in
     the scene runs is ~0.0021–0.0028 rad/Myr ≈ 1.3–1.8 cm/yr at Earth radius, against ~2–5 cm/yr for present-day
     continents. A factor of ~2–3, not an order of magnitude.
4. **Decided:** add `materialCoord` and the provenance channels to tectonics, as passive fields, and propose them
   in the output contract.
5. **Decided:** new assembly `DiscountEden.Surface` (namespace `PlanetGen.Surface`) with a `PlanetEnvironment`
   component.
6. **Decided:** temperatures in **°C** in the UI (kelvin internally where physics needs it); water in
   "Earth oceans".
7. **Decided (2026-12-07):** the equilibrium surface temperature is derived from star flux, planet albedo and the
   greenhouse effect of the atmosphere (section 5.1), with the fixed value kept as an optional override. A star-flux
   setting is added. The cooling timescale scales with the greenhouse. Atmosphere presets fill composition and
   pressure. Order: atmosphere and temperature before water.
