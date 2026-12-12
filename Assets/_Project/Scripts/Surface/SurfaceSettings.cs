using System;
using Unity.Mathematics;
using UnityEngine;

namespace PlanetGen.Surface
{
    /// <summary>
    /// Bulk composition of the crust as relative amounts of the primary mineral groups (Docs/Surface/
    /// SURFACE_COMPOSITION.md §4.1). The values are weights: they are normalised to fractions at use, so they need not
    /// sum to 100 while editing. Secondary minerals (clays, carbonates, iron oxides, evaporites) are not set here; they
    /// emerge from the environment. Defaults are close to Earth's average crust, scaled to 100.
    /// </summary>
    [Serializable]
    public struct CrustComposition
    {
        [Tooltip("Ca–Na feldspar. Grey/white; dominant in basalt and andesite.")] [Min(0f)] public float plagioclase;
        [Tooltip("K feldspar. Pink-salmon granites.")] [Min(0f)] public float alkaliFeldspar;
        [Tooltip("Pale and bright; sandstone, chert.")] [Min(0f)] public float quartz;
        [Tooltip("Pyroxene and amphibole. Dark green-black; basalt, gabbro.")] [Min(0f)] public float pyroxeneAmphibole;
        [Tooltip("Olive green; ultramafic rock, komatiite (common on a young, hot planet).")] [Min(0f)] public float olivine;
        [Tooltip("Micas. Sparkle and dark flecks; schist.")] [Min(0f)] public float micas;
        [Tooltip("Fe–Ti oxides (magnetite, ilmenite): the iron budget. Black when fresh, the source of reds and ochres when oxidised.")] [Min(0f)] public float ironTitaniumOxides;
        [Tooltip("Sulfides and minor ores. Gossans (rusty-yellow caps); future resource hooks.")] [Min(0f)] public float sulfides;

        public static CrustComposition EarthLike => new CrustComposition
        {
            plagioclase = 43f, alkaliFeldspar = 13f, quartz = 13f, pyroxeneAmphibole = 18f,
            olivine = 3f, micas = 6f, ironTitaniumOxides = 3.5f, sulfides = 0.5f
        };

        public float Total => plagioclase + alkaliFeldspar + quartz + pyroxeneAmphibole + olivine + micas + ironTitaniumOxides + sulfides;

        /// <summary>Normalised fractions: a = (plagioclase, alkali feldspar, quartz, pyroxene+amphibole),
        /// b = (olivine, micas, Fe–Ti oxides, sulfides). Falls back to Earth-like when everything is zero.</summary>
        public void Fractions(out float4 a, out float4 b)
        {
            var c = Total > 1e-6f ? this : EarthLike;
            float inv = 1f / c.Total;
            a = new float4(c.plagioclase, c.alkaliFeldspar, c.quartz, c.pyroxeneAmphibole) * inv;
            b = new float4(c.olivine, c.micas, c.ironTitaniumOxides, c.sulfides) * inv;
        }
    }


    /// <summary>Starting points for the (dry) atmosphere. Choosing one fills composition and surface pressure; editing
    /// any of those afterwards turns the choice into Custom. Water vapour is not part of a preset: it follows from the
    /// water inventory and the temperature, so every planet starts as a steam world while its surface is hot.
    /// Explicit values keep serialised scenes stable (1 was a removed "Steam" preset).</summary>
    public enum AtmospherePreset
    {
        Custom = 0,
        /// <summary>CO₂-rich, no free oxygen, a little methane (Archean-like).</summary>
        EarlyEarth = 2,
        ModernEarth = 3,
        /// <summary>Thick CO₂ (92 bar), runaway greenhouse.</summary>
        VenusLike = 4,
        /// <summary>Thin CO₂ (6 mbar), almost no greenhouse.</summary>
        MarsLike = 5
    }

    /// <summary>Composition of the dry (non-condensing) atmosphere as relative amounts, normalised to mole fractions at
    /// use. Water vapour is derived (<see cref="SimpleClimate.VapourBar"/>), not set here.</summary>
    [Serializable]
    public struct AtmosphereComposition
    {
        [Min(0f)] public float nitrogen;
        [Tooltip("Drives carbonate weathering (limestone needs CO₂ and liquid water) and the greenhouse effect.")] [Min(0f)] public float carbonDioxide;
        [Tooltip("Unused: water vapour follows from the water inventory and the temperature.")]
        [HideInInspector, Min(0f)] public float waterVapour;
        [Tooltip("Free oxygen drives oxidation: iron-bearing rock turns red and ochre, and dissolved iron leaves the oceans.")] [Min(0f)] public float oxygen;
        [Tooltip("Strong greenhouse gas. Hazes (which cool) are not modelled yet.")] [Min(0f)] public float methane;
        [Tooltip("Sulfur dioxide: sulfate and acid alteration (volcanic worlds), acidic yellow-green water.")] [Min(0f)] public float sulfurDioxide;

