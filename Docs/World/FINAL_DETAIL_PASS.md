# Final Detailing Pass

Status: **draft** (2026-12-11). Everything here is **Open** until approved, except where marked Confirmed or
Decided. Nothing is implemented beyond the empty `FinalDetailPass.Run` in `Scripts/World/WorldStore.cs`.

The detailing pass runs once, when the user presses "Proceed with this Planet" (`GEOLOGICAL_OUTPUT.md` §5.3). It turns
the frozen tectonic state into the planet's lasting geography: the data every later system and every finer LOD
elaborates on.

## 1. Requirements

**Confirmed** (user, 2026-12-11):
- Visually, the pass needs little. The coastlines need work, and continental terrain should show the environmental
  factors that are visible from space.
- Most of its results are worth storing in abstract, less visible forms. Example: the Mississippi isn't visible from
  space, but later systems must know where it is (plants grow along it).
- Mountains need the general direction of their ridgelines, plus noise that follows reality well enough for clean
  LOD transitions. The fine detail isn't visible at this stage.
- Goals include realistic ocean ridges and accounting for sufficiently significant hydrology.
- The main test is that the data supports both realism and consistency all the way down the LOD tree.
- Saved fields may change later. Raw orogeny is less useful than data that shows the actual shape of a mountain range.

**Decided** (user, 2026-12-11):
- **Rivers stay where they are**, however the player changes the climate. Their water level can change.
- **New rivers are rare** and come from player action, such as digging a canal. They are player modifications, stored
  as such.
- **Generation creates lakes** (Confirmed, 2026-12-11): where a river's downhill flow is interrupted, including
  terminal lakes, at any LOD level (§6.2).
- **Changing the climate does not create lakes.** A wetter climate doesn't turn a desert into a lake. Sea level may
  vary, so an ocean can advance or retreat.
- **The climate stays changeable throughout gameplay.** Gameplay is too short for large geographic change, so the
  geography is fixed at finalisation.

Consequence: the pass uses a **formation climate**, the long-term climate that shaped the landscape. It is used only
to shape terrain and drainage. The gameplay climate is a separate, later system. It reads the fixed geography and
never changes it.

## 2. Scale

At ~20k vertices on an Earth-size planet, mesh vertices are ~160 km apart. The Andes are about two vertices wide and
a large river basin spans tens of vertices. So:
- Mean elevation, crust type and basins can live on the mesh.
- Crestlines, ridge axes and river routes can't. They need vector features (splines) placed between vertices.
- Fine terrain (individual ridges, valleys, coastline wiggles) is procedural: generated on demand by a deterministic
  function, never stored.

## 3. Core idea: one elevation function

Proposed. Every LOD, from the orbital view to ground level, evaluates the **same deterministic elevation function**.
A finer LOD adds more octaves of detail; it never replaces coarser ones.

    elevation(p, detail level) = base(p)              isostatic elevation from the geology (sampler)
                               + features(p)          splines with type-specific cross-section profiles
                               + erosion(p)           the pass's stored erosion adjustment
                               + fabric(p, level)     directional noise steered by stored fields

- **Coastlines follow for free.** A coastline is where the function crosses sea level, at any LOD and any sea level.
  It needs no storage, and the coast seen from orbit is the coast walked along later.
- **Generation versioning.** The function's version is saved with the world. Changing the function changes every
  unmodified region, so older versions must stay available, or saves must be marked incompatible.

### 3.1 Implementation, step 1 (Experimental, 2026-12-11)

Version 1 of the function is `base + detail`; the later terms (features, erosion, fabric) arrive with steps 2–4.

- **`ElevationFunction`** (`Scripts/Surface/ElevationFunction.cs`, namespace `PlanetGen.Surface`): the CPU
  definition. Built from a `GeologySampler` and the world's `TerrainSettings`.
  - **Base:** per-vertex `TMath.ElevationKm` (the formula and parameters the Surface view uses), interpolated with
    the gnomonic barycentric weights of the containing triangle. Those are also what the rasteriser uses on the flat
    triangle the view draws, so base agrees with the shader by construction. Weights are recomputed in double from
    the located triangle.
  - **Detail:** `detailReliefKm` × additive fbm of the interpolated, normalised material coordinate × radius /
    `detailWavelengthKm`.
  - `ElevationKm(direction, octaves)`, `OctavesFor(resolutionKm)`; at most 28 octaves (finest wavelength ~1 cm).
- **Additive octaves.** Before, the fbm was divided by the total amplitude of the octaves drawn, so adding octaves
  rescaled the coarse ones and moved coastlines. The relief now uses `FbmAdditive`, normalised by the amplitude of
  infinitely many octaves (2). A coarse LOD is now exactly the fine one truncated. Shader: `SD_FbmAdditive`. The
  view's relief amplitude changed by under 1% (7 octaves: 1.984 → 2). The albedo texture and crack noise keep `Fbm`;
  they are cosmetic.
- **Double-precision lattice.** `SurfaceDetail.Value(double3)` and `FbmAdditive(double3)`: the cell index is exact
  to ~2e9 lattice units, the fraction to float precision at any depth. Same values as the float path wherever float
  still resolves the position.
- **Saved: `terrain.json`** (`TerrainSettings`: `version`, `detailReliefKm`, `detailWavelengthKm`), written on
  Proceed and listed in the manifest. The version fixes the noise salt (deriving it from the world seed is still
  Open). The two settings moved from the view-only "Sub-vertex detail" group to a saved "Terrain detail" group.
  `detailOctaves` stays a view setting: the terrain has every octave, and the view chooses how many to draw.
- **Fixed for a final planet.** On Proceed and Load, `PlanetEnvironment.LockTerrain` fixes the settings; the view
  and `PlanetEnvironment.Terrain` use the saved values until the planet leaves the final state. Edits to the fields
  then apply to the next planet (an inspector note says so). A save from before `terrain.json` loads with the
  current fields and a warning.
- **Agreement test:** menu *Discount Eden → Surface → Elevation Agreement Test*
  (`Editor/ElevationAgreementTest.cs`, with `Shaders/Surface/ElevationAgreement.compute`, which runs the shader's
  own `SD_FbmAdditive`). It logs GPU vs CPU, float vs double, view vs ground, and land/water agreement.

**Verified** (2026-12-11; saved test world, seed 52341 at 450 Myr, 23,717 vertices; Earth radius; relief 0.6 km,
wavelength 1500 km; 100,000 random points):
- Compiles with no errors or warnings.
- **GPU vs CPU (double):** max 0.74 mm at the view's 7 octaves; under 1 mm at every octave count up to 24.
- **Land/water at 7 octaves:** 0 of 100,000 points differ between GPU and CPU (321 within 50 m of sea level).
- **View vs ground:** the 7-octave view and the 28-octave ground evaluation differ by at most 3.9 m (bound 4.7 m).
  Finer octaves only add detail.
- **Float vs double, one octave on its own** (value range ±1): 8e-5 at octave 7, 0.03 at 16, 0.5 at 20 (2.9 m
  wavelength), 1.6 at 22. Float can't resolve the lattice below ~10 m. In the relief term this doesn't show, because
  each octave has half the amplitude of the last (octave 20 is worth ~0.6 mm). It will matter for later terms whose
  amplitude doesn't fall as fast (ground-level roughness), which must use the double path.
- **Save, load and lock:** `terrain.json` written and listed; with the field set to 2 km while final, the function
  kept 0.6 km; after Clear it used the field.
- **Cost:** `ElevationKm` at 28 octaves, 20.5 µs per point (managed, single thread, not Burst).
- **Not verified:** the inspector note (the window capture failed), and a before/after render of the Natural view
  for the under-1% relief change.

### 3.2 Version 3: smooth, warped base (Experimental, 2026-12-11)

**Problem.** From orbit, coastlines and shading followed the mesh's triangles: the base was interpolated linearly
inside each ~150 km triangle, so land showed straight coast segments and faceted, contour-like shading.

**Decided** (user, 2026-12-11): fix it per pixel, without raising the mesh resolution (option E, revisit only if
still needed) and without a baked planet texture (option D, see below). Two parts, applied to new planets only:
- **A. Smooth blending.** Each vertex gets a surface gradient of the base (weighted least squares over its
  neighbours, weight 1/distance², in a tangent basis). Inside a triangle the base is
  `Σ wₖ hₖ + 0.75 · Σ wₖ gₖ·(q − pₖ)`: the linear blend plus each vertex's own tangent plane, blended by the same
  weights. It is continuous across edges (C0), so there are no seams.
- **B. Boundary wobble.** The base is looked up at a warped position `q`: the point moved by two octaves of vector
  noise (400 km wavelength, at most ~60 km measured), so mesh boundaries wiggle instead of running straight. `q` is
  located by walking from the drawn triangle across neighbours (`triNb`, the triangle across the edge opposite each
  vertex) at most 12 steps; a point within 1e-5 (relative) of an edge counts as inside, and the weights are always
  recomputed for the triangle returned.
- **Lighting** uses the vertex gradients blended at `q` (continuous), not the derivative of the base (only C0, which
  showed creases at edges). **Rock colour** is read per pixel at `q` too, so colour boundaries wobble with the relief.

**Code:** `ElevationV3` in `ElevationFunction.cs` (CPU) and `EV3_*` in `ElevationV2.hlsl` (GPU), same arithmetic;
`ElevationInputs.BuildSmoothBase` (vertex base and gradient, triangles, neighbours); `SurfaceDetail.Value3` /
`SD_Value3` (three noise components from one lattice). `ElevationFunction.Version` is 3, saved in `terrain.json`;
worlds saved with 1 or 2 keep their version and look as they did. The agreement test compares the version 3 base on
GPU and CPU (`EvalBaseV3`).

**Verified** (2026-12-11; "Planet 62523 at 2625 Myr", 23,496 vertices, with version 3 switched on in memory;
20,000 random points):
- Compiles; the view shader and the compute shader compile with no messages.
- **Version 3 base, GPU vs CPU:** max 0.17 m. The first run showed 141 m at one point lying on a triangle edge: the
  walk bounced across the edge until it ran out of steps and returned the weights of the previous triangle. Fixed by
  the edge tolerance and recomputing the weights (both sides).
- **Whole function (base + features + grain detail):** max 33.8 m / rms 0.24 m, 0 land/water differences: the same
  as version 2 alone on this planet (the 33.8 m outlier is version 2's). View vs ground: max 7 m.
- **Smoothness:** the base differs from the linear base by up to 3 km. Renders show curved coastlines and smooth
  shading where version 2 showed triangle facets.
- **Cost:** the view's frame time at 1920×1080 showed no measurable difference from version 2 (18.6 vs 17.9 ms and
  24.9 vs 23.9 ms in two runs). CPU `ElevationKm` ~89 µs per evaluation (managed, single thread).

**Known limitations:**
- **Remaining angular patterns on land come from version 2's grain detail noise** (the stretched, oriented noise):
  they mostly disappear with detail octaves at 0. The grain inputs are still interpolated linearly at the drawn
  point. **Open:** read them at `q` as well, or rework the stretched noise.
- Not checked on a fresh Proceed (no new planet was generated); tested by switching a saved planet to version 3 in
  memory.

**Continental faults and rifts in version 3** (user decision, 2026-12-11). Version 2 drew continental strike-slip
faults with the ocean transform's profile (a 300 m groove, 8 km wide) and rifts as a 1 km valley 20 km wide with
shoulders; with the shading exaggeration both read as trenches running through continents. Version 3:
- **Strike-slip faults draw no profile** at this level (barely visible from orbit; the San Andreas or North Anatolian
  faults hardly show). The lines stay in `detail.bin` for finer LODs.
- **Rifts** (class 8, `RiftV3Class`): a broad valley 0.6 km deep and ~40 km wide with 0.2 km shoulders at ~80 km,
  tapering at both ends like the trenches (East African Rift-like).
- `ElevationV2.ClassOf(type, version)` picks the class; `ElevationInputs.Build` takes the world's terrain version.
  Version 2 worlds draw as before.
- Checked on "Planet 62523 at 2625 Myr" with version 3 in memory: the line through the continent is gone; GPU vs CPU
  base max 0.14 m, whole function max 41.4 m / rms 0.29 m, 0 land/water differences (version 2 alone gives the
  same 41.4 m with these features: a pre-existing version 2 outlier).

**Inland pits.** Single mesh points of trapped ocean crust inside continents (20 on that planet, 0.5–2.8 km below
sea level) show as small polygonal lakes. Kept: such depths are realistic for basins floored by ocean crust
(Black Sea 2.2 km, south Caspian ~1 km). What is wrong in principle is their water level: the view floods anything
below the global sea level, but an enclosed basin's level comes from its own water balance. Left to hydrology (§6,
lakes with climate-dependent levels).

**Why not a baked texture (D), for now.** A texture re-rendered when the planet changes would be a cache, which fits a
dynamic planet, and could be redrawn on the GPU in under a second. It only pays off once the per-pixel work becomes
expensive (for example erosion or river detail finer than the mesh); today the per-pixel version 3 base costs no
more than version 2. It would also cost 24–100 MB of memory and fix a resolution limit. **Open:** revisit with
hydrology and erosion detail.

## 4. Outputs

Proposed. Stored in a new world file, `detail.bin`, in the same sectioned container as `geology.bin`
(`GEOLOGICAL_OUTPUT.md` §5.3), with its own contract version. The geology is not modified.

### 4.1 Features (splines)

Only for features whose identity and route matter at a distance:

| Feature | Source data | Stored per point |
|---|---|---|
| Mountain crestline | orogeny, fault strike, convergence direction | height above base, half-width, asymmetry, style, age |
| Ocean ridge segment | divergent faults, spreading rate | spreading rate, axis depth |
| Transform fault | offsets between ridge segments | slip direction |
| Trench | convergent oceanic faults | depth, polarity (which side subducts) |
| Rift axis | extension, divergent continental faults | width, maturity |
| Volcanic chain | arc volcanism, plume exposure | activity, spacing |
| River trunk | drainage (§6) | catchment area, corridor width, valley depth |

Each feature type has a **cross-section profile** that turns a spline into terrain. Examples:
- a collision belt is broad with a plateau;
- an Andean arc is narrow, with a volcanic crest and a trench offshore;
- a slow-spreading ridge has a central rift valley;
- a fast-spreading ridge is a smooth rise.

Profiles are code (part of the versioned function), not data.

### 4.2 Fields (per vertex)

Interpolated by the contract sampler like the geological fields. This is what replaces raw orogeny as the description
of terrain shape:

| Field | Meaning |
|---|---|
| `reliefAmplitudeKm` | envelope of local relief: high and rugged where young and high, subdued where old |
| `fabricDirection` | tangent unit vector: the grain of the terrain (ridges and valleys run along it) |
| `fabricStrength` | 0 = no grain, 1 = strongly linear (fold-and-thrust belts, abyssal hills) |
| `terrainStyle` | category, e.g. shield, fold-and-thrust belt, plateau, volcanic arc, rift, sediment plain, eroded orogen, continental shelf, abyssal plain, abyssal hills |
| `erosionAdjustKm` | the pass's erosion and deposition (§6), kept separate so the geology stays authoritative |
| drainage fields | see §6 |
| formation climate | annual-mean temperature and precipitation (§5) |

**Why fields as well as splines:** a mountain range is hundreds of parallel ridges, far too many to store as splines.
A grain direction plus directional noise gives believable ridge-and-valley terrain at every LOD, and stays
consistent because it is deterministic.

### 4.2.1 Implementation, step 2a (Experimental, 2026-12-11)

Files: `Scripts/Surface/Detail/TerrainDescriptors.cs` (data, `TerrainStyle`, `DetailFile`) and
`TerrainDescriptorPass.cs` (the computation), in the Surface assembly so the elevation function can read them (2c).
`FinalDetailPass.Run` (World) calls it on Proceed. The world gains `detail.bin` (magic `DEDETAIL`, the same section
container as `geology.bin`, now shared as `SectionWriter` / `SectionReader` in `Tectonics/SectionFile.cs`). A save
from before `detail.bin` gets its descriptors computed on load (deterministic), not written back.

Stored per vertex (geology vertex order): `reliefAmplitudeKm`, `fabricDirection`, `fabricStrength`,
`terrainStyle` (byte), `spreadingRateMmYr`. Header: descriptor contract version (0.1.0, Experimental), vertex count,
geology state hash and time; Load refuses a detail.bin computed from a different geology.

Rules (all constants are first guesses, §9 question 7):
- **Style and relief:** each candidate style has a weight w from the geology and a relief R (km). Relief = max of
  w·R over candidates, never below the background (ocean: abyssal hills, 0.03 + 0.25·e^(−age/100 Myr) km, or plain
  below 0.1 km; continents: shield 0.15 km where metamorphic grade ≥ 0.01, else platform 0.08 km), blended by
  continental fraction. Style = the candidate with the largest w·R among those with w ≥ 0.3.
  - Ocean: spreading ridge (divergent × axis: local age minimum or age < 30 Myr ramped; R = 1.2 km slow → 0.25 km
    fast, 20 → 80 mm/yr), fracture zone (transform, 0.6), trench (subduction, 0.8), island arc (arc index / 0.05,
    0.8), seamounts (plume exposure / 50, 0.6).
  - Continent: young orogen or plateau (≥ 55 km crust) (max of orogeny / 0.02 and belt × youth; R = 0.2 + 0.65 ×
    elevation), old orogen (belt × (1 − youth); 0.15 + 0.25 × elevation), continental arc, rift (1.0), strike-slip
    (0.4). Belt = metamorphic grade ramped 0.01 → 0.025; youth = e^(−time since last orogeny / 150 Myr).
- **Spreading rate:** the largest opening velocity between any two vertices within 4 rings of a divergent vertex.
- **Grain:** structure tensor of unit gradient directions (ocean: crust age; continent: metamorphic grade weighted by
  belt-ness; active faults: across `faultStrike`), integrated over a vertex's 1-ring. Grain is perpendicular to
  the dominant direction; strength = the style's base grain × coherence.
- **Clean-up:** feature-style vertices with no neighbour of the same style fall back to the background; relief
  is smoothed over one ring.

Map views (flat map overlay, final planet): *Terrain style*, *Relief amplitude*, *Grain*
(`Editor/DetailMapViews.cs`, 512×256). Grain hue: red E–W, yellow-green NE–SW, cyan N–S, violet NW–SE; brightness =
strength. Style colours:

| Style | Colour | Style | Colour |
|---|---|---|---|
| Abyssal plain | dark navy | Shield | brown-grey |
| Abyssal hills | blue | Platform | sand |
| Spreading ridge | light cyan | Young orogen | red |
| Fracture zone | lavender | Plateau | orange |
| Trench | near black | Old orogen | dark brown |
| Island arc | pink | Continental arc | magenta |
| Seamounts | yellow | Rift | green |
| | | Strike-slip | light green |

