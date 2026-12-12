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
    fraction, bluer. So snowlines follow the ridges of the detail relief rather than the mesh.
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