        public static AtmosphereComposition EarlyEarth => new AtmosphereComposition
        { nitrogen = 98.98f, carbonDioxide = 1f, oxygen = 0f, methane = 0.01f, sulfurDioxide = 0.01f };

        /// <summary>Preset composition and dry surface pressure (bar). Argon is folded into nitrogen.</summary>
        public static bool TryPreset(AtmospherePreset p, out AtmosphereComposition c, out float pressureBar)
        {
            switch (p)
            {
                case AtmospherePreset.EarlyEarth:
                    c = EarlyEarth; pressureBar = 1f; return true;
                case AtmospherePreset.ModernEarth:
                    c = new AtmosphereComposition { nitrogen = 79.01f, oxygen = 20.95f, carbonDioxide = 0.04f, methane = 0.00018f };
                    pressureBar = 1f; return true;
                case AtmospherePreset.VenusLike:
                    c = new AtmosphereComposition { nitrogen = 3.5f, carbonDioxide = 96.5f, sulfurDioxide = 0.015f };
                    pressureBar = 92f; return true;
                case AtmospherePreset.MarsLike:
                    c = new AtmosphereComposition { nitrogen = 4.8f, carbonDioxide = 95f, oxygen = 0.17f };
                    pressureBar = 0.006f; return true;
                default:
                    c = default; pressureBar = 0f; return false;
            }
        }

        public bool Approximately(in AtmosphereComposition o)
        {
            bool E(float x, float y) => math.abs(x - y) <= 1e-4f * math.max(1f, math.max(math.abs(x), math.abs(y)));
            return E(nitrogen, o.nitrogen) && E(carbonDioxide, o.carbonDioxide)
                && E(oxygen, o.oxygen) && E(methane, o.methane) && E(sulfurDioxide, o.sulfurDioxide);
        }

        public float Total => nitrogen + carbonDioxide + oxygen + methane + sulfurDioxide;

        /// <summary>Dry mole fractions: a = (N₂, CO₂, 0, O₂), b = (CH₄, SO₂). The third slot (formerly H₂O) is always 0.</summary>
        public void Fractions(out float4 a, out float2 b)
        {
            var c = Total > 1e-6f ? this : EarlyEarth;
            float inv = 1f / c.Total;
            a = new float4(c.nitrogen, c.carbonDioxide, 0f, c.oxygen) * inv;
            b = new float2(c.methane, c.sulfurDioxide) * inv;
        }
    }

    /// <summary>
    /// The environment settings in internal units, blittable for Burst. Built by <see cref="PlanetEnvironment"/>.
    /// Units: temperatures K, water km³ (liquid equivalent), pressure bar, time Myr, radius km.
    /// </summary>
    public struct SurfaceParams
    {
        public const float EarthOceanKm3 = 1.335e9f;   // one "Earth ocean" of liquid water
        public const float CelsiusToKelvin = 273.15f;

        public float waterKm3, dryPressureBar;
        public float starFlux, albedo;
        public float initialTempK, equilibriumTempK, coolingTauMyr;
        /// <summary>Cooling-time multiplier of the future ocean basins relative to the highlands.</summary>
        public float basinCoolingFactor;
        public float radiusKm;
        /// <summary>Surface gravity, m/s²: the setting clamped to the plausible range (PlanetBulk).</summary>
        public float gravity;
        public float4 crustA, crustB;     // CrustComposition.Fractions
        public float4 atmA; public float2 atmB;   // AtmosphereComposition.Fractions (dry)
        // Temperatures over time come from ClimateHistoryJob (CO₂ drawdown makes the equilibrium time-dependent).
    }

    /// <summary>Global atmosphere and water state at one moment.</summary>
    public struct ClimateState
    {
        public float tempK;          // global surface temperature
        public float vapourBar;      // water vapour partial pressure
        public float pressureBar;    // total surface pressure (dry + vapour)
        public float depth;          // greenhouse optical depth
        public float liquidFrac;     // share of the water inventory at the surface as liquid or ice (not vapour)
        public bool frozen;          // surface water is ice (global temperature below 0 °C)
        public bool runaway;         // absorbed stellar flux above the runaway-greenhouse limit: no water can condense
    }

