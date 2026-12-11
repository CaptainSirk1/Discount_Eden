# Planetary Parameters and Cloud Overlay — Design

Status labels follow CLAUDE.md: **Confirmed** (a requirement), **Decided**, **Experimental**, **Open**. "Proposed"
marks a recommendation for an item still Open.

**Approved by the user on 2026-12-10**, with two changes, both reflected below:
- The gravity range follows from size **and composition** (2.3).
- Clouds run at **timelapse speed**: as fast as they can while staying readable (3.4).

Questions listed as Open in section 6 stay open.

**Cloud overlay dropped (user decisions 2026-12-10):** after seeing steps 4–5 in the scene, the user found seams and
that "the overall effect just doesn't really serve the scene at this stage". For the tectonics phase it is replaced by
ocean mist and an atmospheric tint (`ATMOSPHERE_VIEW.md`). Complex clouds wait until tectonics is finished. The planet
parameters (section 2) and the playback clock (steps 1–2) stay in use; the geography map (step 3) is now built on demand.
- The cloud code (`PlanetClouds`, `CloudFields.compute`, `CloudShell.shader`) was removed after commit a029d8f,
  which has the last version. The user does not expect to revive it. The record of steps 4–5 below stays as a
  reference.
- **Open** (the user's direction, for after tectonics): a more sophisticated climate/weather simulation run in the
  background once the player has chosen the final planet. Possibly with procedurally generated weather phenomena
  saved and replayed. Unsolved: making replayed weather seamless, and adapting it as terraforming changes the
  climate. Shortcuts are still to be worked out.

Related: `SURFACE_COMPOSITION.md` (the Surface assembly, `PlanetEnvironment`, the climate stand-in and the Natural
view, which this builds on). The cloud overlay comes **before** the later moisture/erosion pass, as a visual aid for
climate.

## 1. Requirements (user, 2026-12-10)

**Planet parameters**
- Users control what they would actually want to choose. All Confirmed:
  - planet size;
  - surface gravity, within a range that depends on the size;
  - atmospheric thickness;
  - atmospheric decay (how fast the atmosphere is lost);
  - rotation speed;
  - axial tilt.
- Less visible properties are **derived from** those choices, never set directly (Confirmed): core composition
  and magnetic field strength.
- Earth-like defaults, so the physics stays real at the default (Confirmed). Control over the perceived passage of
  time comes later (Open, not part of this work).
- Rotation speed during the tectonics run is a slider that need not reflect reality. The true speed is set after
  the planet is accepted: that phase shows the planet as it really looks, and is where users will fine-tune it
  (Confirmed). The acceptance phase does not exist yet.

**Clouds**
- A flat cloud layer over the planet, no volumetrics (Confirmed). Its height above the surface depends on planet
  size and the resulting atmospheric thickness.
- It should look like an accelerated atmospheric simulation, if that can be done inexpensively, and look good.
  Geography should affect the weather where that is efficient (Confirmed).
- It is visual only. It must not slow the tectonics simulation (Confirmed).
- It is divorced from the tectonic time scale: no animation speed could match geological time (Confirmed).
- It stays **tied to the timeline**: skipping the tectonics animation back skips the clouds back too, for visual
  coherence. The clouds can be toggled on and off independently (Confirmed).

## 2. Planet parameters

### 2.1 User-set (Proposed)

| Setting | Default (Earth) | Where | Notes |
|---|---|---|---|
| Planet radius | 6371 km | tectonics `physicalRadiusKm` (exists) | unchanged |
| Surface gravity | 9.81 m/s² | `PlanetEnvironment` (new) | range limited by radius (2.3) |
| Surface pressure | 1 bar | `PlanetEnvironment` (exists) | "atmospheric thickness" |
| Atmospheric decay | Earth-like (≈ none over the run) | `PlanetEnvironment` (new) | stored now; its effect on pressure over time is a later step (Open) |
| Day length | 24 h | `PlanetEnvironment` (new) | drives the wind bands (section 3.2) |
| Axial tilt | 23.4° | `PlanetEnvironment` (new) | seasons and the swing of the rainy equatorial band |
| Displayed spin speed | 0 (off) | `PlanetTectonicsMesh` (new) | viewport convenience only: how fast the drawn planet turns (2.4) |

### 2.2 Derived and shown, not set (Proposed)

- **Bulk density** = 3g / (4πGR).
- **Core mass fraction** from bulk density, with a two-layer rock + iron model (rock ~3.3–4 g/cm³, iron core
  ~8–12 g/cm³ compressed). Shown as a readout. Compression at large radius is ignored at first (Open).
- **Magnetic field strength:** the field needed to hold the atmosphere at the chosen decay rate. A slow decay
  implies a strong field and a fast decay a weak one, cross-checked against core size and rotation. A large
  mismatch could be flagged ("this planet would struggle to hold a field this strong"). The exact model is Open; it
  has no effect until atmosphere loss is modelled.
- **Atmospheric scale height** H = R·T / (M·g):
  - R is the gas constant, T the surface temperature from the climate stand-in, M the mean molar mass of the
    atmosphere's composition.
  - Earth: ≈ 8.5 km.
  - It sets the cloud deck's altitude (section 4.3) and feeds the wind model.

### 2.3 Gravity range from size and composition (Decided 2026-12-10, model Experimental)

The planet is modelled as three layers, always in this order:
1. an iron core;
2. a rock mantle;
3. the planet's water inventory (the existing setting) as an outer water/ice shell.

Iron is always inside, so a water-rich planet is light and cannot carry iron near the surface. The user's
requirement: no ice world with iron on the outside.

**Model:**
- **Rocky part:** the Zeng et al. (2016) mass–radius fit, R = (1.07 − 0.21·CMF)·M^e, in Earth units.
  - e = 1/3.7 at or above 1 Earth mass, as published.
  - e = 1/3.3 below it, because small bodies are less compressed. Fitted here; continuous at 1 M⊕.
- **Water/ice shell:** added by volume at 1300 kg/m³.
- **Gravity range:** for the chosen radius and water inventory, the gravity of the lightest plausible planet
  (core mass fraction 0, no core) to the heaviest (CMF 0.7, Mercury-like).
- **Derived readouts:** from the gravity the user sets, mass, bulk density, core mass fraction and water mass
  fraction.
- **Water that cannot fit:** if the inventory alone would make a planet larger than the chosen radius, the
  inventory is flagged as impossible for that size.

Check of the model against real bodies (radius from the real mass and core fraction):

| Body | Model radius error |
|---|---|
| Earth | +0.2% |
| Venus | −0.4% |
| Mars | −2.9% |
| Mercury | +0.2% |
| Moon | +3.1% |
| Ganymede (≈ 45% water) | −0.4% |

Resulting ranges:

| Case | Gravity range |
|---|---|
| Earth radius, 1 ocean | 7.9–13.2 m/s² (Earth 9.81 ↔ CMF 0.32, Earth's real value) |
| Earth radius, 600 oceans | 4.4–6.4 m/s² |
| Mars radius, 1 ocean | 3.4–5.6 m/s² |
| Ganymede radius, 50 oceans | 1.4–1.8 m/s² (real 1.43) |

**Use of gravity:**
- Gravity replaces the "Earth density, g ∝ radius" assumption in `SimpleClimate.AllVapourBar`.
- The value used is the setting clamped to the plausible range.
- With the default (9.81 m/s² at Earth radius), results are unchanged.

Not modelled: the crust composition sliders (surface minerals, a negligible share of the bulk), and lighter
ices or gas envelopes.

### 2.4 Rotation during the run vs after acceptance (Proposed reading of the requirement)

Two separate quantities:
- **Day length:** the physical value. It always drives the winds, so the circulation pattern is what that planet
  would really have.
- **Displayed spin:** how fast the drawn planet visibly turns. Purely a viewport convenience, set freely, on real
  time. After acceptance the view shows the true day length instead (acceptance phase: Open).

**Spin axis:** the planet's local +Y, which is also the flat map's north.

**Displayed spin (Decided, user 2026-12-10: the planet turns, not the sun; a viewport convenience only):**
- Wholly separate from the planet's physical rotation (`dayLengthHours`, which drives the winds). Neither one
  changes the other.
- Runs on real time only: a steady rate while the simulation runs, is paused, or replays at any speed. Not part of
  the timeline, so it does not rewind (user request 2026-12-10).
- Default 0 (off).
- The drawn planet rotates about +Y. Its drawn children (tectonics preview, replay mesh, Natural view, later the
  clouds) and the gizmos all get `PlanetTectonicsMesh.DisplayRotation`.
- The Planet object in the scene never moves. So the scene is not modified every frame, and the flat map and all
  simulation data stay in the planet's own frame.
- The spin slider sits in the tectonics inspector's Simulation box, under the playback buttons, labelled "Planet spin
  (visual)" (user request: easy to find, and clearly visual only).

**Tilt and seasons:** the sun's latitude over the surface follows the season (subsolar latitude). The axis is drawn
upright; the sun moves north and south over the year instead of the axis nodding toward it. Seen from the planet's
surface the two are the same.

## 3. Cloud model

### 3.1 Principle: a function of (displayed planet, cloud time) (Proposed)

A cloud animation that integrates step by step cannot be run backwards, and recording it would cost memory. Instead,
the clouds on screen are a **pure function** of two things:
1. the geography of the displayed frame;
2. a cloud time derived from the displayed tectonics time.

The same frame therefore always shows the same clouds. Rewinding, scrubbing or replaying regenerates them exactly,
with nothing stored but a small geography map per recorded step (section 4.1).

The animation uses the **flow-map** technique:
- Cloud texture coordinates are carried along a steady wind field for a limited time.
- Two copies, offset by half a cycle, are cross-faded so the stretching never builds up.
- Combined with noise that evolves slowly over time, this looks like advected weather but can be evaluated at any
  time directly.

Storms are swirls whose turning direction follows the Coriolis sign of each hemisphere, placed along the storm
tracks.

### 3.2 Large-scale circulation from rotation, tilt and gravity (Proposed)

- **Hadley cell extent** follows the Held–Hou scaling, φ_H ∝ √(g·H·Δθ) / (Ω·a), calibrated so Earth gives ~30°.
  Ω is the rotation rate and a the radius.
  - Slow rotation: one cell from equator to pole (Venus-like).
  - Earth: three cells per hemisphere.
  - Faster rotation: more, narrower bands.
- **Winds:** easterly trades in the Hadley cell, westerlies in the Ferrel cell, polar easterlies, and jets at the
  cell edges.
- **Rainy equatorial band** (the intertropical convergence zone): it follows the subsolar latitude. Its seasonal
  swing grows with tilt and is larger over land. A year passes on the cloud clock (3.4), so seasons cycle visibly.
- **Cloud occurrence by latitude:**
  - dense along the rainy equatorial band;
  - clear in the subtropical descending zones (the desert belts);
  - dense along the mid-latitude storm tracks;
  - patchy toward the poles.

### 3.3 Geography (Proposed, cheap and on the GPU)

All of this is computed on a low-resolution latitude–longitude grid (≈ 256 × 128):
- **Moisture source:** open ocean, scaled by surface temperature. Land is a weak source.
- **Moisture transport:** a steady-state solve along the wind, so continental interiors far downwind of the ocean
  are dry. A few hundred relaxation iterations on the GPU, re-run only when the geography changes.
- **Orographic lift:** wind blowing up a slope (wind · ∇h > 0) makes cloud and rain on the windward side. The air
  that crosses is depleted, which gives rain shadows in the lee.
- **Land/sea contrast:** a slight, monsoon-like shift of the rainy band toward large landmasses in summer.

This is the same circulation and moisture logic the later moisture/erosion pass needs. That pass would run it
properly, to a settled long-term state, instead of animating it (Open: whether it reuses this code).

### 3.4 Cloud clock (Decided 2026-12-10: timelapse speed)

**Requirement:** clouds move at timelapse speed, as fast as they can while staying readable.

A fixed "weather per Myr" mapping would not give that: the run's Myr per second varies with mesh size and settings.
So the clock is defined by a **rate in weather time per real second of playback** (`weatherHoursPerSecond`), applied
to the timeline's **playback clock** (`PlaybackClock`, in the tectonics assembly because it belongs to the timeline):
- The clock maps simulated time to playback seconds, recorded as the run goes. Each new completed time adds the wall
  time the simulation actually spent playing since the previous one, so live it runs 1:1 with real time.
- Where no playing time was measured (single steps), it adds ΔMyr / `BaseReplayMyrPerSecond`.
- First version used ΔMyr / `BaseReplayMyrPerSecond` throughout. Early steps run faster than the run's average, so
  the clock ran ahead of real time and the shown clock lagged it by over 3 s. Replaced the same day.
- **Live:** weather runs at the chosen rate.
- **Replay:** 1× replay plays at the run's average pace (`BaseReplayMyrPerSecond` = total Myr / total playing time).
  Over the whole run its duration matches, but weather is faster than live where the run was fast, and slower where
  it was slow. 2× and 4× run proportionally faster.
- Rewinding shows exactly the earlier cloud times. Steps re-simulated after a rewind record new ones.
- **What the shown clock follows:**
  - while a replay plays: the continuous timeline head;
  - otherwise: the time of what is shown (a paused replay frame or the newest step).

  So a paused frame looks exactly like the live view after rewinding to it. It advances smoothly toward that target
  at the playback speed, and snaps on seeks, rewinds and restarts (`PlanetTectonicsMesh.PlaybackSeconds`).
- **Rate:** "as fast as readable" means the fastest-moving clouds shift only a few pixels per frame at normal zoom.
  The starting point is a satellite timelapse (roughly a day of weather every few seconds), tuned by eye in step 5.
  It is a view setting.
- Clouds freeze while the run or replay is paused (Open: idle drift when paused).

### 3.5 Early atmosphere

- While the climate stand-in reports a steam-dominated atmosphere, cloud cover goes to a full overcast deck. It
  thins as water condenses, so the oceans emerge from under clouds. This is the 2026-12-07 idea in
  `SURFACE_COMPOSITION.md` section 6.
- The inputs already exist: surface temperature and water-vapour share.
- Above the temperature where the surface glows, the deck shows the glow from below, dimmed.

## 4. Architecture

### 4.1 Data flow (Proposed)

```
PlanetTectonicsMesh ──PreviewUploaded / TryGetSurfaceView──► PlanetClouds.RecordGeography(step, time)
  (unchanged)                                                 │  128×64 map: elevation above sea level,
                                                              │  land/ocean, surface temperature (~24 KB)
PlanetTectonicsMesh.DisplayTimeMyr ─────────────────────────► │  looked up for the displayed time
                                                              ▼
                                            GPU: circulation + moisture fields (on geography change)
                                                              ▼
                                            GPU: cloud shell shader, flow-map animation (every frame)
```

- **New component** `PlanetClouds` in the `DiscountEden.Surface` assembly. It reads `PlanetEnvironment` (settings,
  climate state, sea level) and the planet. Tectonics is untouched (one-way coupling, decision 11.1 of the surface
  doc).
- **Geography track** (as built in step 3, which differs in places from this outline; see section 5):
  - The Surface side keeps its own small track of geography maps, keyed by step and recorded as the run goes.
  - It is truncated and re-recorded when the run rewinds and branches.
  - During replay the map for the displayed time is looked up (the nearest earlier one; geography changes slowly).
  - Why not read geography from the replayed mesh: the Natural view does not displace the mesh (relief is drawn by
    lighting), so elevation is not reliably in the recorded vertices.
- **Memory:** ~24 KB per map. One map per replay frame is ~10% of the replay's own ~200 KB per frame. It stays
  within the existing timeline budget, or records every few frames.

### 4.2 Costs (targets, to be measured)

- **Tectonics:** none. Recording a map runs on the main thread after the preview upload: a few ms when the preview
  updates, not per step.
- **GPU:**
  - field update only when the geography map changes: < 2 ms;
  - cloud shell per frame: < 1 ms at 1080p.
- **Memory:** the geography track (4.1) plus a few low-resolution textures.

### 4.3 Rendering (Proposed)

- **Shell:** a sphere mesh at radius × (1 + cloud altitude / radius × an exaggeration factor).
  - Altitude ≈ 1–2 scale heights, i.e. ~10 km for Earth. At true scale that is ~0.2% of the radius and invisible
    at display scale, hence an exaggeration slider, as for relief.
- **Lighting:**
  - lit by the same sun as the Natural view;
  - dark on the night side, with a soft terminator;
  - thick cores are brighter;
  - thin edges let the surface show through.
- **Visibility:** drawn over the Natural view and the tectonics debug preview. Toggled independently of both.
- **Not in the first version (Open):** cloud shadows on the surface, an atmosphere limb glow, clouds on the flat
  map overlay.

## 5. Steps

1. ✅ **Planet parameters** (Experimental, 2026-12-10).
   - On `PlanetEnvironment`, header "Planet":
     - `surfaceGravity` (m/s², clamped to the plausible range);
     - `dayLengthHours` (24);
     - `axialTiltDeg` (23.44, 0–180);
     - `atmosphereLossPercentPerGyr` (2, stored only).
   - `PlanetBulk.cs`: the bulk model (2.3), scale height, mean molar mass.
   - `SurfaceParams.gravity` feeds `AllVapourBar`.
   - Inspector readouts: plausible gravity range, mass and bulk density, core and water mass fractions, escape
     velocity, scale height now, and a magnetic-field placeholder. Warnings when the gravity is clamped or the
     water cannot fit.
   - Verified:
     - Compiles with no errors.
     - The default scene planet's gravity is bit-identical to the old `9.81 · R / 6371` at R = 6371 km, so its
       climate is unchanged.
     - Earth defaults derive to 0.999 M⊕, 5.51 g/cm³, CMF 0.33 and escape velocity 11.2 km/s.
     - Scale height of air at 288 K is 8.4 km.
     - Real gravities fall inside the derived ranges for Mars, Mercury (at the top), the Moon and Ganymede.
   - Bug fixed 2026-12-10, reported by the user: oceans missing, and a false "water larger than the planet" warning.
     - Cause: after a script reload, Unity restored the bulk cache's "valid" flag and key (private fields) but not
       the cached `PlanetBulkState` (not serializable). The climate then used gravity 0, so no water could
       condense.
     - Fix: the cache fields are `[NonSerialized]`.
     - Checked after a reload: gravity 9.81 m/s²; liquid water 85% at 400 Myr and 100% at 600 Myr.
   - Known limitation: derived core fractions of small bodies are rough (the Moon gives 0.17 against ≈ 0.02),
     because their model radii are off by up to 3%.
   - Not tested in the inspector by the user.
2. ✅ **Playback clock, displayed spin and seasons** (Experimental, 2026-12-10; revised the same day after user
   feedback).
   - Tectonics:
     - `PlaybackClock.cs` (3.4): the timeline's clock, for the seasons and the clouds;
     - on `PlanetTectonicsMesh`:
       - `displaySpinTurnsPerSecond`, drawn as "Planet spin (visual)" under the playback buttons. Default 0 (off;
         user decision 2026-12-10: people turn it on when they want it). 0.05 is one turn per 20 s at 1×;
       - `PlaybackSeconds`, `PlaybackSecondsAt`, `DisplayRotation`, and the `DisplayClockChanged` event;
     - the rotation is applied to the preview and replay objects and to the gizmo matrix.
   - Surface:
     - `PlanetSun.cs`: the sun's latitude by season. Subsolar latitude = asin(sin tilt · sin 2π·yearPhase); year
       365.25 weather days (internal, Open).
     - `PlanetEnvironment`:
       - `weatherHoursPerSecond` (6), used for the seasons now and the clouds in step 5;
       - turns the Natural view with `DisplayRotation` on `DisplayClockChanged`, in the same frame as the planet's
         own objects;
       - the Natural view's `_SunDir` comes from the season.
     - Inspector readouts: playback clock and season.
   - Revised again 2026-12-10 (user): the spin runs on real time, independent of pause, playback speed and the
     timeline, at up to 1 s per editor tick. Measured at 0.1 turns/s: 0.106 running, 0.099 paused, 0.098 during
     a 4× replay (sampling jitter). The clock-tied checks below still hold for the clock and the seasons.
   - Verified in the scene, live (20k target):
     - Compiles with no errors.
     - Preview, Natural view and replay objects carry the same rotation; the Planet object stays unrotated.
     - The shown clock tracks the recorded clock within 0.1 s and runs at about real time.
     - Seeking back to 24.95 Myr and rewinding there: clock and sun direction identical (0.00000°) to the paused
       replay frame. The spin also matched then; since the revision it no longer follows the timeline.
     - No console warnings during animation (after the TempJob fix in TECTONICS.md, "Topology: marked repeat
       sweeps").
   - Known limitations:
     - During replay the recorded mesh is drawn with its recorded material, so the season's sun latitude is the one
       recorded with each frame. It changes very slowly, so the difference is not visible.
     - Retrograde rotation (tilt > 90°) is not shown: the displayed spin is always eastward.
     - The clock is in memory only: after a script reload it restarts from (time ÷ current rate).
   - Not checked by the user in the scene since the revision.
3. ✅ **Geography track** (Experimental, 2026-12-10). `GeographyTrack.cs` in Surface.
   - **Superseded (user decision 2026-12-10, after the clouds were dropped):** nothing records over the run any more.
     Only the clouds needed past geography while the timeline replays. A later weather simulation needs only the
     chosen planet, so the map is built once, on demand: `PlanetEnvironment.TryBuildGeography(out map, out timeMyr)`
     (`GeographyMap.cs`; the `GeographyTrack` class, `Geography`, `GeographyVersion` and `TryGetGeographyNow` were
     removed).
     - It reuses the Natural view's surface buffers, so it needs a redraw of exactly the current simulation state
       (same time and vertex capacity). It returns false otherwise, or while tectonic jobs run.
     - In practice it works only while the simulation is paused, finished or stepped (tested at 1 and 729 Myr). While
       a run animates, tectonic jobs are in flight between frames, and it returns false every frame. That suits a
       build once the planet is chosen.
     - At 729 Myr: the area-weighted share of sea texels was 0.79, against an ocean area of 0.75 from the sea-level
       solve (coastal texels count as sea if any of their vertices are wet); deepest texel 4.7 km.
     - Measured: 3.4 ms at 25k vertices on the first call, including allocation (~1.5 ms after).
     - Saves ~1.5 ms per redraw and ~26 MB per 4 Gyr run.
     - Past geography, if it is ever needed again, can be rebuilt by rewinding to checkpoints.
     - ~~Inspector: foldout "Geography map" previews the current simulation state's map~~. **Moved 2026-12-11 (user
       request):** the map is not used during tectonics, so it is built only for the final planet and shown as the
       "Relief" and "Temperature" views of the Scene view's flat map overlay (`Surface/Editor/GeographyMapViews.cs`,
       registered through `TectonicsMapOverlay.RegisterView`).
     The record below describes the original track.
   - `GeographyMapJob` (Burst): 128×64 equirectangular map in the planet's own frame (lon = atan2(z, x), lat = asin y,
     the flat map's convention). Texel = half4 (elevation above sea level km, or raw elevation with no ocean; water
     depth km; surface temperature K; 1 = had vertices, 0 = filled). Live vertices are averaged per texel; empty
     texels (mostly near the poles) are filled along their row (longitude wraps), then from the nearest filled row.
   - `GeographyTrack`: maps keyed by simulated time. One is kept every 10 Myr (`IntervalMyr`; geography moves less
     than a texel in that time), plus the newest as a head that the next upload overwrites. An upload at an earlier
     time drops everything after it (rewind, restart). `Find(time)` returns the two maps around a time and a blend
     weight.
   - `PlanetEnvironment` records at the end of each Natural-view upload, after its jobs complete (it reuses their
     elevation, sea level, water depth and temperature), and not while the planet is rewinding (that re-simulates
     states already recorded). API: `Geography`, `GeographyVersion`, `TryGetGeographyNow` (the displayed timeline
     frame). Inspector: foldout "Geography track (cloud overlay)" with count, memory and a relief/temperature
     preview of the map at the displayed time.
   - Departures from 4.1: recorded by `PlanetEnvironment`, not a separate `PlanetClouds` component (it owns the fields
     the map is built from); keyed by time, not step; blended, not nearest-earlier; one map per 10 Myr rather than
     per replay frame, so memory is 64 KB per map, ~26 MB for a 4 Gyr run.
   - Verified in the scene, live (seed 5423, ~25k vertices, 0–115 Myr):
     - Compiles with no errors or warnings.
     - Maps kept at 0.9, 11.6, 22.3, 33.0, 43.7 … Myr (batches are ~1.07 Myr), plus the head. The same times after
       a script reload and a fresh run.
     - Values plausible for the molten early planet: no ocean, temperature 944–1603 K, elevation −4.9 … 1.4 km;
       ~91% of texels have vertices of their own.
     - Seeking back to 43.7 Myr and rewinding there dropped the maps after 43.7; resuming recorded 54.4, 65.1 …
       again. A lookup between maps blends (e.g. w = 0.83 at 52.5 Myr).
     - Map job alone: 1.5 ms per map at 25k vertices (random positions, editor), once per uploaded batch, on the main
       thread inside the Natural-view update. Tectonics jobs unchanged.
   - Not yet checked: values once oceans form (~400 Myr), and the inspector preview by eye.
   - Known limitations:
     - Recorded only while the Natural view is shown. A run made with it off has no track (the clouds will then
       have no geography until the view is turned on and the run re-advances).
     - In memory only, like the replay: lost on script reload. After Clear the old maps stay until the next run's
       first upload replaces them.
     - Environment settings changed later do not change the stored maps (only the head is redrawn).
     - Between kept maps the lookup blends, so the geography of a rewound-to time can differ slightly from the exact
       state the run resumes from. It is replaced by the exact map at the first upload after the rewind.
