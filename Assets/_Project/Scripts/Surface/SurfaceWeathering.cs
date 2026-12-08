using Unity.Mathematics;
using UnityEngine;

namespace PlanetGen.Surface
{
    /// <summary>
    /// Weathering and alteration (Docs/Surface/SURFACE_COMPOSITION.md §5.3, Experimental): secondary minerals at the
    /// surface from the primary minerals, the environment and time. Pure and deterministic; per vertex.
    ///
    /// Weathering degree W = 0.6 (1 − exp(−ΔH)) × freshness, where ΔH is the cumulative weathering intensity the crust has
    /// seen since it formed (climate history H(now) − H(now − crust age): needs liquid water, faster when warm), and
    /// freshness = 1 − 0.8 saturate(orogeny / 0.03): active mountains erode to fresh rock.
    ///   iron oxides (hematite, goethite)  = W × oxic × Fe source        oxic = saturate(O₂ / 1%); none without O₂
    ///   clays (kaolinite, smectite)       = W × ½ (plagioclase + K-feldspar)
    ///   carbonates (limestone)            = sediment cover × carbonateShare   (buried CO₂ from the carbon cycle)
    ///   sulfates (gypsum, jarosite)       = W × acid × (0.02 + 5 × sulfides)   acid = saturate(SO₂ / 0.5%)
    /// Fe source = Fe–Ti oxides + 0.3 × (pyroxene + olivine + micas). Secondary total capped at 0.9.
    /// Not modelled: evaporites and laterite vs desert varnish (need regional moisture: climate), serpentinisation
    /// (under water), oxygen produced by life.
    /// </summary>
    public static class SurfaceWeathering
    {
        /// <summary>Pigment strength in the log-space colour mix: (iron oxides, clays, carbonates, sulfates).</summary>
        public static readonly float4 Pigment = new float4(4f, 1f, 1f, 1.5f);
        public const float OrogenyRef = 0.03f, OxicO2 = 0.01f, AcidSO2 = 0.005f;
        /// <summary>Weathering degree of old, stable surfaces: erosion keeps exposing some fresh rock.</summary>
        public const float MaxDegree = 0.6f;
        /// <summary>Buried carbonate (bar of CO₂) at which limestone reaches half of the sediment cover.</summary>
        public const float CarbonateRefBar = 0.3f;

        public static readonly Color[] SecondaryColors =
        {
            new Color(0.62f, 0.26f, 0.13f), // iron oxides: hematite red to goethite ochre
            new Color(0.76f, 0.71f, 0.60f), // clays: pale buff
            new Color(0.88f, 0.86f, 0.80f), // carbonates: cream limestone
            new Color(0.82f, 0.72f, 0.36f), // sulfates: gypsum white to jarosite yellow
        };

        public static void LogReflectances(out float4 r, out float4 g, out float4 b)
        {
            float L(float srgb) => math.log(math.max(Mathf.GammaToLinearSpace(srgb), 1e-3f));
            var c = SecondaryColors;
            r = new float4(L(c[0].r), L(c[1].r), L(c[2].r), L(c[3].r));
            g = new float4(L(c[0].g), L(c[1].g), L(c[2].g), L(c[3].g));
            b = new float4(L(c[0].b), L(c[1].b), L(c[2].b), L(c[3].b));
        }

        public static float CarbonateShare(float buriedBar) => 0.5f * math.saturate(buriedBar / CarbonateRefBar);

        /// <summary>Secondary mineral fractions of the exposed surface: (iron oxides, clays, carbonates, sulfates).</summary>
        public static float4 Secondary(in Mix8 sur, float deltaH, float orogeny, float4 prov, float oxic, float acid, float carbonateShare)
        {
            float fresh = 1f - 0.8f * math.saturate(orogeny / OrogenyRef);
            float W = MaxDegree * (1f - math.exp(-math.max(deltaH, 0f))) * fresh;
            float feSource = sur.b.z + 0.3f * (sur.a.w + sur.b.x + sur.b.y);
            float cover = math.saturate(SurfaceComposition.CoverGain * prov.z);
            var s = new float4(W * oxic * feSource,
                               W * 0.5f * (sur.a.x + sur.a.y),
                               cover * carbonateShare,
                               W * acid * (0.02f + 5f * sur.b.w));
            float total = math.csum(s);
            return total > 0.9f ? s * (0.9f / total) : s;
        }
    }
}
