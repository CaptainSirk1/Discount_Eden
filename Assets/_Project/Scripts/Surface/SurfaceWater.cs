using PlanetGen.Tectonics;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace PlanetGen.Surface
{
    /// <summary>
    /// Oceans (Docs/Surface/SURFACE_COMPOSITION.md §6, Experimental).
    ///
    /// Liquid volume = water inventory × liquid share of the climate state (steam condenses as the surface cools
    /// below the critical point). Sea level: the level at which Σ area × max(0, level − elevation) equals that volume,
    /// found by bisection in a single-threaded job (fixed summation order: deterministic). Elevation is the tectonic
    /// rough isostatic estimate (<see cref="TMath.ElevationKm"/>), so absolute depths are approximate.
    /// Simplifications: every basin below sea level is flooded, also if not connected to the ocean (separating them
    /// needs a flood fill: climate, endorheic basins); no water-load isostasy (real basins deepen ~30% under water);
    /// sea ice has the volume of liquid water.
    ///
    /// Water colour (linear reflectance, reflected light only):
    ///   deep colour = pure water (absorbs red: navy), shifted toward green by dissolved ferrous iron (anoxic ocean
    ///   with an iron-bearing crust: no O₂ to remove it) and toward yellow-green by acidic sulfur (SO₂);
    ///   shallow: the floor shows through with two-way absorption exp(−2 k d), k = (0.35, 0.06, 0.02) /m (R, G, B);
    ///   plus ~2% Fresnel reflection of the sky, whose colour follows the pressure (thin: dark blue, ~1 bar: blue,
    ///   thick: white).
    /// A frozen planet (global temperature below 0 °C) shows sea ice instead.
    /// </summary>
    public static class SurfaceWater
    {
        public static readonly float3 PureDeep = new float3(0.006f, 0.020f, 0.060f);
        public static readonly float3 FerrousDeep = new float3(0.008f, 0.032f, 0.026f);
        public static readonly float3 AcidDeep = new float3(0.020f, 0.030f, 0.014f);
        public static readonly float3 SeaIce = new float3(0.55f, 0.60f, 0.66f);
        public static readonly float3 AbsorptionPerM = new float3(0.35f, 0.06f, 0.02f);
        public const float SkyFresnel = 0.02f;

        /// <summary>Deep-water body colour from ocean chemistry. o2, so2: dry atmosphere mole fractions;
        /// ironOxides: crust Fe–Ti oxide fraction.</summary>
        public static float3 DeepColour(float o2, float so2, float ironOxides)
        {
            float ferrous = (1f - math.saturate(o2 / 0.002f)) * math.saturate(ironOxides / 0.035f);
            float acid = 0.5f * math.saturate(so2 / 0.005f);
            float3 c = math.lerp(PureDeep, FerrousDeep, ferrous);
            return math.lerp(c, AcidDeep, acid);
        }

        /// <summary>Sky colour (linear) seen in reflection, from the total surface pressure.</summary>
        public static float3 SkyColour(float pressureBar)
        {
            float P = math.max(pressureBar, 1e-6f);
            float3 blue = new float3(0.30f, 0.50f, 1.00f);
            float3 white = new float3(0.90f, 0.90f, 0.85f);
            float3 c = math.lerp(blue, white, math.saturate(math.log10(P) / 1.5f));
            return c * math.saturate(P / 0.1f);   // thin atmospheres scatter little: dark sky
        }
    }

    /// <summary>
    /// Lighting normals (Docs/Surface/SURFACE_COMPOSITION.md §7): area-weighted face normals of the exaggerated relief
    /// surface p̂ · (1 + k·h / R), where h is the elevation of the surface the light falls on (the water surface where
    /// there is water, so oceans stay flat), k the exaggeration and R the physical radius. Single-threaded scatter
    /// over the triangles (fixed order: deterministic), then normalised. The mesh itself stays on the sphere.
    /// Runs after <see cref="SurfaceViewVertexJob"/>, which wrote sphere normals for every slot; only live vertices are
    /// overwritten.
    /// </summary>
    [BurstCompile]
    public struct SurfaceNormalsJob : IJob
    {
        public float exaggeration, radiusKm;
        public int waterFlat;
        [ReadOnly] public NativeArray<byte> alive, triAlive;
        [ReadOnly] public NativeArray<int> V;
        [ReadOnly] public NativeArray<float3> pos;
        [ReadOnly] public NativeArray<float> elev, sea;
        public NativeArray<float3> acc;       // vCap, scratch
        public NativeArray<float3> normals;   // vCap + 1

        public void Execute()
        {
            int n = acc.Length;
            float level = waterFlat != 0 ? sea[0] : -1e6f;
            float k = exaggeration / math.max(radiusKm, 1e-3f);
            for (int i = 0; i < n; i++) acc[i] = float3.zero;
            for (int t = 0; t < triAlive.Length; t++)
            {
                if (triAlive[t] != 1) continue;
                int a = V[t * 3], b = V[t * 3 + 1], c = V[t * 3 + 2];
                float3 pa = Lift(a, level, k), pb = Lift(b, level, k), pc = Lift(c, level, k);
                float3 fn = math.cross(pb - pa, pc - pa);   // length = 2 × area: area weighting
                acc[a] += fn; acc[b] += fn; acc[c] += fn;
            }
            for (int i = 0; i < n; i++)
            {
                if (alive[i] == 0) continue;
                float3 sphere = math.normalize(pos[i]);
                float3 nn = math.normalizesafe(acc[i], sphere);
                normals[i] = math.dot(nn, sphere) >= 0f ? nn : -nn;   // orient outward whatever the winding
            }
        }

        float3 Lift(int i, float level, float k) => math.normalize(pos[i]) * (1f + k * math.max(elev[i], level));
    }

    /// <summary>Per vertex: tectonic elevation (km).</summary>
    [BurstCompile]
    public struct SurfaceElevationJob : IJobParallelFor
    {
        public TectonicParams P;
        [ReadOnly] public NativeArray<byte> alive;
        [ReadOnly] public NativeArray<float> thickness, age;
        [WriteOnly] public NativeArray<float> elev;

        public void Execute(int i) => elev[i] = alive[i] != 0 ? TMath.ElevationKm(thickness[i], age[i], P) : 0f;
    }

    /// <summary>
    /// Single-threaded: vertex areas (a third of each live triangle, km²), then the exact sea level. Vertices are
    /// sorted by elevation; with A_k and S_k the summed area and area × elevation of the k lowest, the volume below
    /// level L (between the k-th and the next elevation) is A_k·L − S_k, so one sweep finds the level that holds the
    /// liquid volume. Fixed order (sort, then sequential sums): deterministic.
    /// result[0] = sea level (km; −1e6 when there is no liquid), [1] = ocean area fraction, [2] = ocean volume (km³),
    /// [3] = total area (km²), [4] = sea level if the whole inventory were liquid (km; −1e6 without water): the
    /// level that marks the future ocean basins; [5], [6] = area-weighted mean and standard deviation of the
    /// elevation (km).
    /// </summary>
    [BurstCompile]
    public struct SeaLevelJob : IJob
    {
        public float radiusKm, liquidKm3, inventoryKm3;
        [ReadOnly] public NativeArray<byte> alive, triAlive;
        [ReadOnly] public NativeArray<int> V;
        [ReadOnly] public NativeArray<float3> pos;
        [ReadOnly] public NativeArray<float> elev;
        public NativeArray<float> area;     // vCap, scratch
        public NativeArray<float2> sorted;  // vCap, scratch: (elevation, area)
        public NativeArray<float> result;   // 7

        struct ByElevation : System.Collections.Generic.IComparer<float2>
        {
            public int Compare(float2 a, float2 b) => a.x.CompareTo(b.x);
        }

        public void Execute()
        {
            int n = area.Length;
            for (int i = 0; i < n; i++) area[i] = 0f;
            float r2 = radiusKm * radiusKm;
            for (int t = 0; t < triAlive.Length; t++)
            {
                if (triAlive[t] != 1) continue;
                int a = V[t * 3], b = V[t * 3 + 1], c = V[t * 3 + 2];
                float A = 0.5f * math.length(math.cross(pos[b] - pos[a], pos[c] - pos[a])) * r2 / 3f;
                area[a] += A; area[b] += A; area[c] += A;
            }
            int m = 0; double total = 0, sumH = 0, sumH2 = 0;
            for (int i = 0; i < n; i++)
            {
                if (alive[i] == 0 || area[i] <= 0f) continue;
                sorted[m++] = new float2(elev[i], area[i]);
                total += area[i]; sumH += (double)area[i] * elev[i]; sumH2 += (double)area[i] * elev[i] * elev[i];
            }
            result[3] = (float)total;
            result[0] = -1e6f; result[1] = 0f; result[2] = 0f; result[4] = -1e6f; result[5] = 0f; result[6] = 0f;
            if (m == 0) return;
            double meanH = sumH / total;
            result[5] = (float)meanH;
            result[6] = (float)math.sqrt(math.max(sumH2 / total - meanH * meanH, 0.0));
            var live = sorted.GetSubArray(0, m);
            live.Sort(new ByElevation());
            if (liquidKm3 > 0f)
            {
                Solve(live, liquidKm3, out double level, out double Ak, out double Sk);
                result[0] = (float)level; result[1] = (float)(Ak / total); result[2] = (float)(Ak * level - Sk);
            }
            if (inventoryKm3 > 0f)
            {
                Solve(live, inventoryKm3, out double full, out _, out _);
                result[4] = (float)full;
            }
        }

        static void Solve(NativeArray<float2> live, double volume, out double level, out double Ak, out double Sk)
        {
            Ak = 0; Sk = 0; level = 0;
            for (int k = 0; k < live.Length; k++)
            {
                Ak += live[k].y; Sk += (double)live[k].y * live[k].x;
                double next = k + 1 < live.Length ? live[k + 1].x : double.MaxValue;
                level = (volume + Sk) / Ak;
                if (level <= next) return;
            }
        }
    }
}
