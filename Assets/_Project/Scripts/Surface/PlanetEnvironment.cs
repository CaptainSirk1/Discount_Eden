using PlanetGen.Tectonics;
using PlanetGen.Tectonics.MeshSim;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering;

namespace PlanetGen.Surface
{
    /// <summary>
    /// Planetary composition and environment settings, and the realism ("Natural") view of the planet
    /// (Docs/Surface/SURFACE_COMPOSITION.md). Sits next to <see cref="PlanetTectonicsMesh"/> and only reads it: the
    /// coupling is one-way, so every setting here stays adjustable after a run without re-simulating tectonics.
    /// The view redraws whenever the tectonic preview does (every played batch, and after any edit here).
    /// </summary>
    [ExecuteAlways]
    [RequireComponent(typeof(PlanetTectonicsMesh))]
    public class PlanetEnvironment : MonoBehaviour
    {
        // ---------------------------------------------------------------- settings
        // Inspector parent sections (FoldoutInspector; presentation only). "Saved" = exactly the fields a saved world
        // keeps (EnvironmentSettings in environment.json, Terrain detail in terrain.json); nothing under "Display" is saved (view settings, plus the composition
        // solver's iteration count).
        const string SavedGroup = "Planet settings (saved with the world)";
        const string DisplayGroup = "Display (not saved)";
        [InspectorGroup("Planet", Parent = SavedGroup)]
        [Tooltip("Surface gravity, m/s² (Earth 9.81). Limited to what is plausible for the planet's radius (tectonics " +
                 "settings) and water inventory: from no iron core to a Mercury-like one. Core composition and mass follow " +
                 "from it (shown below).")]
        [Min(0.1f)] public float surfaceGravity = PlanetBulk.EarthGravity;
        [Tooltip("Share of the atmosphere lost to space per Gyr, %. Earth today ≈ 2% (mostly hydrogen from water). " +
                 "Stored only for now: atmosphere loss over time is not modelled yet. A slow loss implies a strong " +
                 "magnetic field (derived later).")]
        [Range(0f, 100f)] public float atmosphereLossPercentPerGyr = 2f;

        // ---- orbit and spin (FINAL_DETAIL_PASS.md §5): set the seasons and the formation climate; none affects tectonics
        [InspectorGroup("Orbit & spin", Parent = SavedGroup)]
        [Tooltip("Length of the year (one orbit), Earth days. Earth 365.25.")]
        [Min(1f)] public float yearLengthDays = 365.25f;
        [Tooltip("How oval the orbit is: 0 = circle, the default (Earth 0.017, Mars 0.093). The planet is nearer the " +
                 "star, and so warmer, around periapsis: seasons even without axial tilt, and harsher ones with it. Makes " +
                 "the game harder: life has to survive the whole year's swing. The star flux setting is the yearly average.")]
        [Range(0f, 0.9f)] public float eccentricity = 0f;
        [Tooltip("Season of the closest approach to the star, as solar longitude, degrees: 0 = northern spring equinox, " +
                 "90 = northern summer solstice, 180 = autumn, 270 = winter. Earth ≈ 283 (early January), which softens " +
                 "northern winters.")]
        [Range(0f, 360f)] public float periapsisSolarLongitudeDeg = 283f;
        [Tooltip("Free: the planet turns once per day length. Tidally locked: once per orbit, so one face always looks " +
                 "toward the star (the Moon toward Earth). 3:2 resonance: three turns per two orbits (Mercury).")]
        public SpinMode spinMode = SpinMode.Free;
        [Tooltip("Length of one rotation (sidereal day), hours, for free spin. Slow rotation gives one circulation cell " +
                 "per hemisphere, Earth three, faster rotation more and narrower bands.")]
        [Min(0.5f)] public float dayLengthHours = 24f;
        [Tooltip("Axial tilt, degrees (Earth 23.4, Uranus 82). Sets the seasons and how far the rainy band swings north " +
                 "and south; above ~54° the poles get more sunlight over a year than the equator.")]
        [Range(0f, 90f)] public float axialTiltDeg = 23.44f;
        [Tooltip("The planet spins backwards (clockwise seen from its north pole, like Venus): east and west swap.")]
        public bool retrogradeSpin = false;
        [Tooltip("Where the spin axis (north pole) passes through the finished geography: latitude and longitude on the " +
                 "map, degrees. 90 = the map's own north pole. Moving it turns the whole geography under the axis " +
                 "(drag the handle on the globe in the Scene view).")]
        [Range(-90f, 90f)] public float poleLatitudeDeg = 90f;
        [Range(-180f, 180f)] public float poleLongitudeDeg = 0f;
        [Tooltip("Turn of the geography about the spin axis, degrees. For tidally locked and resonant planets it sets " +
                 "which side faces the star (at periapsis); for free spin it only sets the prime meridian.")]
        [Range(-180f, 180f)] public float facingLongitudeDeg = 0f;

        [InspectorGroup("Water", Parent = SavedGroup)]
        [Tooltip("Total water inventory in all phases, in Earth oceans (1 = 1.335e9 km³ of liquid water). Distinct from " +
                 "regional moisture, which a later climate system decides.")]
        [Min(0f)] public float waterInventoryEarthOceans = 1f;

        [InspectorGroup("Atmosphere", Parent = SavedGroup)]
        [Tooltip("Fills composition and surface pressure. Editing either afterwards switches this to Custom.")]
        public AtmospherePreset atmospherePreset = AtmospherePreset.EarlyEarth;
        [Tooltip("Pressure of the dry (non-condensing) atmosphere at the surface, bar. Water vapour comes on top of it " +
                 "(up to ~260 bar while one Earth ocean is steam). Broadens the greenhouse absorption.")]
        [Min(0f)] public float surfacePressureBar = 1f;
        [Tooltip("Composition of the dry atmosphere (relative amounts, normalised at use). Water vapour is derived from " +
                 "the water inventory and the temperature.")]
        public AtmosphereComposition atmosphere = AtmosphereComposition.EarlyEarth;
        [SerializeField, HideInInspector] AtmospherePreset _appliedPreset = AtmospherePreset.EarlyEarth;

        [InspectorGroup("Star", Parent = SavedGroup)]
        [Tooltip("Stellar flux at the planet, Earth = 1 (1361 W/m²). The young Sun was ~0.75.")]
        [Min(0f)] public float starFlux = 1f;
        [Tooltip("Bond albedo of the planet as a whole (clouds, ice, surface). Stand-in until a climate system exists.")]
        [Range(0f, 0.95f)] public float planetAlbedo = 0.3f;

        [InspectorGroup("Surface temperature", Parent = SavedGroup)]
        [Tooltip("Surface temperature at formation, °C (molten surface).")]
        public float initialSurfaceTemperatureC = 1500f;
        [Tooltip("Off: the equilibrium temperature follows from star, albedo and greenhouse (shown below). " +
                 "On: use the value set here.")]
        public bool overrideEquilibrium = false;
        [Tooltip("Temperature the surface cools toward when overridden, °C.")]
        public float equilibriumSurfaceTemperatureC = 15f;
        [Tooltip("e-folding time of surface cooling at the Early Earth greenhouse, Myr. A stronger greenhouse slows the " +
                 "cooling in proportion to its warming factor. 100 Myr: cooled (within ~1%) by ~500 Myr.")]
        [Min(0.1f)] public float surfaceCoolingTimescaleMyr = 100f;
        [Tooltip("The future ocean basins (below the sea level the whole water inventory would reach) cool this many times " +
                 "slower than the highlands: the highlands solidify first as rafts while the basins stay molten, fade " +
                 "through red to black, and then fill with water. 1.8: oceans complete by ~500 Myr. 1 = one curve.")]
        [Range(1f, 5f)] public float basinCoolingFactor = 1.8f;

        [InspectorGroup("Weathering and carbon cycle", Parent = SavedGroup)]
        [Tooltip("Silicate weathering draws CO₂ down into carbonates while liquid water exists (faster when warm); volcanic " +
                 "outgassing adds it back. Together they act as a thermostat. Off: CO₂ stays at its initial value.")]
        public bool carbonCycle = true;
        [Tooltip("Volcanic CO₂ outgassing relative to Earth today (calibrated so 0.0004 bar at 15 °C is a steady state).")]
        [Range(0f, 20f)] public float outgassingRelative = 1f;
        [Tooltip("Time for surface weathering to develop at 15 °C with liquid water, Myr (faster when warmer, none when " +
                 "frozen or dry). Sets how quickly rock reddens (with O₂) and turns to clay.")]
        [Min(1f)] public float weatheringTimescaleMyr = 150f;

        [InspectorGroup("Crust composition (bulk, primary minerals)", Parent = SavedGroup)]
        [Tooltip("Relative amounts of the primary mineral groups in the bulk crust (normalised at use). Not the visible " +
                 "surface share. Secondary minerals emerge from the environment.")]
        public CrustComposition crust = CrustComposition.EarthLike;

        [InspectorGroup("Terrain detail", Parent = SavedGroup)]
        [Tooltip("Amplitude of the relief detail added between vertices, km (sd ≈ 0.3 × this). Shapes the coastline " +
                 "across triangles and bump-maps the land. 0 = coastlines follow the mesh. Part of the terrain: saved " +
                 "with the world (terrain.json) and fixed once the planet is final.")]
        [Range(0f, 3f)] public float detailReliefKm = 0.6f;
        [Tooltip("Largest wavelength of the relief detail, km. Each further octave halves it. Saved with the world and " +
                 "fixed once the planet is final.")]
        [Range(100f, 5000f)] public float detailWavelengthKm = 1500f;

