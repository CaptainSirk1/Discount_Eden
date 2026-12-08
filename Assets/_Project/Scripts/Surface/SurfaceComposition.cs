using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace PlanetGen.Surface
{
    /// <summary>Mineral-group fractions in two float4: a = (plagioclase, alkali feldspar, quartz, pyroxene+amphibole),
    /// b = (olivine, micas, Fe–Ti oxides, sulfides). Same order as <see cref="CrustComposition.Fractions"/>.</summary>
    public struct Mix8
    {
        public float4 a, b;
        public Mix8(float4 a, float4 b) { this.a = a; this.b = b; }
        public static Mix8 operator *(Mix8 m, float s) => new Mix8(m.a * s, m.b * s);
        public static Mix8 operator +(Mix8 x, Mix8 y) => new Mix8(x.a + y.a, x.b + y.b);
        public static Mix8 Lerp(Mix8 x, Mix8 y, float t) => new Mix8(math.lerp(x.a, y.a, t), math.lerp(x.b, y.b, t));
        public float Sum => math.csum(a) + math.csum(b);
        public Mix8 Normalized() { float s = Sum; return s > 1e-12f ? this * (1f / s) : this; }
    }

    /// <summary>
    /// The composition model (Docs/Surface/SURFACE_COMPOSITION.md §3.2, step 4). Pure and deterministic: a function of
    /// the tectonic fields and the settings only. CPU-authoritative; the shader only displays its result.
    ///
    /// Rock end-members (approximate modal mineralogy, fresh rock):
    ///   ultramafic (komatiite / peridotite), basalt (oceanic and primary crust), andesite (arc), granite (felsic,
    ///   differentiated crust), sediment (arkosic sandstone: quartz-enriched, mafic minerals weathered out).
    /// Column (bulk) composition:
    ///   bedrock  = felsic × granite + (1 − felsic) × [basalt → ultramafic by earliness, → andesite by arc share]
    ///   column   = (1 − prov.z) × bedrock + prov.z × sediment
    /// Surface (exposed) composition: bedrock under a sediment cover of saturate(coverGain × prov.z). prov.z is read
    /// as a surface-cover indicator, not a volume share: in this model erosion is lateral crust diffusion, and every net
    /// receiver counts as deposition (§3.1 finding).
    /// Metamorphism is treated as isochemical: it does not change the minerals, only the rock class (texture), which
    /// later steps use.
    /// Global constraint: per-group scale factors make the volume-weighted planet mean of the column approach the
    /// bulk-crust targets (the sliders); the same factors apply to the surface. Not exact conservation (allowed by the brief).
    /// </summary>
    public static class SurfaceComposition
    {
        public static readonly Mix8 Ultramafic = new Mix8(new float4(5f, 0f, 0f, 30f), new float4(58f, 0f, 6f, 1f)) * 0.01f;
        public static readonly Mix8 Basalt     = new Mix8(new float4(50f, 2f, 1f, 38f), new float4(4f, 0f, 4.5f, 0.5f)) * 0.01f;
        public static readonly Mix8 Andesite   = new Mix8(new float4(55f, 6f, 8f, 22f), new float4(0f, 5f, 3.5f, 0.5f)) * 0.01f;
        public static readonly Mix8 Granite    = new Mix8(new float4(28f, 32f, 30f, 3f), new float4(0f, 6f, 1f, 0f)) * 0.01f;
        public static readonly Mix8 Sediment   = new Mix8(new float4(20f, 15f, 50f, 5f), new float4(0f, 8f, 2f, 0f)) * 0.01f;

        /// <summary>Sediment cover = saturate(CoverGain × prov.z). 1.5 maps the ~50% sedimentary share of mature
        /// continents (2000 Myr) to ~75% cover, close to Earth's ~70% of continental surface.</summary>
        public const float CoverGain = 1.5f;
        /// <summary>Earliness: the ultramafic share of primary mafic crust is EarlyMax × exp(−formationTime / EarlyMyr):
        /// a young, hot mantle melts more deeply (komatiites are almost all Archean).</summary>
        public const float EarlyMax = 0.5f, EarlyMyr = 300f;
        /// <summary>Metamorphic grade reference: metaGrade / MetaRef ≈ 1 for strongly reworked crust (≈ p95 of
        /// metaGrade at 2000 Myr on seed 5234532).</summary>
        public const float MetaRef = 0.03f;

        /// <summary>Fresh-mineral colours (sRGB, approximate hand-sample colours). Converted to linear log
        /// reflectance for mixing.</summary>
        public static readonly Color[] MineralColors =
        {
            new Color(0.78f, 0.78f, 0.76f), // plagioclase: white-grey
            new Color(0.85f, 0.62f, 0.55f), // alkali feldspar: salmon pink
            new Color(0.88f, 0.87f, 0.85f), // quartz: clear / white
            new Color(0.12f, 0.13f, 0.11f), // pyroxene + amphibole: green-black
            new Color(0.42f, 0.48f, 0.20f), // olivine: olive
            new Color(0.25f, 0.22f, 0.18f), // micas: biotite-dominated, dark brown
            new Color(0.06f, 0.06f, 0.07f), // Fe–Ti oxides: black
            new Color(0.75f, 0.65f, 0.30f), // sulfides: brassy
        };

        /// <summary>Log of the linear reflectance per channel, packed for <see cref="Reflectance"/>.</summary>
        public static void LogReflectances(out float4 rA, out float4 gA, out float4 bA, out float4 rB, out float4 gB, out float4 bB)
        {
            float L(float srgb) => math.log(math.max(Mathf.GammaToLinearSpace(srgb), 1e-3f));
            var c = MineralColors;
            rA = new float4(L(c[0].r), L(c[1].r), L(c[2].r), L(c[3].r)); rB = new float4(L(c[4].r), L(c[5].r), L(c[6].r), L(c[7].r));
            gA = new float4(L(c[0].g), L(c[1].g), L(c[2].g), L(c[3].g)); gB = new float4(L(c[4].g), L(c[5].g), L(c[6].g), L(c[7].g));
            bA = new float4(L(c[0].b), L(c[1].b), L(c[2].b), L(c[3].b)); bB = new float4(L(c[4].b), L(c[5].b), L(c[6].b), L(c[7].b));
        }

        /// <summary>Per-vertex rock-class weights (sum 1 over ultramafic..sediment) and the normalised metamorphic grade.</summary>
        public struct RockClasses { public float ultramafic, mafic, intermediate, felsic, sediment, metamorphic; }

        public static void Classify(float felsicFrac, float4 prov, float formationMyr, float metaGrade, out RockClasses rc, out float cover)
        {
            float bedrockShare = math.max(prov.x + prov.y + prov.w, 1e-6f);
            float arc = math.saturate(prov.y / bedrockShare);                       // arc share of the bedrock
            float early = EarlyMax * math.exp(-math.max(formationMyr, 0f) / EarlyMyr);
            float f = math.saturate(felsicFrac);
            cover = math.saturate(CoverGain * prov.z);
            float nonF = (1f - f) * (1f - cover);
            rc.felsic = f * (1f - cover);
            rc.intermediate = nonF * arc;
            rc.ultramafic = nonF * (1f - arc) * early;
            rc.mafic = nonF * (1f - arc) * (1f - early);
            rc.sediment = cover;
            rc.metamorphic = math.saturate(metaGrade / MetaRef);
        }

        /// <summary>Unscaled column (bulk) and surface compositions of one vertex.</summary>
        public static void Compose(float felsicFrac, float4 prov, float formationMyr, out Mix8 column, out Mix8 surface)
        {
            float bedrockShare = math.max(prov.x + prov.y + prov.w, 1e-6f);
            float arc = math.saturate(prov.y / bedrockShare);
            float early = EarlyMax * math.exp(-math.max(formationMyr, 0f) / EarlyMyr);
            Mix8 primaryMafic = Mix8.Lerp(Basalt, Ultramafic, early);
            Mix8 nonFelsic = Mix8.Lerp(primaryMafic, Andesite, arc);
            Mix8 bedrock = Mix8.Lerp(nonFelsic, Granite, math.saturate(felsicFrac));
            column = Mix8.Lerp(bedrock, Sediment, math.saturate(prov.z));
            surface = Mix8.Lerp(bedrock, Sediment, math.saturate(CoverGain * prov.z));
        }

        /// <summary>Applies the global scale factors and renormalises.</summary>
        public static Mix8 Scale(Mix8 m, float4 sA, float4 sB) => new Mix8(m.a * sA, m.b * sB).Normalized();
    }

    /// <summary>Pass 1 (parallel): unscaled column and surface composition per vertex, and its volume weight.</summary>
    [BurstCompile]
    public struct CompositionColumnJob : IJobParallelFor
    {
        public float timeMyr;
        [ReadOnly] public NativeArray<byte> alive;
        [ReadOnly] public NativeArray<float> volume, felsic, age;
        [ReadOnly] public NativeArray<float4> prov;
        [WriteOnly] public NativeArray<float4> colA, colB, surA, surB;
        [WriteOnly] public NativeArray<float> weight;

        public void Execute(int i)
        {
            if (alive[i] == 0) { colA[i] = colB[i] = surA[i] = surB[i] = float4.zero; weight[i] = 0f; return; }
            float v = volume[i];
            float fel = v > 0f ? felsic[i] / v : 0f;
            SurfaceComposition.Compose(fel, prov[i], timeMyr - age[i], out var col, out var sur);
            colA[i] = col.a; colB[i] = col.b; surA[i] = sur.a; surB[i] = sur.b;
            weight[i] = math.max(v, 0f);
        }
    }

    /// <summary>
    /// Pass 2 (single-threaded, so the sum order is fixed and the result deterministic): per-group scale factors
    /// that bring the volume-weighted planet mean of the column toward the bulk targets. A few multiplicative
    /// iterations, since renormalising each vertex after scaling couples the groups. Factors clamped to [0.05, 20].
    /// out: scales[0..1] = (sA, sB); diag[0..1] = unscaled bulk mean, diag[2..3] = achieved bulk mean.
    /// </summary>
    [BurstCompile]
    public struct CompositionConstraintJob : IJob
    {
        public float4 targetA, targetB;
        public int iterations;
        [ReadOnly] public NativeArray<float4> colA, colB;
        [ReadOnly] public NativeArray<float> weight;
        public NativeArray<float4> scales, diag;

        public void Execute()
        {
            float4 sA = 1f, sB = 1f;
            Mean(sA, sB, out float4 m0A, out float4 m0B);
            diag[0] = m0A; diag[1] = m0B;
            float4 mA = m0A, mB = m0B;
            for (int it = 0; it < iterations; it++)
            {
                sA = math.clamp(sA * SafeRatio(targetA, mA), 0.05f, 20f);
                sB = math.clamp(sB * SafeRatio(targetB, mB), 0.05f, 20f);
                Mean(sA, sB, out mA, out mB);
            }
            scales[0] = sA; scales[1] = sB;
            diag[2] = mA; diag[3] = mB;
        }

        static float4 SafeRatio(float4 t, float4 m) => math.select(t / math.max(m, 1e-9f), 1f, m <= 1e-9f);

        void Mean(float4 sA, float4 sB, out float4 mA, out float4 mB)
        {
            double4 accA = 0, accB = 0; double W = 0;
            for (int i = 0; i < weight.Length; i++)
            {
                float w = weight[i];
                if (w <= 0f) continue;
                var m = SurfaceComposition.Scale(new Mix8(colA[i], colB[i]), sA, sB);
                accA += (double4)(m.a * w); accB += (double4)(m.b * w); W += w;
            }
            double inv = W > 0 ? 1.0 / W : 0.0;
            mA = (float4)(accA * inv); mB = (float4)(accB * inv);
        }
    }

    public enum SurfaceViewMode
    {
        /// <summary>Realistic appearance (reflected colour; later: emission, water, weathering).</summary>
        Natural,
        /// <summary>False colour of the rock classes: ultramafic olive, mafic blue-grey, intermediate violet, felsic
        /// pink, sediment yellow; metamorphic grade tints toward red.</summary>
        RockType,
        /// <summary>False colour of the secondary minerals: grey unweathered, red iron oxides, white clays, cyan
        /// carbonates, yellow sulfates.</summary>
        Weathering
    }

    /// <summary>Pass 3 (parallel): scaled surface minerals per vertex, and the view colour (reflected light only;
    /// thermal emission is a separate vertex channel added in the shader).</summary>
    [BurstCompile]
    public struct CompositionColourJob : IJobParallelFor
    {
        public int vCap, mode;
        public float timeMyr, contrast;
        public float4 lnRA, lnGA, lnBA, lnRB, lnGB, lnBB;
        [ReadOnly] public NativeArray<float4> scales;
        [ReadOnly] public NativeArray<byte> alive;
        [ReadOnly] public NativeArray<float> volume, felsic, age, metaGrade;
        [ReadOnly] public NativeArray<float4> prov, surA, surB;
        /// <summary>From <see cref="SurfaceThermalJob"/>: w = molten fraction (the surface turns to dark glass).</summary>
        [ReadOnly] public NativeArray<float4> emission;
        // weathering (SurfaceWeathering): history table (w = cumulative weathering H), current H, environment factors
        [ReadOnly] public NativeArray<float4> history;
        public float historyDtMyr, nowH, oxic, acid, carbonateShare;
        public float4 lnSecR, lnSecG, lnSecB;
        [ReadOnly] public NativeArray<float> orogeny;
        [WriteOnly] public NativeArray<float4> secondary;   // (iron oxides, clays, carbonates, sulfates) surface fractions (vCap)
        // water depth per vertex (authoritative): elevation km, sea[0] = sea level km
        [ReadOnly] public NativeArray<float> elev, sea;
        [WriteOnly] public NativeArray<float> waterDepth;   // km, 0 on land (vCap)
        [WriteOnly] public NativeArray<float4> minA, minB;
        [WriteOnly] public NativeArray<Color32> colors;

        const float RefLn = -1.6f;   // log reflectance the contrast setting pivots on (~0.2 linear)
        const float CoverGainForTexture = SurfaceComposition.CoverGain;
        /// <summary>Fading of the primordial crack texture per unit of cumulative weathering (0.3 / persistence).</summary>
        public float persistK;

        public void Execute(int i)
        {
            if (i >= vCap || alive[i] == 0) { colors[i] = default; if (i < vCap) { minA[i] = float4.zero; minB[i] = float4.zero; waterDepth[i] = 0f; secondary[i] = float4.zero; } return; }
            var sur = SurfaceComposition.Scale(new Mix8(surA[i], surB[i]), scales[0], scales[1]);
            minA[i] = sur.a; minB[i] = sur.b;
            float4 then = ClimateHistoryJob.Sample(history, historyDtMyr, timeMyr - math.max(age[i], 0f));
            float hThen = then.w;
            float4 sec = SurfaceWeathering.Secondary(sur, nowH - hThen, orogeny[i], prov[i], oxic, acid, carbonateShare);
            // primordial crack texture (shader): crust that solidified from the magma surface (formed while the basins
            // were still hotter than ~1250 K) keeps its chilled-skin crack pattern as dark glassy seams, fading with
            // weathering, sediment cover and metamorphism. Crust formed later (rifts, ridges) has none.
            float primordial = math.smoothstep(900f, 1250f, then.y)
                             * (1f - math.saturate(CoverGainForTexture * prov[i].z))
                             * math.exp(-persistK * math.max(nowH - hThen, 0f))
                             * (1f - math.saturate(metaGrade[i] / SurfaceComposition.MetaRef));
            secondary[i] = sec;
            float depth = math.max(sea[0] - elev[i], 0f);
            waterDepth[i] = depth;

            float3 lin;
            if (mode == (int)SurfaceViewMode.RockType)
            {
                float v = volume[i];
                SurfaceComposition.Classify(v > 0f ? felsic[i] / v : 0f, prov[i], timeMyr - age[i], metaGrade[i], out var rc, out _);
                float3 c = rc.ultramafic * new float3(0.35f, 0.45f, 0.10f) + rc.mafic * new float3(0.10f, 0.14f, 0.22f)
                         + rc.intermediate * new float3(0.35f, 0.18f, 0.45f) + rc.felsic * new float3(0.85f, 0.45f, 0.45f)
                         + rc.sediment * new float3(0.85f, 0.75f, 0.25f);
                lin = math.lerp(c, new float3(0.75f, 0.08f, 0.05f), 0.6f * rc.metamorphic);
            }
            else if (mode == (int)SurfaceViewMode.Weathering)
            {
                // false colour: grey = unweathered, red = iron oxides, white = clays, cyan = carbonates, yellow = sulfates
                float3 c = new float3(0.08f) + sec.x * new float3(3f, 0.2f, 0.1f) + sec.y * new float3(1.5f)
                         + sec.z * new float3(0.2f, 1.5f, 1.5f) + sec.w * new float3(3f, 3f, 0.2f);
                lin = c;
            }
            else
            {
                // log-space (geometric) mixing of mineral reflectances: dark minerals dominate, as in real rock
                // secondary minerals replace part of the primaries; pigment-weighted (a little hematite reddens a lot)
                float total = math.csum(sec), prim = 1f - total;
                float4 w = sec * SurfaceWeathering.Pigment;
                float norm = 1f / math.max(prim + math.csum(w), 1e-6f);
                float3 ln = new float3(prim * (math.dot(sur.a, lnRA) + math.dot(sur.b, lnRB)) + math.dot(w, lnSecR),
                                       prim * (math.dot(sur.a, lnGA) + math.dot(sur.b, lnGB)) + math.dot(w, lnSecG),
                                       prim * (math.dot(sur.a, lnBA) + math.dot(sur.b, lnBB)) + math.dot(w, lnSecB)) * norm;
                lin = math.exp(math.lerp(RefLn, ln, contrast));
                // molten or freshly quenched surface: dark basaltic glass, composition not visible yet
                lin = math.lerp(lin, new float3(0.035f, 0.033f, 0.030f), emission[i].w);
                // water is drawn per pixel in the shader (SurfaceWater colours as uniforms): the coastline follows
                // the detailed elevation, not the triangles. This colour is the floor / land beneath.
            }
            float3 s = LinearToSrgb(math.saturate(lin));
            // alpha: weight of the primordial crack texture (0..1)
            colors[i] = new Color32((byte)(s.x * 255f + 0.5f), (byte)(s.y * 255f + 0.5f), (byte)(s.z * 255f + 0.5f),
                                    (byte)(math.saturate(primordial) * 255f + 0.5f));
        }

        static float3 LinearToSrgb(float3 c)
            => math.select(1.055f * math.pow(c, 1f / 2.4f) - 0.055f, 12.92f * c, c <= 0.0031308f);
    }
}
