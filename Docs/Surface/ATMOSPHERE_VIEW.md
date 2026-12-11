# Atmosphere View: Ocean Mist and Atmospheric Tint

Status: **draft**, Experimental implementation (2026-12-10). View only: nothing here feeds the simulation, the climate
stand-in or the surface state.

Replaces, for the tectonics phase, the cloud overlay of `CLOUDS.md` (steps 4–5). See "History" below.

## 1. Requirements (user, 2026-12-10)

- **Confirmed:** while tectonics is the focus, the planet view shows only:
  - steam generated slowly over the ocean areas before the planet is cool enough for liquid water: an ocean mist;
  - (2026-12-10, after the first version) the oceans must not pop in. The future ocean areas are shown ahead of the
    temperature threshold as steam-coloured, cloud-textured basins; the patchy mist stays as an added touch on top;
  - a slight atmospheric tint that matches the atmospheric composition.
- **Confirmed:** more complex cloud work (weather, storms, moving clouds) waits until tectonics is finished.
- **Confirmed:** the toggle sits at the top of the planet inspector, next to the playback controls.

## 2. Atmospheric tint

`AtmosphereOptics.Compute` (Experimental) and `Shaders/Surface/AtmosphereShell.shader`.

- **Molecular (Rayleigh) scattering**, vertical optical depth per channel:
  τ(λ) = τ⊕(λ) · (p / p⊕) · (g⊕ / g) · (μ⊕ / μ) · (σ̄ / σ̄⊕).
  - The column of molecules is p / (g·μ).
  - τ⊕ = 0.052 / 0.097 / 0.22 at 650 / 550 / 450 nm.
  - Cross-sections relative to N₂: CO₂ 2.45, O₂ 0.86, CH₄ 2.3, SO₂ 3.7, H₂O 0.66.
  - Inputs: the climate at the displayed time, with CO₂ from the climate history and water vapour from the
    climate state.
- **Hazes** (stand-ins, Open):
  - sulfate from SO₂: 300 per bar, pale yellow (Venus);
  - organic haze from CH₄ once CH₄/CO₂ exceeds about 0.1: 60 per bar, orange (Titan, the Archean haze);
  - a white veil while steam lasts: 0.6 × min(p_H₂O / 50 bar, 1).
- **Rendering:**
  - A sphere 4 scale heights × exaggeration above the surface, at most 6% of the radius. Default exaggeration 1
    (true scale, user 2026-12-10: a thicker shell makes the planet look smaller). The vertical optical depth does not
    depend on the shell height, so the disc tint is the same; only the limb gets thinner.
  - Per pixel, the view ray is intersected analytically with the shell and the planet. Single scattering is summed
    in 12 steps through an exponential layer (density scale = shell height / 4).
  - Rayleigh phase 3/4 (1 + cos²); Henyey–Greenstein (g = 0.6) for hazes.
  - Sunlight reaching each point is attenuated along its slant path, which reddens the terminator.
  - Premultiplied output; alpha is the extinction of the surface behind it.
  - Back faces with ZTest Always, so it works from outside and inside the shell.
- **Displayed optical depth is softly capped** (Decided 2026-12-10, the "slight tint" requirement):
  - molecules: τ′ = τ / (1 + τ_blue / 0.25). All channels are scaled together, so the blue-to-red ratio is kept and
    it stays a tint;
  - hazes: τ′ = τ / (1 + τ / 0.2);
  - the physical values are shown in the Planet Environment inspector.
  - Tried first: no cap. The 260-bar steam atmosphere of the early planet (τ ≈ 14–60) hid the planet behind a golden
    wall.
  - Then a per-channel cap of 0.5 and 0.3: every channel saturated to the same value, so a thick atmosphere was a
    flat grey veil with no colour.
- **Settings** (Planet Environment, "Natural view: atmosphere"): `showAtmosphere`, `atmosphereStrength` (0.7),
  `atmosphereHeightExaggeration` (1).

## 3. Steam over the basins and ocean mist

### 3.1 Steam blanket (the ocean ahead of the water)

`AtmosphereOptics.SteamSea` and the steam block in `SurfaceNatural.shader` (Experimental).

- **Why:** the real water is drawn at the actual sea level as soon as any liquid exists, so oceans appeared suddenly.
  The patchy mist covered too little to hide it.
- **Where:** the whole future ocean basin (below the full-inventory sea level), with a ragged edge that spills a
  little past it (fbm, 0.8 km ramp).
- **When:** ahead = smoothstep(T_b + 600 K, T_b + 150 K, T_basin), so it is complete before the first condensation;
  clearing = 1 − smoothstep(0.35, 0.95, liquid share); blanket = ahead × clearing. The shallow margins clear first,
  so the water is uncovered from the edges inwards. None without water or in a runaway greenhouse.