        [InspectorGroup("Natural view", Parent = DisplayGroup)]
        [Tooltip("Draw the planet with the realism view instead of the tectonics debug colours. The flat map keeps the debug view.")]
        public bool showNaturalView = true;
        [Tooltip("Light that acts as the sun. Empty: the scene's sun (Lighting settings), else the first directional light.")]
        public Light sun;
        [Tooltip("Optional material for the view. Empty: an automatic one using PlanetGen/SurfaceNatural.")]
        public Material naturalMaterial;
        [Range(0f, 0.5f)] public float ambient = 0.06f;
        [Tooltip("View only: weather time per second at 1x playback, hours (a timelapse). Drives the seasons now and the " +
                 "clouds later.")]
        [Range(0f, 48f)] public float weatherHoursPerSecond = 6f;
        [Tooltip("View only: multiplies thermal emission. 1 = physical brightness relative to sunlit rock, at which the " +
                 "glow is gone by ~600 °C. The default 15 keeps the cooling magma basins visible (dark continental rafts " +
                 "in red basins, ~60–125 Myr) the way a long camera exposure would; early magma stays orange either way.")]
        [Range(0f, 50f)] public float emissionExposure = 15f;
        [Tooltip("Natural: realistic reflected colour. Rock type: false colour of the rock classes (check the composition model).")]
        public SurfaceViewMode viewMode = SurfaceViewMode.Natural;
        [Tooltip("View only: 1 = physical mineral reflectance contrast, 0 = uniform grey. Does not change the composition data.")]
        [Range(0f, 1f)] public float rockContrast = 0.8f;
        [Tooltip("Iterations of the global composition constraint (planet bulk → slider targets).")]
        [Range(0, 8)] public int constraintIterations = 3;
        [Tooltip("Draw oceans (and sea ice). Off shows the rock beneath; the composition data is the same either way.")]
        public bool showWater = true;
        [Tooltip("View only: opacity of oceans and sea ice. Lower it to see the sea floor's relief and rock beneath. Also " +
                 "on the planet inspector's View row.")]
        [Range(0f, 1f)] public float waterOpacity = 1f;
        [Tooltip("View only: draw snow, glaciers, ice sheets and sea ice. Off shows the ground beneath their colour (an ice " +
                 "sheet's shape stays: the elevation is its surface). Also on the planet inspector's View row.")]
        public bool showIce = true;
        [Tooltip("View only: vertical exaggeration of the relief used for lighting (the mesh stays a sphere). Relief of a " +
                 "few km is invisible at planetary scale without it. 0 = smooth sphere.")]
        [Range(0f, 100f)] public float reliefExaggeration = 25f;
        [Tooltip("View only: vertical exaggeration of the relief finer than the mesh (detail noise, feature profiles such " +
                 "as trenches and ridge axes) used for lighting. Lower than the broad relief's, so narrow features don't " +
                 "read as gouges at planetary scale. Version 1 terrain (and a running simulation) uses the broad exaggeration for both.")]
        [Range(0f, 100f)] public float detailExaggeration = 6f;
        [Tooltip("View only: relief shading with the sun overhead, as a share of the shading near the day/night line. " +
                 "From orbit, mountains stand out at dawn and dusk and hardly at all at noon. 1 = the same everywhere.")]
        [Range(0f, 1f)] public float reliefAtNoon = 0.3f;
        [Tooltip("View only, final planets: surface cover from the formation climate: bare rock on slopes and ridges, " +
                 "sediment in the lowlands, sand where it is dry and flat, darker damp ground where it is wet, snow and " +
                 "glaciers. No vegetation (the planet has no life yet). 0 = rock colour only.")]
        [Range(0f, 1f)] public float surfaceCover = 1f;
        [Tooltip("View only: lighter, greener shallow seas from sediment held in the water over the shelves (clear by " +
                 "~150 m). 0 = off.")]
        [Range(0f, 2f)] public float shelfWaterTint = 1f;
        [Tooltip("View only: strength of the sun's reflection (glint) on open water. 1 = physical (2% Fresnel, calm sea).")]
        [Range(0f, 5f)] public float waterGlint = 1f;

        [InspectorGroup("Atmosphere look", Parent = DisplayGroup)]
        [Tooltip("Draw the atmosphere: a haze and limb glow tinted by the composition and pressure, and steam mist over " +
                 "the ocean basins while the planet cools. Also on the planet inspector, next to the playback controls.")]
        public bool showAtmosphere = true;
        [Tooltip("View only: brightness of the atmosphere's scattered light. 1 = single scattering of the derived optical " +
                 "depths.")]
        [Range(0f, 3f)] public float atmosphereStrength = 0.7f;
        [Tooltip("View only: vertical exaggeration of the atmosphere's height (4 scale heights × this, at most 6% of the radius). At true scale (1) " +
                 "the limb is a hairline at planetary scale.")]
        [Range(1f, 20f)] public float atmosphereHeightExaggeration = 1f;
        [Tooltip("View only: strength of the steam blanket over the whole future ocean basin. It forms before the basins " +
                 "cool to the boiling point, so the water appears beneath it, and clears as the oceans fill. 0 = none.")]
        [Range(0f, 1f)] public float steamSea = 1f;
        [Tooltip("View only: strength of the steam mist over the ocean basins (it follows the climate: builds as the basins " +
                 "cool toward the boiling point, fades as the oceans fill). 0 = none.")]
        [Range(0f, 1f)] public float oceanMist = 1f;
        [Tooltip("Size of the mist patches, km.")]
        [Range(100f, 3000f)] public float mistPatchKm = 900f;

        [InspectorGroup("Sub-vertex detail", Parent = DisplayGroup)]
        [Tooltip("View only: number of relief detail octaves drawn (finer ones fade out automatically when smaller than " +
                 "a pixel). The terrain itself has every octave; this is how many the view shows. Octaves (finer ones fade out automatically when smaller than a pixel).")]
        [Range(1, 10)] public int detailOctaves = 7;
        [Tooltip("View only: strength of the reflectance texture on land (log-reflectance amplitude).")]
        [Range(0f, 0.5f)] public float detailAlbedo = 0.15f;
        [Tooltip("Cell size of the chilled magma skin, km: glowing cracks between dark plates while the surface " +
                 "solidifies.")]
        [Range(20f, 2000f)] public float magmaCrackCellKm = 300f;
        [Tooltip("View only: strength of the magma detail (cracks and convection). 0 = uniform glow per vertex.")]
        [Range(0f, 1f)] public float magmaDetail = 1f;
        [Tooltip("How long the primordial crack pattern survives as dark glassy seams on crust that solidified from the " +
                 "magma surface. It fades with weathering (so a dry or frozen planet keeps it longer), sediment cover " +
                 "and metamorphism. 1: mostly gone by ~600–700 Myr on Early Earth. 0 = no seams.")]
        [Range(0f, 5f)] public float crackPersistence = 1f;

        // ---------------------------------------------------------------- saved world settings
        [System.NonSerialized] TerrainSettings _terrainLock;
        [System.NonSerialized] bool _hasTerrainLock;

        /// <summary>True while a final planet is shown whose saved terrain settings override the Terrain detail fields.</summary>
        public bool TerrainLocked => _hasTerrainLock && _planet != null && _planet.IsFinalized;

        /// <summary>The terrain settings in effect: the saved world's while a final planet is shown, otherwise the
        /// Terrain detail fields (which a Proceed would save).</summary>
        public TerrainSettings Terrain => TerrainLocked ? _terrainLock : new TerrainSettings
        {
            version = ElevationFunction.Version, detailReliefKm = detailReliefKm, detailWavelengthKm = detailWavelengthKm
        };

        [System.NonSerialized] Detail.TerrainDescriptors _finalDetail;

        /// <summary>The final planet's terrain descriptors (detail.bin), or null when no final planet is shown.</summary>
        public Detail.TerrainDescriptors FinalDetail => _planet != null && _planet.IsFinalized ? _finalDetail : null;

        /// <summary>Set by the World system when a final planet is shown (Proceed or Load).</summary>
        public void SetFinalDetail(Detail.TerrainDescriptors d)
        {
            _finalDetail = d;
            FinalDetailChanged++;
        }

        /// <summary>Incremented whenever <see cref="SetFinalDetail"/> is called (for caches of maps built from it).</summary>
        [System.NonSerialized] public int FinalDetailChanged;

        /// <summary>The terrain settings as JSON, for a saved world's terrain.json.</summary>
        public string ExportTerrainJson() => JsonUtility.ToJson(Terrain, true);

        /// <summary>Fixes the terrain settings of the final planet now shown (from its terrain.json). Cleared in effect
        /// when the planet leaves the final state; the Terrain detail fields are left as they are.</summary>
        public void LockTerrain(TerrainSettings t)
        {
            if (t.version > ElevationFunction.Version)
                throw new System.IO.InvalidDataException($"terrain settings version {t.version} is newer than this build");
            _terrainLock = t; _hasTerrainLock = true;
            if (_planet != null) _planet.MarkPreviewDirty();
        }

        /// <summary>The physical environment settings as JSON (<see cref="EnvironmentSettings"/>), for a saved world's
        /// environment.json. View-only settings are not part of the world.</summary>
        public string ExportSettingsJson() => JsonUtility.ToJson(new EnvironmentSettings
        {
            version = EnvironmentSettings.CurrentVersion,
            surfaceGravity = surfaceGravity, dayLengthHours = dayLengthHours, axialTiltDeg = axialTiltDeg,
            yearLengthDays = yearLengthDays, eccentricity = eccentricity, periapsisSolarLongitudeDeg = periapsisSolarLongitudeDeg,
            spinMode = spinMode, retrogradeSpin = retrogradeSpin, poleLatitudeDeg = poleLatitudeDeg,
            poleLongitudeDeg = poleLongitudeDeg, facingLongitudeDeg = facingLongitudeDeg,
            atmosphereLossPercentPerGyr = atmosphereLossPercentPerGyr, waterInventoryEarthOceans = waterInventoryEarthOceans,
            atmospherePreset = atmospherePreset, surfacePressureBar = surfacePressureBar, atmosphere = atmosphere,
            starFlux = starFlux, planetAlbedo = planetAlbedo, initialSurfaceTemperatureC = initialSurfaceTemperatureC,
            overrideEquilibrium = overrideEquilibrium, equilibriumSurfaceTemperatureC = equilibriumSurfaceTemperatureC,
            surfaceCoolingTimescaleMyr = surfaceCoolingTimescaleMyr, basinCoolingFactor = basinCoolingFactor,
            carbonCycle = carbonCycle, outgassingRelative = outgassingRelative, weatheringTimescaleMyr = weatheringTimescaleMyr,
            crust = crust
        }, true);

        /// <summary>Applies settings saved by <see cref="ExportSettingsJson"/> and redraws.</summary>
        public void ImportSettingsJson(string json)
        {
            var e = JsonUtility.FromJson<EnvironmentSettings>(json);
            if (e.version > EnvironmentSettings.CurrentVersion)
                throw new System.IO.InvalidDataException($"environment settings version {e.version} is newer than this build");
            surfaceGravity = e.surfaceGravity; dayLengthHours = e.dayLengthHours; axialTiltDeg = e.axialTiltDeg;
            if (e.version < 2)
            {
                // version 1 had no orbit settings, and tilt above 90° meant backwards spin
                var d = new EnvironmentSettings().WithOrbitDefaults();
                e.yearLengthDays = d.yearLengthDays; e.eccentricity = d.eccentricity;
                e.periapsisSolarLongitudeDeg = d.periapsisSolarLongitudeDeg; e.spinMode = d.spinMode;
                e.poleLatitudeDeg = d.poleLatitudeDeg; e.poleLongitudeDeg = d.poleLongitudeDeg; e.facingLongitudeDeg = d.facingLongitudeDeg;
                e.retrogradeSpin = e.axialTiltDeg > 90f;
                if (e.retrogradeSpin) e.axialTiltDeg = 180f - e.axialTiltDeg;
            }
            axialTiltDeg = e.axialTiltDeg; yearLengthDays = e.yearLengthDays; eccentricity = e.eccentricity;
            periapsisSolarLongitudeDeg = e.periapsisSolarLongitudeDeg; spinMode = e.spinMode; retrogradeSpin = e.retrogradeSpin;
            poleLatitudeDeg = e.poleLatitudeDeg; poleLongitudeDeg = e.poleLongitudeDeg; facingLongitudeDeg = e.facingLongitudeDeg;
            atmosphereLossPercentPerGyr = e.atmosphereLossPercentPerGyr; waterInventoryEarthOceans = e.waterInventoryEarthOceans;
            atmospherePreset = _appliedPreset = e.atmospherePreset; surfacePressureBar = e.surfacePressureBar; atmosphere = e.atmosphere;
            starFlux = e.starFlux; planetAlbedo = e.planetAlbedo; initialSurfaceTemperatureC = e.initialSurfaceTemperatureC;
            overrideEquilibrium = e.overrideEquilibrium; equilibriumSurfaceTemperatureC = e.equilibriumSurfaceTemperatureC;
            surfaceCoolingTimescaleMyr = e.surfaceCoolingTimescaleMyr; basinCoolingFactor = e.basinCoolingFactor;
            carbonCycle = e.carbonCycle; outgassingRelative = e.outgassingRelative; weatheringTimescaleMyr = e.weatheringTimescaleMyr;
            crust = e.crust;
            _bulkValid = false; _histDirty = true;
            if (_planet != null) _planet.MarkPreviewDirty();
        }

