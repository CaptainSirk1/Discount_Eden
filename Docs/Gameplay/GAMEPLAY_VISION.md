# Gameplay Vision (DRAFT)

Status labels follow CLAUDE.md: **Confirmed** (a requirement), **Decided** (a choice made), **Experimental**,
**Open**. This document records the intended gameplay direction so that planet generation and data contracts can
be built to support it. It is **not** an implementation plan: no gameplay system described here should be built
before its phase (CLAUDE.md, *Current Development Phase*).

Source: a provisional systems-design brief the user developed in discussion (2026-12-13), reviewed against the
existing planet generation, plus decisions the user made in that review. Where this document and the brief
differ, this document wins.

## 0. Scope stance (Decided, 2026-12-13)

Keep possibilities open. Ambitious systems (player-designed electrical components, chemistry discovery, custom
computing hardware, biology) stay on the table until their engineering phase begins, when we find out how far they
can practically go. Removing features later is easier than adding them; this is the same reason the planet
generation is built realistically from the start.

In practice this means:

- Generation keeps **physically meaningful quantities** (discharge, head, rock composition, thermal state), not
  only values tuned for appearance.
- Persistent data separates **baseline** (generated) state from **later changes**, so systems that later become
  dynamic (climate, hydrology, terrain) can be added without reworking saves.
- Data contracts are **versioned**, not assumed final.
- None of this justifies implementing gameplay systems early.

## 1. Core philosophy (Confirmed direction)

- The primary puzzle is **invention**, not logistics, resource management or accumulation (consistent with
  CLAUDE.md, *Gameplay*).
- The player has deliberate advantages over real engineers: global storage, construction directly from blueprints,
  fully autonomous industry, and sophisticated starter equipment. These remove logistical barriers without
  simplifying the engineering itself.
- Default components and blueprints work but are not optimal; players improve on them out of curiosity, need or
  interest.
- Realism should be sufficient for the knowledge players gain to transfer meaningfully to real disciplines.
- Unifying loop: **Design → Characterize → Deploy → Observe → Refine**, at scales growing from components to
  factories, ecosystems and the planet.

## 2. Starting conditions

**Confirmed direction:** the base experience is a planet broadly like Earth before life:

- substantial but unbreathable atmosphere, negligible free oxygen;
- established oceans, rivers and hydrological cycles; relatively warm surface;
- active geology and accessible minerals;
- no biosphere, no fossil fuels, little or no organic soil.

Alternative planets (hot, cold, dry, airless, tidally locked) are possible variants. Tutorial NPCs are prepared for
Earth-like conditions and communicate difficulty on harsher worlds through humour and professional concern, not
difficulty ratings.

**Fit with existing generation:** the tectonics → Proceed pipeline already produces this kind of world (oceans,
rivers and lakes, formation climate, terrain styles). A pre-oxygen world also implies realistic geology for free:
detrital pyrite and uraninite survive in river gravels, there are no banded iron formations, no coal or oil, and far
fewer oxidised ore deposits than on modern Earth. Abiotic carbonates still exist.

**Open:** planets may be deliberately enriched in accessible metals; the distinction between elemental abundance
and economically extractable ore should stay meaningful. How starting viability is guaranteed without removing
geological diversity is unresolved.

## 3. Landing site survey

**Confirmed direction:** when choosing a start, the player gets an estimated geological and energy survey. Sites
offer different engineering opportunities rather than being simply better or worse (e.g. a powerful river lets
early mining run on waterwheels, gears and shafts before electrical machinery).

Most survey quantities already exist as data on a final planet:

| Survey item | Existing source |
|---|---|
| River discharge, hydraulic head | Hydrology (rivers & lakes, runoff, drainage basins) + elevation function (terrain v7) |
| Solar potential, seasonal variation, temperature | Formation climate (warmest/coldest month, precipitation, wind & ice) |
| Geothermal potential | Thermal age, hotspot and magmatism fields |
| Local geology | Felsic content, orogeny age, terrain style, plate age (`GEOLOGICAL_OUTPUT.md`) |
| Water availability | Hydrology, lakes, sea level |
| Accessible minerals and concentrations | **Missing:** no ore/mineral model yet |

**Open:** a mineral deposit model, generated hierarchically from tectonic fields (e.g. sulfides from magmatism at
former plate boundaries, placers from hydrology, ophiolites from collisions). This would extend the geological
output contract and needs approval before implementation.

The original idea of a mandatory peridotite start may be unnecessary if materials and manufacturing support enough
alternatives (**Open**).

## 4. Energy

**Confirmed direction:**

- No fossil fuels. Early industry uses local sources: hydro, solar, geothermal, wind, geologically appropriate
  chemical sources; later nuclear.