- **Look:** steam white (0.86) with cloud-like shading (0.72–1), up to 95% opaque; lit by the sun, 35% ambient, and a
  third of the glow below. Drifts at half the speed of the mist.
- **Setting:** `steamSea` (1).

### 3.2 Ocean mist (patches on top)

`AtmosphereOptics.Mist` and the mist block at the end of `SurfaceNatural.shader` (Experimental).

- **Where:** over the future ocean basins, i.e. below the sea level the whole water inventory would reach
  (`SeaLevelJob` result [4]), with a soft 0.4 km edge. Patchy fbm noise in the planet frame (not the material
  coordinate, so the mist does not ride on the plates). It drifts by one patch size per ~10 weather days on the
  playback clock.
- **When** (from the climate at the redraw):
  - building = smoothstep(T_b + 400 K, T_b, T_basin), where T_b is the boiling point at the vapour pressure
    (Clausius–Clapeyron, L/R = 4895 K, at most 647 K);
  - filling = 1 − smoothstep(0.5, 1, liquid share);
  - sea smoke afterwards: 0.25 × smoothstep(290 K, 340 K, T_basin) over unfrozen water;
  - mist = max(building × filling, sea smoke); none without water or in a runaway greenhouse.
- **Look:** grey-white (0.82), lit by the sun on the sphere, plus a quarter of the glow of the surface below while
  it is hot. Up to 85% cover in its patches.
- **Settings:** `oceanMist` (1), `mistPatchKm` (900).
- It is part of the Natural view material. The replay records material floats per frame, so replayed frames show
  the mist of their own time.

## 4. Verification (2026-12-10)

Seed 5423, ~25k vertices, Early Earth preset, animated run 0–644 Myr. Renders from a temporary camera at 2.8–3.2
planet radii.
- Compiles with no errors or warnings (C#, the Natural shader, the atmosphere shader).
- **63 Myr** (molten, 257 bar of steam, τ_blue = 61): the planet shows through a pale veil, glowing cracks included.
  No mist yet (basins at 1379 K, boiling point 646 K).
- **161 Myr:** mist 7%. **269 Myr:** mist 91%, in patches over the basins. (The first version covered almost all of
  the planet and glowed grey on the night side; it was made patchier, capped at 60% cover, and given 40% ambient.)
- **423 Myr** (22.6 bar of vapour, 91% liquid): mist 25% (sea smoke).
- **569 Myr** (1.6 bar of vapour, τ_blue = 0.61, haze 0.11): faint blue tint over the oceans, sea-smoke patches, a
  blue limb warming toward the terminator, and the surface clearly visible.
- **Replay:** a seek back to 259 Myr shows that frame's mist (recorded material floats). The shell follows the
  displayed time (τ back to the steam values).
- **Cost** (RTX 5070, 1920×1080, planet ~70% of the height): the shell is within the measurement noise
  (11.08 ms with, 11.18 ms without). The mist adds one 5+3-octave noise per basin pixel, inside the Natural shader,
  and only while the mist is above 0.
- **Steam blanket** (second run, same seed, the shell at true scale): 115 Myr 12%, 162 Myr 64%, 296–328 Myr 100%,
  then 340 Myr 93%, 360 Myr 52%, 381 Myr 20%, 403 Myr 6%, 0 from ~435 Myr.
  - The liquid ocean appears in one redraw (0 → 54% of the area between 312 and 317 Myr). Under the full blanket the
    replay frames at 311 and 316 Myr look the same: no pop.
  - Water is uncovered from the margins inwards over ~100 Myr. The young planet's future ocean covers almost
    everything except the first high crust, so before ~340 Myr the planet is mostly steam-white.
  - Cost of the blanket not measured separately (a 6-octave noise per basin pixel while it is above 0).
- Not yet checked:
  - by the user, live;
  - other presets (Venus-, Mars-, methane-rich) and the haze colours;
  - the view from inside the shell (close zoom).

## 5. Open questions

1. The haze stand-ins (rates and colours), and whether hazes should feed back into the climate (they cool).
2. Whether the softly capped optical depth should become a user setting ("realistic opacity").
3. The atmosphere on the flat map overlay.

## 6. History

- 2026-12-10: the cloud overlay of `CLOUDS.md` was built through step 5: geography track, GPU circulation and
  moisture fields, and a flow-map cloud shell with storms and a steam deck. The user's verdict: "there's some awkward
  seams, and the overall effect just doesn't really serve the scene at this stage". It was replaced by this view.
  - The cloud component was removed from the scene. The cloud code was then deleted (the last version is in
    commit a029d8f).
  - The geography track (step 3) no longer records over the run. The map is built on demand
    (`PlanetEnvironment.TryBuildGeography`, `GeographyMap.cs`), see `CLOUDS.md` step 3.
