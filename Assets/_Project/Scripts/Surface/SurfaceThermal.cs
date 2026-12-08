using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace PlanetGen.Surface
{
    /// <summary>
    /// Surface temperature and thermal emission per vertex (Docs/Surface/SURFACE_COMPOSITION.md §5, Experimental).
    ///
    /// Temperature: the global surface temperature (cooling toward the climate equilibrium) everywhere, plus a
    /// fractional area of exposed lava at <see cref="LavaTempK"/> where the crust is newly formed (rifts and ridges)
    /// or arc volcanism is active. Plumes are not included: tectonics exposes only accumulated plume exposure, not
    /// current plume activity (Open).
    ///
    /// Emission: Planck spectral radiance at three wavelengths (R 610, G 550, B 465 nm), in units of the radiance
    /// of a white Lambertian surface lit by the star at the same wavelength. So 1 means "as bright as sunlit white
    /// rock", and the view adds it directly to the reflected colour. Physically scaled: 1500 °C magma outshines sunlit
    /// rock several times; 1100 °C is visible mainly on the night side; below ~550 °C there is no visible glow.
    /// The exposure adapts to the star (divides by its flux), as an eye or camera would.
    /// </summary>
    public static class SurfaceThermal
    {
        public const float LavaTempK = 1450f;       // erupting basalt, ~1180 °C
        public const float SolidusK = 1373f;        // ~1100 °C: basaltic surface fully solid below this
        public const float LiquidusK = 1573f;       // ~1300 °C: fully molten above this
        public const float SunTempK = 5772f;
        /// <summary>Solid angle of the Sun at 1 AU, sr.</summary>
        public const float SunSolidAngle = 6.794e-5f;
        /// <summary>Exposed-lava area fraction at newly formed crust (age 0), and its e-folding age in Myr.</summary>
        public const float FreshLavaFrac = 0.05f, FreshLavaMyr = 1f;
        /// <summary>Exposed-lava area fraction at strong arc activity, and the arc value counted as strong (≈ p99).</summary>
        public const float ArcLavaFrac = 0.02f, ArcRef = 0.05f;

        static readonly float3 Lambda = new float3(610e-9f, 550e-9f, 465e-9f);
        const float C2 = 0.014388f;                 // hc/k, m·K

        /// <summary>Planck radiance at the three wavelengths relative to the Sun's photosphere: B(λ,T) / B(λ,T_sun),
        /// computed in a form that stays finite for cold surfaces.</summary>
        public static float3 PlanckRatio(float tempK)
        {
            float3 xs = C2 / (Lambda * SunTempK);
            float3 x = C2 / (Lambda * math.max(tempK, 1f));
            // (e^xs − 1) / (e^x − 1) ≈ (e^xs − 1) e^−x for large x
            return (math.exp(xs) - 1f) * math.select(1f / (math.exp(x) - 1f), math.exp(-x), x > 40f);
        }

        /// <summary>Emission relative to sunlit white: B(T)/B(T_sun) · π / (Ω_sun · starFlux).</summary>
        public static float3 RelativeEmission(float tempK, float starFlux)
            => PlanckRatio(tempK) * (math.PI / (SunSolidAngle * math.max(starFlux, 1e-3f)));

        public static float MoltenFraction(float tempK) => math.saturate((tempK - SolidusK) / (LiquidusK - SolidusK));
    }

    /// <summary>Per vertex: temperature (K) and the emission colour, plus the molten fraction of the surface in w.
    /// Slot vCap is the dead vertex.</summary>
    [BurstCompile]
    public struct SurfaceThermalJob : IJobParallelFor
    {
        public int vCap;
        /// <summary>Highland and basin temperatures now (K), from the climate history.</summary>
        public float highlandK, basinK, starFlux;
        /// <summary>Equilibrium temperature now (K): the local cooling offset scales the remaining excess over it.</summary>
        public float equilibriumK;
        /// <summary>Relative cooling advance per standard deviation of elevation (±2.5 sd: ±10% of the excess
        /// temperature, ~±120 K while the surface is ~1200 K above equilibrium).</summary>
        public const float LocalCooling = 0.04f;
        [ReadOnly] public NativeArray<byte> alive;
        [ReadOnly] public NativeArray<float> age, arc;
        /// <summary>Elevation (km); sea[0] = sea level (lava under water is quenched), sea[4] = full-inventory sea level
        /// (marks the basins, which cool slower), sea[5], sea[6] = elevation mean and sd.</summary>
        [ReadOnly] public NativeArray<float> elev, sea;
        [WriteOnly] public NativeArray<float> tempK;      // length vCap
        [WriteOnly] public NativeArray<float4> emission;  // length vCap + 1: rgb relative emission, w molten fraction

        public void Execute(int i)
        {
            if (i >= vCap || alive[i] == 0)
            {
                emission[i] = float4.zero;
                if (i < vCap) tempK[i] = 0f;
                return;
            }
            float lava = math.max(SurfaceThermal.FreshLavaFrac * math.exp(-math.max(age[i], 0f) / SurfaceThermal.FreshLavaMyr),
                                  SurfaceThermal.ArcLavaFrac * math.saturate(arc[i] / SurfaceThermal.ArcRef));
            // lava only matters while it is hotter than the surroundings
            // future ocean basins (below the full-inventory sea level, sea[4]) cool slowest; 0.6 km ramp at the edge
            float basin = math.saturate(0.5f + (sea[4] - elev[i]) / 0.6f);
            float globalTempK = math.lerp(highlandK, basinK, basin);
            // local onset: higher (thicker, buoyant) crust cools a little faster than the planet mean, so the chilled
            // skin nucleates over the proto-continents and spreads into the basins. Relative to the elevation spread
            // (sea[5] mean, sea[6] sd), so it also works on the nearly flat early surface; vanishes once cooled.
            float z = math.clamp((elev[i] - sea[5]) / math.max(sea[6], 1e-4f), -2.5f, 2.5f);
            globalTempK = equilibriumK + (globalTempK - equilibriumK) * (1f - LocalCooling * z);
            if (globalTempK >= SurfaceThermal.LavaTempK) lava = 0f;
            // submarine eruptions are quenched: fades out over the first 100 m of water
            lava *= math.saturate(1f - (sea[0] - elev[i]) / 0.1f);
            float3 e = (1f - lava) * SurfaceThermal.RelativeEmission(globalTempK, starFlux)
                     + lava * SurfaceThermal.RelativeEmission(SurfaceThermal.LavaTempK, starFlux);
            // area-weighted mean temperature by emitted power (T⁴), the value a thermal camera would report
            float t4 = (1f - lava) * math.pow(globalTempK, 4f) + lava * math.pow(SurfaceThermal.LavaTempK, 4f);
            tempK[i] = math.pow(t4, 0.25f);
            float molten = math.max(SurfaceThermal.MoltenFraction(globalTempK), lava);
            emission[i] = new float4(e, molten);
        }
    }
}