        // ---------------------------------------------------------------- diagnostics (last redraw)
        /// <summary>Volume-weighted planet mean of the column composition before scaling (what the tectonics alone
        /// implies) and after the global constraint, both as fractions. Order as <see cref="CrustComposition.Fractions"/>.</summary>
        public Mix8 BulkUnscaled { get; private set; }
        public Mix8 BulkAchieved { get; private set; }
        public Mix8 BulkTarget { get; private set; }
        /// <summary>Wall time of the last view update (all surface jobs plus mesh upload), ms.</summary>
        public float LastUpdateMs { get; private set; }
        /// <summary>Last redraw: sea level (km, same datum as the tectonic elevation), share of the surface under water
        /// (by area), and the ocean volume in km³.</summary>
        public float SeaLevelKm { get; private set; }
        public float OceanAreaFraction { get; private set; }
        public float OceanVolumeKm3 { get; private set; }

        // ---------------------------------------------------------------- derived (read-only)
        /// <summary>Settings in internal units (K, km³, bar), as the surface jobs consume them.</summary>
        public SurfaceParams Params
        {
            get
            {
                var P = new SurfaceParams
                {
                    waterKm3 = waterInventoryEarthOceans * SurfaceParams.EarthOceanKm3,
                    dryPressureBar = surfacePressureBar,
                    starFlux = starFlux, albedo = planetAlbedo,
                    initialTempK = initialSurfaceTemperatureC + SurfaceParams.CelsiusToKelvin,
                    basinCoolingFactor = basinCoolingFactor,
                    radiusKm = RadiusKm,
                    gravity = Bulk.gravity
                };
                crust.Fractions(out P.crustA, out P.crustB);
                atmosphere.Fractions(out P.atmA, out P.atmB);
                float derived = SimpleClimate.EquilibriumK(P, out var eq);
                P.equilibriumTempK = overrideEquilibrium ? equilibriumSurfaceTemperatureC + SurfaceParams.CelsiusToKelvin : derived;
                float g = SimpleClimate.GreenhouseFactor(SimpleClimate.StateAt(P, P.equilibriumTempK).depth);
                P.coolingTauMyr = surfaceCoolingTimescaleMyr * g / SimpleClimate.ReferenceFactor;
                return P;
            }
        }

        float RadiusKm => _planet != null ? _planet.physicalRadiusKm : 6371f;

        /// <summary>Bulk planet derived from radius, gravity and water inventory (cached; Docs/Surface/CLOUDS.md §2.3).</summary>
        public PlanetBulkState Bulk
        {
            get
            {
                float r = RadiusKm, w = waterInventoryEarthOceans * SurfaceParams.EarthOceanKm3;
                if (!_bulkValid || r != _bulkKey.x || surfaceGravity != _bulkKey.y || w != _bulkKey.z)
                {
                    _bulk = PlanetBulk.Derive(r, surfaceGravity, w);
                    _bulkKey = new float3(r, surfaceGravity, w);
                    _bulkValid = true;
                }
                return _bulk;
            }
        }
        // not serialized: Unity keeps private fields across script reloads, but not this non-serializable struct, so a
        // kept "valid" flag would serve a zeroed state (gravity 0: no oceans)
        [System.NonSerialized] PlanetBulkState _bulk; [System.NonSerialized] float3 _bulkKey; [System.NonSerialized] bool _bulkValid;

        /// <summary>Atmospheric scale height now (km): the height over which pressure falls by e. Earth ≈ 8.5 km.</summary>
        public float ScaleHeightKm => ScaleHeightKmAt(NowMyr);

        /// <summary>Atmospheric scale height at simulated time t (km), from the climate history.</summary>
        public float ScaleHeightKmAt(float t)
        {
            var St = ClimateAt(t, out var a, out _);
            var c = SimpleClimate.StateAt(St, a.y);
            return PlanetBulk.ScaleHeightKm(c.tempK, PlanetBulk.MolarMassKgMol(St.atmA, St.atmB, St.dryPressureBar, c.vapourBar), St.gravity);
        }

        /// <summary>The planet the environment belongs to.</summary>
        public PlanetTectonicsMesh Planet => _planet;
        /// <summary>Physical radius of the planet, km (tectonics setting).</summary>
        public float PhysicalRadiusKm => RadiusKm;

        float NowMyr => _planet != null && _planet.HasSurfaceData ? _planet.CurrentTimeMyr : 0f;

        // ---------------------------------------------------------------- seasons, sun (CLOUDS.md §2.4, §3.4)
        // The playback clock and the displayed spin belong to the timeline (PlanetTectonicsMesh.PlaybackSeconds,
        // DisplayRotation): the drawn planet turns; the sun only moves north and south with the seasons.
        /// <summary>Length of the year in weather time, Earth days (internal for now; Open).</summary>
        public const float YearLengthDays = 365.25f;
        double _seenSec = double.NaN; Quaternion _seenRot;

        /// <summary>Playback seconds of what is shown (the timeline's clock).</summary>
        public double PlaybackSeconds => _planet != null ? _planet.PlaybackSeconds : 0.0;
        /// <summary>Weather time of what is shown, hours.</summary>
        public double WeatherHours => PlaybackSeconds * weatherHoursPerSecond;
        /// <summary>Fraction of the year (weather time) of what is shown: 0 = northern spring equinox.</summary>
        public double YearPhase => WeatherHours / (math.max(yearLengthDays, 1f) * 24.0);
        /// <summary>Latitude of the subsolar point now, degrees (the season).</summary>
        /// <summary>Tilt in the 0 … 180° convention (above 90 = backwards spin), as the sun's seasonal path uses it.</summary>
        public float EffectiveTiltDeg => retrogradeSpin ? 180f - axialTiltDeg : axialTiltDeg;

        /// <summary>The orbit and spin settings, for the formation climate.</summary>
        public Detail.OrbitSpin OrbitSpin => new Detail.OrbitSpin
        {
            yearLengthDays = yearLengthDays, eccentricity = eccentricity, periapsisSolarLongitudeDeg = periapsisSolarLongitudeDeg,
            spinMode = spinMode, dayLengthHours = dayLengthHours, axialTiltDeg = axialTiltDeg, retrograde = retrogradeSpin,
            poleLatitudeDeg = poleLatitudeDeg, poleLongitudeDeg = poleLongitudeDeg, facingLongitudeDeg = facingLongitudeDeg
        };

        public float SubsolarLatitudeDeg => math.degrees(PlanetSun.DeclinationRad(EffectiveTiltDeg, YearPhase));

        /// <summary>Direction to the sun (world): the scene light's direction in the orbit plane (perpendicular to the
        /// planet object's +Y). The season comes from the drawn spin axis, which is tilted (DisplayAxisTilt).</summary>
        public Vector3 SunDirection => PlanetSun.Direction(transform.up, SunReference, 0f, 0.0);

        Vector3 SunReference
        {
            get
            {
                var L = ResolveSun();
                return L != null ? -L.transform.forward : new Vector3(0.5f, 0.6f, -0.6f).normalized;
            }
        }

        /// <summary>Display only: the rotation (planet object frame) tilting the drawn spin axis from +Y by the axial
        /// tilt. The axis leans toward the sun at the northern summer solstice and away at the winter one, so the sun
        /// stands over latitude asin(sin(tilt)·sin(2π·yearPhase)), as PlanetSun.DeclinationRad.</summary>
        public Quaternion DisplayAxisTilt
        {
            get
            {
                Vector3 up = Vector3.up;
                Vector3 e1 = Vector3.ProjectOnPlane(transform.InverseTransformDirection(SunReference), up);
                if (e1.sqrMagnitude < 1e-8f) e1 = Vector3.right;
                e1.Normalize();
                Vector3 t = Vector3.Cross(up, e1);
                double f = YearPhase - System.Math.Floor(YearPhase);
                Vector3 h = (float)System.Math.Sin(2.0 * System.Math.PI * f) * e1 - (float)System.Math.Cos(2.0 * System.Math.PI * f) * t;
                float tilt = math.radians(math.clamp(axialTiltDeg, 0f, 90f));
                return Quaternion.FromToRotation(up, math.cos(tilt) * up + math.sin(tilt) * h);
            }
        }

        /// <summary>Follows the timeline: turns the view with the drawn planet and moves the sun with the seasons.
        /// True when anything changed.</summary>
        bool FollowTimeline()
        {
            if (_planet == null) return false;
            ApplyDisplayOrientation();   // the axis tilt follows the season
            double sec = PlaybackSeconds; var rot = _planet.DisplayRotation;
            if (sec == _seenSec && rot == _seenRot) return false;
            _seenSec = sec; _seenRot = rot;
            if (_go != null) _go.transform.localRotation = rot;
            return true;
        }

        // the timeline's clock moved: follow it in the same frame as the planet's own objects
        void OnDisplayClockChanged(PlanetTectonicsMesh planet)
        {
            if (FollowTimeline())
            {
                if (_go != null && WantView(planet)) UpdateMaterial();
                UpdateAtmosphere();
            }
        }

        /// <summary>Climate at time t from the cached history: settings with the CO₂ of that time, and the history rows
        /// a = (T_highland K, T_basin K, p_CO₂ bar, H), b = (buried carbonate bar, liquid share, frozen, equilibrium K).</summary>
        public SurfaceParams ClimateAt(float t, out float4 a, out float4 b)
        {
            var P = Params;
            EnsureHistory(P, t);
            a = ClimateHistoryJob.Sample(_histA, HistoryDtMyr, t);
            b = ClimateHistoryJob.Sample(_histB, HistoryDtMyr, t);
            float p0 = P.atmA.y * P.dryPressureBar;
            return ClimateHistoryJob.WithCO2(P, a.z, math.max(P.dryPressureBar - p0, 0f));
        }