    /// <summary>
    /// Zero-dimensional climate stand-in (Docs/Surface/SURFACE_COMPOSITION.md §5.1, Experimental). Replaced by the
    /// climate system later; until then it ties temperature, steam and oceans to the star, the atmosphere and the
    /// water inventory, so changing them has a visible cause and effect.
    ///   T_eff = (S · 1361 W/m² · (1 − A) / 4σ)^¼                         radiative equilibrium (S: star flux, Earth = 1)
    ///   T_surf = T_eff · (1 + ¾ τ)^¼                                       grey-atmosphere greenhouse
    ///   τ = 3.44 p_CO₂^0.335 P^0.495 + 0.55 (p_H₂O P / 0.0102)^0.3 + 18.6 (p_CH₄ P)^½   (bar; P total pressure)
    ///   p_H₂O = min(all water as vapour, RH · p_sat(T)); RH 0.6 when cool, 1 above 100 °C; all vapour above 374 °C
    /// The optical-depth fit is a gameplay calibration, not radiative transfer: it reproduces Earth (288 K), Venus
    /// (≈737 K with its albedo 0.77 and flux 1.91) and Mars (≈210 K) within a few kelvin. The water term is weaker
    /// than linear and, below the runaway limit (~282 W/m² absorbed, Simpson–Nakajima), capped at τ = 1.5, so a
    /// temperate planet is stable; a planet absorbing more than the limit cannot keep liquid water at all. Not modelled: clouds, hazes, aerosols, ice-albedo feedback,
    /// the steam blanket slowing the early cooling, CO₂ drawdown (weathering step).
    /// </summary>
    public static class SimpleClimate
    {
        public const float SolarConstantWm2 = 1361f, StefanBoltzmann = 5.670e-8f;
        public const float RunawayLimitWm2 = 282f;
        public const float CriticalK = 647.1f, CriticalBar = 220.64f, FreezeK = 273.15f;
        const float EarthRadiusKm = 6371f, EarthG = 9.81f;

        public static float AbsorbedFlux(float starFlux, float albedo)
            => math.max(starFlux, 0f) * SolarConstantWm2 * (1f - math.saturate(albedo)) * 0.25f;

        public static float EffectiveTempK(float starFlux, float albedo)
            => math.pow(AbsorbedFlux(starFlux, albedo) / StefanBoltzmann, 0.25f);

        /// <summary>Greenhouse optical depth. atmA/atmB: dry mole fractions; dryBar: dry pressure; vapourBar: water vapour.</summary>
        /// <param name="capWater">Below the runaway limit the water-vapour term saturates (moist atmospheres cannot
        /// radiate less than ~282 W/m², so they cannot hold a steam climate): capped at <see cref="MaxWaterDepth"/>.</param>
        public static float GreenhouseDepth(float4 atmA, float2 atmB, float dryBar, float vapourBar, bool capWater)
        {
            float D = math.max(dryBar, 0f), w = math.max(vapourBar, 0f), P = D + w;
            float pCO2 = atmA.y * D, pCH4 = atmB.x * D;
            float water = 0.55f * math.pow(w * P / 0.0102f, 0.3f);
            if (capWater) water = math.min(water, MaxWaterDepth);
            return 3.44f * math.pow(pCO2, 0.335f) * math.pow(P, 0.495f)
                 + water
                 + 18.6f * math.sqrt(pCH4 * P);
        }

        /// <summary>Cap of the water-vapour optical depth below the runaway limit (Earth today: 0.55).</summary>
        public const float MaxWaterDepth = 1.5f;

        /// <summary>Greenhouse warming factor T_surf / T_eff.</summary>
        public static float GreenhouseFactor(float depth) => math.pow(1f + 0.75f * math.max(depth, 0f), 0.25f);

        /// <summary>Saturation vapour pressure of water, bar. Magnus formula up to 100 °C (±0.5% below 50 °C), then
        /// Clausius–Clapeyron anchored at 100 °C and at the critical point (374 °C, 220.6 bar).</summary>
        public static float SaturationBar(float tempK)
        {
            const float T100 = 373.15f;
            float tc = math.min(tempK, T100) - FreezeK;
            float magnus = 6.1094e-3f * math.exp(17.625f * tc / (tc + 243.04f));
            if (tempK <= T100) return magnus;
            const float pM100 = 1.0414f;              // Magnus at 100 °C
            const float B = 4721f;                    // ln(220.64 / 1.0414) / (1/373.15 − 1/647.1)
            return pM100 * math.exp(B * (1f / T100 - 1f / math.min(tempK, CriticalK)));
        }

        /// <summary>Vapour pressure (bar) of the whole water inventory at the surface: weight of the column under the
        /// planet's surface gravity (m/s²).</summary>
        public static float AllVapourBar(float waterKm3, float radiusKm, float g)
        {
            float areaM2 = 4f * math.PI * radiusKm * radiusKm * 1e6f;
            return waterKm3 * 1e12f * g / areaM2 * 1e-5f;    // km³ → kg (1e9 m³ × 1000 kg/m³), Pa → bar
        }