**Verified** (2026-12-11; the user's save "Planet 52341 at 1699 Myr", 22,702 vertices):
- Compiles with no errors or warnings.
- **The geology.bin format is unchanged by the container refactor:** the save's geology.bin, read and rewritten,
  is byte-identical (2,459,120 bytes).
- **Deterministic:** two runs give identical arrays. **detail.bin** round-trips exactly; 416 KB.
- **Proceed** on a fresh run (20,252 vertices) writes `detail.bin` (347 KB) and reads it back past the geology check, in
  364 ms including the pass. The test world was deleted afterwards.
- **Cost:** the pass takes ~0.2 s; load with the pass ~0.9 s; the map views ~0.3 s.
- **Style shares** (by vertex): abyssal plain 34%, hills 13%, ridge 1.0%, fracture zone 8.1%, trench 0.8%, island arc
  3.5%, seamounts 2.2%, shield 8.3%, platform 16%, young orogen 4.0%, plateau 8 vertices, old orogen 5.6%, continental
  arc 1.4%, rift 0.2%, strike-slip 1.5%. 1,464 specks removed.
- **Spreading rate:** median 7.9 mm/yr, p90 19 (full rate; the simulation's plate speeds are a median of 24 mm/yr).

The ocean candidates and grain above were replaced in step 2b (§4.2.2); the continental rules are unchanged.

**Findings (for the 2b decision):**
- **Plate boundaries in the simulation are broad zones, not lines.** "Divergent" covers whole regions (in the test
  planet, most of one ocean basin), transforms are diffuse patches, and convergent labels cluster.
- **Ocean crust age is noisy at vertex scale:** old and young crust interleave from vertex to vertex, because new
  crust forms wherever floor is stretched, not only at ridge axes. So there are no clean isochrons; the ocean grain
  is incoherent outside a few regions; and the velocity changes gradually, so spreading rates depend on the window.
- **Continents look plausible:** young orogens along active margins, old belts and shields inside, platforms
  elsewhere.
- **Already visible in the elevation:** the per-vertex ocean-floor elevation is speckled (crust thickness and age
  vary from vertex to vertex). This predates this step.

### 4.2.2 Implementation, step 2b: plates and features (Experimental, 2026-12-11)

Option (b) of §9 question 9. Files in `Scripts/Surface/Detail/`: `MeshAdjacency.cs`, `PlateSegmentation.cs`,
`PlateBoundaries.cs`, `PlateFeatures.cs`, plus `FeatureDistance` in `TerrainDescriptorPass.cs`. All single-threaded
and deterministic.

**Pipeline:**
1. **Plates.** A watershed on the strain rate (|Δv| across edges) gives ~850 regions. Neighbours merge while their
   relative motion along the shared boundary is below 10 mm/yr (`mergeMmYr`); plates under 0.4% of the surface merge
   into their best neighbour. Each plate gets a least-squares Euler vector, (Σw(I−ppᵀ))ω = Σw p×v. The test planet
   gives 17 plates with an area-weighted misfit of 5.5 mm/yr against the simulation's velocities (34 plates and
   4.2 mm/yr at 6 mm/yr; 67 and 3.2 at 3 mm/yr).
2. **Boundaries.** Plate boundaries are traced as chains through triangle centroids, ending at triple junctions,
   smoothed (6 Laplacian passes), resampled every 80 km, and classified from the two plates' Euler vectors:
   divergent, convergent, or transform (obliquity under 30°); below 2 mm/yr inactive.
3. **Features** (`TerrainFeature`: type, the two plates, polarity, points on the unit sphere, rate per point):
   - **Ridges** follow the Earth's staircase: ridge segments along great circles through the pair's relative pole,
     offset by **transforms** along small circles about it (segments ≥ 150 km, offsets ≥ 60 km).
   - **Fracture zones** continue each transform 800 km past its ends, as inactive scars.
   - **Trenches** sit on convergent boundaries with oceanic crust on at least one side (probed 150 km from the
     boundary). The oceanic side subducts; if both are oceanic, the older one. Polarity records which plate subducts.
   - **Volcanic arcs** run 200 km into the overriding plate, parallel to the trench.
   - **Collision crests** on continent–continent convergence, **rifts** on continental divergence, **strike-slip
     faults** on continental transforms.
4. **Descriptors.** Distances to each feature type come from a flood over the mesh that carries the nearest feature
   point (great-circle distance; unlimited for ridges, 400 km for the rest). These replace the 2a ocean candidates
   that used the simulation's per-vertex fault labels:
   - ridge: weight falls to 0 at 100 km, R = 1.2 km slow → 0.25 km fast (20 → 80 mm/yr);
   - transform 60 km (0.8 km), fracture zone 40 km (0.4), trench 80 km (0.8), island arc 100 km (0.8);
   - continents: collision crest 250 km (feeds young orogen), continental arc 100 km, rift 80 km (1.0), strike-slip
     40 km (0.4). The continental belt rules from 2a are unchanged.
   - `spreadingRateMmYr` = the nearest ridge's rate within 300 km.
   - The hills-or-plain choice uses the crust age averaged over three one-ring passes, since the raw age is noisy.
5. **Grain.** On the ocean floor, perpendicular to the spreading direction of the nearest ridge's plate pair,
   evaluated at the vertex (abyssal hills run parallel to the ridge); within 60 km of a transform or fracture zone,
   along it. Within 150 km of a trench, arc, collision crest, rift or strike-slip fault, along that feature. Elsewhere
   on continents, the metamorphic-grade structure tensor from 2a.

**Stored** in `detail.bin` (descriptor contract **0.2.0**): per vertex `plate` (int); per plate `plates.euler`
(float3, rad/Myr); features as `features.type`, `features.polarity`, `features.plates` (2 per feature),
`features.start` (offsets, F+1), `features.points` (float3 on the unit sphere), `features.rate` (mm/yr). The header
adds the plate and feature counts. A detail.bin from contract 0.1.0 is recomputed from the geology on load (no
migration while Experimental).

**Map view:** *Plates & features* (plate colours, lighter on continental crust; ridges cyan, transforms yellow, fracture
zones olive, trenches black, arcs pink, collision crests red, rifts green, strike-slip light green).

**Verified** (2026-12-11; the user's save "Planet 52341 at 1699 Myr", 22,702 vertices; read only):
- Compiles with no errors or warnings.
- **Deterministic:** two runs give identical arrays. **detail.bin** round-trips exactly (plates and features
  included); 502 KB.
- **Cost:** the pass takes 0.4–0.5 s (2a: 0.2 s), of which segmentation ~0.2 s.
- **Plates and features:** 17 plates; 1,271 features (10,153 points): 314 ridge segments (77,000 km), 317 transforms,
  545 fracture zones, 40 trenches (70,000 km), 40 arcs, 9 strike-slip faults, 5 rifts, 1 collision crest. Visually
  Earth-like: crisp ridge staircases, trenches along the ocean side of active margins, arcs behind them.
- **Style shares** (by vertex): abyssal plain 48%, hills 6.6%, ridge 2.1%, fracture zone 1.1%, trench 0.8%, island arc
  1.1%, seamounts 3.1%, shield 8.6%, platform 16.7%, young orogen 5.8%, old orogen 5.6%, continental arc 0.2%;
  plateau, rift and strike-slip ~0. 634 specks removed. Ridge styles now form thin continuous lines, and the
  ocean grain is coherent across whole basins (2a: incoherent).
- **Spreading rate** (where > 0, 10.5% of vertices): median 13 mm/yr, p90 19.
- **Proceed and Load:** a fresh 4,000 Myr run (23,496 vertices, 10 plates, 833 features) saved `detail.bin` (478 KB)
  under contract 0.2.0 and loaded it back in 41 ms, matching the live descriptors. The test world was deleted.

**Known limitations:**
- Rifts, strike-slip faults and fracture zones are narrower than the mesh spacing (~150 km), so they rarely
  win a vertex's style; they exist as features, and 2c's profiles will draw them at any resolution.
- The fracture-zone comb is dense (one per transform end). Possible tuning: longer minimum ridge segments.
- Continental arcs mostly lose to young orogen on active margins, since the simulation thickens those margins too.
- **Fixed 2026-12-11 (new planets):** (1) a boundary's feature was decided once per run of one boundary kind, by the
  majority of its points, so a convergent run that reached a continent stayed a trench across it. The crust is now
  classified point by point (convergent: trench where either side is oceanic, collision where both are continental;
  divergent and transform: oceanic only where both sides are), and runs split where it changes. (2) The simulation's
  boundary can sit up to ~150 km inside a continental margin, which cut trenches into the coast (7% of trench points
  on continental crust on "Planet 62523 at 2625 Myr"). A trench point on continental crust now moves toward the
  subducting side, in 10 km steps up to `SideProbeKm`, until it reaches oceanic crust: 4 of 755 points remain.
- Ocean crust age is still noisy at vertex scale, and so is the ocean-floor elevation drawn from it (pre-existing).
  2c could take ocean-floor depth from distance to the ridge instead.

### 4.2.3 Implementation, step 2c: elevation function version 2 (Experimental, 2026-12-11)

The terrain descriptors and features now shape the shared elevation function (§3). Files:
`Scripts/Surface/ElevationFunction.cs` (`ElevationFunction`, now version 2, and `ElevationV2`, the CPU definition),
`Scripts/Surface/Detail/ElevationInputs.cs` (per-vertex and per-triangle inputs), `Shaders/Surface/ElevationV2.hlsl`
(the GPU twin), used by `SurfaceNatural.shader` and `ElevationAgreement.compute`.

    elevation = base' + profiles + detail'

- **base':** the version 1 base (isostatic elevation, interpolated), with open-ocean vertices (themselves and all their
  neighbours oceanic) averaged over three one-ring passes. This removes the ocean floor's vertex-to-vertex speckle
  without moving coastlines.
- **profiles:** a cross-section per feature class, as a function of the great-circle distance d (km) to the nearest
  segment of that class:

  | Class | Profile (km) |
  |---|---|
  | Ridge | slow (≤ 20 mm/yr): axial valley −0.6·G(d/12) with rift mountains +0.2·G((d−25)/10); fast (≥ 80): axial high +0.25·G(d/35); blended by the nearest ridge's rate (the broad swell comes from the ocean province, §4.2.4) |
  | Transform, strike-slip | −0.3·G(d/8) |
  | Fracture zone | −0.12·G(d/6) |
  | Trench | −3·G(d/35), outer rise +0.3·G((d+120)/45) on the subducting side (d signed, + = overriding side); tapered, see below |
  | Volcanic arc | platform +0.4·G(d/70); tapered; wanders sideways by up to 40 km and varies ±30% in size, both as value noise over ~700 km (`ArcWobbleKm`, `ArcSizeVariation`), so it isn't perfectly parallel to its trench. The individual volcanoes are left to finer LODs (user decision, 2026-12-11: a continuous 1 km ridge, +1.0·G(d/35), read as an artificial line beside every trench) |
  | Collision crest | +1.0·G(d/70) |
  | Rift | −1.0·G(d/20) with shoulders +0.4·G((d−40)/15) |

  G(x) = e^(−x²). All amplitudes and widths are first guesses (§9 question 7). They were softened on 2026-12-11
  after the user found the first set too extreme for planetary scale.

  **Taper (trenches and arcs, 2026-12-11, at the user's request):** real trenches are deepest and widest in the
  middle and shallow out toward their ends. Depth scales from 0.15 at a tip to 1, and widths (and the outer rise's
  offset) from 0.4 to 1, as sin(π/2·u), u = distance from the nearer end / min(1500 km, half the feature's length)
  (`ElevationV2.Taper`, `TaperKm`, `TipDepth`, `TipWidth`). Each trench or arc segment carries the taper at both of
  its ends in place of the spreading rate, which these classes don't use: q0·2048 + q1 with q = taper × 1000, an
  integer below 2²¹ and so exact in a float on CPU and GPU (`EncodeTaper` / `DecodeTaper`). A point takes the taper
  interpolated along its nearest segment. On the test planet the 30 trenches are 800 km (25th percentile) to 6,700 km
  long, median 1,600 km, so most never reach full size. Where one trench is split into several features (at plate
  junctions) each piece tapers, so a long subduction zone can pinch at the junction.
- **ocean province:** see §4.2.4; it replaces the simulation's crust age in the ocean-floor depth (abyssal hills are left to finer
  LODs).
- **detail':** continental relief amplitude (weighted by 1 − ocean fraction) (`reliefAmplitudeKm`, interpolated) × noise, × detailReliefKm / 0.6 (so the saved
  terrain setting still scales it; 0.6 = as computed). The noise blends an isotropic fbm with six fbm layers stretched 4×
  along the axes of an icosahedron, weighted by how well each axis matches the local grain (the interpolated tensor
  s·g·gᵀ, which unlike a direction can be interpolated without cancelling). A spatially varying stretch was avoided:
  it distorts more at every finer octave. The noise is evaluated in the planet frame (unit direction × radius /
  wavelength), not the material frame: a final planet doesn't move.

**How the features reach every pixel.** Each triangle lists the feature segments within 250 km of any point of it
(`ElevationInputs.triStart` / `triSeg`, ~8 per triangle on the test planet, at most 82). The shader finds its
triangle with `SV_PrimitiveID` and the CPU with the sampler's locate, and both compute exact distances to those
segments, so features are sharp at any resolution and every LOD sees the same profile. Interpolating per-vertex signed
distances was tried first and rejected: it drew false features wherever the nearest feature changed inside a triangle
(ridge staircase ends, the fracture-zone comb).

**Precision.** GPU `asin` is only good to ~1e-4 rad (~0.5 km), which gave 100 m errors on trench walls. Both sides
now use its series below 0.2 rad. The shader widens profiles narrower than ~2 pixels with their area kept (CPU: no
widening), so they fade instead of aliasing at orbital distance.

**Per vertex, for the sea level and lighting:** the sea level is computed from base' + profiles at the vertices;
the vertex normals use base' alone (the shader's bump adds the profiles and detail per pixel).