        /// <summary>Global climate state (basin temperature, vapour, pressure, liquid share) at the planet's current time.</summary>
        public ClimateState CurrentClimate
        {
            get { var St = ClimateAt(NowMyr, out var a, out _); return SimpleClimate.StateAt(St, a.y); }
        }

        /// <summary>What the formation climate (FINAL_DETAIL_PASS.md §5) needs at time t: the global sea-level
        /// temperature (basin), the surface water as liquid or ice, the total pressure, rotation and tilt.</summary>
        public Detail.FormationClimateInputs FormationClimateInputsAt(float t)
        {
            var St = ClimateAt(t, out var a, out _);
            var c = SimpleClimate.StateAt(St, a.y);
            return new Detail.FormationClimateInputs
            {
                meanTempK = c.tempK, liquidWaterKm3 = St.waterKm3 * c.liquidFrac, pressureBar = c.pressureBar,
                starFlux = starFlux, albedo = planetAlbedo, orbit = OrbitSpin
            };
        }

        /// <summary>Greenhouse optical depth at the current equilibrium (dimensionless; Earth ≈ 0.82).</summary>
        public float GreenhouseDepth { get { var St = ClimateAt(NowMyr, out _, out var b); return SimpleClimate.StateAt(St, b.w).depth; } }

        /// <summary>Equilibrium surface temperature now (derived or overridden; changes as CO₂ is drawn down), °C.</summary>
        public float EquilibriumTemperatureC { get { ClimateAt(NowMyr, out _, out var b); return b.w - SurfaceParams.CelsiusToKelvin; } }
        /// <summary>Equilibrium surface temperature with the initial atmosphere, °C.</summary>
        public float InitialEquilibriumTemperatureC => Params.equilibriumTempK - SurfaceParams.CelsiusToKelvin;
        /// <summary>CO₂ partial pressure now, and the CO₂ buried as carbonate so far (bar).</summary>
        public float CurrentCO2Bar { get { ClimateAt(NowMyr, out var a, out _); return a.z; } }
        public float BuriedCarbonateBar { get { ClimateAt(NowMyr, out _, out var b); return b.x; } }
        /// <summary>Radiative equilibrium without greenhouse, °C.</summary>
        public float EffectiveTemperatureC => SimpleClimate.EffectiveTempK(starFlux, planetAlbedo) - SurfaceParams.CelsiusToKelvin;
        /// <summary>Cooling e-folding time in use, Myr.</summary>
        public float CoolingTimescaleMyr => Params.coolingTauMyr;

        /// <summary>Global surface temperature at the planet's current time, °C.</summary>
        public float CurrentSurfaceTemperatureC { get { ClimateAt(NowMyr, out var a, out _); return a.x - SurfaceParams.CelsiusToKelvin; } }

        // ---------------------------------------------------------------- climate history cache
        const float HistoryDtMyr = 2f;
        NativeArray<float4> _histA, _histB;
        float _histEndMyr; bool _histDirty = true;

        /// <summary>Recomputes the climate history when a setting changed or the time runs past it (Burst, single job;
        /// covers at least the planet's total run time).</summary>
        void EnsureHistory(in SurfaceParams P, float t)
        {
            if (!_histDirty && _histA.IsCreated && t <= _histEndMyr) return;
            float end = math.max(math.max(t, _planet != null ? _planet.totalTimeMyr : 0f), 100f);
            int steps = (int)math.ceil(end / HistoryDtMyr) + 1;
            if (!_histA.IsCreated || _histA.Length != steps)
            {
                DisposeHistory();
                _histA = new NativeArray<float4>(steps, Allocator.Persistent);
                _histB = new NativeArray<float4>(steps, Allocator.Persistent);
            }
            new ClimateHistoryJob
            {
                S = P, dtMyr = HistoryDtMyr, overrideEquilibrium = overrideEquilibrium ? 1 : 0,
                coolingSettingMyr = surfaceCoolingTimescaleMyr, referenceFactor = SimpleClimate.ReferenceFactor,
                weatheringTauMyr = weatheringTimescaleMyr, outgassingRelative = outgassingRelative,
                carbonCycle = carbonCycle ? 1 : 0, a = _histA, b = _histB
            }.Schedule().Complete();
            _histEndMyr = (steps - 1) * HistoryDtMyr;
            _histDirty = false;
        }

        void DisposeHistory()
        {
            if (_histA.IsCreated) _histA.Dispose();
            if (_histB.IsCreated) _histB.Dispose();
        }

        // ---------------------------------------------------------------- state
        PlanetTectonicsMesh _planet;
        GameObject _go; MeshRenderer _renderer; Mesh _mesh; Material _autoMaterial;
        NativeArray<float3> _verts, _normals; NativeArray<Color32> _colors; NativeArray<int> _tris;
        // composition buffers (vCap): column and surface groups, volume weight, scaled surface minerals; scales(2), diag(4)
        NativeArray<float4> _colA, _colB, _surA, _surB, _minA, _minB, _scales, _diag; NativeArray<float> _weight;
        // surface state (authoritative per vertex, recomputed each redraw): temperature K (vCap); emission rgb + molten (vCap+1)
        NativeArray<float> _tempK; NativeArray<float4> _emission;
        // water: elevation km, vertex area km² (scratch), water depth km (vCap); sea-level result (4)
        NativeArray<float> _elev, _area, _waterDepth, _sea; NativeArray<float2> _sorted;
        NativeArray<float3> _normalAcc;   // vCap, scratch of the relief normals
        NativeArray<float4> _secondary;   // vCap: secondary minerals at the surface (iron oxides, clays, carbonates, sulfates)
        NativeArray<float4> _detail;      // vCap + 1: (material coordinate, elevation km), shader TEXCOORD2
        // geography map, built on demand (GeographyMap.cs): scratch, and which simulation state the redraw buffers hold
        NativeArray<half4> _geoMap; NativeArray<float4> _geoAcc;   // GeographyMap.Texels
        float _redrawTimeMyr = float.NaN; int _redrawVCap = -1;
        /// <summary>Incremented on each redraw of the Natural view, for views that cache something built from it.</summary>
        public int RedrawCount { get; private set; }

        /// <summary>
        /// Builds the geography map (GeographyMap.cs) of the current simulation state, ~1.5 ms at 25k vertices. It
        /// reads the Natural view's surface buffers, so it needs a redraw of exactly the current state: false while the
        /// Natural view is off or has not caught up (after a step without a redraw call <c>planet.MarkPreviewDirty()</c>
        /// and try again after the next redraw), and while tectonic jobs are running.
        /// </summary>
        public bool TryBuildGeography(out half4[] map, out float timeMyr)
        {
            map = null; timeMyr = float.NaN;
            if (_planet == null || !_tempK.IsCreated || !_planet.TryGetSurfaceView(out var view)) return false;
            if (view.vCap != _redrawVCap || view.timeMyr != _redrawTimeMyr) return false;
            if (!_geoMap.IsCreated) _geoMap = new NativeArray<half4>(GeographyMap.Texels, Allocator.Persistent);
            if (!_geoAcc.IsCreated) _geoAcc = new NativeArray<float4>(GeographyMap.Texels, Allocator.Persistent);
            new GeographyMapJob
            {
                vCap = view.vCap, alive = view.alive, pos = view.pos,
                elev = _elev, waterDepth = _waterDepth, tempK = _tempK, sea = _sea, acc = _geoAcc, map = _geoMap
            }.Schedule().Complete();
            map = _geoMap.ToArray();
            timeMyr = view.timeMyr;
            return true;
        }
        // water state of the last redraw, for the shader (linear colours)
        float _matSeaLevel = -1e6f, _matPhysRadiusKm = 6371f, _matPreviewRadius = 1f; bool _matFrozen;
        float _matMist, _matSteamSea, _matMistLevel = -1e6f;   // ocean mist of the last redraw (amount 0..1, basin level km)
        float3 _matDeep, _matSky;
        static readonly int SunDirId = Shader.PropertyToID("_SunDir"), AmbientId = Shader.PropertyToID("_Ambient"),
                            ExposureId = Shader.PropertyToID("_EmissionExposure"),
                            GlintId = Shader.PropertyToID("_Glint"),
                            SeaLevelId = Shader.PropertyToID("_SeaLevel"), ShowWaterId = Shader.PropertyToID("_ShowWater"),
                            FrozenId = Shader.PropertyToID("_Frozen"), ShowIceId = Shader.PropertyToID("_ShowIce"), WaterDeepId = Shader.PropertyToID("_WaterDeep"),
                            SkyReflId = Shader.PropertyToID("_SkyRefl"), SeaIceId = Shader.PropertyToID("_SeaIce"),
                            AbsorbId = Shader.PropertyToID("_Absorb"), DetailFreqId = Shader.PropertyToID("_DetailFreq"),
                            SubGridId = Shader.PropertyToID("_SubGrid"), DetailOctavesId = Shader.PropertyToID("_DetailOctaves"),
                            ElevVersionId = Shader.PropertyToID("_ElevVersion"), EvRadiusId = Shader.PropertyToID("_EvRadiusKm"),
                            EvSegAId = Shader.PropertyToID("_EvSegA"), EvSegBId = Shader.PropertyToID("_EvSegB"),
                            EvTriStartId = Shader.PropertyToID("_EvTriStart"), EvTriSegId = Shader.PropertyToID("_EvTriSeg"),
                            EvVertBaseId = Shader.PropertyToID("_EvVertBase"), EvBaseGradId = Shader.PropertyToID("_EvBaseGrad"),
                            EvStyleId = Shader.PropertyToID("_EvStyle"),
                            EvChanAId = Shader.PropertyToID("_EvChanA"), EvChanBId = Shader.PropertyToID("_EvChanB"),
                            EvChanCId = Shader.PropertyToID("_EvChanC"), EvChanWId = Shader.PropertyToID("_EvChanW"),
                            EvChanStartId = Shader.PropertyToID("_EvChanStart"), EvChanListId = Shader.PropertyToID("_EvChanList"),
                            EvTriId = Shader.PropertyToID("_EvTri"), EvTriNbId = Shader.PropertyToID("_EvTriNb"),
                            NvColorId = Shader.PropertyToID("_NvColor"), BaseSlopeScaleId = Shader.PropertyToID("_BaseSlopeScale"),
                            DetailReliefId = Shader.PropertyToID("_DetailRelief"),
                            DetailAlbedoId = Shader.PropertyToID("_DetailAlbedo"), BumpScaleId = Shader.PropertyToID("_BumpScale"),
                            ReliefNoonId = Shader.PropertyToID("_ReliefNoon"), CoverId = Shader.PropertyToID("_Cover"),
                            ShelfTintId = Shader.PropertyToID("_ShelfTint"), NvClimateId = Shader.PropertyToID("_NvClimate"),
                            SeaIceStoredId = Shader.PropertyToID("_SeaIceStored"),
                            NvWaterId = Shader.PropertyToID("_NvWater"), NvSaltId = Shader.PropertyToID("_NvSalt"),
                            ReliefTexId = Shader.PropertyToID("_ReliefTex"), MeasuredId = Shader.PropertyToID("_Measured"), LakesId = Shader.PropertyToID("_Lakes"),
                            CrackFreqId = Shader.PropertyToID("_CrackFreq"), MagmaDetailId = Shader.PropertyToID("_MagmaDetail"),
                            SeamId = Shader.PropertyToID("_Seams");