- Mechanical power can be used directly. Steam, hydraulics, gears and shafts remain viable alongside electric motors.
- Manufactured fuels (hydrogen, methane, methanol, reactive metals) are **storage**, not sources; their production
  pays its energy cost and conversion losses.
- Once construction labour and transport are largely removed, **energy is the fundamental constraint** on
  industry and terraforming.

## 5. Invention systems (Open aspirations)

All of the following are kept open (section 0). Their depth is decided when their phase begins.

- **Chemistry and materials:** a dynamic material registry that starts small and registers materials as players
  discover or make them (elements, compounds, alloys, ceramics, polymers, composites, later biological materials).
  A starter laboratory separates, combines and characterises materials at research rates, far below factory rates;
  discovery and mass production are separate challenges. Properties (density, conductivity, strength, melting
  point, corrosion, magnetism, …) affect component performance and depend on processing as well as composition.
  Full predictive chemistry is unlikely; material families may need separate empirical models.
- **Electrical engineering:** progression emerges from available materials (e.g. iron conductors: workable but
  lossy). Material limits affect efficiency, reliability and difficulty, not computational capability. Possible
  abstractions: resistance, current, heat, dipoles, distance-dependent magnetic interaction, torque, switching
  delay, degradation. Motors and generators derive behaviour from real relationships (torque, commutation,
  back-EMF, resistive heat, load).