**Versions.** `ElevationFunction.Version` = 2, saved in terrain.json by Proceed. A world saved with version 1 keeps
version 1 (the user's existing saves); version 2 needs detail.bin. The inputs are rebuilt on load from the geology
and detail.bin (deterministic; not saved).

**Verified** (2026-12-11; the user's save "Planet 52341 at 1699 Myr", 22,702 vertices, shown in memory with version 2
terrain; the save itself was only read):
- Compiles; the shader compiles with no messages; no console errors.
- **GPU vs CPU** (agreement test, 20,000 random points; height above the base): max 0.77 m, rms 2.4 cm, at 7, 12 and
  16 octaves; **0 land/water differences**. Version 1 unchanged (max 0.7 mm).
- **View vs ground:** 7 octaves vs 28 differ by at most 5.5 m.
- **Cost:** building the inputs takes 0.7 s on load (8,882 segments); redraw 34 ms; CPU `ElevationKm` ~86 µs per point
  (version 1: 20 µs; managed, single thread). GPU frame cost not measured.
- **Visual:** ridge staircases with transforms, fracture zones as small-circle arcs, trenches with outer rises, arcs;
  no false features; no aliasing at orbital distance. Profiles at the vertices range −3.0 to +1.3 km; the sea level
  moves from −1.579 to −1.557 km.

**Known limitations:**
- Ridge axial valleys end in rounded pits where they meet transforms (distance to a segment's endpoint).
- Pinwheel-like spots at trench junctions.
- **Fixed 2026-12-11:** the outer rise was on the overriding (arc) side of every trench. The trench orientation came
  from a plate-membership vote whose side test had the opposite sign to the profile's. Each trench now takes its
  orientation from its own volcanic arc, which PlateFeatures emits right after it, point for point, offset into the
  overriding plate. Checked at the midpoint of all 30 trenches on the test planet: the outer rise is on the
  subducting side in every case.
- The polygonal, contour-like banding on land and sea floor (visible in both versions) predates this step; it comes
  from per-vertex shading, not the elevation function.
- Profiles don't yet depend on the crust's age (e.g. trench depth with the subducting plate's age) or on which side
  of a collision is thicker.


### 4.2.4 Ocean provinces (Experimental, 2026-12-11)

The user's proposal (2026-12-11): treat the ocean floor as provinces either side of each ridge, each with its own
direction, filled with ridge-parallel noise that fades away from the axis. The user decided that the ocean-floor
depth comes from the distance to the ridge, replacing the simulation's crust age, which is noisy at vertex scale.
Google Maps with the ocean hidden is the visual reference (an exposed sea floor must look right for dry planets).

- **Age from ridge distance:** age = distance to the nearest ridge segment / half its spreading rate (at least
  2.5 km/Myr), per vertex in `ElevationInputs.ocean` and exactly per pixel within 250 km of a ridge. The base uses it
  in place of the crust age in `TMath.ElevationKm` (the age term only acts on oceanic crust, so continents are
  unchanged and margins blend by crust fraction), which gives each ridge its swell: about −2.5 km at the axis, sinking
  with √age to about −5.6 km at 150 Myr.
- **Time calibration:** the simulation's plates spread several times slower than Earth's (median ~16 mm/yr full rate
  on the test planet), which made the median ocean floor 366 Myr old and every swell a narrow band. The detail pass
  scales spreading rates so the median ocean-floor age is 60 Myr (Earth's mean is ~60 Myr), at most 10×
  (`ElevationV2.TargetMedianAgeMyr`, `MaxRateScale`; the factor is `ElevationInputs.rateScale`). Relative rates, and
  so which ridges are fast or slow, are kept; the scaled rate also sets each ridge's character (slow and rough vs
  fast and smooth). This is a look decision, not a simulation fix: the simulation's own rates stay in geology.bin.
- **Abyssal hills: deferred to finer LODs** (user decision, 2026-12-11). A first version (ridge-parallel ridged
  noise at 94 km and finer, 0.2–0.45 km, fading with age) was built and removed: at this scale the hills (~90 m rms)
  couldn't be seen next to the profiles, and real abyssal hills (1–10 km wide, 50–300 m high) are only tall enough to
  notice at finer LODs, where transforms and overlapping spreading centres also break them up. The data they need
  stays available: the sea-floor age and scaled spreading rate (`ElevationInputs.ocean`), the ridge-parallel grain,
  the ridge, transform and fracture-zone segments, and the AbyssalHills / AbyssalPlain styles. At this level the
  ocean floor gets no noise (continental detail is weighted by 1 − ocean fraction).
- **Fracture zones per province:** fracture zones now run up to 3000 km (was 800), along small circles of their plate
  pair's rotation, and are cut where they leave their ridge's province: the sea floor nearer to a ridge of their own
  plate pair than to any other ridge (`PlateFeatures.TrimToProvinces`). Without that cut, fracture zones of different
  plate pairs crossed in a grid.

**Verified** (2026-12-11; fresh planet, seed 52341, 4000 Myr, 23,496 vertices, saved as the test world
"Province test (delete me)"):
- Compiles; both shaders compile with no messages; no console errors.
- **Agreement test** (20,000 points, after the trench taper and with the hills removed): GPU vs CPU max 0.42 m,
  rms 1.3 cm at 7, 12 and 16 octaves; 0 land/water differences; version 1 unchanged (< 1 mm). View (7 octaves) vs
  ground (28): max 3.7 m. CPU cost ~87 µs per point (managed, single thread).
- **Depths:** rate scale 6.1; ocean-floor age median 60 Myr, 90th percentile 201 Myr; ocean depth median −4.2 km
  (5th–95th percentile −5.9 to −1.2 km). Before the calibration the median was −5.3 km, with a quarter of the ocean
  at the age cap.
- **Fracture zones:** 4,443 segments after the province cut, from 7,095. Regional maps show one parallel family
  per province, without the crossing grid.
- **Visual:** broad ridge swells, ringed by contours, in the Exaggerated relief map.

**Inspection map:** *Exaggerated relief* in the flat map overlay (`Surface/Editor/ReliefMapView.cs`) shows the
elevation function itself, per pixel at the view's octave count: a depth ramp below sea level and a height ramp
above, each over its own range, 500 m contours (2.5 km stronger), the coastline in black and a 40× hillshade. It
builds in ~2 s at 512×256 on all cores. The Relief geography map shows where the coast falls; this one shows the
terrain.

**Known limitations:**
- Isolated vertices of thicker crust in the ocean show as pyramids (straight-line interpolation over ~150 km
  triangles), and contour-like polygonal banding remains (the same cause). A smooth interpolation of the base, with
  per-vertex gradients, would fix both; it isn't built.
- The calibration uses one factor for the whole planet; a planet with no ocean-floor ridges gets no calibration.

The raw indices (orogeny, extension and so on) stay in `geology.bin` as the pass's inputs. Later systems should read
the descriptors above instead. Whether they stay in the contract long-term is in §9.

### 4.3 Erosion and continental margins (Experimental, 2026-12-12; elevation function version 4)

**Problem.** The tectonics simulation has no erosion to sea level, and continents end in steep, uniformly thick
blocks (median ~40 km). On the Earth-like showcase planet (seed 31415, 4000 Myr) the land stood a median 3.0 km
above sea level, with no shelves, and the formation climate turned half the land to ice.

**Decided (user, 2026-12-12): in the detail pass, not in tectonics.** The pass knows the final water amount and
sea level; shelves (Earth's average ~80 km wide) are narrower than the mesh spacing (~150 km), so the pass would have
to reshape them anyway; and tectonics stays unchanged (no re-baselining). What is given up: erosion feeding back into
the simulation over time. Shelf width follows the margin type, using the fitted plates and features, and sediment
never crosses a plate boundary (user requirement).

**Method** (`Surface/Detail/MarginErosion.cs`, run by `FinalDetailPass.AddMargins` before the formation climate,
only for terrain version ≥ 4):
1. **Margin type** of each vertex within 400 km of a continent's edge (crust fraction 0.5), from features nearby:
   trench within 300 km → active; transform or strike-slip within 200 km → transform; ridge or rift within 300 km →
   young rift; otherwise passive.
2. **Passive-margin stretching:** each oceanic vertex next to the continent (same plate) is thickened to 35% of the
   way to its continental neighbours' thickness, taking the material from them (conserved; never below 25 km).
3. **Erosion** of continental land: height above sea H = Hb + (H₀ − Hb)·max(exp(−t/150 Myr), 0.1), where t is the
   time since the last mountain building (`lastOrogenyMyr`; the crust's age if never) and the base level Hb rises from
   0 at the coast to 0.45 km inland (scale 1000 km; rivers need a gradient). The 0.1 floor keeps a trace of old
   relief, so interiors follow the geology rather than the coast distance. The crust is thinned until the isostatic
   elevation (`TMath.ElevationKm`) gives H, never below 25 km.
4. **Routing:** priority flood from the ocean (interior basins spill; below-sea basins under 0.5% of the surface are
   lakes and are drained through). Eroded crust becomes sediment by mass (2.8 → 2.4 g/cm³) and is summed down the
   drainage to river mouths. Routing is downhill, not to the nearest coast, so mountains near active margins can
   drain to the passive side.
5. **Deposition** at each mouth, over marine vertices of the mouth's plate only, nearest first: passive: shelf filled
   to 130 m below sea level out to 350 km; then the continental rise (to 1.5 km below sea level, at most 4 km thick,
   within 1200 km); then a deep-sea fan (exp(−d/800 km) weighting, within 2500 km, same depth cap). Transform and
   young rift: the mouth vertex filled to 1 km below sea level (upper slope), then rise and fan. Active: the mouth
   filled to 1 km below sea level (forearc), the rest subducted. Anything the plate's ocean can't hold is recycled
   into subduction (Earth's deep-sea sediment mostly is). Sediment raises the floor 0.4 km per km (Airy, under water).
6. **Sea level** depends on the result and the result on it, so it is solved: bisection (18 steps) on S such that
   the water over the resulting surface gives S.

Saved in `detail.bin` (contract 0.5.0; 0.4.0 files still read, without these sections): `margins.crustChangeKm` (thickness change from stretching and erosion, km),
`margins.sedimentKm` (km), `margins.type` (`MarginType`), and the volumes and solved sea level in the header. The
geology's crust thickness stays as tectonics left it; `ElevationInputs.Build` adds the change and the sediment for
version 4. Open-ocean smoothing skips vertices with margin changes (it flattened the shelves into the deep floor).

**Verification** (showcase planet "Showcase 31415 (Earth-like)", 25,794 vertices, 1 Earth ocean, 14 °C; computed in
memory, the save unchanged):
- **Compiles**; no console errors. **Deterministic:** two runs identical at every vertex. **detail.bin round trip:**
  exact (1.5 MB). **Agreement test** (20,000 points, version 4): GPU vs CPU max 0.76 m, 0 land/water differences.
- **Heights:** land height above sea level p10/50/90/max 0.39/0.61/1.04/2.63 km (before 2.25/3.02/4.14). Land 20.2%
  of the surface (unchanged). Shelf (0–300 m deep) 1.6% of the surface (before 0.1%), almost all on passive margins.
- **Volumes:** 1.6e9 km³ of crust eroded; ~8e7 km³ of sediment stays on the margins, the rest is recycled into
  subduction; sea level rises only ~0.1 km. Sediment wedges up to 15 km thick.
- **Climate on the lowered land:** land mean temperature median 19 °C (before −20 °C), warmest month median 26 °C,
  precipitation median 511 mm/yr, 23% of land under 250 mm/yr, no ice (no land near the poles on this seed).
- **Cost:** ~1.8 s for this step (20 sea-level evaluations); the whole detail pass ~10.5 s at Proceed (the climate
  is most of it).

**Known limitations:**
- **The low sea level is inherited.** This planet's oceans cover 80% of the surface (Earth 71%), so 1 Earth ocean
  fills them only to 1.3 km below the ridge datum. Erosion therefore has to thin the crust a lot: 921 vertices reach
  the 25 km floor. More water, or more continental crust from tectonics, would keep the crust thicker. Which knob,
  and whether to change defaults, is §9 question 10.
- **Shelves are one vertex wide** at this mesh spacing and barely read from orbit. Drawing them finer than the mesh
  (from distance to the coast, like the ocean depth from the ridge) belongs to the coastline step (§7).
- **Not in the tectonics preview yet.** The planet seen before Proceed is the uneroded one. Running this step in the
  preview needs the plate fit on the live mesh (~2.5 s with the descriptors), so it can't run every frame; a
  paused-only or background version is unbuilt.
- The sediment routing ignores lakes (it passes through them) and is replaced by hydrology later.
- All constants are first guesses.

### 4.3.1 Version 5: erosion keeps the long-wavelength shape (Experimental, 2026-12-12)

The user chose option (a) of §9 question 11. Land height above sea H₀ is split into a long-wavelength part L (repeated
one-ring averages over continental land only, ≈ a Gaussian of 600 km, `MarginErosion.LongWave`) and the rest r. They
decay separately: H = max(0, k_L·L + k_S·r)·(1 − e^(−d/200 km)), with d the distance from the coast,
k_L = max(e^(−t/300 Myr), 0.2) and k_S as in version 4. The coast-distance base level of version 4 is gone. The
elevation function itself is version 4's; only the stored margins differ. Version 4 worlds keep the old rule.

**Result** (the user's save "Planet 31415 at 2704 Myr", 24,748 vertices, recomputed in memory at version 5):
- Erosion and sea level: 7.8e8 km³ of crust eroded. Sea level −1.14 → −0.75 km. 94 vertices at the 25 km floor.
- Land height above sea level: p10/50/90 0.12/0.31/1.08 km.
- Drainage **barely changed**:
  - the largest basin is 1.9% of the land, the five largest 8.9%;
  - closed basins cover 2.4% of the land;
  - 319 trunk mouths; 36 lakes covering 2.6 M km².
- **Why:** the dome is already in the uneroded surface. Tectonics leaves continents thickest inland, so before erosion
  the mean land height rises from 1.35 km one cell from the coast to 2.2 km seven cells (~1,000 km) in. Version 5
  keeps that shape, as asked, so drainage stays radial. Removing version 4's base level did not remove the dome.
- **Physical reading:** on Earth, large basins come from two things. One is tectonic rims and sags (an Andes on one
  side, cratonic sag basins). The other is drainage integration by erosion itself: a larger river incises faster,
  lowers its valley and captures its neighbours (headward capture). Neither process is modelled: §4.3 lowers each
  vertex independently of the water flowing through it.

### 4.3.2 Drainage integration by stream power (removed 2026-12-12; record only)

**Removed** at the user's request once §4.3.3 showed it adds nothing; the code is in git history only. What was
tried: the user chose option (d) of §9 question 11. `MarginErosion.IntegrateDrainage` (version 5 only): implicit
stream-power incision (Braun–Willett, n = 1, m = 0.5), `IntegrationSteps` = 20 steps. Each step re-routes the land
(priority flood, steepest descent on the filled surface), so a valley that deepens faster can capture its
neighbours. Per step h ← (h + F·h_r)/(1 + F), F = (strength / steps)·√(A / 10⁶ km²)·(150 km / L). The vertex never
drops below S + (1 − cap)·(its height above sea before incision). The new elevation is reached by thinning the crust,
and the removed crust joins the sediment. Cost: the sea level is solved without integration first, then integration
is added in up to 4 fixed-point iterations of the sea level. That adds ~1–2 s at Proceed; inside every bisection
step it added ~10 s.

**Sweep** ("Planet 31415 at 2704 Myr", margins only; basins from area-only routing, so no climate; Earth for
reference: largest basin ~4.7% of the land, five largest ~14%):

| Strength | Cap | `LongResidual` | Largest | Five largest | Land height p50 | Notes |
|---|---|---|---|---|---|---|
| 0 | — | 0.2 | 2.2% | 9.7% | 0.33 km | version 5 without integration |
| 10 | none | 0.2 | 3.9% | 13.2% | 0.14 km | 10% of the land drowned |
| 30 | none | 0.2 | 2.8% | 13.1% | 0.01 km | 44% of the land drowned |
| 10 | 0.5 | 0.2 | 2.5% | 10.5% | 0.21 km | |
| 30 | 0.5 | 0.2 | 2.2% | 9.3% | 0.17 km | |
| 10 | 0.8 | 0.35 | 2.6% | 10.9% | 0.26 km | |
| 20 | 0.8 | 0.35 | 2.4% | 9.8% | 0.14 km | |
| 20 | 0.9 | 0.5 | 2.8% | 11.5% | 0.13 km | |

**Finding:** without uplift to balance it, incision strong enough to integrate the drainage also wears the land down
to the sea. Capped, it adds only ~1 point to the five largest basins. On a dome, flow lines diverge; capture needs
valleys to deepen sideways by more than the dome's radial drop (~0.1–0.15 km per cell). The root cause is the dome
that tectonics leaves (§4.3.1). (§4.3.3 later showed the dome came from an erosion-clock bug instead.)

### 4.3.3 Erosion clock fix and continental thermal state (Experimental, 2026-12-12; version 5)

The user chose the detail-pass version of the thermal subsidence. Two changes, both for version 5 only:
- **Erosion clock (bug fix).** Versions 4 and earlier fed `lastOrogenyMyr`, which is the simulation *time* of the
  last orogeny (GEOLOGICAL_OUTPUT.md), into the erosion as if it were the time *since* it. Erosion was therefore
  inverted for crust with a recorded orogeny: recent belts were worn flat and ancient ones kept high.
  `TerrainDescriptorPass` already used `timeMyr − lastOrogenyMyr` correctly. Version 5 uses
  `ContinentalThermal.ThermalAgeMyr`, which is min(crust age, time since the last orogeny). Version 4 keeps the old
  behaviour, so its results stay reproducible.
- **Continental thermal offset** (`ContinentalThermal`): Δ = −A·(1 − e^(−t/τ))·cf, with A = 0.6 km, τ = 100 Myr and
  t the thermal age above. The area-weighted continental mean is subtracted, so average continental height (and land
  area) stays as the tectonics calibration set it; only the pattern changes. It is derived from the geology, added
  to the base in `ElevationInputs.Build` and to the fixed per-vertex term in `MarginErosion`. Nothing is stored.

**Results** ("Planet 31415 at 2704 Myr"; `DrainageMetrics`, area-only routing; Earth: largest basin ~4.7% of the
land, five largest ~14%):

| Surface | Largest | Five largest | Land height p50 | Height by steps from the coast (1 → 7) |
|---|---|---|---|---|
| Uneroded (version 4 inputs) | 4.1% | 14.5% | 2.13 km | 1.57 … 2.47, rising |
| Eroded, version 5 before this fix | 2.2% | 9.7% | 0.33 km | rising (dome) |
| Clock fix only | 3.2% | 14.1% | 0.35 km | 0.39 … 0.74, then falling inland |
| Clock fix + thermal | 3.2% | 14.2% | 0.33 km | 0.45 … 0.77, then falling inland |
| Clock fix + thermal + stream power 3 | 3.2% | 14.2% | 0.31 km | |

**This corrects the diagnosis in §4.3.1:** the uneroded surface already drains like Earth. The inverted erosion
clock created the radial pattern: it flattened young belts, which lie mostly near the margins, and kept old interiors
high. The thermal offset is physically grounded but changes the drainage little. Stream-power integration (§4.3.2)
adds nothing measurable now and has been removed.

**Full pass** (version 5; in memory, the save unchanged):
- Erosion and sea level: sea level −1.14 → −0.77 km; 6.9e8 km³ of crust eroded; margins step 3.3 s.
- Drainage:
  - the largest basin is 3.2% of the land, the five largest 14.3%;
  - maximum discharge 123,000 m³/s (Amazon ~209,000);
  - 278 trunk mouths;
  - closed basins cover 2.8% of the land (Earth ~18–20%, still low).
- Lakes: 27 lakes, 2.4 M km², still too large (§6.3).
- One continent still drains radially. The young orogen on the eastern continent now stays high.
- **Checks:**
  - compiles;
  - margins deterministic (two runs identical, and equal to the full pass);
  - agreement test (20,000 points): 0 land/water differences, GPU vs CPU max 4.6 m, rms 3.6 cm. The earlier 0.76 m
    was measured on another planet; whether version 5 or this planet raised it is not yet checked.
- **Tunables:** `ContinentalThermal.AmplitudeKm`, and `MarginErosion.LongResidual` are static fields until tuning is settled. `Surface/Editor/DrainageMetrics.cs` measures them
  from scripts.

### 4.4 Terrain comparison against Earth (Experimental, 2026-12-13)

`World/Editor/TerrainCompare.cs` (`TerrainCompare.Run(world, folder, octaves, versionOverride)`, from scripts, ~8 s)
renders patches 1,600 km across at 8 km per pixel (gnomonic, hillshade ×8) from the CPU elevation function:
- ten named Earth regions from the Earth baseline (`Docs/World/EARTH_BASELINE.md`): Himalaya, Tibet, Andes, Rockies,
  Appalachians, Canadian Shield, Basin and Range, East African Rift, Norway coast, Sahara platform;
- one patch per terrain style on a generated world: the land vertex at the 75th percentile of relief amplitude for
  that style.

It writes `earth.png`, `generated.png` and `stats.csv`. Per patch: height standard deviation, mean absolute height
difference at 8, 32 and 128 km (d8, d32, d128), a roughness exponent (Hurst, log(d128/d8)/log 16), mean slope and
land share. Output goes to `TectonicsRuns/TerrainCompare/<name>/`.

Version 5 against Earth (showcase planet, seed 31415 at 2,704 Myr): generated relief was smooth domes. The roughness
exponent was 0.87–0.95 against Earth's 0.59–0.75, and mountains had d8 0.04–0.07 km against 0.10–0.12.

### 4.5 Elevation function version 6: smooth base, drainage valleys, terrain-style noise (Experimental, 2026-12-13)

Three changes on top of version 5, in the order they were made: a smooth base, valleys along the stored drainage, and
relief noise by terrain style (land only). No stored data changes: style weights and valley pieces are derived from
the stored `terrainStyle` and hydrology when the planet loads. Older worlds keep their version. CPU `ElevationV6` in
`ElevationFunction.cs`, GPU `EV6_*` in `ElevationV2.hlsl`, same constants. **Decided (2026-12-13, user):** the drawn
terrain may depend on the stored hydrology (valleys).

**Smooth base (replaces version 3's for version 6).** The angular look on land came from the base, not the noise.
- Version 3 blends each vertex's gradient plane with linear weights, so the slope still jumps at every triangle edge. In
  a hillshade of the base alone, single high vertices stand out as pyramids.
- Version 6 draws the base as a **Clough–Tocher surface** of the vertex heights and gradients: each triangle is split at
  its centroid into three cubic Bézier patches, with each edge's cross-derivative linear between its vertices'.
  - It passes through every vertex height and is C1 everywhere: `ElevationAgreementTest.CloughTocherCheck` measures
    derivative jumps of ~0.01% of the mean slope across edges and ~0.1% across the split lines (float rounding).
  - The view lights the base from the surface's own gradient, and the gullies follow it.
- The remaining facets were in the data: neighbouring vertices differ by kilometres, and any surface through them bends
  sharply. So the version 6 base is **low-passed** first: 5 Taubin passes (λ 0.5, μ −0.53), which remove one-vertex
  bumps without shrinking the broad shape. Continents and oceans are each smoothed within themselves; vertices on the
  boundary between continental and oceanic crust (the continental slope) keep their heights.
  - The base feeds climate, erosion and hydrology too, so all of them see the smoothed heights.
  - On the showcase, after rerunning the detail pass: highest vertex 5.63 → 5.53 km, land vertices +0.4%, sea level
    −0.785 → −0.802 km, lakes 27 → 35, land in closed basins 1.6% → 2.1%.

**Valleys along the drainage.** The broad structure of dissected land (50–300 km) comes from the drainage network
rather than from noise, so ranges follow basin divides.
- Pieces (`ElevationInputs.BuildValleys`): at each land vertex v with a receiver r, one quadratic Bézier per incoming
  leg u→v (or from v itself at a source), from the midpoint of u–v through v to the midpoint of v–r. All pieces at v
  end on the same tangent, so tributaries merge into the stem and the stem continues into r's pieces without a kink.
- Catchment A from the stored receivers (climate-free). Depth = s(A)·(0.03 km + 0.7·relief amplitude averaged over the
  leg), s = 0.6 + 0.2·log10(A / 20,000 km²) clamped to 1. Half-width 60 km·(A / 20,000 km²)^0.15, at most 120 km, so
  neighbouring valleys meet and leave ridges at the divides.
- Depth is capped at 0.6 × the leg's height above the sea, so valleys fade out at coasts; it is zero in lake basins
  (any depression not breached), so lake levels stay valid.
- Per pixel: distance to each piece listed for the warped triangle (pieces whose control vertex is in its one-ring,
  within reach; 2.8 per triangle on the showcase), each piece as three chords; profile 1 − smoothstep(distance /
  half-width); the deepest valley wins. Its gradient joins the base's, for the gullies and the view's lighting.
- The detail pass routes drainage on the terrain without valleys; the valleys are added once hydrology exists (on
  Proceed's result and on load). Saved worlds from before need their detail pass rerun to get valleys from current data.

**Relief noise by terrain style.**
- **Grain detail:** version 2's grain-aligned fBm at 0.3 of its strength on land, with 80% of it removed in proportion
  to the style's ridged weight.
- **Ridged multifractal:** kept in the code, scale 0 (a sweep with it at 0.4–2.5 drew crests unrelated to the valleys).
- **Gullies:** stripes aligned down the slope of base and valleys, from 60 km halving for up to 5 octaves. Each octave
  turns with 30% of the previous octaves' own slopes, so side gullies branch off the valley sides. Cells weighted
  exp(−2d²). Amplitude 0.6 × max(relief amplitude, 0.3 km) × dissection; strength rises with slope from 0 on flat
  ground (reached at 0.5%), so lake floors and plains stay smooth.
- Chosen by the user from a sweep of five render variants (c: ridged 0, grain 0.3, gullies 0.6
  from 60 km, valley depth 0.7 of relief).

**Style weights** (ridged, dissection):

| Style | Ridged | Dissection |
|---|---|---|
| Young orogen | 1 | 1 |
| Continental arc | 0.9 | 1 |
| Island arc | 0.8 | 1 |
| Strike-slip | 0.6 | 0.8 |
| Rift | 0.5 | 0.8 |
| Plateau | 0.3 | 0.5 |
| Old orogen | 0.2 | 0.7 |
| Platform | 0 | 0.5 |
| Shield | 0 | 0.25 |

**Measured (showcase, TerrainCompare, d8 km, generated / Earth):** young orogen 0.067 / 0.10–0.12, plateau 0.150 / Tibet
0.114, continental arc 0.051 / Andes 0.120, old orogen 0.021 / Appalachians 0.028, shield 0.024 / 0.015, platform
0.016 / Sahara 0.018, rift 0.036 / East African Rift 0.051. Mountains score lower than Earth at 8 km: the valleys
carry their relief at 50–300 km instead (d128 young orogen 0.715 against Earth's 0.5–1.0).

Tried and changed while tuning:
- The first constants changed nothing measurable.
- Polynomial gully cell weights and full gully feedback gave corduroy stripes and grids.
- Gullies on flat ground (floor 0.4) cut ridges through shallow lake floors and made lowlands twice as rough as Earth's.
- Ridged noise at 2.5 matched Earth's mountain roughness numerically, but looked a level too fine and unrelated to
  the land's structure (user review); the valleys replaced it as the broad structure.
- First valleys (half-width 25 km, depth 0.6 of relief × s from 0.4): median depth 71 m, drawn as scratches on flat
  uplands rather than a ridge-and-valley landscape.

**Known gaps:**
- Valley curves follow the mesh's drainage legs (~150 km) with the base's 50 km warp; at closer LODs they will need
  meanders and finer tributaries from the finer LOD's own routing.
- The continental arc is still smoother than the Andes.
- Lowland patches carry two to three times Earth's relief at 1,000 km (d128); that comes from the base (erosion and
  tectonics), not this pass.

**Checks:**
- Agreement test (EvalV6 kernel, whole height with valleys, 100,000 points): GPU vs CPU rms 3.2 cm, max 5.1 m; no
  land/water differences at 9, 12 or 16 octaves.
- `CloughTocherCheck`: C1 across edges and split lines (above).
- Detail pass on the showcase: 45.4 s (43.1 s at version 5).
- CPU elevation ~120 µs per evaluation in the agreement test (version 5 ~90–110).
- Rendering: about 0–2 ms more per 1080p full-planet frame; wall-clock in the Editor and noisy, not a profiler
  measurement.

#### 4.5.1 Valleys shaped by terrain, rounded ridges (Experimental, 2026-12-13)

Changes after review of variant c. The user's observations: grooves too uniform and too narrow; texture cut off at the
valley edges; a crisscross pattern up close; valleys ending short of lakes in a haze; and polygon rings on flat land.

- **Polygon rings (view only, all final planets).** The land colour texture was sampled in the crust's material
  coordinates. Billions of years of deformation distort them, and they are interpolated per triangle, so the texture
  showed concentric polygons around the vertices. It was found by switching the layers off one at a time. A final
  planet's crust no longer moves, so the texture now uses the position (`SurfaceNatural.shader`, `texPos`). The
  primordial seam pattern still uses material coordinates; it is faint and only on surviving old crust.
- **Width and floor by terrain** (`ElevationInputs.BuildValleys`):
  - Lowland: half-width `ValleyWidthKm·(A/ref)^0.35`, from 16 km and capped at 120 km. A flat floor takes
    `ValleyLowFloor` (0.45) of the width, giving narrow channels widening into broad floors.
  - Mountains: at least `ValleyMountainWidthKm` (85 km). Neighbouring valleys meet, so the land is slopes and
    ridges with V-shaped floors.
  - Platforms: canyons, `ValleyCanyonWidthKm·(A/ref)^0.3` from 18 km, floor 0.1.
  - Plateaus: half canyon, half mountain. As full canyons they read as scratches from orbit.
  - The mountain share comes from style (young orogen 1, arcs 0.8–0.9, old orogen 0.7, plateau 0.8, strike-slip 0.6,
    rift 0.5, shield 0.2), raised with relief. Relief alone missed most ranges: young-orogen relief amplitude has a
    median of 0.5 km on the showcase.
  - Sources start at 0.3 (lowland) to 0.7 (mountain) of the first leg's width.
- **Variation.** Each drainage edge's width varies ±27% and its depth ±15%, keyed by a hash of the edge. That keeps
  consecutive pieces continuous, and ridges wander and vary in height.
- **Rounded ridges** (`ElevationV6.CombineValley` / `EV6_CombineValley`):
  - Pieces combine by a smooth maximum (iq's polynomial) over `ValleyRidgeSoftness` (0.5) × the smaller carve.
  - It applies only in proportion to how much the two slope against each other, so a ridge is rounded while
    consecutive pieces of one valley still join without a bump.
  - Its gradient is the blend of the two, used for lighting and gullies, so the gully texture no longer flips at a
    crease.
- **Gullies.**
  - Feedback is 0: 0.3 turned finer octaves across coarser ones, the crisscross up close.
  - Strength eases in with smoothstep of the slope.
  - Footprint fade starts earlier (`1.5 − 4·footprint·fq`; gone at 3/8 period per pixel).
- **Lakes.**
  - A valley whose receiver is a lake runs on to the lake vertex, under the water, limited by the lake's level (a dry
    basin's floor), so it reaches the shore.
  - The lake surface stays level over most of a shore triangle: its drop toward outside vertices is `(1 − m)^4`
    instead of linear (`Hydrology.WaterLevelKm` and its shader twin). The tilted level had made a wide band of very
    shallow, see-through water, a hazy shore. This affects all lake worlds, version 5 too.

**Checks:**
- Compiles.
- Agreement test (100,000 points): version 6 whole height GPU vs CPU rms 3.0 cm, max 4.6 m; no land/water
  differences at 9/12/16 octaves; 6,647 valley pieces, 2.3 per triangle. CPU cost 116 µs per evaluation.
- Renders before and after (`RenderRegions`, the three showcase regions) and the planet view at the reported spot.
- Not rerun: the Earth roughness comparison (TerrainCompare), the detail pass timing, and erosion and drainage on the
  saved worlds. Version 6 worlds rebuild valleys on load. Erosion was computed against the earlier valleys; small
  difference, not measured.

### 4.6 Erosion prototype on a fine grid (Experimental, editor-only, 2026-12-13)

**Why.** Version 6 builds the terrain from separately designed layers: the tectonic base, drainage valleys and
per-style noise. Each is reasonable, but nothing makes them agree. The result "almost looks right" but doesn't hold up
close: lowland coasts and salt-flat edges follow the smooth base, and the ridges and texture are rules, not
consequences. Earth's landscape is one process at every scale: uplift against erosion and deposition. The user
approved a prototype that simulates that once, on a fine grid. It is the "fine height layer" planned provisionally in
`EARTH_BASELINE.md`. The version 6 work is kept on the branch `terrain-v6-valleys`.

**Prototype** (`World/Editor/ErosionPrototype.cs`; nothing in the game uses it):
- **Grid:** equiangular cube-sphere, N² × 6 cells (N 512: ~19.5 km; N 1024: ~9.8 km). 8 neighbours each, continued
  across face edges.
- **Start:** the version 6 smooth base (Clough–Tocher, no valleys or noise) plus hashed white noise (20 m × (1 +
  relief amplitude)) to seed channels.
- **Each iteration** (dt 0.2 Myr, 120 iterations):
  1. Priority flood from the sea gives an ε-filled surface, the processing order and steepest-descent receivers.
  2. Drainage area by multiple flow directions (share ∝ slope², so channels aren't locked to the 8 grid directions).
  3. Stream-power incision, implicit (Braun and Willett 2013): rate K·A^0.5·S, K 0.6 × style factor (young orogen 1
     … platform 0.4). Closed-basin cells fill 5% of their depth below spill per iteration (sediment).
  4. Hillslope diffusion, D 0.6 km²/Myr × style factor (old orogen 2, young 0.5).
  5. **Uplift balancing erosion at the mesh scale:** the mean height change per mesh vertex (barycentric weights) is
     put back, so the planet keeps its tectonic shape at ~150 km and erosion only organises the relief below it. This
     keeps the hierarchy of `CLAUDE.md`: the finer level elaborates the coarser and doesn't contradict it. Without it
     the rivers cut the land to sea level within the run.
- `Report` renders the three showcase regions (start, eroded, version 6) and roughness statistics by style
  (TerrainCompare's measures). Output in `TectonicsRuns/Erosion/`.

**Results** (showcase, `run6_1024`):

| Style | Eroded d8 / d128 (km) | Version 6 | Earth (comparable) |
|---|---|---|---|
| Young orogen | 0.070 / 0.716 | 0.067 / 0.722 | Himalaya 0.098 / 0.501 |
| Plateau | 0.270 / 1.025 | 0.141 / 0.771 | Tibet 0.114 / 0.667 |
| Continental arc | 0.071 / 0.537 | 0.053 / 0.536 | Andes 0.120 / 0.971 |
| Old orogen | 0.038 / 0.145 | 0.020 / 0.150 | Appalachians 0.028 / 0.295 |
| Shield | 0.082 / 0.416 | 0.025 / 0.302 | Canadian Shield 0.015 / 0.100 |
| Platform | 0.081 / 0.427 | 0.027 / 0.318 | Sahara 0.018 / 0.136 |
| Rift | 0.078 / 0.426 | 0.039 / 0.407 | E. African Rift 0.051 / 0.360 |

- **Better:** coherent branching valley networks with ridges between them, valleys widening downstream and merging,
  and ragged coasts where valleys meet the sea, all from one process. Mountains match Earth's roughness about as well
  as version 6.
- **Worse:** everything is dissected about equally, so shields, platforms and plateaus are three to five times too
  rough at 8 km. Earth's low-relief regions are flat because they are resistant, dry or depositional, and the
  prototype has none of that yet: the style factors are too mild, and there's no transport-limited deposition on
  plains. The mesh-scale restore also regrows relief wherever erosion happens. Faint diagonal streaking remains at
  19.5 km; at 9.8 km it is much weaker.

**Costs** (single editor process, plain C# with `Parallel.For`, not Burst): N 512: build 3.5 s, erosion 83–104 s. N
1024: build 13.5 s, erosion 560 s. That's too slow for Proceed as it stands. The priority flood and the drainage
accumulation are single-threaded, and Burst jobs or a compute shader would be the next step. Memory at N 1024: about
0.7 GB during the run (neighbour tables); not measured.

#### 4.6.1 Flat regions and the coast (Experimental, 2026-12-13)

Added to the prototype, all at N 512 (19.5 km), K 0.6, D 0.6, 120 iterations of 0.2 Myr:
- **Erodibility and diffusivity by terrain style.** Young belts and arcs cut fastest (K × 1); shields (× 0.15) and
  platforms (× 0.12) resist. Old orogens, shields and platforms diffuse more (rounded, low relief).
- **Water, not area, cuts valleys.** Discharge is area × formation precipitation / 700 mm/yr (clamped 0.02–3), so dry
  regions barely incise.
- **Transport-limited deposition** (Yuan et al. 2019, G = 1): eroded material travels down the routing and settles
  where discharge is large and flow slow; a cell never aggrades above where it was before the step (or a closed basin
  above its spill level), and at the coast the load passes to the sea.
- **Restoring uplift by style.** The mesh-scale restore (uplift balancing erosion) applies fully in young belts, arcs
  and plateaus, partly in rifts (0.6), strike-slip (0.7) and old orogens (0.4), and not at all on shields and platforms,
  which simply wear down. Interpolated between vertices.
- **Restoring capped.** Uplift never lifts a cell above its start + 0.3 × the local relief amplitude.

**The coastal rim.** Earlier runs grew a narrow, sharp ridge along coasts, with a steep drop to the sea and drainage
blocked behind it. Isolating it:
- Deposition off: rim stays. Drowned cells excluded from the restore: rim stays.
- Restore off: no rim, but mountains and plateaus are planed nearly to sea level in 24 Myr.
- The worst case (showcase, 13.6°N 118.9°W) is a real coastal belt in the tectonic data, young orogen and continental
  arc about 0.4 km high, not a lowland. Its flanks eroded steeply toward the sea, and the restore put the lost height
  back on the crest, which rose from 0.38 to 0.81 km.
- The cap fixed it: the belt is now a low dissected range (run13).

| Style | run6_1024 (no style factors) | run13 (all of the above) | Earth (d8 km) |
|---|---|---|---|
| Young orogen | 0.070 | 0.057 | Himalaya 0.098 |
| Plateau | 0.270 | 0.109 | Tibet 0.114 |
| Continental arc | 0.071 | 0.043 | Andes 0.120 |
| Old orogen | 0.038 | 0.016 | Appalachians 0.028 |
| Shield | 0.082 | 0.025 | Canadian Shield 0.015 |
| Platform | 0.081 | 0.025 | Sahara 0.018 |
| Rift | 0.078 | 0.031 | E. African Rift 0.051 |

run6_1024 is at 9.8 km cells; run13 at 19.5 km, so the two columns are not strictly comparable. Low-relief styles are
now within 1.4–1.7× of Earth (from 4–5×); the plateau matches; young belts and arcs are now too smooth (0.5–0.6× of
Earth), so their erodibility or their restore needs to go up. Results in `TectonicsRuns/Erosion/run7`–`run13`.

**Erosion previews (2026-12-13).** `ErosionPrototype.BuildPreviews` eroded the seven version 6 test worlds at N 1024
(9.8 km) and saved each as "… (erosion preview)" with the eroded grid as its height raster, the Earth baseline's
measured-planet path (`MeasuredRelief`, `relief.bin`, 2160 rows), so the view, climate and hydrology run on the eroded
heights. Erosion 280–600 s per world, detail pass 11–24 s. The user's verdict: it reads much cleaner as a whole than
the noise-based version 6, despite having no detail below the grid. This is the direction (§4.6.2).

**Open:**
- Young belts and arcs too smooth after the cap; old orogens and rifts too.
- A 9.8 km (N 1024) run with these settings.
- Plateau interiors (internally drained, not dissected).
- Whether to store the layer or recompute it.
- How the view and the elevation function use it (as Earth's relief raster).
- Speed.

#### 4.6.2 The erosion layer in the detail pass (approved 2026-12-13; version 7 built, Experimental)

Making the grid erosion part of "Proceed with this Planet" instead of the version 6 valleys and gullies. It changes the
detail pass's architecture and adds a file to saved worlds, so it needs approval (CLAUDE.md, Decision Authority).

**Order of the pass:**
1. Terrain descriptors, plates and features, as now.
2. The smooth version 6 base (Clough–Tocher over the smoothed vertex heights), without valleys or gullies.
3. A first formation climate on that base (already run once before erosion, for the sediment rule of §4.3).
4. Grid erosion (this section's model) on a cube-sphere grid, driven by that climate's precipitation and the stored
   terrain styles.
5. Margins and shelves, the formation climate and hydrology on the eroded heights, as the measured-planet path does for
   Earth (vertex means of the layer, routing along its floors).

**Stored data:** the eroded heights as a new world file beside detail.bin, as int16 metres on the cube-sphere grid
(N 1024: 6 × 1024² × 2 bytes = 12.6 MB, against 18.7 MB for the equirectangular 2160-row raster Earth uses, and no
crowding at the poles). It is derived data, but it costs minutes to recompute, so it is stored, not rebuilt on load
(CLAUDE.md: loading must not repeat expensive generation). Earth's `relief.bin` stays as it is, or moves to the same
grid later. Versioned as elevation function version 7; version 6 and older worlds load unchanged.

**Detail below the grid:** the version 6 terrain-style noise, added on top of the layer only at wavelengths below about
20 km and faded out from orbit, so close-ups get texture without changing what is seen from space. Per-style mountain
character then comes from the erosion parameters at large scales and from this noise at small ones.

**Speed:** now 280–600 s per world at N 1024 in managed C#, with the priority flood and the drainage accumulation
single-threaded. Moving the loops to Burst jobs should give several times that (not measured); the target is under
about two minutes per planet, which fits the provisional "several minutes of initial generation" budget. Compute
shaders are the further option if needed.

**What it replaces:** the version 6 drainage valleys and gullies (kept in code for version 6 worlds) and the mesh-scale
margin erosion's role in shaping land relief (its sediment and shelf accounting stay until the grid model covers them).

**As built (2026-12-13), elevation function version 7** (`Surface/Detail/GridErosion.cs`, `FinalDetailPass.AddGridErosion`):
- Proceed runs the version 6 pass (margins, formation climate, hydrology), then the grid erosion on the version 6
  base driven by that climate and sea level, then the formation climate and hydrology again on the eroded heights.
  New planets default to version 7; older worlds load unchanged.
- Model and settings are the prototype's (§4.6.1): N 1024, 120 × 0.2 Myr, K 0.6, D 0.6, style factors, rain-weighted
  discharge, deposition G 1, restoring by style with the 0.3 × relief cap. The initial roughness is seeded from the
  geology's seed.
- **Deviation from the approved storage:** the eroded heights are stored as the Earth baseline's equirectangular raster
  (`relief.bin`, 2160 rows, int16 m, 18.7 MB) through `MeasuredRelief`, not as a cube-sphere file (12.6 MB). That
  reused the view, saving, loading and hydrology paths with no new format code. Moving to a cube-sphere file is open.
  A version 7 world is therefore a "measured planet" to the rest of the code: its elevation function samples the
  raster, and rerunning its detail pass keeps the layer (no second erosion).
- **Sub-grid noise (built 2026-12-13, `ElevationV7`):** additive fbm from ~23 km down (lattice at the detail frequency
  × 2⁶, as many octaves as the caller's detail octaves, faded per pixel in the view), added to the raster on CPU and GPU.
  Its amplitude is 0.025 km + 1.2 × the raster's local standard deviation over ±3 cells, computed once per raster
  (`MeasuredRelief.DetailAmplitudeKm`) and carried to the view in the relief texture's second channel. Flats, lake
  floors and salt pans get faint texture and ragged shores; rough terrain gets more. Only rasters tagged as the eroded
  grid (`MeasuredRelief.Generated`) get it: Earth's measured relief stays untouched. Version 7 worlds pick it up on
  load (nothing stored).
  - **Per-style character:** the noise blends toward ridged noise (`ElevationV6.Ridged`, weight
    `ElevationV7.RidgedScale` 1.5) by the terrain style's ridged share, interpolated on the warped base's triangle as
    in version 6 (`ElevationV7.StyleAt`; the view's `EV6_StyleAt`). Young belts and arcs get sharp crests; shields,
    platforms and plains keep the soft fbm. Version 7 keeps the style for eroded rasters (Earth has none).
  - **Agreement test** (`ElevationAgreementTest`, kernel `EvalV7`), showcase planet, 100,000 points: GPU vs CPU
    1.7 m rms, 41 m max, 5–6 land/water differences. The noise agrees exactly; the residual is in reading the raster:
    it remains with no noise and with a hand-written bilinear in place of the texture unit's, so it comes from the
    GPU's fast `asin`/`atan2` placing a point a few percent of a 9.8 km cell off. It shows on steep slopes (the worst,
    a −4 km sea-floor scarp) and shifts the view's terrain by a fraction of a cell: accepted, not a defect.
- **Speed** (one serial Burst job for the priority flood and one for the routing; receivers, diffusion and restoring in
  parallel jobs; the flood seeded from coastal sea cells only): erosion 26–107 s per world at N 1024, against 280–630 s
  for the prototype; grid build 12.5 s (managed, parallel); whole detail pass 101–189 s on the seven test worlds. Two
  runs on the same inputs give identical rasters. The routing was dominated by `math.pow` until the defaults (flow
  exponent 2, m 0.5) got fast paths.
- **Test worlds:** the seven version 6 worlds rebuilt as "… (terrain v7)" (`ErosionPrototype.RebuildWorlds`); the version 6
  worlds stay as the sources for rebuilding after changes to the erosion.
- **Tuning note:** at N 1024 the 8 km roughness of young belts stays about 0.06 km (Himalaya 0.098) even with 2.5× the
  erodibility and crest room (`TectonicsRuns/Erosion/tune1024`): the 9.8 km grid can't hold relief at that scale, which
  is the sub-grid noise's job.

**Open within the proposal:**
- Grid resolution: N 1024 (9.8 km) as the default, or N 2048 (4.9 km, 50 MB, ~4× the time) for close-up quality.
- Whether the hydrology's mesh-scale rivers should then come from the grid's drainage (more consistent) or stay as now.
- Fixed seed per world for the erosion's initial roughness (reproducibility).

## 5. Formation climate

A coarse climate, computed once by Proceed to shape terrain and drainage (step 4). It is not the gameplay climate:
that is a later system, which reads the fixed geography and never changes it (§1, §6.1).

**Decided (user, 2026-12-11):**
- The wind-carried moisture model (not latitude bands only); results stored in detail.bin.
- Ice is computed only if the temperature distribution allows it somewhere on the planet, and then only its extent is
  recorded (terrain effects such as fjords wait for the coastline step, §7). Ice comes from moisture, temperature and
  elevation together. Users set the planet's overall temperature before leaving the tectonics stage, and the
  formation climate follows that setting.
- An orbit and spin model replaces the single tilt setting: orbit shape, spin modes including tidal locking, and the
  pole's position on the finished geography (§5.1). It belongs to the environment and Proceed stage; tectonics doesn't
  depend on rotation.
- **Orbits are circular by default** (eccentricity 0). Strong seasons make the game harder, since life has to survive
  the whole year and testing a biological system over a year is slow; the inspector warns when the orbit is oval.
- **The view shows the real spin axis:** the drawn globe spins about its tilted axis, and changing the day length
  sets the view spin to match (§5.1). The view spin stays separately adjustable.
- **Moisture:** dry deserts are wanted, but continents shouldn't be mostly desert whatever the ocean area. Storm
  mixing and soil-water evaporation were added (2026-12-11); the mountain barrier effect is kept as it is for now.
- **Seasons during gameplay:** players need an estimate of how their world changes over a year, not a detailed
  simulation. The later gameplay climate should run a seasonal check periodically, together with the other climate
  checks terraforming needs. If a full-year computation is ever too slow for interactive use, show a single moment
  first and finish the year in the background. The formation climate itself costs ~6 s once, at Proceed, so it
  computes the full year directly. It is already a fast seasonal estimate, not a weather simulation: a year is 12
  monthly temperature steps and 4 seasons of moisture transport, each season brought to its typical state.

### 5.1 Implementation, step 3 (Experimental, 2026-12-11, version 2)

`Scripts/Surface/Detail/FormationClimate.cs`, called by `FinalDetailPass` (World) at Proceed and, for a world whose
detail.bin predates it, on load. Inputs (`PlanetEnvironment.FormationClimateInputsAt(t)`): the global sea-level
temperature (the Surface climate's basin temperature) and liquid water at the chosen moment, total pressure, star
flux, planetary albedo, the orbit and spin settings, and the final elevation at the vertices (base' + profiles, §4.2.3).

**Orbit and spin settings** (environment, *Orbit & spin*, saved with the world; environment.json version 2, older
files migrate: a tilt above 90° becomes retrograde spin):
- Year length (days), eccentricity (0–0.9, default 0), season of periapsis (solar longitude, Earth 283°).
- Spin: *Free* (day length), *Tidally locked* (one face to the star, as the Moon to Earth) or *3:2 resonance*
  (Mercury: three turns per two orbits). Tilt 0–90° and a separate *retrograde* switch.
- Pole position: the latitude and longitude on the finished geography where the north spin pole lies, and a facing
  angle about it (for a locked planet, which longitude faces the star).
- **View (display only):** the globe is drawn with the chosen pole on its spin axis, the axis tilted from the orbit's
  normal (the planet object's +Y) by the axial tilt, and the spin runs backwards when retrograde
  (`PlanetTectonicsMesh.SetDisplayOrientation(axisTilt, orientation, retrograde)`, set by the environment). The sun
  stays in the orbit plane; the axis leans toward it at the northern summer solstice and away at the winter one, so
  the season is shown by the tilt (`PlanetEnvironment.DisplayAxisTilt`; the year phase now uses the year-length
  setting). Changing the rotation period (day length, or the year for a locked or 3:2 planet) sets *View: spin* to
  weather clock ÷ rotation period (Earth at 6 h/s: 0.25 turns/s); afterwards it is freely adjustable.

**Steps:**
- **Sea level:** the level that holds the liquid water over the vertex elevations (bisection).
- **Sunlight:** 12 months from the northern spring equinox, Kepler orbit (flux ∝ 1/r²; scaled so the yearly mean is
  1361 W/m² × star flux). Fast free spin uses the analytic daily mean (6 samples per month); locked, resonant and slow
  planets are sampled 48 times per month with the point under the star moving at orbital minus spin rate (two years
  for 3:2).
- **Temperature:** an energy balance per vertex. Heat capacity: 60 m ocean mixed layer, or land (and sea ice below
  −1.8 °C). Outgoing radiation A + 2 W/m²/K × T. Heat spreads with D = 0.33 W/m²/K × pressure (at least 0.03) on the
  unit sphere, discretised as the cotangent Laplacian (weight D/√3 per edge on an equilateral mesh, so independent of
  resolution). Ice-albedo feedback: planetary albedo +0.3 where the surface (after the lapse rate) is 10 K below
  freezing, ramping from 0 at freezing. The yearly-mean steady state is solved first (6 rounds, recalibrating A so the
  global mean equals the setting), then two years of monthly implicit steps by conjugate gradients; the second year
  is kept, and a final uniform shift restores the exact mean. Then −6.5 K per km above sea level.
- **Circulation, per season:** for a rotating planet, cells per hemisphere = round(3·√(1/rotation days)), 1–8
  (Earth 3), arranged about the season's warmest latitude band (rising air follows the sun: monsoon-like shifts).
  Tidally locked: surface flow toward the point under the star, rising there and sinking on the night side.
- **Moisture, per season:** semi-Lagrangian steps along the wind (a step is the time to cross one mesh spacing at
  7 m/s, ~6 h at 23k vertices), evaporation from open water toward saturation (~7 %/K), rain-out by uplift, climbing
  and excess, run for two cycles of four seasons; the second is kept and scaled so the global mean is
  1000 mm/yr × e^(0.02·(T − 288 K)) × min(1, ocean fraction / 0.3). Added 2026-12-11:
  - **Storm mixing:** eddy diffusion of moisture, 10⁶ m²/s × pressure (0.1–3 bar) in the mid-latitude storm belts,
    35 % of that in the tropics and near the poles (shape sin²(2·latitude) in the spin frame; uniform on a locked
    planet). Applied implicitly every 16 steps (conjugate gradients, cotangent weights); conserves total moisture.
  - **Soil water:** each land vertex keeps a bucket (4 model units, ~120 mm at Earth calibration) filled by rain.
    Evaporation = 0.6 × the open-water rate × wetness (bucket fill) × how far the air is from saturation, a tenth of
    that on frozen ground; overflow runs off; 0.2 % drains per step. This replaces the fixed 35 % recycling: wet
    regions pass moisture inland, dry ground gives little back.
- **Ice (land):** only if some land month is below +2 °C. Snow = monthly precipitation × the snow share (all snow
  below −2 °C, all rain above +2 °C); melt by positive degree-days (4 mm water per degree-day, monthly temperature
  spread σ = 4.5 K, Calov and Greve 2005). A lasting surplus of 30 mm/yr or more gives full ice (over the
  formation timescale even a thin surplus builds a sheet; Antarctica's interior receives ~50 mm/yr). So cold dry
  interiors stay ice-free (as Siberia did in the last ice age), and high mountains ice over where it snows enough.

**Stored** in detail.bin (terrain descriptor contract 0.4.0): `climate.temperatureK` (yearly mean),
`climate.warmestMonthK`, `climate.coldestMonthK`, `climate.precipitationMmYr`, `climate.precipitationSeasonMmYr`
(four seasons from the northern spring equinox), `climate.windMs` (yearly mean, tangent, m/s), `climate.iceFraction`
(only when ice is possible). The header records the sea level used, the mean temperature, the cell count and whether
ice exists. A detail.bin with an older contract is recomputed on load and not written back.

**Map views** (flat map overlay, final planet): *Formation temperature*, *Warmest month*, *Coldest month*,
*Precipitation* (logarithmic, 50–4000 mm/yr), *Wind & ice*; the coastline in black (`Surface/Editor/ClimateMapViews.cs`).

**Verified** (2026-12-11, the user's world "Planet 62523 at 2625 Myr": 29 % land, average land 2.1 km above sea
level; its saved environment is 33 °C, tilt 78°):
- Compiles; no console errors. Two runs give identical results. detail.bin round trip exact (1.37 MB). Loading the
  world recomputes the climate (contract 0.3.0 file) in 4.6 s and leaves its files untouched.
- Cost ~6 s (sunlight 0.2, temperature 1.5, moisture 2.5, plus setup), managed C#, parallel. Storm mixing every 8
  steps instead of 16 cost 1 s more with nearly the same result.
- **Moisture with storm mixing and soil water** (Earth-like, circular orbit): land precipitation p10 / median / p90
  64 / 366 / 1842 mm/yr (before: 7 / 184 / 1808); 40 % of land under 250 mm/yr (Earth ~30 %; this planet's land is
  a 2 km plateau). Mean by distance from the coast: 2368 mm/yr within ~300 km (the climb onto the plateau), 521 at
  450–750 km, 455 at 0.9–1.5 Mm, 390 at 1.6–3 Mm. Land by latitude: tropics 1200–1350 mm/yr, subtropics 220–370.
  Land ice 9.4 % (before 5.3 %; Earth ~10 %). At 5 °C: median 60 mm/yr, 70 % under 250, ice 45 %; at −15 °C:
  median 10, ice 46 %; the saved 33 °C: median 302, 41 % under 250, no ice. Deterministic.
- **View:** at tilt 78.2° and the solstice, the drawn axis leans 78.2° and the sun stands over 78.20° latitude (as the
  season formula); the chosen pole lies on the drawn axis (0.000°). A 12 h day set the view spin to 0.5 turns/s,
  24 h to 0.25 (weather clock 6 h/s).
- **Earth-like** (15 °C, tilt 23.4°, same geography), sea-level zonal means: equator 29 °C; 70–90° −8 °C (north,
  mostly ocean) and −14 °C (south); polar winters −22 and −32 °C. 5 % of land iced, 82 % in both polar bands (this
  planet has little polar land). At 5 °C: 27 % of land iced (Earth's last glacial maximum ~25 %); at 20 °C: 1 %;
  at −15 °C: 31 % (dry interiors stay bare).
- **The saved 33 °C, tilt 78°:** poles warmer than the equator (52 vs 25 °C yearly; polar summers 66 °C), as expected
  for a tilt above 54°; no ice.
- **Eccentricity 0.4, tilt 5°:** land swings from 31 °C (warmest month) to −9 °C (coldest), the seasons set by the
  orbit. **Tidally locked:** the face toward the star 19 °C, the far side down to −9 °C; rain falls under the star
  and the night side is dry. **3:2 resonance (88-day year)** runs and gives one cell per hemisphere.
- Pole moved to map point (0°, 0°): that point is drawn at the top of the globe.
- **Fixed during testing:** the first solver (4 Jacobi sweeps per month) was far from converged under strong heat
  spreading and flattened everything (seasonal range under 1 K, 7 K from equator to pole); replaced by conjugate
  gradients. Without the ice-albedo feedback the Earth-like poles were ~10 K too warm.

**Known limitations:**
- No ocean currents; the wind follows zonal bands about the warmest latitude, so continents don't steer it except
  through rain-out (no monsoon lows over land, no blocking).
- Cold planets are still dry (median land precipitation 60 mm/yr at 5 °C, 10 at −15 °C) and so very icy at 5 °C
  (45 % of land; this planet's high land is ~13 K colder than sea level). No monsoon inflow yet; the mountain barrier
  still rains out most moisture on the first slope (both proposed, not decided).
- Soil-bucket units are model moisture units, so its size in mm follows the global calibration.
- Ice sheets don't flow: ice covers only where snow outlasts melt, not the margins a real sheet spreads over.
- Sea ice changes the heat capacity and albedo but isn't stored as a field.
- The cell-count scaling, the diffusion and albedo constants and all rain rates are calibrated on one geography.

### 5.1.1 Snow and ice fixes (Experimental, 2026-12-12)

**Problem (user, 2026-12-12):** on the Earth-like showcase (version 3, land ~3 km high) snow and ice filled the dry
land at every latitude. Measured: equatorial land at 3.3 km averaged −11 °C (a real tropical highland at that height
is ~+9 °C); 52 % of land iced, 41 % even at 0–10°; land ice 62 % where precipitation was under 100 mm/yr and 22 % at
250–500. Nothing had a flipped sign; two gaps in the model combined:
1. **Ice-albedo lock-in.** The temperature solve started from the global mean everywhere, so high land started below
   freezing even at the equator, took the full snow albedo (up to ~120 W/m² less sunlight) and stayed in the cold
   state. The global-mean calibration then warmed everything else (tropical ocean 33 °C). The feedback also counted
   temperature only, so dry land got the reflective cover without any snow.
2. **No sublimation.** Snowfall only had to beat melt by 30 mm/yr, so cold deserts glaciated.

**Changes (decided, user 2026-12-12):**
- **Warm start:** the first 2 steady-state rounds run without the feedback (`WarmStartRounds`), so each place starts
  from its sunlight-driven temperature.
- **Snow cover needs snowfall:** after the moisture pass, the temperature is solved again with the land's feedback
  scaled by yearly snowfall / 200 mm (`SnowCoverRefMm`); sea ice keeps the full feedback. Rain and wind keep the
  first pass's temperatures.
- **Sublimation** in the ice balance in months below freezing: 150 mm/yr × e^(0.07·T °C) (~75 mm/yr at −10 °C,
  ~5 at −50 °C; `SublimationMmYr0`).

**Verification** (showcase planet, 25,794 vertices, computed in memory; land annual mean by latitude from the spin pole):

| | 0–10° | 20–30° | 40–50° | 60–70° | Tropical ocean | Land iced |
|---|---|---|---|---|---|---|
| Version 3, 14 °C, before | −11 °C | −14 °C | −31 °C | −29 °C | 33 °C | 52 % |
| Version 3, 14 °C, after | +7 °C | +2 °C | −18 °C | −24 °C | 28.5 °C | 5 % (none below 30°) |
| Version 4, 14 °C, after | +23 °C | +18 °C | +2 °C | −11 °C | 28.4 °C | 0 % (summers melt) |
| Version 4, 3 °C, after | +16 °C | +10 °C | −11 °C | −27 °C | 20.8 °C | 2 % (24 % at 50–60°) |

Land ice by precipitation band (version 4, 3 °C): 1–3 % in every band (before: most where driest). Polar deserts
(~35 mm/yr) stay mostly bare, like Ice Age Siberia. Deterministic (two runs identical). Cost: the second temperature
pass adds ~2.5 s (climate ~12 s at Proceed in total; was ~9.5 s).

**Known limitations:** the cover is computed once (no further iteration); without ice flow, ice still covers only
where snow outlasts ablation; this planet has no polar land, so polar ice sheets on land are untested.

### 5.1.2 Ocean heat memory, ocean currents and spin-dependent transport (Experimental, 2026-12-13)

**Problem (user, 2026-12-13):** sea-ice caps were large (annual-mean edge ~52°S, ~62°N on the 14 °C showcase) and
circular. Measured first: the zonal-mean temperatures were already close to Earth's (ocean 4 °C at 50°S, −5 °C at
60°S), so the heat diffusion (0.33, half the usual Earth EBM value, but calibrated against land temperatures) was left
alone. What was missing is the ocean: Earth's sea surface at 55–60°S stays above freezing through winter because
currents bring tropical heat and winter overturning mixes it up; here the 60 m mixed layer followed the air.

**Implemented (`FormationClimate.EnergyBalance`):**
- **Deep ocean layer** (`DeepLayerM` 500 m) under the mixed layer: exchange `DeepMixWinter` 15 W/m²/K when the surface
  is colder than the deep layer (overturning), `DeepMixSummer` 1 when warmer (stratification), `DeepMixUnderIce` 0.5
  under sea ice. Starts at the yearly-mean steady state; implicit in the surface, explicit in the deep layer.
- **Ocean currents:** the deep layer diffuses laterally over ocean–ocean edges only (`OceanDiffusivity` 3e5 m²/s,
  implicit, conjugate gradients). Heat follows the basins, so enclosed seas run colder than open ocean and the ice
  edge varies with longitude.
- **Spin-dependent transport** (`TransportScale`): heat diffusion and storm moisture mixing × √(rotation days),
  clamped 0.5–2 (faster spin, weaker poleward transport, as in idealised circulation models); Earth's day unchanged,
  tidally locked 1. A first guess.

**Sweep** (showcase, in memory; ice edge = lowest |latitude| with drawn concentration > 0.5, per 30° sector):

| Setting | Equator ocean | 80–90°N / 80–90°S ocean | Ice edge N | Ice edge S |
|---|---|---|---|---|
| Before (no deep layer) | 28.7 °C | −10.5 / −22.8 °C | ~62° (uniform) | ~52° (uniform) |
| Deep layer, currents 2e5 | 26.9 | −7.3 / −16.0 | 61–66° | 51–56° |
| Deep layer, currents 3e5 (kept) | 26.1 | −4.9 / −12.5 | 64–69° | 52–60° |
| Deep layer, currents 5e5 | 25.1 | −3.0 / −5.2 | 67–74° | 57–66° |

Earth: equator ~27 °C, Arctic ~−18 °C, annual-mean ice edge ~70–75°N (60s in the Pacific), ~60–65°S. 3e5 keeps the
tropics right while the high north is too warm (−5 against −18); stronger currents shrink the caps further but make
the poles warmer still. The model has one temperature for air and sea surface; on Earth the high-latitude sea is
warmer than the air above it, which a single field can't hold. Open: a separate sea-surface temperature.

**Heat carried by the wind (tried, removed):** air as an upwind-weighted mean of the surface (1,000 km memory), its
zonal mean removed (the surface winds alone would carry cold air equatorward without the warm return flow aloft),
coupled at 25 W/m²/K over open water. No measurable effect: the air–surface difference was 0.4 K rms (3 K at most),
because the energy balance's land–sea contrasts are small (no −30 °C continental winter air masses). Worth revisiting
only with a model that makes such contrasts.

**Survey worlds rerun** (2,000 Myr, `Redetail`, in memory): all seven completed, water balance residual ≤ 3.3e-10.
Closed land: Earth-like 2718 8.1% → 5.5%, 1618 2.7% → 1.6%, Dry cold 4242 27.3% → 25.1%, 9021 13.7% → 8.2% (its
1.8 M km² cold lake → 346k), Wet hot 1337 7.1% → 5.9%, 7777 30.0% → 26.9%. The formation climate takes ~10–11 s
instead of ~8 s (run twice by Proceed). `SeedSurvey.ClimateZonal()` reruns the shown planet's climate and returns
the zonal temperatures, ice concentration and ice edges.

### 5.1.3 Sea surface temperature and sea ice (Experimental, 2026-12-13)

The ocean surface is now its own temperature, separate from the air above it, and sea ice is a state of the ocean,
not a reading of air temperature.

- **Three layers over the ocean:** air (heat capacity 1e7 J/m²/K), the mixed layer (`OceanHeatCapacity`) and the
  500 m deep layer (§5.1.2). Air and ocean exchange heat at 100 W/m²/K over open water; over ice only by conduction
  through the ice, 2 W/m²/K, so air over ice can get far colder than the water under it.
- **Sea ice as stored latent heat** (J/m²; at 3e8 J/m³, 3e8 J/m² is 1 m of ice). Water cooled below 271.35 K freezes
  instead of cooling; ice melts from above when the air over it rises past 0 °C and from below when the ocean
  warms. Under ice the deep layer feeds the surface at `DeepMixUnderIce` = 2 W/m²/K, about 2–4 W/m² for the 1–2 K
  difference seen, as measured under Arctic ice. This is the main lever on ice extent (below).
- **Stored** (contract 0.7.0, `climate.seaSurfaceK` and `climate.seaIceFraction`, ocean vertices only): yearly mean
  sea-surface temperature, and the share of the year each ocean vertex is under ice. The view draws sea ice from the
  stored share; worlds from before 0.7.0 fall back to the estimate from air temperature (§5.2.1).

**Tuning** on Planet 31415 at 2704 Myr (`ClimateZonal`; edges are where the yearly ice share falls below 0.5, by 30°
sector):

| DeepMixUnderIce | OceanDiffusivity | Air at 80N | Ice edges N | Ice edges S |
|---|---|---|---|---|
| 0.5 | 3e5 | −17.0 | 54–63 | 50–53 |
| **2 (kept)** | **3e5** | **−13.2** | **56–64** | **52–56** |
| 3 | 3e5 | −8.6 | 58–74 | 55–59 |
| 5 | 3e5 | −7.7 | 64–74 | 60–64 |
| 0.5 | 8e5 | −15.6 | 58–65 | 51–53 |
| 2 | 5e5 | −7.8 | 60–74 | 54–58 |
| 5 | 8e5 | −5.0 | 74–90 | none |

Above about 2 the northern ocean flips to largely open water at 70–80N with polar air near −8 °C, much warmer than
Earth's −18 °C; the switch is sharp (ice–albedo feedback). 2 keeps the Arctic cold and moves the edges about 2–3°
poleward. Equator: air 28.0 °C, sea surface 30.6 °C (Earth ~27 and ~28).

**Known limitations:**
- The ice edges are still about 5° nearer the equator than Earth's (~65–75N, ~60–65S annual mean). Missing: ice
  moved by wind and currents (export melts ice farther out), leads, and summer melt ponds.
- The tropical ocean is ~2–3 K too warm.
- Ice persists in a model year only through the 2-year spin-up; multi-year ice thickness is not tracked beyond it.

**Sea ice drift, tried and removed (2026-12-13).** Ice moved each month by free drift (2% of the yearly-mean surface
wind, turned 30° by the rotation, upwind advection over ocean–ocean edges, blocked by land, melting at once over water
above freezing), with and without a pack-ice stress term (thick ice held still) and a rule that freezing-point water
under freezing air skins over within the month. Showcase planet:

| Drift | Air at 80N | Ice share 70N / 80N | Ice edges N | Ice edges S |
|---|---|---|---|---|
| none | −13.2 | 0.93 / 1.00 | 56–64 | 52–56 |
| 2% of wind | −6.3 | 0.18 / 0.23 | 58–79 | 56–57 |
| 0.5% of wind | −10.0 | 0.77 / 0.79 | 57–65 | 55–57 |
| 2%, pack held still above 1 m | −8.9 | 0.62 / 0.82 | 56–64 | 51–56 |

Drift does not pull the edges back. The model's polar cell blows outward (3 m/s equatorward at 70–80°), so drift
carries the pack to the edge, where it melts and chills the water: the edge stays or moves out, and the polar ocean
opens and warms. This is physical: divergent drift is part of why the Antarctic winter pack is so wide. Earth's Arctic
pack stays because land encloses it, and the Atlantic side is ice-free to 80°N because of warm currents, not ice
motion. The levers that remain are ocean heat carried by currents with a direction (wind-driven gyres, western
boundary currents), which the deep-layer diffusion lacks. Drift may return with gyres, for the look of the edge zone.

**Survey worlds rerun** (2,000 Myr, `Redetail`, in memory, plus the showcase): all completed, water balance
residual ≤ 1.8e-10; the detail pass takes 44–56 s per world. Closed land: Earth-like 2718 6.1%, 1618 1.7%, Dry cold
4242 26.6%, 9021 7.5%, Wet hot 1337 5.8%, 7777 27.5%. Dry cold 9021's cold interior lake grew back from 346k to
1.0 M km²: colder polar air now reaches it.

### 5.1.4 Wind-driven ocean gyres (Experimental, 2026-12-13)

`OceanGyres.cs`. Stommel's model on the mesh: over each ocean basin the depth-integrated transport streamfunction ψ
(m³/s) solves r·∇²ψ + β·∂ψ/∂x = curl(τ)/ρ₀ with ψ = 0 on every coast. τ is the wind stress from the climate's
yearly-mean surface wind (ρ_air·C_d·|U|·U, C_d 1.3e-3); β = 2Ω·cos(lat)/R from the planet's rotation, x along the
spin. The β term gives the slow interior (Sverdrup) flow, and friction closes it in a current along each basin's
western side. The mesh cannot resolve Earth's ~100 km boundary currents, so the friction holds them two mesh
spacings wide (~300 km); it is never less than Earth's would be, so a slowly spinning planet's flow is
friction-limited rather than unbounded. The transport, spread over the mixed and deep layers (560 m), carries both
layers' heat each month by upwind advection. The existing lateral diffusion (§5.1.2) stays as eddies and overturning.

- Solved once per climate run, after the winds and before the final temperature pass: 0.4–1 s (BiCGSTAB,
  deterministic). Not saved: it follows from the geography and the winds, so a gameplay climate can redo it.
- Showcase (Earth-like, 24 h day): subtropical and subpolar gyres in each basin, up to 21 Sv (Earth's subtropical
  gyres 30–50 Sv), boundary currents ~6 cm/s at this width. Ice edges moved 1–3° poleward (N 59–66, S 53–56).
  Wet hot 7777 (10 h day): 3.8 Sv, as expected for faster spin (Sverdrup transport ∝ 1/β). Dry cold 4242: its main
  ocean is a band round the planet with no coasts across it, so the flow is zonal and carries little heat poleward,
  as on Earth's Southern Ocean.
- All seven survey worlds rerun (`Redetail`): water balance residual ≤ 3.9e-10; closed land and lakes within a few
  tenths of a percent of the run before.

**Known limitations:**
- Islands are walls at ψ = 0: no flow round them, and no circumpolar current where a continent blocks the band.
- The yearly-mean wind gives a weaker stress than the year's mean stress (the seasons partly cancel).
- The thermohaline overturning is a separate step (§5.1.6).
- Currents are not drawn: from orbit they show only through sea temperature and ice. `SeedSurvey.ClimateZonal(png)`
  maps them (sea temperature, streamlines every 3 Sv; east is to the left on these maps).

### 5.1.6 Salinity and the thermohaline overturning (Experimental, 2026-12-13)

`Overturning.cs`. The upper ocean (mixed and deep layers, 560 m) has a salinity, and its densest surface water sinks.

- **Freshwater forcing:** precipitation minus evaporation over each ocean vertex. Evaporation is the moisture model's
  ocean uptake, kept per vertex and put on the precipitation's mm/yr scale. River water returns evenly over each
  ocean (its mean is removed); sea-ice brine is ignored, since without drift ice melts where it forms.
- **Density:** linear in salinity (7.6e-4 /psu), nonlinear in temperature (α = 0.5e-4 + 1e-5·T °C per K), so cold
  water's density depends mostly on salt, which decides where polar water sinks.
- **Sinking:** in each connected ocean, the densest 3% of its area, weighted by excess density. Strength by
  thermal-wind scaling, Q = C·g′·D²/f × the ocean's share of the total area. g′ is the reduced gravity of the sinking
  water against the ocean's mean surface density, D 560 m, f at 60° (never below Earth's). C = 0.25 gives ~16 Sv on a
  temperature-only Earth-like test and 18–24 Sv on the survey's Earth-like worlds (Earth: North Atlantic Deep Water
  ~17 Sv, Antarctic Bottom Water ~10–20).
- **Return flow:** the abyss returns the same volume by upwelling over the rest of the same ocean, at the sunk water's
  temperature and salinity. The upper ocean flows toward the sinking sites as a potential flow (H·u = ∇φ,
  ∇²φ = upwelling − sinking, no flow through coasts), carrying heat in the final temperature pass (with the gyres).
- **Salinity** takes centuries to settle, longer than the 2-year spin-up, so it is solved as a steady state
  (advection by gyres and overturning, eddy mixing 1e4 m²/s, upwelling, a 3,000-year exchange with the abyss that
  keeps isolated seas defined), with each ocean's mean held at 35 psu. Sinking and salinity are iterated 6 times
  against the first temperature pass. Not saved.
- **Cost:** 4.5–6.5 s per climate run, run once by Proceed. The climate before erosion skips gyres and overturning
  (it needs only runoff). Detail pass 48–61 s per survey world (was 46–57).

**Results** (`ClimateZonal`):

| World | Overturning | Sinks at | Abyss | Effect |
|---|---|---|---|---|
| Showcase 31415 | 18.4 Sv | 50–80°N | −1.8 °C | ice edges ≈ unchanged: its northern ocean is a ring, so sinking spreads all round |
| Earth-like 1618 | 22.6 Sv | 50–60°N, heads of three enclosed northern basins | 1.1 °C | those basins ice-free to their coasts; the open south keeps a wide ice belt |
| Earth-like 2718 | 23.7 Sv | 50–90°S | −1.0 °C | sinks in the south, like Antarctic Bottom Water |

The hemisphere and sites come out of the geography and freshwater, not a rule: deep water forms where basins are
enclosed and salty. Subtropical salinity 35.5–36.8 psu, polar 34.2–35.3 (Earth's open ocean 33–37.5).

**Findings:**
- At a salt mixing of 2e3 m²/s a synthetic test settled into the haline mode instead (warm, salty subtropical water
  sinking at 12 °C, 6 Sv). This is the bistability Stommel found for the real ocean. 1e4 keeps the thermal mode.
- Lowering the heat diffusivity now that currents are explicit (1e5, 3e4) only made the poles colder (ice edges
  52–58°N on the showcase), so it stays at 3e5.
- The solver (BiCGSTAB) broke down in float arithmetic when asked for a residual below ~1e-5 relative; it now keeps
  its best iterate and stops if it diverges.

**Known limitations:** no brine from sea ice; rivers return evenly, not at their mouths; one upper-ocean salinity (no
separate mixed-layer salinity, so no fresh surface lid over the Arctic); the densest 3% rule fixes the sinking area.

### 5.1.5 Toward the gameplay climate (Open)

The formation climate is a **steady repeating year**: one year brought to equilibrium (2 spun-up years), standing for
the long-term climate that shaped the terrain. The gameplay climate is a later system (§1, §5 Decided); the user has
confirmed (2026-12-13) that any seasonal outlook in gameplay is a prediction from the current state, and that the
climate must be recomputed as it changes. What the current design already provides for that:

- **Fixed geography, changeable climate** (§1): terrain, drainage routes and depressions are stored once; climate
  results feed only quantities meant to change (runoff, discharge, lake level, snow and ice, sea ice).
- **The climate code is reusable as a model, not a table:** every input is planet state (star, orbit, spin,
  atmosphere, sea level, geography), and a full year costs ~10 s at 25k vertices, gyres included.
- **Stored formation results are a baseline, not the live state:** the view reads its climate through one GPU buffer
  that a gameplay climate can fill instead.

Open, for the gameplay climate's design:
1. **State carried forward.** The formation run spins up to equilibrium. Gameplay should instead keep the slow
   state between checks (air and land temperature, mixed and deep ocean, sea ice, ice sheets, soil water) and step
   it forward, so that changes take their real time: ocean decades, ice sheets centuries or more.
2. **Forecast versus record:** a seasonal outlook as a run of the next year from the current state, against a
   history of what actually happened.
3. **How game time maps to climate time,** how often checks run, and whether a check is a full year or a few months
   (§5 Decided: show a moment first, finish the year in the background if needed).
4. **What a climate change may alter,** beyond runoff and ice: vegetation, sea level (and so the coastline view),
   and whether the formation climate is ever recomputed (no, so far: it is the terrain's history).

### 5.1.7 Climate against Earth: dry ground, and what is still missing (Experimental, 2026-12-13)

Measured against 43 stations on the Earth baseline (`EarthImport.ClimateCheck`, EARTH_BASELINE.md §5): rms error of
the annual mean temperature (moved to the station's height at 6.5 K/km) and of log10 annual precipitation.

| Change | rms T | rms log10 P |
|---|---|---|
| Before (Earth target 14 °C) | 5.85 K | 0.677 |
| Earth's target as the sea-level mean, 15.5 °C (an import setting, not physics) | 5.32 K | 0.671 |
| + dry-ground warming (kept) | **5.18 K** | **0.671** |

**Dry ground is warmer (kept).** A surface that can't evaporate must give its net radiation to the air as sensible
heat, which needs a warmer surface: ΔT = Rn·(1 − EF)·r_a/(ρc_p), with Rn = 0.5 × sunlight − 100 W/m², EF =
precipitation / potential evaporation (≤ 1), r_a/(ρc_p) = 0.04 K per W/m² (50 s/m). Applied to land after the
precipitation is known, like the lapse rate (a surface diagnostic; the column's balance is unchanged). +2–3 K in the
deserts now, more once they are dry. 0.07 overshoots the stations.

**Tried and dropped:**

- **Rain only from nearly saturated air** (efficiency rising with relative humidity): it dried the Amazon and the
  Congo (hot air needs so much water to saturate that rainforests read as dry) and moved rain onto mountains; the
  deserts didn't change (rainfall 0.677 → 0.70–1.18). The deserts' air isn't dry in the model: they are too cold and
  too well supplied.
- **Lower land heat capacity:** no effect on annual means (it only changes the seasons).
- **Weaker heat diffusion everywhere:** continents get their seasons (Yakutsk January −28 to −40 °C, Riyadh July
  30–35 °C) but the tropics overheat (Manaus 36–40 °C) and the poles freeze; scores worse (6.0–7.9 K).

**Built, switched off: land–sea circulation** (`ThermalCirculation`, gain 0). Each season a place warmer than its
latitude's sea-level mean is low pressure, a colder one high pressure (smoothed ~700 km); the wind circles the anomaly
(cyclonic about lows, fading to the equator) and drifts toward the lows, air rises over lows and sinks over highs:
monsoons, the subtropical highs that dry the west coasts, the winter highs over cold continents. On Earth it barely
helps (rainfall 0.649 at gain 2, temperature worse), because there is no summer heat low to drive it (below). Switched on
with the seasonal split (§5.1.8).

**What Earth says is missing (Open, needs a decision):**

1. **Land–sea temperature contrast.** The temperature diffusion (0.33 W/m²/K on the unit sphere) exchanges heat
   between land and the ocean beside it ~6× faster than land radiates at continental scales (~1000 km), so continents
   are clamped to the surrounding ocean: summers far too cool (Riyadh July 27 °C vs 35.5, Phoenix 23 vs 34.5), winters
   too mild (Yakutsk January −21 vs −39), no monsoon lows, mild Siberia. The diffusion does carry the pole-ward heat
   the zonal pattern needs, so it can't simply be weakened. Candidate: split the atmosphere's transport into a
   zonal-mean (pole-ward) diffusion at the current strength and a weak local one, plus heat carried by the wind
   (warm maritime west coasts, cold continental east sides). Then the land–sea circulation above can work.
2. **North Atlantic too cold** (55° N 20° W 6.9 °C vs 10.5; sea ice half the year in the Norwegian Sea, which is
   8 °C): London is ~7 K cold in every season. The overturning's heat doesn't reach the far north (§5.1.6).
3. **Eastern-boundary upwelling missing:** the equatorial Pacific cold tongue is 30 °C (Earth 24), Benguela 21.5
   (18), California 19 (17); this also keeps the west-coast deserts (Lima, Atacama, Namib) wet.
4. **Antarctic summer too warm** (Vostok warmest month −9 °C vs −32): too little reflected or too much heat carried in.
5. **Orographic spikes:** air reaching a high, cold vertex rains out its whole excess (Mexico City 9–14 m/yr).

### 5.1.8 Seasonal transport split and land–sea winds (Experimental, 2026-12-13)

Follows item 1 of §5.1.7. Earth station scores (`EarthImport.ClimateCheck`, rms temperature / rms log10 rainfall):

| Setting | rms T | rms log10 P |
|---|---|---|
| §5.1.7 state (one diffusion, no land–sea winds) | 5.18 K | 0.671 |
| Zonal split: band-mean diffusion + local share 0.3 / 0.15 / 0.05 | 6.02 / 6.76 / 8.65 K | 0.686 / 0.701 / 0.703 |
| Seasonal split, share 0.5 / 0.3 / 0.2 / 0.1 / 0.05 | 5.13 / 5.39 / 5.66 / 6.40 / 8.45 K | 0.651 / 0.648 / 0.642 / 0.634 / 0.645 |
| **Seasonal split 0.5 + land–sea winds gain 2 (kept)** | **5.01 K** | **0.623** |

**Tried and dropped: zonal split.** The diffusion split into a pole-ward part acting on latitude-band means (60
bands) and a weak local part. Seasons became continental (Yakutsk July 27 °C, January −36; Riyadh July 34), but land's
yearly means fell far too low (Phoenix annual 6 °C, Moscow −10) and Manaus overheated. On Earth the atmosphere does
move heat between land and the ocean beside it over a year (the Sahara loses more to space than it absorbs and is kept
warm by the air); only on seasonal time scales is land on its own. Code removed.

**Kept: seasonal split** (`SeasonalSplit`, `SeasonalTransportShare` 0.5). The yearly-mean steady state is spread by
the full diffusion; each month's departures from it by half of it. The implicit matrix carries the weak part, and the
rest acts on the steady state as a fixed source. Updating that source from each simulated year's mean instead
overshoots year on year below a share of about 0.5 (at 0.1, Yakutsk +73 °C), so the anchor is the steady state.
Shares below 0.5 lengthen the continental seasons further (0.05: Yakutsk −38 / +37 °C) but let North American winter
snow run away (Denver annual −23 °C), so 0.5 it is.

**Kept: land–sea winds on** (`ThermalWindGain` 2, §5.1.7). With the larger seasonal contrast they help a little:
Beijing 146 → 331 mm (570), New York 407 → 1336 (1200), Phoenix 725 → 267 (200), Yakutsk 141 → 420 (240).

**Generated planets** (formation climate rerun in memory, saves unchanged; `SeedSurvey.ClimateCheck`): all three
types run. Rain on land falls: Earth-like 1618 874 → 813 mm, Dry cold 4242 342 → 229, Wet hot 7777 804 → 524; the
wettest spots soften (land p99 3852 → 3370, 5497 → 3203, 14016 → 7408 mm). Global rain is calibrated and unchanged.
Climate time unchanged (~15 s on Earth).

**Still wrong on Earth** (unchanged by this step): no Indian monsoon (Delhi 106 mm vs 800, Mumbai 393 vs 2200);
hot deserts wet and cool (Riyadh 593 mm, annual 21 °C vs 26.5; In Salah 271 vs 15); the far North Atlantic cold
(Bergen annual 2 °C vs 8); Lima and the Atacama warm and wet (no upwelling); Mexico City's orographic spike (8.9 m).
These are now mainly about where rain falls (subsidence over the subtropical highs, moisture reaching the monsoon
lows) and the ocean, not the atmosphere's heat transport.

### 5.1.9 Rain placement (Experimental, 2026-12-13)

Earth station scores after §5.1.8: 5.01 K / 0.623. Diagnostics (`FormationClimate.DiagRain`, `DiagRh`: per season,
rain from the background rate, from climbing and from supersaturation, plus uplift and relative humidity) showed
where desert rain comes from:

- **Slopes.** About half of the rain at Riyadh, Alice Springs and Windhoek came from air climbing gentle plateau
  slopes, which rained whatever the air's humidity.
- **Background rain in neutral or weakly sinking air** at Timbuktu and In Salah.
- **India and East Asia sink all year.** The latitude bands keep Delhi in sinking air even in summer (uplift −0.75)
  and Shanghai and Tokyo at −1; the land–sea uplift is too weak to overturn that.

**Kept: slope rain needs humid air** (`ClimbRh0` 0.7): none below 70 % relative humidity, the full rate at
saturation. Earth: **4.94 K / 0.613**. Riyadh 593 → 300 mm (Earth 100), Alice Springs 894 → 483 (280), Windhoek
868 → 666 (360). Generated planets: rain on land 813 → 786 mm (Earth-like 1618), 229 → 211 (Dry cold 4242), 524 → 506
(Wet hot 7777); the wettest land (p99) 3370 → 2869 mm on 1618.

**Tried and dropped:**

- **Drier sinking air** (background rain under full sinking cut by 90–100 % instead of 70 %): Cairo and Los Angeles
  dry correctly, but Shanghai, Sydney and Perth (sinking all year in the model) dry out too; the hot deserts barely
  change, since their rain wasn't from sinking air (0.623 → 0.645–0.780).
- **Stronger land–sea uplift** (0.1–0.2 per K): India barely changes (Delhi 113 → 176 mm), interior North America
  gets wetter (Chicago 628 mm at 0.2); no net gain.
- **Rain belt by longitude.** Each 10° sector's own warmest latitude, at sea level, with hot land counted where a
  cell is at least a quarter land. On Earth the belt still moves at most ~10° north in northern summer (the
  tropical ocean, 2–3 °C too warm (§5.1.7), stays the warmest belt), so India stays dry; the score doesn't improve
  (0.620–0.630). Code removed.

**What a monsoon still needs** (Open): Delhi gets 113 mm (Earth 800), Mumbai 407 (2200), Shanghai 187 (1200). The
model has no way to move the rain belt over a continent in summer while its tropical oceans are too warm. Candidates,
in order: cooler tropical seas (upwelling and the cold tongue, §5.1.7 item 3), then a rain belt that follows where
moist air converges (the land–sea winds' convergence) rather than the warmest latitude.

### 5.1.10 Wind-driven upwelling (Experimental, 2026-12-13)

Follows §5.1.7 item 3 (no eastern-boundary or equatorial upwelling; tropical seas too warm).

**Ekman upwelling** (`OceanGyres.EkmanUpwelling`). The wind stress moves the surface layer at M = up × τ / (ρ₀ f), to
the right of the wind in the north. The map frame's east × north points down (`GeographicEast`), so in the code
"right of the wind" is `cross(up, τ)`; the first version had it backwards and downwelled on the equator. |f| is held
at least its value at 5° (sign kept, so the trades still drive water apart at the equator). The divergence of M over
each dual cell, with land carrying none (so water pushed off a coast is replaced from below), is the vertical
velocity, capped at ±3·10⁻⁵ m/s (2.6 m/day). In the ocean step, rising water mixes the mixed layer toward the layer
below, and that layer toward the overturning's abyssal water; sinking water mixes the mixed layer down into the layer
below.

**Position across the basin.** Cooling the whole equator evenly took the western Pacific warm pool from 31 to 22 °C
and tropical land with it (Singapore −5 K). On Earth the trades pile warm water against the western side of a basin,
so the cold water below is near the surface only toward the east. Upwelling is scaled by the squared share of the way
across its basin from the western shore (distances to land marching east and west through neighbours within 60°),
and by 1 − exp(−width / 8000 km), so narrow seas between islands (Indonesia) don't upwell.

**Equatorial trades** (`EquatorTradeMs` 6 m/s). The band circulation's zonal wind came only from its meridional flow
turning, so it was zero at the rainy band and nothing drove the equatorial upwelling. An easterly now fades over a
third of the tropical cell either side (~10° on Earth; narrower on fast spinners).

**Earth sea-surface temperatures** (yearly mean, °C):

| Place | Before | Now | Earth |
|---|---|---|---|
| Equatorial Pacific 110° W | 31.3 | 23.7 | 24 |
| Equatorial Pacific 140° W | 31.2 | 24.7 | 26 |
| Equatorial Pacific 170° W | — | 27.6 | 28 |
| Warm pool 160° E | 31.4 | 30.8 | 29.5 |
| Equatorial Atlantic 10° W | 31.1 | 26.4 | 25.5 |
| Equatorial Indian 70° E | — | 28.7 | 28.5 |
| Peru 15° S | 27.0 | 23.8 | 19 |
| Benguela 20° S | 24.8 | 24.1 | 18 |

Stations: **4.92 K** / 0.617 (from 4.94 / 0.613). Tropical land is closer (Manaus 28.2 → 27.6 °C, Lagos 28.4 → 27.6,
Lima 26.9 → 24.3). Rain moves only through the new trades (0.613 → 0.617), because the moisture step runs on the first
temperature pass, before the ocean currents and upwelling: rain doesn't see the cooler seas yet.

**Generated planets** (formation climate in memory, saves unchanged; on / off):

| | Tropical SST | Rain on land | Wettest land (p99) |
|---|---|---|---|
| Earth-like 1618 | 20.7 … 29.8 °C | 818 mm | 3,031 mm |
| Dry cold 4242 | 5.8 … 19.5 / 4.6 … 19.7 °C | 218 / 211 mm | 2,962 / 3,014 mm |
| Wet hot 7777 | 35.9 … 48.4 / 45.6 … 48.7 °C | 613 / 506 mm | 12,172 / 7,672 mm |

The wet hot world's small, high islands catch more trade-wind rain. Its tropical seas reaching 48 °C predate this step.

**Still missing:** coastal upwelling is weak (Peru and Benguela 5–6 K warm). The band winds along those coasts aren't
the equatorward winds of the subtropical highs, and one mesh cell (~150 km) is wider than the upwelling strip. The
moisture step should run on the temperatures after the ocean, which is the step the monsoon waits on (§5.1.9).

### 5.2 Surface look from orbit (Experimental, 2026-12-11; view only)

**Problem.** After version 3 the coastlines no longer followed the mesh, but land still looked blobby: colour came only
from rock composition, blended smoothly between vertices ~150 km apart, and the relief shading was exaggerated the
same way at every sun angle, so the planet read like a shaded relief map.

**Decided** (user, 2026-12-11): three view changes before hydrology. None changes saved data or the elevation function.
- **Relief shading follows the sun angle.** From orbit, mountains stand out near the day/night line and hardly at
  noon. The slope part of the shading normal is scaled by `lerp(1, reliefAtNoon, μ)`, μ = cos(sun zenith).
  Setting *Relief at noon* (default 0.3; 1 = as before).
- **Shelf water tint.** Sediment held in shallow water scatters light back: water over the shelves gets a lighter,
  greener tint, fading to nothing by ~150 m depth, made patchy by noise (200 km). Setting *Shelf water tint*
  (default 1). River plumes come with hydrology.
- **Abiotic surface cover from the formation climate** (final planets). Setting *Surface cover* (default 1).
  - **No vegetation:** the planet has no life until the player brings it (the weathering model has no life either).
    Vegetation will join this when a biosphere exists.
  - Per pixel, read at the same (warped, for version 3) position as the base: precipitation, warmest-month
    temperature and glacier ice. Only land vertices' climate is blended on land.
  - **Classes**, as multipliers of the rock mix: bare rock ×0.62 on steeper slopes (true slope above ~1% at the
    mesh scale) and on the crests of the detail relief; fine sediment ×1.15 in the lowlands; sand and dust (bright,
    ×1.35–1.65) where it is dry (below ~150 mm/yr) and flat; damp ground ×0.62 where it is wet (above ~700 mm/yr).
    Boundaries frayed by noise at 350 km and 60 km.
  - **Snow** where the warmest month stays below freezing at the pixel's own height (the stored temperature
    corrected by 6.5 K/km from the vertex height), if at least ~120 mm/yr falls; **glaciers** from the stored ice
    fraction; their tone fresh snow or bare blue ice (§5.2.1). So snowlines follow the ridges of the detail relief rather than the mesh.
  - The view smooths the precipitation over mesh neighbours (3 passes, log space) before upload: per-vertex rainfall
    jumps sharply (land beside lakes gets the lake's moisture), and blending it traced triangles and vertex fans.
    The stored climate is unchanged.

**Code:** `SurfaceCover` and the shading and water terms in `SurfaceNatural.shader`; settings, the per-vertex climate
buffer (`_NvClimate`: mean K, warmest month K, precipitation, ice) and `SmoothedPrecipitation` in
`PlanetEnvironment.cs`. The triangle buffers are now bound on every final planet (version 2 reads the climate in
the drawn triangle).

**Verified** (2026-12-11; "Planet 62523 at 2625 Myr", 23,496 vertices, version 3 switched on in memory):
- Compiles; the shader compiles with no messages.
- A temporary false-colour output showed the classes where expected: sand and dust across the dry continental
  interior, damp ground in a band along the wetter coasts, bare rock in the southern mountains. After smoothing the
  precipitation, no triangle or vertex-fan shapes.
- Renders with the sun at 35° from the zenith: brighter dusty interior, darker wet margins, calmer relief shading.
- **Cost:** 1920×1080 with the continent filling the view, fastest of 8 runs: 6.0 ms without the three terms,
  7.4 ms with them (~1.4 ms). Medians were dominated by editor noise (23–27 ms).

**Known limitations and what this planet couldn't show:**
- This planet is warm (warmest month 18–54 °C on land): no snow or glaciers to check. Its land stands 1.4–3.1 km
  above sea level with almost no shelf (83 ocean vertices shallower than 200 m), so the shelf tint barely appears.
  Both need checking on a cooler planet with shelves.
- A barren planet's colour range is inherently narrow (Mars-like); most of Earth's contrast from orbit is
  vegetation. The rock pigment dominates.
- The angular patterns from version 2's grain detail noise remain (§3.2).
- Not yet: salt flats in closed dry basins, dune fields aligned with the wind, river sediment and plumes, wet-tropics
  laterite vs desert varnish (these need hydrology or the wind field in the view).

### 5.2.1 Sea ice and snow versus bare ice (Experimental, 2026-12-13; view only)

**Problem (user, 2026-12-13):** large snow and ice areas, and whole frozen oceans, were flat colours. The ocean was
all or nothing: a planet-wide switch (mean temperature below 0 °C) turned all of it to one grey-blue, and a temperate
planet had no sea ice at all.

**What a frozen surface looks like from orbit** (the basis for the choices below): ice sheets vary subtly, by surface
shape, by fresh snow versus wind- and sublimation-stripped blue ice, and at their edges; pack ice is broken into
floes, with leads lined up by the wind and a grey, thinning marginal zone; nobody has seen a frozen ocean on a planet
with weather, but Snowball Earth models and Europa agree on bright snow where it falls, a darker band of bare ice
where sublimation beats snowfall (usually the tropics), long cracks, and ridges against coasts.

**Implemented** (steps 1 and 2 of the plan agreed with the user; derived in the shader from the stored formation
climate, nothing new stored):
1. **Sea ice per location** on final planets (the planet-wide switch stays for previews). The ocean freezes in months
   below −1.8 °C (`FormationClimate.FreezeK`, the climate's own rule). With a sinusoidal year (coldest month mirroring
   the warmest about the mean) f, the share of the year frozen, follows from the mean and warmest month. The annual
   mean is drawn: concentration rises from f = 0.15 to 0.7; floes larger than a pixel break the edge up (a warped
   fbm, 250 km down to the pixel, threshold softened), smaller ones average to the concentration. Ice that lasts only
   part of the year is thinner and greyer; ice that lasts the year carries snow. The ocean vertices' climate is read,
   as the land cover reads the land vertices'. No glint on ice.
2. **Snow versus bare ice** (`IceTone`, land snow and glaciers, and sea ice): fresh snow (albedo ~0.82) where yearly
   snowfall exceeds sublimation (`SublimationMmYr0` × e^0.07T over the frozen part of the year) by 4× or more, bare
   blue ice (~0.5) where it does not, mottled by noise. Replaces the previous glacier tint (bluer with ice fraction).

**Verified** (2026-12-13): the shader compiles with no messages. Rendered on "Survey Dry cold seed 4242 at 2000 Myr"
(−2 °C) and "Planet 31415 at 2704 Myr" (14 °C): open water at low latitudes, pack ice with a diffuse grey edge toward
the poles, bluish bare ice in cold, dry areas and white snow where snow falls. On the 14 °C planet the annual-mean
ice edge lies at ~52°S and ~62°N (Earth ~60–65°S, ~70–75°N): the formation climate has no ocean heat transport, so its
high-latitude ocean is cold; the view follows the climate. Performance not measured.

**Cold land (2026-12-13):** polar deserts are real (the McMurdo Dry Valleys, Peary Land), but the view drew dry
cold land as warm brown rock, which looked wrong inside sea ice. Two additions:
- **Seasonal snow** as the annual mean: lying through the frozen share of the year where the snowfall over it exceeds
  0.3 × sublimation by ~20 mm (about what covers tundra), thinner on windswept slopes and crests. A 58 mm/yr polar
  desert at −7 °C is then snow-covered most of the year, as Arctic polar deserts are.
  Partial cover (2026-12-13, user: "less TV static") is drawn as a soft threshold of the cover against a field
  that is mostly the local relief (higher ground keeps snow longer) with large-scale noise only fraying the edge,
  instead of a per-pixel blend modulated by fine noise and crest detail, which read as static. A noise-led version
  looked like clouds. The permanent snow line's noise is the regional (350 km) one for the same reason.
- **Cold ground tone:** desaturated and slightly lightened with the mean temperature (full at −15 °C, 35%): iron
  oxide reds form faster where it is warm, frost-shattered polar ground is greyer. Mild; the rock still dominates.

**Not yet** (step 3 and later): leads and cracks lined up with the wind (needs the wind in the view buffer), pressure
ridges against coasts, dusty ice downwind of bare land, ice-sheet flow stripes, lake ice (with phase B lakes).
A fully frozen ocean is still fairly uniform until the cracks exist. The value-noise lattice could show at the floe
edges before the warp; check on other planets.

## 6. Hydrology

Proposed. Drainage comes from the terrain; rivers don't come first.

1. **Routing.** Each vertex drains to its steepest-descent neighbour. Pits are filled, except where the formation
   climate is too dry to overflow them; those become closed (endorheic) basins.
2. **Catchment.** Accumulate area downstream. This is climate-independent and is the **primary stored quantity**.
3. **Formation discharge.** Accumulate runoff (precipitation minus evaporation) to get the discharge that shaped the
   valleys.
4. **Erosion.** A stream-power rule widens and deepens valleys according to discharge and rock erodibility (felsic,
   sediment or crystalline crust; the `crust` composition). The result goes to `erosionAdjustKm`. Divides then fall
   on real ridges, and rivers always run downhill.
5. **Trunks.** Paths above a catchment threshold become river splines. Each stores a **corridor**: a polyline plus a
   width within which finer LODs place the channel and its meanders. The route and the outlet are fixed here,
   because neighbouring regions generated separately must agree where a river goes (CLAUDE.md: lower levels
   elaborate, never contradict).

**Stored:** receiver (downstream vertex) per vertex, catchment area, basin id, trunk corridors, closed-basin extents.

**Drainage includes the continental shelf.** Sea level can fall during gameplay, so routes are computed down to the
shelf edge. When the sea retreats, rivers extend across the exposed shelf along routes that already exist. When it
rises, river mouths drown into estuaries.

### 6.1 During gameplay (Decided, from §1)

- The drainage graph is fixed. A change in climate changes **runoff**, and therefore discharge and water level. It
  never changes routes.
- Discharge is one pass over the fixed graph in downstream order: each vertex adds its runoff to its receiver's. That
  is cheap, aggregate simulation; it doesn't scale with interactive resolution.
- Closed basins: a wetter climate never creates a lake that wasn't there (Decided). Whether an existing terminal lake
  may rise toward its stored maximum extent is an open question (§9).
- Player-made rivers and canals are player modifications that edit the graph locally.

### 6.2 Finer LODs (user plan, 2026-12-11)

**Confirmed** as the intended direction (details Open):
- Each LOD level adds more river splines, and splines behave differently per level.
- High levels hold the core tributaries.
- The lowest levels only add erosion texture to the terrain.

Constraints this design must meet so the hierarchy stays consistent (proposed):
- **Nesting.** A level's splines are tributaries of the level above. Each joins its parent at a confluence, and its
  catchment lies inside the parent's. Finer basins subdivide coarser ones and never cross a parent divide.
- **Locality.** Tributaries are generated per parent segment, from the parent and a seed derived from it, within that
  segment's side catchment. This keeps generation spatially bounded (no need to load a whole Amazon basin) and
  independent of loading order.
- **Downhill and in step with the terrain.** At each level the elevation function includes that level's carving. A
  confluence sits at the parent's elevation there, and every channel descends monotonically. Below the stored trunks,
  generation is probably river-first: place the channels inside the parent constraints, then shape terrain around
  them, which guarantees downhill flow.
- **Lakes.** Fine levels may create lakes where flow is interrupted (user, Confirmed). A lake with an outlet is
  consistent at any level: its water continues to the parent. A terminal lake (no outlet) means its water never
  reaches the parent. That is physical only where evaporation can match inflow, so proposed: fine-level terminal lakes
  only where the formation climate is dry enough, or inside a closed basin the parent already marks. In wet areas a
  pit fills to its lowest rim and overflows as an ordinary lake.
- **Drainage density** (how close channels sit) depends on the formation climate and rock erodibility. It may need
  to be stored per vertex for the levels below to read.
- **Water.** Discharge at a level comes from its catchment and the current gameplay runoff, computed only where that
  level is loaded. The erosion-texture levels carry no water.

**Seams (discussion, 2026-12-11).**
- **Where they come from.** Two river systems grown independently (from separate tiles, or upward from springs) can
  disagree where they meet. Under this design no fine system is independent: the detail pass computes the coarse
  drainage for the whole planet (cheap at mesh resolution), so every piece of land already belongs to exactly one
  coarse basin. Every fine network descends from that one global tree. Neighbouring fine systems meet only at
  divides, where no water crosses.
- **The rule that keeps it seamless:** every generation decision may depend only on data from the coarser levels,
  which every region can see. Then two regions generated at different times compute the same result for anything
  they share: a divide between sibling sub-catchments, a confluence, a lake rim.
- **What still breaks it:**
  - a decision that uses data only one side has, e.g. fine terrain noise on one side lowering a divide below the
    other side's channel;
  - terrain noise ignoring the network. Under river-first generation the terrain must rise away from channels up to
    the divide, with noise kept inside that constraint;
  - adjacent regions generated with different generation versions. Caches can be regenerated, but a region anchored
    by player modifications can't. Generation versioning has to handle this;
  - player modifications such as canals. These are intentional; they edit the network locally.
- **Impact-crater fallback (user idea).** Where a genuine conflict remains, place a crater large enough to hold a
  terminal lake. Physically reasonable: real crater lakes include Manicouagan, Pingualuit and Bosumtwi. Caveats:
  - the crater is itself a cross-region decision. It must be computed identically by both sides (from coarser-level
    data), or it creates a new seam;
  - if conflicts are systematic, craters would line up along region boundaries, which players would notice. Better
    to use it as a rare safety net, and to treat any crater pattern as a bug report;
  - a crater population could also be a natural feature type placed by the detail pass (old, eroded craters on an
    active planet). The fallback could then reuse that machinery.

**Traversal (user, 2026-12-11).** Movement through the LODs is mostly by rocket or space elevator, on flight paths
that can be computed in advance. Consequences:
- Fine levels can be generated ahead of arrival along the known path and at the destination, so a level may take
  seconds to generate, not milliseconds per frame.
- Descending, the view still covers a wide area at moderate detail (the horizon at 100 km altitude is ~1,100 km away),
  so the coarse and middle levels must be cheap over large areas.
- Generated levels are caches, rebuildable from saved data. Ground travel between sites still needs on-demand
  generation.

### 6.3 Build plan (approved by the user 2026-12-12; implementation Experimental)

**Decided (user, 2026-12-12):**
- **Orbital visibility rule:** the look from orbit (texture and elevation in the Natural view) changes only for
  features that are visible from space. Rivers barely are, deltas not at all. Their data is stored for finer LODs
  but not drawn or carved at orbit. Large lakes, ice, mountain ranges and shelves qualify. Debug map views are exempt.
  So phase C (valley carving) is **deferred** to the ground-LOD work, and phase B draws only lakes.
- Lakes in gameplay may rise to their spill level and overflow along the stored spill route; dry valleys flowing
  again is the desired behaviour (question 1 below).
- The sediment discrepancy was accepted at first (erosion drained every pit, question 2). After the 2,000 Myr survey
  the user approved sediment infill of closed depressions (2026-12-12, below).
- Shelf drainage depth stays at S − 0.13 km (question 3).
- Thresholds (question 4): tune after measuring.

This turns §6 into concrete steps. It **changes two things in the list above**:
- no stream-power erosion on the mesh (step 4). At ~150 km spacing a valley is narrower than one cell, and §4.3
  already did the large-scale lowering. Valleys are carved in the elevation function instead (phase C), so there is no
  `erosionAdjustKm` and `margins.crustChangeKm` stays as it is;
- catchment and trunks are **derived** from the stored receivers rather than stored. That avoids storing the same
  information twice (CLAUDE.md). Rebuilding them is O(n) and deterministic, like `ElevationInputs`.

**Scale at the current mesh** (25.8k vertices, Earth radius): each vertex covers ~20,000 km², and spacing is ~150 km.
The Amazon basin (~7 M km²) would be ~350 vertices and the Mississippi (~3.2 M km²) ~160. Macro basins are resolved;
channel paths are not, which matches the user's plan (§6, item 4 of the handoff): exact paths belong to finer LODs.
**No mesh refinement in this step** (§9 question 6). Revisit if basins or divides look wrong.

#### Phase A: drainage graph, runoff, lakes (no elevation change, terrain version stays 4)

New `Surface/Detail/Hydrology.cs`, run by `FinalDetailPass` after the formation climate (it needs precipitation),
only for terrain version ≥ 4.

1. **Drainage base.** Routes are computed down to a level below today's sea level, so that rivers can extend
   across an exposed shelf (§6). Proposed: `drainageBaseKm` = S − 0.13 km (the shelf break `ShelfBreakKm`; Earth's last
   glacial lowstand was ~120 m). Marine vertices below it are sinks. Vertices between it and S get receivers like
   land. At runtime a river's mouth is the first vertex on its route below the current sea level. One graph therefore
   serves any sea level in that range (ties to §9 question 8).
2. **Routing.** A priority flood from the sinks gives the filled surface. Each vertex's receiver is then the neighbour
   with the steepest descent *by slope* (Δh / edge length) on the filled surface, with flats resolved by flood order
   toward the outlet. The existing code takes the first neighbour popped, which ignores edge length. Deterministic:
   index tie-breaks, as in `MarginErosion.MinHeap`. Shared code: `MarginErosion` switches to the same routing, so
   sediment mouths and river mouths agree (phase D).
3. **Depressions.** The flood also finds each pit's basin and spill point. Ordered upstream-first (the reverse of
   flood order), depressions form a tree toward the sea.
4. **Runoff (formation).** Budyko–Fu: E/P = 1 + φ − (1 + φʷ)^(1/w), φ = PET/P, w ≈ 2.6; runoff = P − E. PET comes from
   the formation temperature (warmest and coldest month too). It is a standard, robust relation that takes two inputs,
   and **the same function runs in gameplay** on the gameplay climate's P and T. The climate's internal soil bucket is
   in model units and isn't used. Constants are first guesses, calibrated so Earth-like zones look right.
5. **Lakes from the water balance.** Each depression, processed upstream-first, receives the runoff of its catchment
   plus any overflow from upstream lakes. Its level rises through its hypsometry (member vertices sorted by height)
   until evaporation over the lake surface (open-water PET minus precipitation on it) matches the inflow:
   - balance reached below the spill level → **terminal lake** at that level. Its water stops there; downstream gets
     none (the Caspian, Lake Chad);
   - not reached → **open lake** at the spill level. The surplus continues down the spill route;
   - no lake at all (inflow ≈ 0) → **dry closed basin** (salt flat; §7).
   Below-sea-level basins cut off from the ocean are handled the same way. This replaces `MarginErosion`'s "under 0.5%
   of the surface is a lake" rule for display, though not inside erosion (see Open question 2 below).
   **Mesh-scale pits:** one vertex is 20,000 km², so every shallow pit becoming a lake would give Earth hundreds of
   Caspian-sized lakes. Depressions shallower than a minimum depth (proposed 50 m below the spill level) or smaller
   than a minimum number of vertices (proposed 2) are **breached**: no lake, flow passes through. Measure the
   depression count on a few seeds before fixing these numbers.
6. **Catchment, discharge, trunks (derived).** Catchment area and formation discharge are accumulated downstream.
   Trunks are routes whose catchment exceeds a threshold, stored in the header: proposed 100,000 km², about 5 vertices.
   A trunk's geometry is a smooth curve through its vertices (centripetal Catmull–Rom), and its **corridor** is ± half
   the local edge length (~75 km). Finer LODs place the channel and meanders inside the corridor.
7. **Which basin a point belongs to:** its nearest vertex (the mesh's Voronoi cell). Coarse divides therefore follow
   the dual edges, and both sides can compute them from coarse data alone (§6.2's seam rule). Finer levels may roughen
   a divide only with noise seeded from that dual edge.

**Stored** (`detail.bin` section `hydrology`, contract **0.6.0**; 0.4.0 and 0.5.0 still read, without it):
- header: `hasHydrology`, `drainageBaseKm`, trunk threshold (km²), breach depth and size, Budyko w, depression count;
- per vertex: `receiver` (int, −1 = sink) and `depression` (int, −1 = none). Lake extent at any level = the members of
  that depression below the level;
- per depression: spill vertex, spill level (km), formation lake level (km, NaN = dry), kind (terminal / open / dry /
  breached).

That is ~200 KB at 25k vertices. The receivers of breached and dry basins are stored too, so a spill route always
exists in advance.

**Views** (debug first, per CLAUDE.md): flat-map overlay views *Drainage basins* (by outlet), *Discharge* (log, trunks
drawn), *Runoff* and *Lakes*. Plus a console summary.

**Verification:**
- Every vertex reaches a sink or a terminal lake, with no cycles.
- Water balance: total runoff = ocean inflow + terminal-lake evaporation, to rounding.
- Deterministic across two runs. Exact `detail.bin` round trip.
- Measured on the showcase planet and two or three other seeds, against Earth for reference: share of land with no
  outlet to the sea (Earth ~18–20%), count of trunks, largest basins' share of the land, lake count and area.
- Cost at 25k vertices. Expected well under 1 s; the climate dominates.

#### Phase A implementation (Experimental, 2026-12-12)

`Surface/Detail/Hydrology.cs`, run by `FinalDetailPass.AddHydrology` after the formation climate (terrain version ≥ 4).
As planned above, with these details:
- The receiver is steepest descent on the filled surface. Inside a depression, flow follows a breadth-first tree to
  the vertex the flood reached first, which drains to the rim. This guarantees that each depression resolves its
  balance before its outlet.
- A flooded region is **one depression even if it holds several pits**, and its lake is balanced as one water body.
  The log counts such regions as "with several pits".
- Runoff: Budyko–Fu, w = 2.6. PET = 5.1 mm per °C-month above 0 °C, over a sinusoidal year between the coldest and
  warmest month. Open water loses 1.25 × PET − P. Ice-covered land returns all its precipitation.
- `Hydrology.Derive(geology, detail, inputs, seaLevel)` rebuilds the catchment, discharge, basins, lakes and trunks
  from the stored graph (also the entry point for gameplay discharge later). Flat map views: *Drainage basins*,
  *Rivers & lakes*, *Runoff* (`Surface/Editor/HydrologyMapViews.cs`). Nothing changes on the planet itself.

**Verification** (the user's save "Planet 31415 at 2704 Myr", 24,748 vertices, version 4; hydrology added in memory,
the save unchanged):
- **Compiles**; no console errors. **Runs in Unity.**
- **Correct:**
  - every vertex reaches a sink (topological order covers all 24,748; no cycles);
  - every receiver is a mesh neighbour;
  - water balance residual 1e-10 km³/yr;
  - deterministic (two runs identical);
  - exact `detail.bin` round trip (1.6 MB).
- **Results:**
  - 19,018 sinks.
  - 123 depressions: 11 terminal lakes, 29 open, 83 breached, 0 dry; 10 hold several pits.
  - Lakes: 2.5 M km² in total; the largest are 335k, 202k and 141k km² (Caspian 371k, Superior 82k).
  - Closed basins: 2.8% of the land (Earth ~18–20%).
  - Basins: the largest is 2.0% of the land, the five largest 7.6% (Earth: Amazon ~4.7%, the five largest ~14%).
  - 297 trunk mouths; maximum discharge 41,600 m³/s (Amazon ~209,000, Congo ~41,000).
  - Land: mean precipitation 1,244 mm/yr, PET 1,120, runoff 562, which is 45% of precipitation (Earth ~38%). Total
    runoff is 56,800 km³/yr from 1.0e8 km² of land (Earth ~40,000 from 1.5e8).
- **Cost:** 81 ms.

**Findings:**
- **Drainage is radial.** Each continent (40, 30, 18 and 12 M km²) splits into many small coastal basins, and rivers
  run straight to the nearest coast. The cause is in §4.3, not here: erosion lowers land toward a base level that
  rises with distance from the coast, which turns each continent into a dome. Earth's large basins need raised rims
  (escarpments, rift shoulders, marginal mountains) and interior sags (cratonic basins such as the Congo and Chad).
  This is now Open (§9 question 11).
- **Lakes are too large and too many** for Earth: 40 lakes over 2.5 M km². At ~20,000 km² a vertex, any closed
  depression in a wet climate fills to a huge lake. The breaching thresholds are still first guesses.
- **Land is wetter than Earth's.** That comes from the formation climate, not from the runoff rule.

#### Seed survey before tuning (2026-12-12, terrain version 5)

`World/Editor/SeedSurvey.cs` (menu *Discount Eden → World → Seed Survey*) ran six planets through the full
simulation (4000 Myr, ~25,000 vertices, timeline off) and Proceed, each saved as a world "Survey …". Output:
`TectonicsRuns/SeedSurvey_20261212_143657/` (`summary.csv`, `report.md`, three maps per planet). Configurations: the
scene's Earth-like settings (14 °C, 1 ocean, 23.44°, 24 h); dry cold (0.35 oceans, −2 °C, 45°, 40 h); wet hot fast
spin (1.8 oceans, 26 °C, 5°, 10 h).

| Planet | Land | Land T | Land P mm/yr | Runoff ratio | Largest / five largest basins | Closed basins | Lakes, largest |
|---|---|---|---|---|---|---|---|
| Earth-like 2718 | 27.8% | 18.6 °C | 1,049 | 0.41 | 5.0% / 19.8% | 0.8% | 2, 208k km² |
| Earth-like 1618 | 31.4% | 21.9 °C | 1,254 | 0.40 | 8.4% / 20.3% | 0.2% | 24, 1.8 M km² |
| Dry cold 4242 | 37.8% | −12.2 °C | 115 | 0.91 | 36.8% / 77.4% | 0.8% | 34, 2.0 M km² |
| Dry cold 9021 | 35.6% | −15.7 °C | 655 | 0.93 | 22.3% / 59.8% | 0.0% | 25, 343k km² |
| Wet hot 1337 | 4.8% | 25.8 °C | 1,485 | 0.54 | 21.1% / 35.7% | 7.7% | 11, 422k km² |
| Wet hot 7777 | 10.2% | 8.3 °C | 786 | 0.60 | 28.3% / 42.0% | 0.0% | 1, 37k km² |

**Works on all six:** no failures; water balance residual ≤ 4e-10 km³/yr; Proceed 12–16 s; simulation 13–15 min
per planet at this size.

**Findings:**
- **Domes are back on the Earth-like planets.** Both drain radially from the centre of their largest continent
  (maps), although the basin shares look Earth-like. The test planet (31415 at 2704 Myr) did not; these are 1,300 Myr
  older. Basin shares alone do not detect the pattern; judge the maps too.
- **Low sea level gives integrated drainage.** The dry worlds (sea level ~−3 km) expose the old shelves and margins,
  and their rivers join into long trunks (largest basin 22–37% of land; Earth's largest continents allow less).
- **Cold worlds fill their lakes.** PET counts only months above 0 °C, so at −12 °C nearly all rain runs off
  (ratio 0.91–0.93) and depressions overflow: 34 lakes, 6.3 M km² on 4242 with 115 mm/yr of rain. Sublimation and
  ice-covered lakes are not modelled.
- **Lakes too large** on four planets (largest 0.34–2.0 M km²; Caspian 371k): the §6.3 breaching thresholds.
- **Closed basins rare** everywhere except the small, steep land of 1337 (0–0.8% vs Earth ~18–20%).
- **Wet land** on the Earth-like planets (1,049–1,254 mm/yr vs ~800): the climate step.
- The wet hot worlds have little, high land (sea level +1.5–2.1 km): 4.8–10% land, colder than the sea (7777: 8 °C).

#### Fixes after the seed survey (Experimental, 2026-12-12)

The user asked for the survey's issues to be addressed (and set 2,000 Myr as the test simulation length).
- **Drainage follows the drawn terrain (version 5).** `Hydrology.Elevation` evaluates the elevation function at each
  vertex (base, profiles and grain detail, with the octaves the mesh resolves: finest wavelength ≈ 2 × the vertex
  spacing) instead of the per-vertex base + profiles. The difference is small (~80 m rms on land) but on worn-down
  continents it decides the drainage: on Earth-like 2718 the radial pattern became irregular basins, five largest
  20% → 30% of the land. Cost ~4 s per evaluation at 25,000 vertices (computed once per Run and reused). The erosion
  step (§4.3) still routes over its own per-vertex surface; phase D unifies them.
- **Sill incision (version 5).** An open (overflowing) lake cuts its outlet down over geological time and drains,
  so after the water balance every open depression becomes breached unless its basin is tectonically active: a
  member vertex with `faultActivity` ≥ 0.3 or a continental thermal age below 50 Myr (rifts, forelands, young
  belts). The balance is then rerun (at most 4 passes). Terminal lakes are unaffected; in gameplay they may still
  rise to their spill point (§6.3 decisions). The two thresholds are constants in `Hydrology`, not in the header.
- **Sublimation in the potential evaporation (version 5).** Months below 0 °C add the climate's sublimation rate
  (`FormationClimate.SublimationMmYr0` × e^(0.07·T), ~65 mm/yr at −12 °C), so cold dry land no longer returns ~90%
  of its precipitation as runoff.
- **Orographic rain (climate, all versions).** `ClimbRainPerKm` 0.5 → 0.1: the old value rained out ~45% of the
  passing moisture on a coastal cell 0.9 km up, giving 15,000–23,000 mm/yr on such cells and land wetter than the
  ocean. At 0.1 a 1 km range takes ~10% of the moisture flux (Western Ghats estimate 5–10%). Earth-like 1618: land
  maximum 23,268 → 8,026 mm/yr, 99th percentile 6,806 → 3,388. Land by latitude then matches Earth (0–10°: 1,958;
  10–20°: 1,294; 20–30°: 518 mm/yr); the land mean stays high (1,178) because 59% of that planet's land lies within
  20° of the equator. Known extreme: a saturated onshore flow climbing a 2.5 km cliff in one cell still condenses
  ~26 m/yr there (dry cold 4242, the exposed continental slope); 0.2% of its land exceeds 4,000 mm/yr. Saves with a
  detail.bin keep their stored climate; only saves recomputed on load change.
- **Rain target uses the open sea (climate).** The global precipitation target's ocean factor counts sea frozen in
  a season at the moisture step's reduced uptake (0.1). No change on the surveyed planets (open sea above 30% on all).
- **Tools:** `DrainageMetrics.Measure(…, basinOut)` and `RenderBasins` (basin map of any surface);
  `SeedSurvey.Rehydrate` (rerun a saved world's hydrology in memory, with maps) and `ClimateCheck` (rerun its climate,
  precipitation summary); the survey takes a simulation length (menu: 2,000 Myr) and names worlds with their time.
- **Not changed:** the wet hot planets' small, high land (1.8 oceans on Earth's continental volume floods all but the
  highest land; its land is colder than its sea through the lapse rate). That follows from the configuration.

#### Seed survey after the fixes (2026-12-12, 2,000 Myr)

Same configurations and seeds, 2,000 Myr (`TectonicsRuns/SeedSurvey_20261212_165112/`; worlds "Survey … at 2000 Myr").

| Planet | Land | Land P mm/yr | Runoff ratio | Largest / five largest basins | Closed basins | Lakes, total / largest km² | Max Q m³/s |
|---|---|---|---|---|---|---|---|
| Earth-like 2718 | 26.5% | 668 | 0.42 | 4.4% / 16.0% | 13.0% | 3.2 M / 736k | 51,000 |
| Earth-like 1618 | 33.1% | 869 | 0.43 | 15.2% / 33.4% | 19.0% | 8.1 M / 3.3 M | 258,000 |
| Dry cold 4242 | 37.2% | 374 | 0.89 | 47.6% / 60.7% | 61.6% | 8.3 M / 5.3 M | 87,000 |
| Dry cold 9021 | 31.9% | 475 | 0.86 | 31.7% / 67.0% | 32.3% | 13.3 M / 12.8 M | 92,000 |
| Wet hot 1337 | 10.2% | 490 | 0.44 | 15.0% / 29.2% | 23.5% | 2.6 M / 2.1 M | 23,000 |
| Wet hot 7777 | 8.5% | 869 | 0.56 | 26.2% / 49.5% | 41.6% | 1.0 M / 400k | 51,000 |

All six ran without errors; water balance residual ≤ 3.2e-10 km³/yr; Proceed 16–21 s (the elevation function at the
vertices adds ~4 s); simulation ~6.5–7 min per planet.

- **Fixed:** no radial drainage on any planet; branching, integrated networks (1618 has one Amazon-scale river,
  258,000 m³/s). Earth-like land precipitation 668–869 mm/yr and runoff ratio 0.42–0.43 (Earth ~800, ~0.4). Closed
  basins 13–19% of the land on the Earth-like planets (Earth ~18–20%).
- **Still wrong: giant terminal lakes in cold interiors** (12.8 M km² on 9021, 3.3 M on 1618's northern interior;
  Caspian 371k). At 2,000 Myr the continents keep deep, broad interior depressions, and in a cold climate a lake must
  cover most of such a basin before its small evaporation balances the inflow. On Earth closed basins of that size
  are filled with sediment (Tarim, Chad, the West Siberian plain); here erosion sends all its sediment to the sea
  (§6.3: accepted for now). Open question for the user: sediment infill of closed depressions (phase D brought
  forward), or another limit.
- Cold runoff ratios remain high (0.86–0.89) with sublimation added: below about −10 °C potential evaporation is
  only tens of mm/yr.

#### Sediment infill of closed depressions (Experimental, 2026-12-12, terrain version 5)

Approved by the user after the survey above. Sediment trapping does not depend on climate: a closed hollow, wet or
dry, keeps what flows into it until it is full (overflowing water leaves clear). So it is done in `MarginErosion`,
before the climate, and the sea-level solve accounts for it.
- **Routing surface:** the erosion's routing (priority flood from the ocean) runs over its eroded base plus the
  elevation function's own relief at the vertices (function − base at mesh resolution, the surface the hydrology
  routes over), taken once from the uneroded surface (~4 s). Filling hollows of the base alone missed the lakes: on
  Dry cold 9021 the base under the 12.8 M km² lake spanned 150 m while the drawn surface dipped 320 m below it.
- **Basins:** connected non-ocean vertices below their flood level. Everything reaching any of their vertices
  collects in the basin; it is filled from its lowest vertex up to a flat floor, at most to the spill level, and the
  rest overflows from the vertex the flood entered by. Stored in `margins.sedimentKm` (raising the base by
  `SedimentUplift` per km, as marine sediment does); the ledger counts it as deposited.
- **Active basins** (at least `ActiveBasinShare` = 25% of their area active by the hydrology's sill rule: fault
  activity ≥ 0.3 or thermal age < 50 Myr) subside as fast as they fill and trap nothing; sediment passes through, so
  rift lakes survive. A rule of any active vertex was too strict (Wet hot 1337: 5 of 158 vertices kept a 2 M km² lake).

Rerun in memory on the six 2,000 Myr survey worlds (`SeedSurvey.Redetail`, saves unchanged):

| Planet | Largest lake before → after (km²) | Lakes total after | Closed basins before → after | Five largest basins after |
|---|---|---|---|---|
| Earth-like 2718 | 736k → 197k | 1.8 M | 13.0% → 8.8% | 14.9% |
| Earth-like 1618 | 3.3 M → 748k | 1.3 M | 19.0% → 2.3% | 41.8% |
| Dry cold 4242 | 5.3 M → 7.6 M | 10.9 M | 61.6% → 61.0% | 56.0% |
| Dry cold 9021 | 12.8 M → 107k | 0.6 M | 32.3% → 2.3% | 63.8% |
| Wet hot 1337 | 2.1 M → 500k | 0.8 M | 23.5% → 6.8% | 28.9% |
| Wet hot 7777 | 400k → 42k | 0.1 M | 41.6% → 3.4% | 56.7% |

Water balance residual ≤ 1e-10 km³/yr on all six; nearly every fed basin is filled to its spill level (e.g. 1618:
607 of 611). Erosion takes ~6 s instead of ~2.4 s (the function evaluation); the detail pass rerun took 33–40 s in
`Redetail`. Repeated runs give identical statistics (9021 and 7777 unchanged by the active-share change).
- **Remaining large lakes** are not climate artefacts: 1618's is an enclosed below-sea basin 4.8 km deep on
  continental crust, a cut-off piece of ocean (Black Sea, Caspian), only partly filled; 4242's sits on old ocean floor
  exposed by the dry world's low sea level (−3.3 km), 13% of the planet, with no continental crust to erode nearby.
- **Trade-off, Open (question for the user):** closed basins fell to 2–9% of the land on four planets (Earth ~18–20%).
  Erosion's volume is an end state of the planet's whole history, enough to fill every hollow to its rim, and the
  model has no arid-climate limit on supply or tectonic rim uplift (Great Basin, Tibet, the Altiplano). Options: (a)
  accept; (b) scale the sediment a basin traps by its formation-climate runoff (arid basins receive little), which
  needs the climate before erosion (the climate would then run twice, or once on the uneroded surface); (c) widen
  "active" to the hydrology's endorheic regions near young belts.
- Not checked yet: the elevation agreement test with the new sediment field; a fresh Proceed (only in-memory reruns).

**Delivery limited by aridity (option (b), chosen by the user 2026-12-12; Experimental).** Before erosion the formation
climate is run once on the uneroded surface (~9–11 s) and turned into runoff by the hydrology's rule
(`Hydrology.RunoffMm`). Each closed basin receives the share min(1, R̄ / `DeliveryRunoffMm`) of its catchment's
erosion, R̄ being the mean runoff of everything that reaches it (overflow from basins upstream included); land whose
drainage first reaches the basin keeps the rest as crust (its erosion does not happen: dry land erodes little and
stores what moves in fans), so the ledger stays closed. The routing found before the correction is kept. The final
climate still runs after erosion, so the climate runs twice: Proceed takes ~12 s longer.

| Planet | Largest lake (km²) | Lakes total | Closed basins | Five largest basins | Crust kept by aridity |
|---|---|---|---|---|---|
| Earth-like 2718 | 197k | 1.7 M | 8.1% | 16.6% | 2.6e8 km³ (26% of erosion) |
| Earth-like 1618 | 748k (inland sea) | 1.7 M | 2.7% | 35.1% | 3.5e8 km³ |
| Dry cold 4242 | 211k | 3.2 M | 27.3% | 21.0% | 1.7e9 km³ |
| Dry cold 9021 | 1.8 M | 2.5 M | 13.7% | 39.6% | — |
| Wet hot 1337 | 485k | 0.8 M | 7.1% | 29.5% | — |
| Wet hot 7777 | 208k | 0.5 M | 30.0% | 40.7% | — |

(`DeliveryRunoffMm` = 100 mm/yr; residual ≤ 3.2e-10 km³/yr on all six; the detail pass rerun took 43–50 s.)
- Dry worlds keep closed basins again; Earth-like planets stay at 3–8% (Earth ~18–20%).
- Sweep on the Earth-like worlds: a reference of 300 or 1,000 mm/yr raises 1618's closed share to 14–15%, but brings
  back its 3 M km² lake, because they are the same basin: a cold interior basin with moderate runoff. On Earth closed
  basins are deserts and their lakes small; a basin collecting that much water would overflow and drain. Kept at 100.
- 9021 has a 1.8 M km² terminal lake again (a cold, arid basin left mostly unfilled, where low evaporation needs a large
  surface). Open: whether cold terminal lakes need a further limit (frozen lakes evaporating less but also receiving
  meltwater only in summer).
- Open: the Earth-like closed-basin share. It likely reflects how little true desert the formation climate makes on
  these planets; check the arid land share before changing erosion further.

#### Waterfalls and maximum river steepness (user requirement, 2026-12-12; Open, for the ground LOD)

The user wants rivers to have a maximum steepness: where a river would be steeper, it forms a waterfall instead.
- **Not at this stage.** A waterfall is a sub-kilometre feature; mesh vertices are ~150 km apart, so every route
  segment averages its drop over 150 km and none is steep. Nothing is visible from orbit (orbital visibility rule), and
  nothing needs storing: the receiver graph and the elevation function determine where the steep reaches are, so the
  ground LOD can derive them deterministically.
- **Where it belongs:** valley carving (phase C), when channels get an elevation profile z_c(s) at the LOD's
  resolution. Proposed: a maximum channel gradient depending on discharge (large rivers grade gently: S_max ∝ Q^−0.3 to
  −0.5, as in Earth's concave long profiles, with a floor for small streams); where the terrain's drop along the route
  exceeds what S_max allows, the channel stays graded and the excess drop is concentrated in vertical steps
  (knickpoints) at the lips of the steep reach: fault scarps, escarpments, plateau edges, hanging valleys left by ice
  (feature profiles and the ice field give these). A step is a waterfall above a height threshold, rapids below.
- **Data later:** knickpoints are derived, not stored; a debug overlay can list them once LOD carving exists.

#### Phase B: lakes in the Natural view (built 2026-12-13, Experimental)

The shader needs a water level per location: S everywhere, or the lake level inside a lake. Proposed: a per-vertex
lake level, with each triangle taking the highest level of its lake vertices. Water is drawn where the elevation is
below that level. Shorelines are mesh-accurate at orbit; finer LODs refine them. Lake water at the same depth reads
like the ocean's (shelf tint and so on). Salt-flat tint for dry closed basins belongs to §5.2. CPU twin for
ground-level and land/water queries; the agreement test gains a lake check.

**As built.** Nothing new is stored: the view derives everything from phase A's fields.
- `Hydrology.WaterCodes` gives each vertex a code: sea (below sea level, outside inland depressions), coast (land
  next to the sea), land, a lake level (a depression holding a lake, and the ring of vertices around it), or dry (a
  depression without a lake). The view uploads it as `_NvWater`; `Hydrology.WaterLevelKm` and the shader's
  `WaterLevelKm` are twins.
- Level per point, from the triangle the climate is read in (version 3: the warped base's triangle and weights):
  - a triangle touching a lake's depression or ring: the highest lake level among its vertices, falling by
    `ShoreFadeKm` (0.5 km) toward vertices outside the lake and its ring, so the level is continuous and the shore
    follows the terrain instead of ending at a triangle edge (the drawn terrain has finer detail than the
    hydrology's, and dips below the level just outside the depression);
  - a triangle touching only a dry depression: no water, **even below sea level** (before, such basins showed sea);
  - any other: the sea, falling by the same 0.5 km toward land vertices away from the coast. Coastal triangles keep
    the exact sea level, so coastlines are unchanged; inland dips below sea level that the hydrology does not
    resolve stay dry (before, they showed as polygonal patches of sea on flat lowland just above sea level).
- Lake water uses the ocean's water colour and depth absorption. Lake ice is estimated from the air over the lake
  (freezing at 0 °C instead of −1.8 °C), with the sea ice's look. The surface cover treats inland depressions as land
  even below sea level.
- Old worlds without hydrology (contract < 0.6.0) draw as before.

**Checks (seed 1618 Earth-like at 2,000 Myr, detail pass rerun in memory):** compiles; elevation agreement test: GPU
and CPU elevations differ by at most 5.07 m (rms 3.3 cm) and land/water, now against each point's water level,
differs at **0** of 100,000 points at 7, 12 and 16 octaves (1,363 points in lake triangles, 6,903 in dry-basin
triangles). Rendered from orbit: terminal and open lakes show with turquoise shallows; cold lakes freeze.

**Known limitations:**
- On near-flat lowland, shores (lake and sea alike) follow the smooth base's polygonal contours, visible as straight
  edges; the terrain function's, not the water's (§7 coastlines).
- Lakes are the formation climate's; gameplay lake levels are later work.
- Salt flats: built 2026-12-13, below.

**Salt flats (built 2026-12-13, Experimental).** Salt gathers only where water leaves a basin by evaporation, so
open lakes (with an outlet) count as fresh and get none; terminal lakes count as saline. Their flats are the floor a
lake floods in wetter periods and leaves crusted as it shrinks (Lake Bonneville's floor around the Great Salt Lake),
so they reach a **high stand**, not the rim:
- `Hydrology.HighStandKm`: the lake level from the same balance (`Derive`) with `HighStandRunoffFactor` (2) times
  the formation runoff, at most the spill level. Computed when the view is built, not stored (one elevation
  evaluation per vertex: **~4.2 s per planet load**, measured on seed 4242).
- `Hydrology.SaltLevels` gives each vertex of a terminal lake's depression that high stand (a `Dry` depression, which
  the Budyko rule never produces today since some runoff always arrives: its floor + `SaltPanDepthKm`, 0.1 km). The
  view uploads it as `_NvSalt`; the pan level fades by 0.5 km toward vertices outside the basin, like the lakes
  (`Hydrology.SaltLevelKm` and the shader's `SaltPan` are twins).
- Drawn in the surface cover where the elevation is below the pan level, on gentle slopes only (fading out between
  1 % and 2 %: on slopes old shorelines are terraces, not crust): patchy tan-grey mud and gypsum to white halite, a
  darker damp fringe. Lake water is drawn over it; snow covers it.
- Seed 4242 (dry cold, 2,000 Myr): 50 terminal lakes, 46 rise at the high stand (mean 46 m), 5 to their spill; the
  band between lake and high stand covers ~584,000 km² (33 vertices). It shows as a grey-white rim around the largest
  terminal lake.
- Open: what sets salinity beyond closed/open (salt supply from evaporite or volcanic rock, groundwater, age of
  closure, wind) is not modelled; the high-stand factor is a placeholder for the climate's past variability. A wetter
  gameplay climate can raise a lake over its flats (gameplay lake levels, later).

#### Arid land and closed basins (measured 2026-12-13, current climate with ocean circulation)

UN aridity index (precipitation / PET, PET by `Hydrology.PetMm`), share of land; ice-covered land (ice fraction > 0.5)
apart. Earth (UNEP): hyper-arid ~7.5 %, arid ~12 %, semi-arid ~18 %, dry sub-humid ~10 %; closed basins ~18–20 %.

| World | Land | Rain on land | Hyper-arid | Arid | Semi-arid | Dry sub-humid | Drylands | Closed land |
|---|---|---|---|---|---|---|---|---|
| Showcase 31415 (2,704 Myr) | 20 % | 1,108 mm | 0.7 % | 5.1 % | 26.5 % | 9.7 % | 42 % | 8.7 % |
| Earth-like 2718 (2,000 Myr) | 27 % | 677 mm | 0.5 % | 6.0 % | 28.0 % | 9.9 % | 44 % | 6.1 % |
| Earth-like 1618 (2,000 Myr) | 33 % | 870 mm | 3.1 % | 8.4 % | 22.0 % | 7.2 % | 41 % | 2.7 % |

Findings:
- Rain on land is now near Earth's (~800 mm); the 1,050–1,250 mm measured before the ocean circulation (§5.1.4–5.1.6)
  is gone. The total dryland share matches Earth's.
- **Too little true desert:** hyper-arid and arid land is a third to a half of Earth's, semi-arid land too much. On the
  showcase, 21.5 % of the land gets < 250 mm/yr (Earth-like), but half of that dry land has a mean below 0 °C: polar
  deserts. Hot, dry subtropical deserts are under-represented: the subtropical dry belt is weak. Part may be the PET
  rule, temperature-only (Thornthwaite-like), which under-predicts evaporation demand in hot deserts against the
  Penman-based UN index.
- **Dry land is closed less often than on Earth:** 21.6 % of the showcase's dry land (< 250 mm) drains nowhere, 5.1 %
  of its wetter land. On Earth roughly half of the drylands are endorheic.
- So the low closed-basin share has two causes: fewer hot deserts (climate) and fewer basins kept closed within the
  deserts (terrain: erosion and infill, or too few tectonic basins). Open; see the handoff for the proposed order.

#### Phase C: valley carving (elevation function version 5) — deferred (orbital visibility rule, 2026-12-12)

Trunks become a new feature class, `River` (appended to `FeatureType`). They reach every pixel through the existing
per-triangle segment lists (§4.2.3), so carving is exact at every LOD and agrees between GPU and CPU.
- **Channel elevation z_c(s)** along each trunk: the vertex elevations, made monotone downstream (a running minimum
  with a small minimum slope) and ending at the drainage base. A route that crosses a filled saddle cuts a gorge, as
  antecedent rivers do. Inside lakes there is no carving.
- **Valley:** elevation = min(terrain, z_c(s) + valley(d)), where d is the distance to the axis. The floor width and
  depth scale with formation discharge (hydraulic geometry, width ∝ Q^0.5) and with relief amplitude. The axis is the
  *valley*, not the channel: the floor spans the corridor, so finer LODs can still place the channel.
- **Noise near the channel:** detail′ is damped toward the axis, so the valley floor descends monotonically at any
  octave count (§6.2: terrain rises away from channels, noise kept inside that constraint).
- Versions: worlds saved at version 4 keep version 4. Rerun the agreement test (GPU vs CPU, land/water), and add a
  check that z_c is monotone, sampled along every trunk.
- Cost: likely a few thousand extra segments (8,882 today). Measure the redraw time and the CPU `ElevationKm` cost.

#### Phase D: sediment at real mouths

`MarginErosion` uses phase A's routing (2) since it runs before the climate; closed depressions trap sediment (see
"Sediment infill" above, done). Its mouths then coincide with the river mouths. Deltas sized by formation discharge and sediment belong to the coastlines step (§7).

#### Later (not in this plan)

- Gameplay discharge: one pass in stored order over the fixed graph with the gameplay runoff (§6.1), plus lake levels
  from the same water balance. It needs a gameplay climate first.
- Finer-LOD tributaries (§6.2). They read: receivers, depressions, trunk corridors, formation runoff and climate,
  crust composition (erodibility) and relief. Drainage density can then be derived from these, with no new stored
  field.

#### Questions put to the user (answered 2026-12-12, see the top of this section)

1. **Lake levels in gameplay** (§9 question 3). Proposed: a lake that existed at formation may rise and fall within its
   depression, up to its spill level. A wetter climate never fills a dry basin. Above the spill level it overflows
   along the stored spill route, so a dry valley can become a river (a wadi flowing again). Is that within "rivers stay
   where they are"?
2. **Erosion and terminal basins.** `MarginErosion` runs before the climate, so it can't know which basins are
   terminal. Its sediment passes through them to the sea. Accept for now, or run erosion → climate → hydrology →
   erosion again (≈ +2 s, and the climate would see slightly different land)?
3. **Shelf drainage depth.** S − 0.13 km by default, or bound it by how far gameplay sea level may fall (§9 question 8)?
4. **Breaching thresholds** (50 m, 2 vertices) and the **trunk threshold** (100,000 km²): first guesses, to be tuned on
   the measured depression and trunk counts.

## 7. Coastlines and other things visible from space

Coastline character comes from the margin type, through the features and fields above:
- **Active margins** (trench offshore): steep, straight coasts and a narrow shelf.
- **Passive margins:** wide shelves and drowned river valleys.
- **Large river mouths:** deltas, sized by formation discharge and sediment.
- **Formerly glaciated coasts:** fjords (if ice is in scope).
- **Rifts:** narrow seas with steep flanks.

Other things that are visible from space and should come out right:
- shallow-shelf colour;
- large lakes and salt flats in closed basins;
- ice caps;
- mountain shading, through relief amplitude and grain;
- later, deserts versus vegetation, from the precipitation field. Vegetation itself is out of scope here.

## 8. Order of work

Each step adds its own sections, so each is a minor contract version.

1. **Shared elevation function.** Move the detail function out of the view shader into a versioned function with a
   CPU twin, driven from saved inputs. This is the foundation, and it fixes coastline consistency.
2. **Tectonic features and fields.** Ridges, transforms, trenches, rifts and orogen crests, plus relief amplitude,
   grain and style. Needs no climate; all the inputs exist.
3. **Formation climate.** Implemented (Experimental, §5.1): version 2 with orbit, spin, seasons and ice mass balance.
4. **Hydrology and erosion.** Erosion and margins implemented first (§4.3, version 4); hydrology to follow.
5. **Coastline character.**

Verification for each step (CLAUDE.md): compiles; runs in Unity; correct (visual inspection, plus checks such as
"every river reaches the sea or a closed basin" and "the CPU and GPU elevation agree to a stated tolerance"); and
cost measured at 20k vertices and at the largest supported mesh.

## 9. Open questions

1. **CPU/GPU agreement of the elevation function.** What tolerance is acceptable? To be settled by testing (user,
   2026-12-11). First measurement (§3.1): under 1 mm, with no land/water disagreements in 100,000 points, for the
   version 1 function. A coastline that differs by a few
   metres between the orbital view and ground level may be invisible; one that differs by a kilometre isn't. This
   ties into the project-wide cross-platform determinism question.
2. **Store or recompute the pass's results?** Recommended: **store**. Unlike Surface colours (recomputed on load,
   `GEOLOGICAL_OUTPUT.md` §7), these results define the world. An algorithm change must not move rivers in existing
   saves. They are small.
3. **Lake levels in gameplay.** May an existing lake, terminal ones included (a Caspian), rise and fall within its
   basin as the climate changes, or is its extent fixed? (Decided: generation creates lakes; climate change
   doesn't.)
4. **Ice.** Is glaciation in scope? It needs the formation climate and changes terrain (fjords, U-shaped valleys).
5. **Raw indices in the contract.** Once the descriptors exist, do orogeny, extension and the other indices stay in
   the save? Recommended: keep them as inputs, since they're cheap.
6. **Mesh refinement.** Should the pass refine the mesh (e.g. 4× the vertices) before hydrology, so basins and divides
   are better resolved? The extra vertices would be stored or regenerated deterministically.
7. **Feature extraction thresholds.** Which orogens become crestline splines and which only get fields? Where does a
   river become a stored trunk? These are tuning questions, to settle by inspection.
8. **Sea level at finalisation.** The pass shapes coasts at the sea level of the chosen moment. How far can gameplay
   sea level move? That bounds how far below today's sea level the drainage and coastline character must be
   meaningful.
9. **Diffuse plate boundaries (2026-12-11, §4.2.1 findings).** **Decided (user, 2026-12-11): option (b).** The
   question was how to make ocean features (ridge axes, transforms, trenches, abyssal-hill grain) Earth-like when the
   simulation's boundaries are broad zones and its ocean ages are noisy. Options were (a) follow the diffuse zones
   (skeletonise them into centre lines); (b) segment the final velocity field into rigid plates and place crisp
   boundaries between them, classified by relative motion, as an elaboration that must agree with the coarse fields;
   (c) narrow the boundaries in the tectonics simulation itself. Implemented in §4.2.2.
10. **Land area and continental freeboard (2026-12-12, §4.3).** With erosion, land stands Earth-like but covers only
    ~20% of the showcase planet (Earth ~29%), and crust is thinned hard because the sea sits low (oceans cover 80% of
    the surface). Options: raise the default water amount; raise the tectonics default for initial continental crust
    (a settings change, but it needs the batch comparison against the baseline); or accept smaller land on such
    planets. Open: measure on several seeds first.
11. **Continental drainage structure (2026-12-12, §6.3 findings).** The base level of §4.3's erosion rises with
    distance from the coast, which makes every continent a dome with radial drainage: the largest basin is 2% of the
    land (Earth's Amazon ~4.7%), and closed basins cover 2.8% (Earth ~18–20%). Options: (a) let erosion keep the
    long-wavelength shape of the uneroded surface (erode the short wavelengths, with interior lows staying low); (b)
    model rims and sags explicitly (passive-margin escarpments and rift shoulders; cratonic sag basins from the
    crust's age and thickness); (c) accept. **(a) chosen by the user (2026-12-12) and implemented as version 5
    (§4.3.1). It did not fix the drainage: the uneroded continents are already domes.** Open again: next options are
    (d) flow-dependent erosion (stream power on the mesh, an implicit O(n) solver per step, which lets big rivers
    capture their neighbours), (b) above, or both. **(d) chosen and built (§4.3.2): it gains little on its own (five
    largest basins 9.7% → ~11% without flattening the land).** Open: the dome itself. One physical candidate for (b):
    old continental lithosphere is cold and subsides thermally (on Earth, old platforms and sag basins lie lower
    than young, warm crust), while the tectonic elevation ignores the continents' thermal state. **Resolved
    (2026-12-12, §4.3.3): the cause was a bug, the inverted erosion clock. With it fixed, the largest basins are
    Earth-like (3.2% and 14.2% of the land). The thermal offset is kept as physically grounded; stream power was removed.**
    Still open: closed basins cover only 2.8% of the land (Earth ~18–20%).