        void OnEnable()
        {
            _planet = GetComponent<PlanetTectonicsMesh>();
            _seenRotationDays = OrbitSpin.RotationDays;
            _planet.PreviewUploaded -= OnPreviewUploaded;
            _planet.PreviewUploaded += OnPreviewUploaded;
            _planet.MarkPreviewDirty();
            _seenSec = double.NaN;
            _planet.DisplayClockChanged -= OnDisplayClockChanged;
            _planet.DisplayClockChanged += OnDisplayClockChanged;
        }

        void OnDisable()
        {
            if (_planet != null)
            {
                _planet.DisplayClockChanged -= OnDisplayClockChanged;
                _planet.PreviewUploaded -= OnPreviewUploaded;
                _planet.hidePreviewRenderer = false;
                _planet.SetDisplayRenderer(null);
            }
            DestroyView();
            DestroyAtmosphere();
            if (_geoMap.IsCreated) _geoMap.Dispose();
            if (_geoAcc.IsCreated) _geoAcc.Dispose();
            DisposeHistory(); _histDirty = true;
            if (_autoMaterial != null) SafeDestroy(_autoMaterial);
            _autoMaterial = null;
        }

        void OnValidate()
        {
            SyncAtmospherePreset();
            _histDirty = true;
            // every setting here is re-evaluated without re-simulating: just ask for a redraw
            if (_planet != null) { SyncViewSpin(); ApplyDisplayOrientation(); _planet.MarkPreviewDirty(); }
        }

        /// <summary>Display only: turns the drawn globe so the chosen pole (Orbit &amp; spin) is its spin axis, and the
        /// spin runs backwards for a retrograde planet. The default pole (latitude 90°, facing 0°) leaves it unturned.</summary>
        void ApplyDisplayOrientation()
        {
            var F = OrbitSpin.SpinFrame();
            // rotation taking the map axes onto the spin frame (columns x, pole, z); its inverse puts the pole on +Y
            var toFrame = Quaternion.LookRotation((Vector3)F.c2, (Vector3)F.c1);
            _planet.SetDisplayOrientation(DisplayAxisTilt, Quaternion.Inverse(toFrame), retrogradeSpin);
        }

        [System.NonSerialized] float _seenRotationDays = -1f;

        /// <summary>When the planet's rotation period changes (day length, or the year for a locked or resonant
        /// planet), the view spin is set to match it at the weather clock (weatherHoursPerSecond); it stays freely
        /// adjustable afterwards. Locked planets turn once per year, which shows as almost no spin.</summary>
        void SyncViewSpin()
        {
            float rot = OrbitSpin.RotationDays;
            bool changed = _seenRotationDays > 0f && math.abs(rot - _seenRotationDays) > 1e-6f * rot;
            _seenRotationDays = rot;
            if (!changed || _planet == null) return;
            float turns = math.clamp(weatherHoursPerSecond / math.max(rot * 24f, 1e-3f), 0f, 1f);
#if UNITY_EDITOR
            UnityEditor.Undo.RecordObject(_planet, "Match view spin to day length");
#endif
            _planet.displaySpinTurnsPerSecond = turns;
#if UNITY_EDITOR
            UnityEditor.EditorUtility.SetDirty(_planet);
#endif
        }

        /// <summary>A newly chosen preset fills composition and pressure; a manual edit of those turns it into Custom.</summary>
        void SyncAtmospherePreset()
        {
            if (atmospherePreset != _appliedPreset)
            {
                if (AtmosphereComposition.TryPreset(atmospherePreset, out var c, out float p)) { atmosphere = c; surfacePressureBar = p; }
                _appliedPreset = atmospherePreset;
            }
            else if (AtmosphereComposition.TryPreset(atmospherePreset, out var c, out float p)
                     && (!atmosphere.Approximately(c) || Mathf.Abs(surfacePressureBar - p) > 1e-4f * Mathf.Max(1f, p)))
            {
                atmospherePreset = _appliedPreset = AtmospherePreset.Custom;
            }
        }

        // In edit mode Update only runs when something in the scene changes, so the show/hide decision is also made
        // on every preview upload (each played batch, and after OnValidate marks the preview dirty).
        void Update()
        {
            if (_planet == null) return;
            ApplyDisplayOrientation();
            FollowTimeline();
            if (!WantView(_planet)) HideView();
            else if (_go != null) UpdateMaterial();
            UpdateAtmosphere();
        }

        bool WantView(PlanetTectonicsMesh planet)
            => showNaturalView && isActiveAndEnabled && planet.HasSurfaceData && planet.showPreviewMesh;

        void HideView()
        {
            if (_planet != null) { _planet.hidePreviewRenderer = false; _planet.SetDisplayRenderer(null); }
            if (_go != null) DestroyView();
        }

        // ---------------------------------------------------------------- view
        void OnPreviewUploaded(PlanetTectonicsMesh planet)
        {
            UpdateAtmosphere();
            if (!WantView(planet)) { HideView(); return; }
            if (!planet.TryGetSurfaceView(out var view)) return;
            long t0 = System.Diagnostics.Stopwatch.GetTimestamp();
            EnsureView(view.vCap, view.tCap);
            int n = view.vCap;
            var v2 = ElevationInputsFor(n);   // version 2 elevation function on a final planet, else null

            var vj = new SurfaceViewVertexJob
            {
                vCap = n, radius = view.previewRadius, alive = view.alive, pos = view.pos,
                verts = _verts, normals = _normals
            }.Schedule(n + 1, 512);
            var ij = new SurfaceViewIndexJob { deadVertex = n, V = view.V, triAlive = view.triAlive, tris = _tris }
                .Schedule(view.tCap, 512);

            // composition: column/surface per vertex → global constraint (single-threaded, deterministic) → colour
            crust.Fractions(out float4 tA, out float4 tB);
            var cj = new CompositionColumnJob
            {
                timeMyr = view.timeMyr, alive = view.alive, volume = view.volume, felsic = view.felsic, age = view.age,
                prov = view.prov, colA = _colA, colB = _colB, surA = _surA, surB = _surB, weight = _weight
            }.Schedule(n, 512);
            var kj = new CompositionConstraintJob
            {
                targetA = tA, targetB = tB, iterations = constraintIterations,
                colA = _colA, colB = _colB, weight = _weight, scales = _scales, diag = _diag
            }.Schedule(cj);
            // climate state now: global temperature, steam vs liquid water
            var S = Params;
            // water collects in the basins, so their temperature decides steam vs liquid
            var St = ClimateAt(view.timeMyr, out var histNow, out var histNowB);
            var climate = SimpleClimate.StateAt(St, histNow.y);
            // oceans: elevation → sea level (single-threaded bisection, deterministic)
            JobHandle ej = default;
            if (v2 != null)
            {
                // version 2: the sea level holds the water above base + features (per vertex); normals and the shader's
                // base use the base alone (the shader adds the features per pixel)
                if (!_baseElev.IsCreated || _baseElev.Length != n) { if (_baseElev.IsCreated) _baseElev.Dispose(); _baseElev = new NativeArray<float>(n, Allocator.Persistent); }
                for (int i = 0; i < n; i++) { _elev[i] = v2.baseKm[i] + v2.vertexProfileKm[i]; _baseElev[i] = v2.baseKm[i]; }
            }
            else
                ej = new SurfaceElevationJob
                {
                    P = view.P, alive = view.alive, thickness = view.thickness, age = view.age, elev = _elev
                }.Schedule(n, 512);
            var sj = new SeaLevelJob
            {
                radiusKm = view.physicalRadiusKm, liquidKm3 = S.waterKm3 * climate.liquidFrac, inventoryKm3 = S.waterKm3,
                alive = view.alive, triAlive = view.triAlive, V = view.V, pos = view.pos, elev = _elev,
                area = _area, sorted = _sorted, result = _sea
            }.Schedule(ej);
            var nj = new SurfaceNormalsJob
            {
                exaggeration = reliefExaggeration, radiusKm = view.physicalRadiusKm, waterFlat = showWater ? 1 : 0,
                alive = view.alive, triAlive = view.triAlive, V = view.V, pos = view.pos, elev = v2 != null ? _baseElev : _elev, sea = _sea,
                acc = _normalAcc, normals = _normals
            }.Schedule(JobHandle.CombineDependencies(vj, sj));
            var tj = new SurfaceThermalJob
            {
                vCap = n, highlandK = histNow.x, basinK = histNow.y, starFlux = starFlux, equilibriumK = histNowB.w,
                alive = view.alive, age = view.age, arc = view.arc, elev = _elev, sea = _sea,
                tempK = _tempK, emission = _emission
            }.Schedule(n + 1, 512, sj);
            SurfaceComposition.LogReflectances(out var rA, out var gA, out var bA, out var rB, out var gB, out var bB);
            SurfaceWeathering.LogReflectances(out var sR, out var sG, out var sB);
            var oj = new CompositionColourJob
            {
                vCap = n, mode = (int)viewMode, timeMyr = view.timeMyr, contrast = rockContrast,
                persistK = 0.3f / Mathf.Max(crackPersistence, 0.01f),
                lnRA = rA, lnGA = gA, lnBA = bA, lnRB = rB, lnGB = gB, lnBB = bB,
                scales = _scales, alive = view.alive, volume = view.volume, felsic = view.felsic, age = view.age,
                metaGrade = view.metaGrade, prov = view.prov, surA = _surA, surB = _surB,
                emission = _emission,
                history = _histA, historyDtMyr = HistoryDtMyr, nowH = histNow.w,
                oxic = math.saturate(S.atmA.w / SurfaceWeathering.OxicO2), acid = math.saturate(S.atmB.y / SurfaceWeathering.AcidSO2),
                carbonateShare = SurfaceWeathering.CarbonateShare(histNowB.x),
                lnSecR = sR, lnSecG = sG, lnSecB = sB, orogeny = view.orogeny, secondary = _secondary,
                elev = _elev, sea = _sea, waterDepth = _waterDepth,
                minA = _minA, minB = _minB, colors = _colors
            }.Schedule(n + 1, 512, JobHandle.CombineDependencies(kj, tj));
            var dj = new SurfaceDetailJob
            {
                vCap = n, alive = view.alive, matCoord = view.matCoord, elev = _elev, detail = _detail
            }.Schedule(n + 1, 512, ej);
            // completed inside the handler: the tectonic buffers are only guaranteed stable until it returns
            JobHandle.CombineDependencies(JobHandle.CombineDependencies(nj, ij, oj), dj).Complete();
            if (v2 != null) for (int i = 0; i < n; i++) { var dd = _detail[i]; dd.w = v2.baseKm[i]; _detail[i] = dd; }
            _matV2 = v2 != null;
            _redrawTimeMyr = view.timeMyr; _redrawVCap = view.vCap; RedrawCount++;
            _matFrozen = climate.frozen;
            _matDeep = SurfaceWater.DeepColour(S.atmA.w, S.atmB.y, S.crustB.z);
            _matSky = SurfaceWater.SkyColour(climate.pressureBar);
            _matPhysRadiusKm = view.physicalRadiusKm;
            _matPreviewRadius = view.previewRadius;
            BulkUnscaled = new Mix8(_diag[0], _diag[1]);
            BulkAchieved = new Mix8(_diag[2], _diag[3]);
            BulkTarget = new Mix8(tA, tB);
            bool wet = _sea[0] > -1e5f;
            _matSeaLevel = _sea[0];
            SeaLevelKm = wet ? _sea[0] : float.NaN;
            // ocean mist over the future basins (below the level the whole inventory would reach)
            _matMistLevel = _sea[4];
            _matMist = AtmosphereOptics.Mist(climate, histNow.y, S.waterKm3);
            MistAmount = _matMist;
            _matSteamSea = AtmosphereOptics.SteamSea(climate, histNow.y, S.waterKm3);
            SteamSeaAmount = _matSteamSea;
            OceanAreaFraction = _sea[1];
            OceanVolumeKm3 = _sea[2];

            const MeshUpdateFlags f = MeshUpdateFlags.DontRecalculateBounds | MeshUpdateFlags.DontValidateIndices;
            _mesh.SetVertices(_verts, 0, _verts.Length, f);
            _mesh.SetNormals(_normals, 0, _normals.Length, f);
            _mesh.SetColors(_colors, 0, _colors.Length, f);
            _mesh.SetUVs(1, _emission, 0, _emission.Length, f);
            _mesh.SetUVs(2, _detail, 0, _detail.Length, f);
            if (v2 != null) SetElevationStreams(v2, n, f);
            _mesh.SetIndices(_tris, MeshTopology.Triangles, 0, false);
            _mesh.bounds = new Bounds(Vector3.zero, Vector3.one * (view.previewRadius * 2.2f));
            planet.hidePreviewRenderer = true;
            UpdateMaterial();
            planet.SetDisplayRenderer(_renderer);   // recorded in the planet's replay, hidden while it replays
            LastUpdateMs = (System.Diagnostics.Stopwatch.GetTimestamp() - t0) * 1000f / System.Diagnostics.Stopwatch.Frequency;
        }