        /// <summary>Water vapour partial pressure at temperature T, given the all-vapour pressure.</summary>
        public static float VapourBar(float tempK, float allVapourBar, bool runaway)
        {
            if (runaway || tempK >= CriticalK) return allVapourBar;
            float rh = math.lerp(0.6f, 1f, math.saturate((tempK - 300f) / 73.15f));
            return math.min(allVapourBar, rh * SaturationBar(tempK));
        }

        /// <summary>Climate state at temperature T (global), for the given settings.</summary>
        public static ClimateState StateAt(in SurfaceParams S, float tempK)
        {
            float all = AllVapourBar(S.waterKm3, S.radiusKm, S.gravity);
            bool runaway = AbsorbedFlux(S.starFlux, S.albedo) >= RunawayLimitWm2;
            float w = VapourBar(tempK, all, runaway);
            return new ClimateState
            {
                tempK = tempK, vapourBar = w, pressureBar = S.dryPressureBar + w,
                depth = GreenhouseDepth(S.atmA, S.atmB, S.dryPressureBar, w, !runaway),
                liquidFrac = all > 0f ? math.saturate(1f - w / all) : 0f,
                frozen = tempK < FreezeK, runaway = runaway
            };
        }

        /// <summary>Equilibrium surface temperature (K) with water-vapour feedback: the lowest self-consistent
        /// temperature, iterating up from the dry greenhouse (monotone, so it converges to the cool branch when one
        /// exists, and to the steam branch otherwise). Under runaway all water is vapour.</summary>
        public static float EquilibriumK(in SurfaceParams S, out ClimateState state)
        {
            float te = EffectiveTempK(S.starFlux, S.albedo);
            float T = te * GreenhouseFactor(GreenhouseDepth(S.atmA, S.atmB, S.dryPressureBar, 0f, true));
            for (int k = 0; k < 64; k++)
            {
                var st = StateAt(S, T);
                float Tn = te * GreenhouseFactor(st.depth);
                if (math.abs(Tn - T) < 1e-3f) { T = Tn; break; }
                T = Tn;
            }
            state = StateAt(S, T);
            return T;
        }

        /// <summary>Greenhouse factor at equilibrium of the default planet (Early Earth preset, 1 Earth ocean, Earth
        /// radius, star 1, albedo 0.3): the reference at which the cooling-timescale setting applies unchanged.</summary>
        public static float ReferenceFactor
        {
            get
            {
                var S = new SurfaceParams { waterKm3 = SurfaceParams.EarthOceanKm3, dryPressureBar = 1f, starFlux = 1f,
                                            albedo = 0.3f, radiusKm = EarthRadiusKm, gravity = EarthG };
                AtmosphereComposition.EarlyEarth.Fractions(out S.atmA, out S.atmB);
                EquilibriumK(S, out var st);
                return GreenhouseFactor(st.depth);
            }
        }
    }
    /// <summary>How the planet turns relative to its orbit. Stored in environment.json: append, never renumber.</summary>
    public enum SpinMode { Free = 0, TidallyLocked = 1, Resonance3To2 = 2 }

    /// <summary>
    /// The physical environment settings of a saved world (environment.json), owned by the Surface system. View-only
    /// settings (exposure, exaggeration, mist strength and so on) are not part of it. Units as on
    /// <see cref="PlanetEnvironment"/>.
    /// </summary>
    [Serializable]
    public struct EnvironmentSettings
    {
        /// <summary>2 (2026-12-11): orbit and spin settings; tilt 0 … 90 with a separate backwards-spin flag.</summary>
        public const int CurrentVersion = 2;
        public int version;
        public float surfaceGravity, dayLengthHours, axialTiltDeg, atmosphereLossPercentPerGyr;
        public float yearLengthDays, eccentricity, periapsisSolarLongitudeDeg;
        public SpinMode spinMode;
        public bool retrogradeSpin;
        public float poleLatitudeDeg, poleLongitudeDeg, facingLongitudeDeg;

        /// <summary>The orbit and spin defaults (Earth-like; pole at the map's north pole), for settings saved before
        /// version 2.</summary>
        public EnvironmentSettings WithOrbitDefaults()
        {
            yearLengthDays = 365.25f; eccentricity = 0f; periapsisSolarLongitudeDeg = 283f; spinMode = SpinMode.Free;
            poleLatitudeDeg = 90f; poleLongitudeDeg = 0f; facingLongitudeDeg = 0f;
            return this;
        }
        public float waterInventoryEarthOceans;
        public AtmospherePreset atmospherePreset;
        public float surfacePressureBar;
        public AtmosphereComposition atmosphere;
        public float starFlux, planetAlbedo;
        public float initialSurfaceTemperatureC;
        public bool overrideEquilibrium;
        public float equilibriumSurfaceTemperatureC, surfaceCoolingTimescaleMyr, basinCoolingFactor;
        public bool carbonCycle;
        public float outgassingRelative, weatheringTimescaleMyr;
        public CrustComposition crust;
    }
}