4. ✅ **Circulation and moisture fields** on the GPU (Experimental, 2026-12-10). `PlanetClouds.cs` (Surface) and
   `Shaders/Surface/CloudFields.compute`.
   - **When it solves:** fields are a pure function of what is shown, solved only when an input changes:
     - the geography: the two maps around the displayed time, blend weight quantized to 1/8, and the track's version;
     - the season: solved at 24 points of the year; the two around now are kept and blended (`SeasonBlend`);
     - settings: day length, tilt, gravity, radius, scale height at the displayed time, and the component's own.
   - **Kernels** (256 × 128, the geography map's grid):
     - `Geography`: blends the maps → land height, open-water share, surface temperature, tropical land share per
       meridian.
     - `Wind`: cells from Held–Hou, φ_H = 30° · √(g·H / g⊕·H⊕) · (Ω⊕·a⊕)/(Ω·a), with H the scale height at the
       displayed time and Δθ taken as Earth's (Open). Extra cells per hemisphere = round((90 − φ_H)/φ_H), none above
       80°. Even cells (Hadley, polar) flow toward the equator and westward, odd ones (Ferrel) poleward and eastward;
       sin profile across each cell; 7 / 10 / 5 m/s zonal, 2.5 m/s meridional. East–west winds weaken below twice
       Earth's day length and reverse with tilt > 90°. The pattern shifts with the rainy band, which follows the
       subsolar latitude by 0.25 over ocean to 0.7 over land (monsoon). Air temperature = map temperature + an
       equator–pole contrast (45 K, setting) shifted with the season − 6.5 K/km over land.
     - `Lift`: ascent = −divergence · scale height + wind · land slope (orographic).
     - `MoistInit` / `MoistStep` (300 iterations, ~2.9 h of weather each at Earth size, so ~36 days): semi-Lagrangian
       transport along the wind; evaporation from open water toward saturation (Clausius–Clapeyron, 6.9%/K), capped
       at 6 mm/day by the energy available and reduced over ice; weak land evaporation (0.15, none on a dry planet);
       removal by ascent (q·w / 2 km vapour scale height), supersaturation, and showers in humid, non-sinking air.
     - `Finalize`: cloud cover from relative humidity and precipitation, reduced in sinking air, zero without water.
     - `Visualize`: the debug view.
   - **API for step 5:** `WindTexture(i)`, `FieldsTexture(i)`, `SeasonBlend`, `HasFields`, `Refresh()`.
   - **UI:**
     - "Clouds (visual)" toggle in the planet inspector under the visual spin slider (user request 2026-12-10). It is
       drawn through `PlanetTectonicsMeshEditor.DrawViewControls`, a static editor hook, so tectonics still does not
       depend on Surface.
     - Planet Clouds inspector: Hadley edge, cells per hemisphere, solve count, and a debug view (Wind arrows,
       Ascent, Humidity, Rain, Clouds, Temperature).
   - Verified in the scene (seed 5423, ~25k vertices, Generate to 4000 Myr, which also records the track: 376 maps):
     - Compiles with no errors or warnings.
     - At 4000 Myr, Earth-like settings: Hadley edge 31.6°, 3 cells. Zonal means show trades, westerlies peaking
       ~45–50° (6.5–8.4 m/s), polar easterlies. Ascent +1.3–1.8 cm/s at the rainy band and ~60°, −1.8 cm/s in the
       subtropics, sinking at the poles. Rain 11–16 mm/day in the rainy band, 6–10 in the storm tracks, 1.3–4 in the
       subtropics, ~0 at the poles; global 8 mm/day (this planet's tropics are ~40–55 °C; Earth 2.7). Cloud cover
       0.85–0.91 in the rainy band, ~0.3 subtropics, 0.8–0.97 storm tracks; global 0.58 (Earth ≈ 0.67). Continental
       interiors dry.
     - At 114 Myr (molten, no ocean): fields computed. Before the dry-planet fix, land "evaporation" gave
       humidity with no water anywhere.
     - Same frame, same fields: seeking 2003 → 812 → 2003 Myr gives a bit-identical checksum.
     - Cost (RTX 5070): a full re-solve (geography + both seasons) 3.7 ms wall time including ~0.5 ms CPU to issue,
       so ~1.8 ms GPU per season point. It runs on each upload while the run plays, ~8 times per 10 Myr while
       scrubbing, and once per 1/24 year of weather (~61 s at 6 h/s). Nothing in the tectonics jobs changed.
   - Tuning changes during verification:
     - evaporation capped (it scaled with saturation and gave 100 mm/day rain in hot tropics);
     - showers limited to humid, non-sinking air (subtropics rained 5–6 mm/day);
     - land friction softened (0.6 → 0.85).
   - Not yet checked: the inspector UI by eye (toggle placement, debug view), and other planets (slow or fast
     rotation, high tilt).
   - Known limitations:
     - Rain piles up on windward coasts. Onshore wind meets the step from sea to plateau (~1 km over one 2.8° map
       texel), which gives a realistic 2–4 cm/s of lift concentrated in one texel. Leeward coasts sink.
     - The fields are banded along latitude. Storms and noise belong to step 5.
     - Equator–pole contrast and Δθ are fixed (not from pressure, rotation or tilt; Open).
     - Lower-end GPUs will take several times longer per solve. If needed: fewer iterations with a longer step, or
       re-solving only the current season point on uploads.
     - The fields stay allocated while clouds are off (~2 MB); nothing is computed.
5. ✅ **Cloud shell** (Experimental, 2026-12-10). `Shaders/Surface/CloudShell.shader`, shell code in
   `PlanetClouds`.
   - A transparent sphere (128 × 64 segments) at preview radius × (1 + 1.2 scale heights × exaggeration 10 / radius),
     turned with `DisplayRotation`. It is drawn whenever the clouds are on and fields exist, including during replay,
     over the Natural view or the debug preview.
   - Per pixel:
     - the two season points' fields, blended;
     - **flow map:** two layers of 6-octave gradient noise with a low-frequency domain warp (filaments rather than
       puffs). Each is carried along the wind for (phase − 0.5) of a 24 h weather cycle, and they are cross-faded half
       a cycle apart. Each cycle gets new noise offsets (splitmix64 of the cycle index);
     - **coverage:** the noise is spread to roughly uniform (logistic, k = 19, for its sd ≈ 0.09), so the share above
       (1 − cover) ≈ the field's cover. Soft edges plus a thin haze where it is cloudy;
     - **storms:** cells of 15° × 12°. Each latitude row drifts with its zonal-mean wind (8 samples), so a storm is
       the same for every pixel and each pixel finds it exactly (±2 cells, ±1 row). Two staggered 5-day life
       cycles, faded in and out. Mid-latitude storms (35–65°, more where air rises; radius 570–960 km) and rarer
       tropical cyclones (8–25°, warm open ocean > 299 K; 250–450 km, stronger, with a clear eye). They twist the
       noise counter-clockwise in the north and clockwise in the south, and add cover;
     - **steam deck:** deck = smoothstep(0, 0.6, 1 − liquid share) × vapour (≥ 0.05 bar = full; 1 when runaway),
       from the climate at the displayed time. It raises the cover; above 0.75 it becomes a banded overcast
       (bands stretched along the latitude circles);
     - **lighting:** the Natural view's sun with a soft terminator, 40% of its ambient, thicker cores brighter, and a
       dimmed glow from below where the surface is above 800 K.
   - Every time input (cycle phases, seeds) is computed on the CPU in double precision from the weather clock
     (`PlanetEnvironment.WeatherHours`). The shader never sees a growing time value, and the same frame draws the same
     clouds.
   - Field changes made while tuning the shell (step 4 kernels):
     - the tropical land share that shifts the rainy band is averaged over ±20° longitude (a per-meridian share made
       vertical rain and cloud streaks once the season moved the band);
     - the orographic slope uses a wide stencil (the bilinear height map's slope steps at every map texel);
     - cover = min(0.05 + 0.65·smoothstep(0.5, 1, RH) + 0.25·min(rain / 8 mm/day, 1), 0.9) × (1 − 0.6·sinking):
       the rainy band no longer saturates into solid white.
   - Verified in the scene (seed 5423, ~25k vertices, animated run 0–1100 Myr; renders from a temporary camera):
     - Compiles with no errors or warnings, shader and compute included.
     - Steam era (58–300 Myr): full banded overcast, deck = 1. 368 Myr: deck 0.5; 405 Myr: 0.12; from ~750 Myr: 0.
     - Ocean era (758–1100 Myr): separate cloud systems over the oceans, clear subtropics, dry continental
       interiors, mid-latitude swirls and small tropical cyclones with eyes. Night side dark.
     - Same frame, same clouds: with the visual spin at 0, a shell-only render at 899 Myr is bit-identical after
       seeking to 500 Myr and back. With the spin on it differs, as it should: the spin runs on real time.
     - Cost (RTX 5070, 1920×1080, planet ~70% of the height): +1.05 ms per frame with clouds on (12.60 vs
       11.54 ms).
   - Not yet checked:
     - by the user, live in the scene view: motion speed and readability at 6 weather hours per second, the
       cross-fade "breathing" of the flow cycle, the toggle;
     - other planets (slow or fast rotation, high tilt);
     - the tectonics state hash with clouds on (step 6).
   - Known limitations:
     - The flow-map cross-fade makes clouds morph a little every half cycle (12 weather hours = 2 s at 6 h/s).
     - Storms drift with their row's mean wind, not the local wind.
     - Cloud features are bounded by the 256 × 128 fields: coastline-aligned edges show where cover changes
       sharply at a coast.
     - No cloud shadows, limb glow or flat-map clouds (Open, 4.3).
     - Cost on lower-end GPUs is several times higher. If needed: 5 octaves, or a precomputed zonal-mean wind
       texture instead of the 8 samples per storm row.
6. **Tuning and verification:**
   - the same displayed frame gives identical clouds after a rewind;
   - costs measured;
   - tectonics state hash unchanged with clouds on.

## 6. Open questions

1. Whether paused clouds idle-drift. The timelapse rate itself is decided (3.4); its value is tuned in step 5.
2. Atmospheric decay: its unit (e.g. fraction lost per Gyr) and when it starts to change pressure over time.
3. The magnetic-field model (2.2), and whether a mismatch warning is wanted.
4. The acceptance phase: when the true rotation takes over the displayed spin.
5. Clouds on the flat map overlay.
6. Whether the later moisture/erosion pass reuses the circulation code (3.3).