        void EnsureView(int vCap, int tCap)
        {
            if (_go != null && _verts.IsCreated && _verts.Length == vCap + 1 && _tris.Length == tCap * 3) return;
            DestroyView();
            _verts = new NativeArray<float3>(vCap + 1, Allocator.Persistent);
            _normals = new NativeArray<float3>(vCap + 1, Allocator.Persistent);
            _colors = new NativeArray<Color32>(vCap + 1, Allocator.Persistent);
            _tris = new NativeArray<int>(tCap * 3, Allocator.Persistent);
            _colA = new NativeArray<float4>(vCap, Allocator.Persistent); _colB = new NativeArray<float4>(vCap, Allocator.Persistent);
            _surA = new NativeArray<float4>(vCap, Allocator.Persistent); _surB = new NativeArray<float4>(vCap, Allocator.Persistent);
            _minA = new NativeArray<float4>(vCap, Allocator.Persistent); _minB = new NativeArray<float4>(vCap, Allocator.Persistent);
            _weight = new NativeArray<float>(vCap, Allocator.Persistent);
            _scales = new NativeArray<float4>(2, Allocator.Persistent);
            _diag = new NativeArray<float4>(4, Allocator.Persistent);
            _tempK = new NativeArray<float>(vCap, Allocator.Persistent);
            _emission = new NativeArray<float4>(vCap + 1, Allocator.Persistent);
            _elev = new NativeArray<float>(vCap, Allocator.Persistent);
            _area = new NativeArray<float>(vCap, Allocator.Persistent);
            _waterDepth = new NativeArray<float>(vCap, Allocator.Persistent);
            _sea = new NativeArray<float>(7, Allocator.Persistent);
            _sorted = new NativeArray<float2>(vCap, Allocator.Persistent);
            _normalAcc = new NativeArray<float3>(vCap, Allocator.Persistent);
            _secondary = new NativeArray<float4>(vCap, Allocator.Persistent);
            _detail = new NativeArray<float4>(vCap + 1, Allocator.Persistent);

            _mesh = new Mesh { name = "Surface Natural View", indexFormat = IndexFormat.UInt32, hideFlags = HideFlags.HideAndDontSave };
            _mesh.MarkDynamic();
            _go = new GameObject("Surface Natural View") { hideFlags = HideFlags.HideAndDontSave, layer = gameObject.layer };
            _go.transform.SetParent(transform, false);
            _go.transform.localRotation = _planet != null ? _planet.DisplayRotation : Quaternion.identity;
            _go.AddComponent<MeshFilter>().sharedMesh = _mesh;
            _renderer = _go.AddComponent<MeshRenderer>();
            _renderer.shadowCastingMode = ShadowCastingMode.Off;
            _renderer.receiveShadows = false;
            _renderer.sharedMaterial = GetMaterial();
        }

        // ---------------------------------------------------------------- elevation function version 2 (final planets)
        NativeArray<float> _baseElev;
        [System.NonSerialized] Detail.ElevationInputs _v2Inputs;
        [System.NonSerialized] int _v2Built = -1;
        [System.NonSerialized] bool _matV2;

        /// <summary>The version 2 elevation inputs of the final planet shown (built from its geology and detail.bin,
        /// cached), or null when the planet is not final, its terrain is version 1, or it has no descriptors.</summary>
        public Detail.ElevationInputs ElevationInputs => ElevationInputsFor(-1);

        Detail.ElevationInputs ElevationInputsFor(int vertexCount)
        {
            var d = FinalDetail;
            if (d == null || Terrain.version < 2) return null;
            if (_v2Inputs == null || _v2Built != FinalDetailChanged)
            {
                _v2Inputs = Detail.ElevationInputs.Build(_planet.FinalSnapshot, d, Terrain.version);
                _v2Built = FinalDetailChanged;
            }
            return vertexCount < 0 || _v2Inputs.VertexCount == vertexCount ? _v2Inputs : null;
        }

        void SetElevationStreams(Detail.ElevationInputs v2, int n, UnityEngine.Rendering.MeshUpdateFlags f)
        {
            using (var a = new NativeArray<float4>(n + 1, Allocator.Temp))
            {
                void Put(int channel, float4[] src)
                {
                    var t = a;
                    for (int i = 0; i < n; i++) t[i] = src[i];
                    t[n] = float4.zero;
                    _mesh.SetUVs(channel, t, 0, n + 1, f);
                }
                Put(3, v2.fab0); Put(4, v2.fab1); Put(5, v2.ocean);
            }
            // feature segments and per-triangle candidate lists (the shader indexes them by SV_PrimitiveID)
            if (_evInputs != v2)
            {
                ReleaseFeatureBuffers();
                _evSegA = Buffer(v2.segA, 16); _evSegB = Buffer(v2.segB, 16);
                _evTriStart = Buffer(v2.triStart, 4); _evTriSeg = Buffer(v2.triSeg, 4);
                _evVertBase = Buffer(v2.vertBase, 16); _evBaseGrad = Buffer(v2.baseGrad, 16);
                _evStyle = v2.style != null ? Buffer(v2.style, 16) : null;
                bool ch = v2.chanList != null && v2.chanList.Length > 0;
                _evChanA = ch ? Buffer(v2.chanA, 16) : null; _evChanB = ch ? Buffer(v2.chanB, 16) : null;
                _evChanC = ch ? Buffer(v2.chanC, 16) : null; _evChanW = ch ? Buffer(v2.chanW, 8) : null;
                _evChanStart = ch ? Buffer(v2.chanStart, 4) : null; _evChanList = ch ? Buffer(v2.chanList, 4) : null;
                _evTri = Buffer(v2.tri, 4); _evTriNb = Buffer(v2.triNb, 4);
                _evInputs = v2;
            }
            // version 3 reads the rock colour per pixel at the warped position
            if (_nvColor == null || _nvColor.count != n + 1) { _nvColor?.Release(); _nvColor = new ComputeBuffer(n + 1, 4); }
            _nvColor.SetData(_colors, 0, 0, n + 1);
            // the surface cover reads the stored formation climate per pixel
            var fd = FinalDetail;
            if (fd != _nvClimateSrc)
            {
                _nvClimate?.Release(); _nvClimate = null; _nvClimateSrc = fd;
                if (fd != null && fd.climateTemperatureK != null && fd.climateTemperatureK.Length >= n)
                {
                    var c = new float4[n + 1];
                    var precip = SmoothedPrecipitation(fd.climatePrecipitationMmYr, v2, n);
                    for (int i = 0; i < n; i++)
                        c[i] = new float4(fd.climateTemperatureK[i],
                                          fd.climateWarmestMonthK != null ? fd.climateWarmestMonthK[i] : fd.climateTemperatureK[i],
                                          precip != null ? precip[i] : 0f,
                                          // land ice; on the ocean (stored sea surface) the share of the year under sea ice
                                          fd.climateSeaIceFraction != null && fd.climateSeaSurfaceK[i] > 0f ? fd.climateSeaIceFraction[i]
                                          : fd.climateIceFraction != null ? fd.climateIceFraction[i] : 0f);
                    _nvClimate = Buffer(c, 16);
                }
                // phase B: lakes, and dry basins below sea level, from the stored hydrology
                _nvWater?.Release(); _nvWater = null; _nvSalt?.Release(); _nvSalt = null;
                if (fd != null && fd.header.hasHydrology && fd.hydroDepression.Length == n)
                {
                    var hb = new float[n];
                    for (int i = 0; i < n; i++) hb[i] = v2.vertBase[i].w;
                    var codes = Detail.Hydrology.WaterCodes(fd, v2.tri, hb, fd.header.hydroSeaLevelKm);
                    var w = new float[n + 1];
                    System.Array.Copy(codes, w, n);
                    w[n] = Detail.Hydrology.LandCode;
                    _nvWater = Buffer(w, 4);
                    var salt = new float[n + 1];
                    // salt flats up to each terminal lake's high stand (one elevation evaluation per vertex, ~2–3 s)
                    var high = _planet != null && _planet.FinalSnapshot != null
                        ? Detail.Hydrology.HighStandKm(_planet.FinalSnapshot, fd, v2, Terrain) : null;
                    System.Array.Copy(Detail.Hydrology.SaltLevels(fd, hb, high), salt, n);
                    salt[n] = Detail.Hydrology.DryCode;
                    _nvSalt = Buffer(salt, 4);
                }
            }
        }