- **Computing:** predefined programmable boards with a restricted language (possibly C#-like) as the accessible
  default; optionally player-built logic, memory and processors, compatible through a standard instruction set or
  interface. Execution budgets and sandboxing will be needed.

Review note: if fully free-form designs prove impractical to characterise (section 6), **parametric design spaces**
(a motor described by turns, wire material, gauge, magnet and gap, evaluated with real formulas) preserve cause
and effect and make characterisation exact. This is a fallback, not a decision.

## 6. Hierarchical subsystems (Confirmed direction; method Open)

Complex systems become reusable components of larger systems. Each subsystem has:

- a **physical definition** (arrangement, materials, geometry, connections, manufacturing requirements, cost), for
  building, inspecting and modifying; and
- a **behavioural definition** (inputs/outputs, state, limits, rates, energy, efficiency, heat, maintenance,
  equations), for simulating efficiently.

The behavioural model must preserve the consequences of the physical design (a poor motor stays inefficient).
Subsystems nest. This matches the existing plan that a placed factory becomes rate terms in global storage.

**Open, and the critical risk:** how behavioural models are derived from arbitrary player designs. Every invention
system depends on it.

## 7. Industrial growth and terraforming

**Confirmed direction:**

- Autonomous factories can produce materials for more factories; growth can be exponential,
  N(t) = N₀ · 2^(t/D) under ideal conditions.
- No artificial progression barriers; limits come from physics: energy, accessible materials, efficiency,
  maintenance, sites, environmental effects, waste heat.
- Industry alters the planet (waste heat, emissions, albedo, hydrology, habitat). Industrial engineering and
  planetary stewardship are linked.
- Terraforming challenges include oxygenation, carbon sequestration, temperature, pressure, water distribution,
  soil formation, toxic compounds and nutrients.

**Scale reference** (order of magnitude, for setting timescales):

- Producing Earth's atmospheric oxygen (~1.2×10¹⁸ kg) by splitting water costs ≈ 15 MJ/kg O₂ (Gibbs energy),
  ≈ 2×10²⁵ J in total.
- That is ≈ 5 years of **all** sunlight absorbed by an Earth-like planet at 100 % efficiency, or ≈ 30,000 years
  of present human primary energy use.
- Terraforming therefore genuinely requires self-replicating industry and/or biology, and at that power level
  waste heat becomes a climate factor.

**Open:** realistic but enjoyable terraforming timescales; how feedback between industry, atmosphere and biology
is handled.

## 8. Space access and life

**Confirmed direction:** reliable space access is a major milestone and enables seeding the planet with life.
Biology is a second self-replicating infrastructure that can take over industrial roles (photosynthesis,
weathering, nitrogen fixation, carbon burial, soil formation, ecosystem regulation). Pioneer species can live in
conditions still hostile to humans. Oxygen budgets include consumption, decay and geological sinks. Industry and
biology coexist, with biology increasingly autonomous as ecosystems mature.

Distant populations are aggregate (size, biomass, distribution, age and trait distributions, rates); individuals
are instantiated only where needed, preserving population characteristics across the transition (**Open**: how).

## 9. Time and cryosleep

**Confirmed direction:**

- Rotation, orbit and seasons keep physically meaningful lengths; they are not shortened.
- **Cryosleep** advances the whole planetary timeline. Systems keep running by their established behaviour
  (production, depletion where applicable, wear, expansion, seasons, atmosphere, ecology).
- Waiting for resources becomes unimportant, which is acceptable because invention is the puzzle. Efficient designs
  still matter: they reach goals in less planetary time.
- How long a player can safely sleep reflects the autonomy and reliability of their designs.
- Wake conditions may be programmable (resource target, oxygen level, capacity drop, elapsed time, …).

**Decided (2026-12-13): predictability over realism.** Results must not depend on how a sleep is divided: one
100-year sleep equals ten 10-year sleeps. Expected approach: all systems advance on a **canonical fixed time
grid** (coarser steps for slower processes), and discrete events and wake conditions are resolved on that grid,
not at whatever moment a sleep ends. The remaining departures from realism (coarse steps, averaged seasons and
weather, aggregate populations, compressed timescales) are explained in-game by a fourth-wall-breaking tutorial
NPC, so players do not conclude that terraforming is easy.

**Open:** the time-step convention itself. It shares its reproducibility requirements with the Open
determinism question in CLAUDE.md and should be decided together with it.

## 10. Simulation architecture (Confirmed direction)

- **Time as the independent variable** wherever practical: compute a system's state at time t directly
  (e.g. M(t) = M₀ + R·t) instead of stepping every object.
- Three methods: **direct evaluation** (constant rates, decay, orbits), **discrete events** (depletion where it
  exists, failure, maintenance, construction, thresholds), **numerical integration** of aggregate models for
  coupled feedback (climate, atmospheric chemistry, ecosystems).
- Systems form a **dependency network** (orbit → insolation → climate → hydrology → industry → atmosphere →
  climate, biology ↔ atmosphere and soil). Player inventions add relationships, not necessarily objects.
- **Temporal levels of detail:** milliseconds (switching) to centuries (planetary change). Normal play and
  cryosleep should use the same behavioural models where possible; cryosleep never runs centuries of frame-by-frame
  simulation.
- **Mathematical transparency:** players may inspect the equations of their inventions and planetary systems,
  without being required to master them.
- Mass and energy are preserved across time advancement and detail changes **where practical**, with explicit
  exceptions (section 12). No exploits from how sleep intervals are split (section 9).

This extends existing project rules: aggregate simulation, generation-time vs runtime costs, and continuous costs
that do not scale with the whole planet (CLAUDE.md, *Simulation and Performance*).

## 11. Storage (Confirmed direction)

- Shared **definitions** (blueprints, programs, materials, processes, species, compiled subsystem models) are
  stored once; **instances** store references plus unique state. A million identical machines do not store a
  million blueprints.
- Terrain is reconstructed from seed, generation parameters and persistent planetary data; saves store global maps,
  player modifications, structures, significant changes and required simulation state (consistent with CLAUDE.md,
  *World Interaction and Persistence*).

**Implication for current work (Open, needs a decision before gameplay depends on it):** the formation climate
and fixed hydrology are computed once at Proceed. Terraforming requires a climate (and eventually hydrology) that
changes at runtime. Expected approach: keep the formation results as the stored **baseline** and represent later
change as state layered on top of it, mirroring "store modifications, not copies of terrain". This affects the
saved-world format.

## 12. Mining (Decided provisionally, 2026-12-13)

- Deposits **do not run out**.
- Large-scale mining should **visibly deform** the world to some extent.
- Exact accounting of moved material is **not** wanted.
- **Open:** the mechanism. One possibility is storing mine workings as compact shape edits (outline, depth, slope)
  with no volume ledger behind them.

This is a deliberate exception to mass conservation (section 10). Later systems must not assume mined volumes
balance (e.g. tailings feeding sediment into hydrology would need their own source term).

## 13. Chaos and emergence (Confirmed direction)

The planet should have enough interacting variables for complex, possibly chaotic outcomes. Chaos is not
catastrophe: unexpected outcomes can be good, bad or just different. The player is an active participant, not a
victim.

## 14. Open questions

- Deriving behavioural models from arbitrary player designs (section 6).
- Practical depth of analog electrical and electromagnetic simulation.
- Supporting arbitrary computing hardware within performance budgets.
- Predicting material properties and reactions without full chemistry; when two player materials share an ID.
- Representing industrial networks and feedback loops during long cryosleep; the canonical time-step convention
  (section 9).
- Consistency across spatial and temporal detail levels.
- Biodiversity and evolution at planetary scale.
- Realistic but enjoyable industrial and terraforming timescales.
- Guaranteeing viable starts without losing geological diversity; the mineral deposit model (section 3).
- Baseline + change representation for climate and hydrology in saved worlds (section 11).
- Mining deformation mechanism (section 12).