        /// <summary>View only: the precipitation smoothed over mesh neighbours (3 passes, log space), so the surface
        /// cover doesn't trace triangles and vertex fans where neighbouring vertices' rainfall jumps (e.g. beside
        /// lakes). The stored climate is unchanged.</summary>
        static float[] SmoothedPrecipitation(float[] precip, Detail.ElevationInputs v2, int n)
        {
            if (precip == null || precip.Length < n) return null;
            var cur = new float[n]; var next = new float[n]; var sum = new float[n]; var cnt = new float[n];
            for (int i = 0; i < n; i++) cur[i] = math.log(math.max(precip[i], 1f));
            var T = v2.tri;
            for (int pass = 0; pass < 3; pass++)
            {
                System.Array.Clear(sum, 0, n); System.Array.Clear(cnt, 0, n);
                for (int t = 0; t + 2 < T.Length; t += 3)
                    for (int k = 0; k < 3; k++)
                    {
                        int a = T[t + k], b = T[t + (k + 1) % 3];
                        if (a < 0 || b < 0 || a >= n || b >= n) continue;
                        sum[a] += cur[b]; cnt[a]++; sum[b] += cur[a]; cnt[b]++;
                    }
                for (int i = 0; i < n; i++) next[i] = cnt[i] > 0 ? 0.5f * cur[i] + 0.5f * sum[i] / cnt[i] : cur[i];
                (cur, next) = (next, cur);
            }
            for (int i = 0; i < n; i++) cur[i] = math.exp(cur[i]);
            return cur;
        }

        ComputeBuffer _evSegA, _evSegB, _evTriStart, _evTriSeg, _evDummy4, _evDummy16;
        ComputeBuffer _evChanA, _evChanB, _evChanC, _evChanW, _evChanStart, _evChanList, _evDummy8, _evZeros;
        ComputeBuffer _evVertBase, _evBaseGrad, _evStyle, _evTri, _evTriNb, _nvColor, _nvClimate, _nvWater, _nvSalt;
        [System.NonSerialized] Detail.TerrainDescriptors _nvClimateSrc;
        [System.NonSerialized] Detail.ElevationInputs _evInputs;

        static ComputeBuffer Buffer<T>(T[] data, int stride) where T : struct
        {
            var b = new ComputeBuffer(math.max(data.Length, 1), stride);
            if (data.Length > 0) b.SetData(data);
            return b;
        }

        void ReleaseFeatureBuffers()
        {
            _evSegA?.Release(); _evSegB?.Release(); _evTriStart?.Release(); _evTriSeg?.Release();
            _evChanA?.Release(); _evChanB?.Release(); _evChanC?.Release(); _evChanW?.Release(); _evChanStart?.Release(); _evChanList?.Release();
            _evChanA = _evChanB = _evChanC = _evChanW = _evChanStart = _evChanList = null;
            _evVertBase?.Release(); _evBaseGrad?.Release(); _evStyle?.Release(); _evTri?.Release(); _evTriNb?.Release(); _nvColor?.Release();
            _evSegA = _evSegB = _evTriStart = _evTriSeg = null; _evInputs = null;
            _evVertBase = _evBaseGrad = _evStyle = _evTri = _evTriNb = _nvColor = null;
            _nvClimate?.Release(); _nvClimate = null; _nvClimateSrc = null;
            _nvWater?.Release(); _nvWater = null; _nvSalt?.Release(); _nvSalt = null;
            SafeDestroy(_reliefTex); _reliefTex = null; _reliefSrc = null;
        }

        void BindFeatureBuffers(Material mat)
        {
            // version 1 binds 1-element placeholders: the shader declares the buffers either way
            _evDummy4 ??= new ComputeBuffer(2, 4); _evDummy16 ??= new ComputeBuffer(1, 16);
            bool on = _matV2 && _evSegA != null;
            mat.SetBuffer(EvSegAId, on ? _evSegA : _evDummy16);
            mat.SetBuffer(EvSegBId, on ? _evSegB : _evDummy16);
            mat.SetBuffer(EvTriStartId, on ? _evTriStart : _evDummy4);
            mat.SetBuffer(EvTriSegId, on ? _evTriSeg : _evDummy4);
            // the triangle buffers serve version 3's smooth base and, on any final planet, the surface cover
            bool tris = on && _evVertBase != null;
            mat.SetBuffer(EvVertBaseId, tris ? _evVertBase : _evDummy16);
            mat.SetBuffer(EvBaseGradId, tris ? _evBaseGrad : _evDummy16);
            mat.SetBuffer(EvStyleId, tris && _evStyle != null ? _evStyle : _evDummy16);
            // valleys: without pieces every triangle's list is empty (a zero-filled start buffer, sized by triangle count)
            bool ch = tris && _evChanList != null;
            int ntri = _evTri != null ? _evTri.count / 3 : 1;
            if (!ch && (_evZeros == null || _evZeros.count != ntri + 1)) { _evZeros?.Release(); _evZeros = new ComputeBuffer(ntri + 1, 4); _evZeros.SetData(new int[ntri + 1]); }
            _evDummy8 ??= new ComputeBuffer(1, 8);
            mat.SetBuffer(EvChanAId, ch ? _evChanA : _evDummy16); mat.SetBuffer(EvChanBId, ch ? _evChanB : _evDummy16);
            mat.SetBuffer(EvChanCId, ch ? _evChanC : _evDummy16); mat.SetBuffer(EvChanWId, ch ? _evChanW : _evDummy8);
            mat.SetBuffer(EvChanStartId, ch ? _evChanStart : _evZeros); mat.SetBuffer(EvChanListId, ch ? _evChanList : _evDummy4);
            mat.SetBuffer(EvTriId, tris ? _evTri : _evDummy4);
            mat.SetBuffer(EvTriNbId, tris ? _evTriNb : _evDummy4);
            mat.SetBuffer(NvColorId, tris && _nvColor != null ? _nvColor : _evDummy4);
            mat.SetBuffer(NvClimateId, on && _nvClimate != null ? _nvClimate : _evDummy16);
            mat.SetBuffer(NvWaterId, on && _nvWater != null ? _nvWater : _evDummy4);
            mat.SetBuffer(NvSaltId, on && _nvSalt != null ? _nvSalt : _evDummy4);
            // a measured planet (EARTH_BASELINE.md): the view draws the relief raster itself
            var mr = on ? _evInputs?.measured : null;
            if (mr != _reliefSrc)
            {
                SafeDestroy(_reliefTex); _reliefTex = null; _reliefSrc = mr;
                if (mr != null) _reliefTex = ReliefTexture(mr);
            }
            mat.SetTexture(ReliefTexId, _reliefTex != null ? _reliefTex : Texture2D.blackTexture);
            mat.SetFloat(MeasuredId, _reliefTex != null ? 1f : 0f);
            mat.SetFloat(SubGridId, _reliefTex != null && mr.Generated ? 1f : 0f);
        }

        [System.NonSerialized] Texture2D _reliefTex;
        [System.NonSerialized] MeasuredRelief _reliefSrc;

        /// <summary>The measured relief as a half-float texture, km: row 0 the southernmost (v = latitude / π + ½),
        /// u = longitude / 2π + ½, bilinear, wrapping in longitude.</summary>
        public static Texture2D ReliefTexture(MeasuredRelief r)
        {
            // R: height, km; G: version 7's sub-grid noise amplitude, km (MeasuredRelief.DetailAmplitudeKm)
            var amp = r.DetailAmplitudeKm();
            var px = new ushort[r.rows * r.cols * 2];
            for (int y = 0; y < r.rows; y++)
            {
                int src = (r.rows - 1 - y) * r.cols, dst = y * r.cols;
                for (int x = 0; x < r.cols; x++)
                {
                    px[2 * (dst + x)] = Mathf.FloatToHalf(0.001f * r.metres[src + x]);
                    px[2 * (dst + x) + 1] = Mathf.FloatToHalf(amp[src + x]);
                }
            }
            var t = new Texture2D(r.cols, r.rows, TextureFormat.RGHalf, false, true)
            {
                name = "Measured relief", hideFlags = HideFlags.DontSave,
                filterMode = FilterMode.Bilinear, wrapModeU = TextureWrapMode.Repeat, wrapModeV = TextureWrapMode.Clamp,
            };
            t.SetPixelData(px, 0);
            t.Apply(false, true);
            return t;
        }

        void DestroyView()
        {
            SafeDestroy(_go); _go = null; _renderer = null;
            SafeDestroy(_mesh); _mesh = null;
            if (_verts.IsCreated) _verts.Dispose();
            if (_normals.IsCreated) _normals.Dispose();
            if (_colors.IsCreated) _colors.Dispose();
            if (_tris.IsCreated) _tris.Dispose();
            if (_colA.IsCreated) _colA.Dispose(); if (_colB.IsCreated) _colB.Dispose();
            if (_surA.IsCreated) _surA.Dispose(); if (_surB.IsCreated) _surB.Dispose();
            if (_minA.IsCreated) _minA.Dispose(); if (_minB.IsCreated) _minB.Dispose();
            if (_weight.IsCreated) _weight.Dispose();
            if (_scales.IsCreated) _scales.Dispose(); if (_diag.IsCreated) _diag.Dispose();
            if (_tempK.IsCreated) _tempK.Dispose(); if (_emission.IsCreated) _emission.Dispose();
            if (_elev.IsCreated) _elev.Dispose(); if (_area.IsCreated) _area.Dispose();
            if (_waterDepth.IsCreated) _waterDepth.Dispose(); if (_sea.IsCreated) _sea.Dispose();
            if (_sorted.IsCreated) _sorted.Dispose(); if (_normalAcc.IsCreated) _normalAcc.Dispose();
            if (_secondary.IsCreated) _secondary.Dispose();
            if (_detail.IsCreated) _detail.Dispose();
            if (_baseElev.IsCreated) _baseElev.Dispose();
            ReleaseFeatureBuffers();
            _evDummy4?.Release(); _evDummy16?.Release(); _evDummy4 = _evDummy16 = null;
            _evDummy8?.Release(); _evZeros?.Release(); _evDummy8 = _evZeros = null;
        }

        Material GetMaterial()
        {
            if (naturalMaterial != null) return naturalMaterial;
            if (_autoMaterial == null)
            {
                var sh = Shader.Find("PlanetGen/SurfaceNatural");
                _autoMaterial = new Material(sh != null ? sh : Shader.Find("Hidden/InternalErrorShader")) { hideFlags = HideFlags.HideAndDontSave };
            }
            return _autoMaterial;
        }

        void UpdateMaterial()
        {
            var mat = GetMaterial();
            if (_renderer != null && _renderer.sharedMaterial != mat) _renderer.sharedMaterial = mat;
            mat.SetVector(SunDirId, SunDirection);
            mat.SetFloat(AmbientId, ambient);
            mat.SetFloat(ExposureId, viewMode == SurfaceViewMode.Natural ? emissionExposure : 0f);
            mat.SetFloat(GlintId, waterGlint);

            bool natural = viewMode == SurfaceViewMode.Natural;
            mat.SetFloat(SeaLevelId, _matSeaLevel);
            mat.SetFloat(ShowWaterId, natural && showWater && _matSeaLevel > -1e5f ? waterOpacity : 0f);
            mat.SetFloat(FrozenId, _matFrozen ? 1f : 0f);
            mat.SetFloat(ShowIceId, showIce ? 1f : 0f);
            mat.SetVector(WaterDeepId, new Vector4(_matDeep.x, _matDeep.y, _matDeep.z, 0f));
            float3 sky = SurfaceWater.SkyFresnel * _matSky;
            mat.SetVector(SkyReflId, new Vector4(sky.x, sky.y, sky.z, 0f));
            mat.SetVector(SeaIceId, new Vector4(SurfaceWater.SeaIce.x, SurfaceWater.SeaIce.y, SurfaceWater.SeaIce.z, 0f));
            var k = SurfaceWater.AbsorptionPerM;
            mat.SetVector(AbsorbId, new Vector4(k.x, k.y, k.z, 0f));
            var terrain = Terrain;
            mat.SetFloat(DetailFreqId, (float)ElevationFunction.Frequency(_matPhysRadiusKm, terrain.detailWavelengthKm));
            mat.SetFloat(DetailOctavesId, detailOctaves);
            mat.SetFloat(DetailReliefId, terrain.detailReliefKm);
            mat.SetFloat(ElevVersionId, _matV2 ? math.max(Terrain.version, 2) : 1f);
            mat.SetFloat(EvRadiusId, _matPhysRadiusKm);
            BindFeatureBuffers(mat);
            mat.SetFloat(DetailAlbedoId, natural ? detailAlbedo : 0f);
            // km of elevation → world units of the exaggerated relief (same scaling as SurfaceNormalsJob)
            mat.SetFloat(BumpScaleId, _matPreviewRadius * (_matV2 ? detailExaggeration : reliefExaggeration) / Mathf.Max(_matPhysRadiusKm, 1e-3f));
            mat.SetFloat(BaseSlopeScaleId, reliefExaggeration / Mathf.Max(_matPhysRadiusKm, 1e-3f));
            mat.SetFloat(ReliefNoonId, natural ? reliefAtNoon : 1f);
            mat.SetFloat(CoverId, natural && _nvClimate != null && _matV2 ? surfaceCover : 0f);
            // contract 0.7.0: the climate's own sea ice is in the buffer's ice channel on ocean vertices
            mat.SetFloat(SeaIceStoredId, FinalDetail != null && FinalDetail.header.hasSeaSurface ? 1f : 0f);
            // hydrology phase B: per-triangle water level (lakes; no sea in dry basins below sea level)
            mat.SetFloat(LakesId, _nvWater != null && _matV2 && _evTri != null ? 1f : 0f);
            mat.SetFloat(ShelfTintId, natural ? shelfWaterTint : 0f);
            mat.SetFloat(CrackFreqId, _matPhysRadiusKm / Mathf.Max(magmaCrackCellKm, 1f));
            mat.SetFloat(MagmaDetailId, magmaDetail);
            mat.SetFloat(SeamId, natural && crackPersistence > 0f ? 1f : 0f);
            mat.SetFloat(MistId, natural && showAtmosphere ? _matMist * oceanMist : 0f);
            mat.SetFloat(SteamSeaId, natural && showAtmosphere ? _matSteamSea * steamSea : 0f);
            mat.SetFloat(MistLevelId, _matMistLevel);
            mat.SetFloat(MistFreqId, _matPhysRadiusKm / Mathf.Max(mistPatchKm, 1f));
            // slow drift with the weather clock: one patch size per ~10 weather days
            mat.SetFloat(MistPhaseId, (float)(WeatherHours / 240.0 % 1000.0));
        }

        // ---------------------------------------------------------------- atmosphere shell (ATMOSPHERE_VIEW.md)
        GameObject _atmoGO; Mesh _atmoMesh; Material _atmoMaterial;
        /// <summary>Optical depths drawn now (climate at the displayed time).</summary>
        public AtmosphereOptics.Look AtmosphereLook { get; private set; }
        /// <summary>Ocean mist amount of the last redraw (0..1, before the view strength).</summary>
        public float MistAmount { get; private set; }
        /// <summary>Steam blanket over the future basins at the last redraw (0..1, before the steamSea setting).</summary>
        public float SteamSeaAmount { get; private set; }

        bool WantAtmosphere(PlanetTectonicsMesh planet)
            => showAtmosphere && isActiveAndEnabled && planet != null && planet.HasSurfaceData && planet.showPreviewMesh;

        void UpdateAtmosphere()
        {
            if (!WantAtmosphere(_planet)) { DestroyAtmosphere(); return; }
            if (_atmoGO == null)
            {
                var sh = Shader.Find("PlanetGen/AtmosphereShell");
                if (sh == null) return;
                _atmoMaterial = new Material(sh) { name = "Atmosphere Shell (auto)", hideFlags = HideFlags.HideAndDontSave };
                _atmoMesh = BuildSphere(96, 48);
                _atmoGO = new GameObject("Atmosphere Shell") { hideFlags = HideFlags.HideAndDontSave, layer = gameObject.layer };
                _atmoGO.transform.SetParent(transform, false);
                _atmoGO.AddComponent<MeshFilter>().sharedMesh = _atmoMesh;
                var r = _atmoGO.AddComponent<MeshRenderer>();
                r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = false;
                r.sharedMaterial = _atmoMaterial;
            }
            float t = _planet.DisplayTimeMyr;
            var St = ClimateAt(t, out var a, out _);
            var c = SimpleClimate.StateAt(St, a.y);
            var look = AtmosphereOptics.Compute(St.atmA, St.atmB, St.dryPressureBar, c.vapourBar, St.gravity);
            AtmosphereLook = look;
            float hs = PlanetBulk.ScaleHeightKm(c.tempK, PlanetBulk.MolarMassKgMol(St.atmA, St.atmB, St.dryPressureBar, c.vapourBar), St.gravity);
            float rKm = Mathf.Max(RadiusKm, 1f);
            float frac = Mathf.Clamp(4f * hs / rKm * atmosphereHeightExaggeration, 0.003f, 0.06f);
            float rp = _planet.previewRadius;
            _atmoGO.transform.localScale = Vector3.one * (rp * (1f + frac));
            float s = transform.lossyScale.x;
            _atmoMaterial.SetVector(AtmoCenterId, transform.position);
            _atmoMaterial.SetVector(AtmoRadiiId, new Vector4(rp * s, rp * (1f + frac) * s, 0f, 0f));
            _atmoMaterial.SetVector(AtmoRayleighId, new Vector4(look.rayleighTau.x, look.rayleighTau.y, look.rayleighTau.z, 0f));
            _atmoMaterial.SetFloat(AtmoHazeId, look.hazeTau);
            _atmoMaterial.SetVector(AtmoHazeColourId, new Vector4(look.hazeColour.x, look.hazeColour.y, look.hazeColour.z, 0f));
            _atmoMaterial.SetFloat(AtmoStrengthId, atmosphereStrength);
            _atmoMaterial.SetVector(SunDirId, SunDirection);
        }

        void DestroyAtmosphere()
        {
            if (_atmoGO != null) SafeDestroy(_atmoGO);
            if (_atmoMesh != null) SafeDestroy(_atmoMesh);
            if (_atmoMaterial != null) SafeDestroy(_atmoMaterial);
            _atmoGO = null; _atmoMesh = null; _atmoMaterial = null;
        }

        static Mesh BuildSphere(int lonSegs, int latSegs)
        {
            var v = new Vector3[(lonSegs + 1) * (latSegs + 1)];
            for (int j = 0; j <= latSegs; j++)
            {
                float lat = -0.5f * Mathf.PI + Mathf.PI * j / latSegs;
                for (int i = 0; i <= lonSegs; i++)
                {
                    float lon = 2f * Mathf.PI * i / lonSegs;
                    v[j * (lonSegs + 1) + i] = new Vector3(Mathf.Cos(lat) * Mathf.Cos(lon), Mathf.Sin(lat), Mathf.Cos(lat) * Mathf.Sin(lon));
                }
            }
            var tris = new int[lonSegs * latSegs * 6];
            int n = 0;
            for (int j = 0; j < latSegs; j++)
                for (int i = 0; i < lonSegs; i++)
                {
                    int a = j * (lonSegs + 1) + i, b = a + 1, c = a + lonSegs + 1, d = c + 1;
                    tris[n++] = a; tris[n++] = c; tris[n++] = b;
                    tris[n++] = b; tris[n++] = c; tris[n++] = d;
                }
            var m = new Mesh { name = "Atmosphere Shell", hideFlags = HideFlags.HideAndDontSave, vertices = v, triangles = tris };
            m.bounds = new Bounds(Vector3.zero, Vector3.one * 2.2f);
            return m;
        }

        static readonly int MistId = Shader.PropertyToID("_Mist"), SteamSeaId = Shader.PropertyToID("_SteamSea"), MistLevelId = Shader.PropertyToID("_MistLevel"),
                            MistFreqId = Shader.PropertyToID("_MistFreq"), MistPhaseId = Shader.PropertyToID("_MistPhase"),
                            AtmoCenterId = Shader.PropertyToID("_Center"), AtmoRadiiId = Shader.PropertyToID("_Radii"),
                            AtmoRayleighId = Shader.PropertyToID("_RayleighTau"), AtmoHazeId = Shader.PropertyToID("_HazeTau"),
                            AtmoHazeColourId = Shader.PropertyToID("_HazeColour"), AtmoStrengthId = Shader.PropertyToID("_Strength");

        Light ResolveSun()
        {
            if (sun != null) return sun;
            if (RenderSettings.sun != null) return RenderSettings.sun;
            foreach (var l in FindObjectsByType<Light>())
                if (l.type == LightType.Directional && l.isActiveAndEnabled) return l;
            return null;
        }

        static void SafeDestroy(Object o)
        {
            if (o == null) return;
            if (Application.isPlaying) Destroy(o); else DestroyImmediate(o);
        }
    }
}
