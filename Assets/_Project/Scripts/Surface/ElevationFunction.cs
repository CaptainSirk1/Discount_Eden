using System;
using PlanetGen.Surface.Detail;
using PlanetGen.Tectonics;
using Unity.Mathematics;

namespace PlanetGen.Surface
{
    /// <summary>
    /// The terrain-defining settings of a world, saved with it as terrain.json (Docs/World/FINAL_DETAIL_PASS.md §3).
    /// Fixed once the planet is final: unlike the environment settings, changing them would move coastlines and
    /// mountains, not just the climate.
    /// </summary>
    [Serializable]
    public struct TerrainSettings
    {
        /// <summary><see cref="ElevationFunction.Version"/> the world was made with. The version also fixes the noise
        /// salt (deriving it from the world seed is Open, CLAUDE.md).</summary>
        public int version;
        /// <summary>Version 1: amplitude of the relief detail, km (sd ≈ 0.3 × this at the view's octave count).
        /// Version 2: scales the terrain descriptors' relief amplitude by detailReliefKm / <see cref="ElevationV2.ReferenceReliefKm"/>
        /// (the default 0.6 km = as computed).</summary>
        public float detailReliefKm;
        /// <summary>Largest wavelength of the relief detail, km. Each further octave halves it.</summary>
        public float detailWavelengthKm;
    }

    /// <summary>
    /// The shared elevation function (Docs/World/FINAL_DETAIL_PASS.md §3, Experimental): what every LOD evaluates, from
    /// the orbital view (the Natural view shader) to ground level (later CPU terrain).
    ///
    ///   elevation(direction, octaves) = base + detail
    ///   base   = the per-vertex isostatic elevation (TMath.ElevationKm) interpolated with the barycentric weights of
    ///            the mesh triangle containing the direction. The weights are gnomonic (central projection onto the
    ///            flat triangle), which is also what the rasteriser does when it draws that flat triangle.
    ///   detail = detailReliefKm × additive fbm of the material coordinate (interpolated the same way, then
    ///            normalised) × radius / detailWavelengthKm.
    ///
    /// Version 2 (final planets with detail.bin, FINAL_DETAIL_PASS.md §4.2.3):
    ///   elevation = base' + profiles + detail'
    ///   base'    = as base, with the open ocean floor's vertex noise smoothed (ElevationInputs.baseKm);
    ///   profiles = cross-section profiles of the features (ridges, transforms, fracture zones, trenches, arcs,
    ///              collision crests, rifts) from the exact distance to the feature segments listed for the containing
    ///              triangle (ElevationV2.ProfilesKm);
    ///   detail'  = relief amplitude × noise stretched along the terrain grain, in the planet frame (ElevationV2.Detail).
    /// A world keeps the version it was saved with (terrain.json), so version 1 worlds look as they did.
    ///
    /// Each change of the function's output for the same inputs must bump <see cref="Version"/>.
    ///
    /// LOD: more octaves only add finer detail (the fbm is normalised by a constant, SurfaceDetail.AdditiveNorm), so
    /// a coarse LOD is the fine one truncated. Precision: positions and lattice coordinates are double; the stored
    /// vertex data is float. Agreement with the shader (float lattice) is measured by Discount Eden → Surface →
    /// Elevation Agreement Test.
    /// </summary>
    public sealed class ElevationFunction
    {
        /// <summary>1: base + additive relief detail (2026-12-11). 2: smoothed ocean base, feature profiles, grain-
        /// aligned detail scaled by the relief amplitude (2026-12-11). 3: the base blended smoothly inside each triangle
        /// from the vertex gradients, at a gently warped position (ElevationV3, 2026-12-11). 4: the base includes
        /// continental erosion and margins (MarginErosion: stretched passive margins, eroded crust, sediment; 2026-12-12).
        /// 5: erosion keeps the continents' long-wavelength shape (MarginErosion.LongWave), measures time since the last
        /// orogeny correctly (version 4 read the orogeny's date as an elapsed time), and the base adds the continents'
        /// thermal offset (ContinentalThermal; 2026-12-12).</summary>
        public const int Version = 5;

        /// <summary>Most octaves the CPU function evaluates: the lattice index stays within int range for planetary
        /// frequencies, and at 1500 km × 2^-27 the finest wavelength is ~1 cm.</summary>
        public const int MaxOctaves = 28;

        public GeologySampler Sampler { get; }
        public TerrainSettings Settings { get; }
        public double RadiusKm { get; }

        /// <summary>The version 2 inputs, or null for a version 1 function.</summary>
        public ElevationInputs Inputs { get; }

        readonly float[] _vertexElevationKm;
        readonly double _frequency;   // lattice units per unit of material coordinate (v2: of the unit direction)

        /// <param name="inputs">Required for settings.version ≥ 2 (ElevationInputs.Build from the geology and detail.bin).</param>
        public ElevationFunction(GeologySampler sampler, TerrainSettings settings, ElevationInputs inputs = null)
        {
            if (settings.version > Version)
                throw new InvalidOperationException($"terrain settings version {settings.version} is newer than this build ({Version})");
            if (settings.version >= 2 && inputs == null)
                throw new InvalidOperationException("a version 2 elevation function needs the terrain descriptors (ElevationInputs)");
            Sampler = sampler;
            Settings = settings;
            var s = sampler.Snapshot;
            RadiusKm = s.header.physicalRadiusKm;
            Inputs = settings.version >= 2 ? inputs : null;
            _vertexElevationKm = Inputs != null ? Inputs.baseKm : VertexElevationsKm(s);
            _frequency = Frequency(RadiusKm, settings.detailWavelengthKm);
        }

        /// <summary>The version 2 vertex attributes interpolated with barycentric weights (as the rasteriser does).</summary>
        public void Interpolate(int triangle, double3 w, out float4 g0, out float4 g1, out float4 oc)
        {
            var T = Sampler.Snapshot.triangles; var I = Inputs;
            int a = T[triangle * 3], b = T[triangle * 3 + 1], c = T[triangle * 3 + 2];
            float3 wf = (float3)w;
            g0 = wf.x * I.fab0[a] + wf.y * I.fab0[b] + wf.z * I.fab0[c];
            g1 = wf.x * I.fab1[a] + wf.y * I.fab1[b] + wf.z * I.fab1[c];
            oc = wf.x * I.ocean[a] + wf.y * I.ocean[b] + wf.z * I.ocean[c];
        }

        /// <summary>Lattice frequency of the base octave, as the shader's _DetailFreq.</summary>
        public static double Frequency(double radiusKm, double wavelengthKm) => radiusKm / math.max(wavelengthKm, 1.0);

        /// <summary>Per-vertex isostatic elevation, km: the same formula and parameters the Surface view uses.</summary>
        public static float[] VertexElevationsKm(GeologicalSnapshot s)
        {
            var P = new TectonicParams { oceanThick = s.header.oceanicThicknessKm, contThick = s.header.continentalThicknessKm };
            var e = new float[s.VertexCount];
            for (int i = 0; i < e.Length; i++) e[i] = TMath.ElevationKm(s.crustThicknessKm[i], s.crustAgeMyr[i], P);
            return e;
        }

        /// <summary>Containing triangle and its gnomonic barycentric weights, in double precision.</summary>
        public bool Locate(double3 direction, out int triangle, out double3 weights)
        {
            double3 p = math.normalize(direction);
            weights = default;
            if (!Sampler.Locate((float3)p, out triangle, out _)) return false;
            var P = Sampler.Snapshot.position; var T = Sampler.Snapshot.triangles;
            double3 a = P[T[triangle * 3]], b = P[T[triangle * 3 + 1]], c = P[T[triangle * 3 + 2]];
            double3 w = new double3(math.dot(p, math.cross(b, c)), math.dot(p, math.cross(c, a)), math.dot(p, math.cross(a, b)));
            w = math.max(w, 0.0);   // the float walk may land on a neighbour within rounding; clamp to its edge
            double sum = math.csum(w);
            weights = sum > 0.0 ? w / sum : new double3(1.0 / 3.0);
            return true;
        }

        public double BaseKm(int triangle, double3 w)
        {
            var T = Sampler.Snapshot.triangles; var e = _vertexElevationKm;
            return w.x * e[T[triangle * 3]] + w.y * e[T[triangle * 3 + 1]] + w.z * e[T[triangle * 3 + 2]];
        }

        /// <summary>Interpolated material coordinate, normalised (as the shader's normalize(i.detail.xyz)).</summary>
        public double3 MaterialCoord(int triangle, double3 w)
        {
            var T = Sampler.Snapshot.triangles; var m = Sampler.Snapshot.materialCoord;
            double3 a = math.normalizesafe((double3)m[T[triangle * 3]]);
            double3 b = math.normalizesafe((double3)m[T[triangle * 3 + 1]]);
            double3 c = math.normalizesafe((double3)m[T[triangle * 3 + 2]]);
            return math.normalizesafe(w.x * a + w.y * b + w.z * c, new double3(0, 0, 1));
        }

        /// <summary>Relief detail at a material coordinate, km.</summary>
        public double DetailKm(double3 materialCoord, int octaves)
            => Settings.detailReliefKm * SurfaceDetail.FbmAdditive(materialCoord * _frequency,
                   math.clamp(octaves, 0, MaxOctaves), SurfaceDetail.ReliefSalt);

        /// <summary>Elevation above the planet's reference level, km, with <paramref name="octaves"/> octaves of detail.
        /// NaN if the direction can't be located.</summary>
        public double ElevationKm(double3 direction, int octaves)
        {
            if (Inputs?.measured != null) return Inputs.measured.SampleKm(direction);   // measured planet: the raster
            if (!Locate(direction, out int t, out double3 w)) return double.NaN;
            if (Inputs == null) return BaseKm(t, w) + DetailKm(MaterialCoord(t, w), octaves);
            Interpolate(t, w, out var g0, out var g1, out var oc);
            double3 d = math.normalize(direction);
            double baseKm = Settings.version >= 3 ? ElevationV3.BaseKm((float3)d, t, Inputs, (float)RadiusKm, out _, out _) : BaseKm(t, w);
            return baseKm + ElevationV2.HeightAboveBaseKm((float3)d, d * _frequency, g0, g1, oc, Inputs, t,
                       math.clamp(octaves, 0, MaxOctaves), Settings.detailReliefKm, (float)RadiusKm);
        }

        /// <summary>Octaves needed for detail down to <paramref name="resolutionKm"/> (finest wavelength ≈ 2 × it).</summary>
        public int OctavesFor(double resolutionKm)
        {
            double finest = 2.0 * math.max(resolutionKm, 1e-6);
            int o = 1 + (int)math.ceil(math.log2(math.max(Settings.detailWavelengthKm / finest, 1.0)));
            return math.clamp(o, 1, MaxOctaves);
        }
    }
}

namespace PlanetGen.Surface
{
    /// <summary>
    /// The version 2 terms of the elevation function (FINAL_DETAIL_PASS.md §4.2.3, Experimental). Must stay identical to
    /// Shaders/Surface/ElevationV2.hlsl. All constants are first guesses, to be tuned by inspection.
    /// </summary>
    public static class ElevationV2
    {
        /// <summary>The detailReliefKm at which the descriptors' relief amplitude is used as computed.</summary>
        public const float ReferenceReliefKm = 0.6f;
        /// <summary>Compression of the noise along a grain axis: continental ridges ~4× longer than wide.</summary>
        public const float Elongation = 0.25f;
        public const uint GrainSalt = 20u;   // grain layer k uses GrainSalt + k

        // ---- ocean province (FINAL_DETAIL_PASS.md §4.2.4): depth from the distance to the ridge. Abyssal hills are left
        // to finer LODs (user decision 2026-12-11): they're only tall enough to see there, and transforms break them up.
        /// <summary>Subsidence with age, km per √Myr, and the age it stops at: TMath.ElevationKm's ocean age term.</summary>
        public const float AgeDepthK = 0.25f, AgeCapMyr = 150f;
        /// <summary>Slowest half spreading rate used to turn ridge distance into age, km/Myr (= mm/yr).</summary>
        public const float MinHalfRate = 2.5f;
        /// <summary>Time calibration of spreading rates (ElevationInputs.Build): target median ocean-floor age, Myr, and
        /// the largest scale applied.</summary>
        public const float TargetMedianAgeMyr = 60f, MaxRateScale = 10f;

        /// <summary>The six axes of an icosahedron (a tight frame: Σ a·aᵀ = 2I), along which the grain layers are stretched.</summary>
        public static readonly double3[] Axes = MakeAxes();

        static double3[] MakeAxes()
        {
            double phi = (1.0 + math.sqrt(5.0)) * 0.5;
            var a = new[] { new double3(0, 1, phi), new double3(0, -1, phi), new double3(1, phi, 0),
                            new double3(-1, phi, 0), new double3(phi, 0, 1), new double3(phi, 0, -1) };
            for (int i = 0; i < a.Length; i++) a[i] = math.normalize(a[i]);
            return a;
        }

        static float G(float x) => math.exp(-x * x);

        /// <summary>Segments farther than this from a triangle are not listed for it; every profile is ~0 beyond.</summary>
        public const float ReachKm = 250f;
        public const int RidgeClass = 1, TransformClass = 2, TrenchClass = 3, ArcClass = 4, CollisionClass = 5,
                         RiftClass = 6, FractureClass = 7, RiftV3Class = 8;

        public static int ClassOf(FeatureType t) => t switch
        {
            FeatureType.RidgeSegment => RidgeClass,
            FeatureType.Transform => TransformClass,
            FeatureType.StrikeSlipFault => TransformClass,
            FeatureType.Trench => TrenchClass,
            FeatureType.VolcanicArc => ArcClass,
            FeatureType.CollisionCrest => CollisionClass,
            FeatureType.Rift => RiftClass,
            FeatureType.FractureZone => FractureClass,
            _ => 0,
        };

        /// <summary>The class a feature draws with in the given elevation function version. Version 3 draws no
        /// continental strike-slip fault at this level (barely visible from orbit; the line stays in the data for finer
        /// LODs) and draws continental rifts as broad valleys that taper at their ends (<see cref="RiftV3Class"/>).
        /// Version 2 is unchanged.</summary>
        public static int ClassOf(FeatureType t, int version)
        {
            if (version >= 3)
            {
                if (t == FeatureType.StrikeSlipFault) return 0;
                if (t == FeatureType.Rift) return RiftV3Class;
            }
            return ClassOf(t);
        }

        /// <summary>Whether a class carries a taper (both ends) in place of a rate.</summary>
        public static bool Tapered(int cls) => cls == TrenchClass || cls == ArcClass || cls == RiftV3Class;

        /// <summary>asin by its series below 0.2 (error &lt; 2e-8), as the shader (GPU asin is only good to ~1e-4 rad).</summary>
        public static float Asin(float x)
        {
            float x2 = x * x;
            float series = x * (1f + x2 * (1f / 6f + x2 * (3f / 40f + x2 * (5f / 112f))));
            return x < 0.2f ? series : math.asin(math.min(x, 1f));
        }

        /// <summary>Angular distance (rad) from unit p to the great-circle arc a → b; side = +1 left of a → b, −1 right.
        /// Chord-based near the endpoints for float precision.</summary>
        public static float SegmentAngle(float3 p, float3 a, float3 b, out float side)
        {
            float3 n = math.cross(a, b);
            float ln = math.length(n);
            float3 nn = ln > 1e-12f ? n / math.max(ln, 1e-30f) : float3.zero;
            float s = math.dot(p, nn);
            float3 q = p - s * nn;
            bool onArc = ln > 1e-12f && math.dot(math.cross(a, q), nn) >= 0f && math.dot(math.cross(q, b), nn) >= 0f;
            side = s >= 0f ? 1f : -1f;
            float da = math.length(p - a), db = math.length(p - b);
            return onArc ? Asin(math.abs(s)) : 2f * Asin(0.5f * math.min(da, db));
        }

        /// <summary>Trenches and arcs taper toward their ends over this distance, km (or half the feature, if shorter):
        /// depth and width grow from the tips to full size in the middle.</summary>
        public const float TaperKm = 1500f;
        /// <summary>Depth and width at a tip, as fractions of full size.</summary>
        public const float TipDepth = 0.15f, TipWidth = 0.4f;
        /// <summary>Arc platform noise, so it isn't perfectly parallel to its trench: it wanders sideways by up to
        /// ArcWobbleKm and its size varies by ± ArcSizeVariation, both over ArcNoiseWavelengthKm (value noise in the
        /// planet frame; same on CPU and GPU).</summary>
        public const float ArcWobbleKm = 40f, ArcSizeVariation = 0.3f, ArcNoiseWavelengthKm = 700f;
        public const uint ArcWobbleSalt = 50u, ArcSizeSalt = 51u;

        /// <summary>Taper (0 at a tip … 1 at full size) at distance s along a feature of length total, km.</summary>
        public static float Taper(float s, float total)
        {
            float u = math.min(s, total - s) / math.max(math.min(TaperKm, 0.5f * total), 1f);
            return math.sin(0.5f * math.PI * math.saturate(u));
        }

        /// <summary>Both ends' tapers in one float, quantised to 1/1000: q0·2048 + q1, an integer below 2²¹ and so exact
        /// in a float on both CPU and GPU.</summary>
        public static float EncodeTaper(float t0, float t1)
            => (int)math.round(math.saturate(t0) * 1000f) * 2048 + (int)math.round(math.saturate(t1) * 1000f);

        /// <summary>The taper at fraction lambda along a segment, from its encoded end values.</summary>
        public static float DecodeTaper(float w, float lambda)
        {
            float q0 = math.floor(w / 2048f), q1 = w - q0 * 2048f;
            return math.lerp(q0, q1, math.saturate(lambda)) / 1000f;
        }

        /// <summary>Fraction (0 … 1) along chord a → b of unit p's projection.</summary>
        public static float SegmentParam(float3 p, float3 a, float3 b)
        {
            float3 ab = b - a;
            return math.saturate(math.dot(p - a, ab) / math.max(math.dot(ab, ab), 1e-30f));
        }

        /// <summary>A Gaussian band of width sigma (km) at distance d (km), widened by the footprint (km) with its area
        /// kept, so features thinner than a pixel fade instead of aliasing (the shader's antialiasing; 0 on the CPU).</summary>
        static float Band(float d, float sigma, float footprintKm)
        {
            float s2 = math.sqrt(sigma * sigma + footprintKm * footprintKm);
            return sigma / s2 * G(d / s2);
        }

        /// <summary>Sum of the feature profiles at unit direction p, km, from the segments listed for triangle tri;
        /// also the distance to the nearest listed ridge segment (1e9 if none) and its spreading rate.</summary>
        public static float ProfilesKm(float3 p, ElevationInputs I, int tri, float footprintKm, float radiusKm,
                                       out float ridgeKm, out float ridgeRate)
        {
            float ridgeD = 1e9f, transD = 1e9f, trenchD = 1e9f, trenchSide = 1f, arcD = 1e9f, collD = 1e9f, riftD = 1e9f,
                  fzD = 1e9f, rate = 0f, trenchT = 1f, arcT = 1f, arcSide = 1f, rift3D = 1e9f, rift3T = 1f;
            for (int k = I.triStart[tri]; k < I.triStart[tri + 1]; k++)
            {
                int sg = I.triSeg[k];
                float4 A = I.segA[sg], B = I.segB[sg];
                float d = SegmentAngle(p, A.xyz, B.xyz, out float side) * radiusKm;
                int cls = (int)math.abs(A.w);
                if (cls == RidgeClass) { if (d < ridgeD) { ridgeD = d; rate = B.w; } }
                else if (cls == TransformClass) transD = math.min(transD, d);
                else if (cls == TrenchClass)
                {
                    if (d < trenchD) { trenchD = d; trenchSide = side * math.sign(A.w); trenchT = DecodeTaper(B.w, SegmentParam(p, A.xyz, B.xyz)); }
                }
                else if (cls == ArcClass) { if (d < arcD) { arcD = d; arcSide = side; arcT = DecodeTaper(B.w, SegmentParam(p, A.xyz, B.xyz)); } }
                else if (cls == CollisionClass) collD = math.min(collD, d);
                else if (cls == RiftClass) riftD = math.min(riftD, d);
                else if (cls == FractureClass) fzD = math.min(fzD, d);
                else if (cls == RiftV3Class) { if (d < rift3D) { rift3D = d; rift3T = DecodeTaper(B.w, SegmentParam(p, A.xyz, B.xyz)); } }
            }
            ridgeKm = ridgeD; ridgeRate = rate;
            if (arcD < 1e8f)
            {
                // the arc wanders sideways (shift the signed distance) and varies in size along its length
                float3 q = p * (radiusKm / ArcNoiseWavelengthKm);
                arcD = math.abs(arcSide * arcD - ArcWobbleKm * SurfaceDetail.Value(q, SurfaceDetail.Salt + ArcWobbleSalt));
                arcT *= 1f + ArcSizeVariation * SurfaceDetail.Value(q, SurfaceDetail.Salt + ArcSizeSalt);
            }
            return Profiles(ridgeD, rate, transD, trenchSide * trenchD, trenchT, arcD, arcT, collD, riftD, fzD, rift3D, rift3T, footprintKm);
        }

        /// <summary>The narrow cross-section profiles, km (the ridge's broad swell is the ocean province's age-depth).
        /// Distances in km (1e9 = none); trench signed, + = overriding side; trenchT, arcT = taper (0 tip … 1 full).</summary>
        public static float Profiles(float ridge, float rate, float transform, float trench, float trenchT, float arc,
                                     float arcT, float coll, float rift, float fz, float rift3, float rift3T, float fw)
        {
            float t = math.saturate((rate - 20f) / 60f);                            // 20 mm/yr slow … 80 fast
            float h = (1f - t) * (-0.6f * Band(ridge, 12f, fw) + 0.2f * Band(ridge - 25f, 10f, fw))   // axial valley, rift mountains
                      + t * 0.25f * Band(ridge, 35f, fw);                                             // axial high
            h += -0.3f * Band(transform, 8f, fw);
            h += -0.12f * Band(fz, 6f, fw);
            float td = math.lerp(TipDepth, 1f, trenchT), tw = math.lerp(TipWidth, 1f, trenchT);
            h += td * (-3f * Band(trench, 35f * tw, fw) + 0.3f * Band(trench + 120f * tw, 45f * tw, fw));   // outer rise on the subducting side
            h += 0.4f * math.lerp(TipDepth, 1f, arcT) * Band(arc, 70f * math.lerp(TipWidth, 1f, arcT), fw);   // arc platform; volcanoes are left to finer LODs
            h += 1f * Band(coll, 70f, fw);
            h += -1f * Band(rift, 20f, fw) + 0.4f * Band(rift - 40f, 15f, fw);
            // version 3 continental rift: a broad valley with low shoulders, tapering at its ends
            float rd = math.lerp(TipDepth, 1f, rift3T), rw = math.lerp(TipWidth, 1f, rift3T);
            h += rd * (-0.6f * Band(rift3, 40f * rw, fw) + 0.2f * Band(rift3 - 80f * rw, 30f * rw, fw));
            return h;
        }

        /// <summary>Age of the sea floor from its distance to the ridge, Myr (the ocean province's clock).</summary>
        public static float RidgeAgeMyr(float distanceKm, float rateMmYr)
            => distanceKm / math.max(0.5f * rateMmYr, MinHalfRate);

        /// <summary>Subsidence of sea floor of this age, km (negative).</summary>
        public static float AgeDepthKm(float ageMyr) => -AgeDepthK * math.sqrt(math.clamp(ageMyr, 0f, AgeCapMyr));

        /// <summary>
        /// Height above the interpolated base, km: the feature profiles, the ocean province (the axis correction of the
        /// age-depth), and the continental grain detail. p = unit direction; pf = p × frequency;
        /// g0, g1 = grain tensor and relief; oc = (ridge age Myr, ocean fraction, ridge rate mm/yr, 0); all interpolated.
        /// </summary>
        public static double HeightAboveBaseKm(float3 p, double3 pf, float4 g0, float4 g1, float4 oc, ElevationInputs I,
                                               int tri, int octaves, float detailReliefKm, float radiusKm)
        {
            float prof = ProfilesKm(p, I, tri, 0f, radiusKm, out float ridgeKm, out float ridgeRate);
            float ocean = math.saturate(oc.y);
            // the per-vertex age-depth is linear across a triangle; near the axis use the exact ridge distance (the √ cusp)
            float axis = 1f - math.smoothstep(150f, 250f, ridgeKm);
            float corr = axis * ocean * (AgeDepthKm(RidgeAgeMyr(ridgeKm, ridgeRate)) - AgeDepthKm(oc.x));
            double cont = (1f - ocean) * DetailKm(pf, g0, g1, octaves, detailReliefKm);
            return prof + corr + cont;
        }

        /// <summary>Continental grain-aligned relief detail, km (relief amplitude × noise stretched along the grain).</summary>
        public static double DetailKm(double3 pf, float4 g0, float4 g1, int octaves, float detailReliefKm)
            => g0.w * (detailReliefKm / ReferenceReliefKm) * Aniso(pf, g0, g1, octaves, GrainSalt, Elongation);

        /// <summary>Isotropic noise blended with six layers stretched along the icosahedron axes, weighted by the grain
        /// tensor; normalised to the variance of one layer. Layer k uses salt + k; the isotropic one salt + 6.</summary>
        static double Aniso(double3 p, float4 g0, float4 g1, int octaves, uint salt, float elongation)
        {
            float tr = math.saturate(g0.x + g0.y + g0.z);
            double iso = SurfaceDetail.FbmAdditive(p, octaves, salt + 6u);
            double sum = (1.0 - tr) * iso, n2 = (1.0 - tr) * (1.0 - tr);
            for (int k = 0; k < 6; k++)
            {
                float3 a = (float3)Axes[k];
                float w = 0.5f * (g0.x * a.x * a.x + g0.y * a.y * a.y + g0.z * a.z * a.z
                                  + 2f * (g1.x * a.x * a.y + g1.y * a.x * a.z + g1.z * a.y * a.z));
                w = math.max(w, 0f);
                if (w > 1e-3f)
                {
                    double3 ad = Axes[k];
                    double3 q = p + (elongation - 1.0) * math.dot(p, ad) * ad;
                    sum += w * SurfaceDetail.FbmAdditive(q, octaves, salt + (uint)k);
                }
                n2 += w * w;
            }
            return sum / math.max(math.sqrt(n2), 0.05);
        }
    }
}

namespace PlanetGen.Surface
{
    /// <summary>
    /// The version 3 base of the elevation function (FINAL_DETAIL_PASS.md §3.2, Experimental). Must stay identical to
    /// Shaders/Surface/ElevationV2.hlsl (EV_BaseV3). Everything else is version 2.
    ///
    ///   q    = the direction p moved along the surface by a smooth noise field (WarpKm, ~WarpWavelengthKm): straight
    ///          triangle edges no longer show as straight boundaries;
    ///   base = Σ w_k·h_k + Blend·Σ w_k·(g_k · (q − p_k)), w the gnomonic barycentric weights of q in the triangle
    ///          containing it, h_k and g_k the vertex base and its surface gradient. Equal to h_k at a vertex, and
    ///          along an edge it uses only that edge's two vertices, so it is continuous across triangles; the
    ///          gradient terms round off the facets, the straight contour segments and the "pyramids" of linear
    ///          interpolation.
    /// Float throughout (as the shader).
    /// </summary>
    public static class ElevationV3
    {
        public const float WarpKm = 50f, WarpWavelengthKm = 400f, Blend = 0.75f;
        public const uint WarpSalt = 60u;   // the second octave 61 (SurfaceDetail.Value3: three components per lattice)
        public const int MaxWalk = 12;
        /// <summary>A point this close outside an edge (relative to the sum of its weights) counts as inside, so the
        /// walk doesn't bounce across an edge the point lies on.</summary>
        public const float EdgeTolerance = 1e-5f;

        public static float3 Warp(float3 p, float radiusKm)
        {
            float3 f = p * (radiusKm / WarpWavelengthKm);
            float3 v = SurfaceDetail.Value3(f, WarpSalt) + 0.5f * SurfaceDetail.Value3(2f * f, WarpSalt + 1u);
            v -= p * math.dot(v, p);
            return math.normalize(p + v * (WarpKm / (1.5f * radiusKm)));
        }

        static float3 Weights(float3 q, float3 a, float3 b, float3 c)
            => new float3(math.dot(q, math.cross(b, c)), math.dot(q, math.cross(c, a)), math.dot(q, math.cross(a, b)));

        /// <summary>Walks from triangle t to the one containing q; returns it and q's weights there (clamped, summing
        /// to 1).</summary>
        public static int Locate(float3 q, int t, ElevationInputs I, out float3 w)
        {
            var T = I.tri; var V = I.vertBase;
            for (int step = 0; step < MaxWalk; step++)
            {
                w = Weights(q, V[T[t * 3]].xyz, V[T[t * 3 + 1]].xyz, V[T[t * 3 + 2]].xyz);
                float m = math.cmin(w);
                if (m >= -EdgeTolerance * math.csum(w)) break;
                int k = w.x == m ? 0 : w.y == m ? 1 : 2;
                int nb = I.triNb[t * 3 + k];
                if (nb < 0) break;
                t = nb;
            }
            // the weights always belong to the triangle returned (a walk that runs out of steps has just moved on)
            w = Weights(q, V[T[t * 3]].xyz, V[T[t * 3 + 1]].xyz, V[T[t * 3 + 2]].xyz);
            w = math.max(w, 0f);
            float sum = math.csum(w);
            w = sum > 0f ? w / sum : new float3(1f / 3f);
            return t;
        }

        /// <summary>The smooth base at direction p (unit), starting the search from triangle t (the one containing p);
        /// also the triangle and weights at the warped position (for other per-vertex fields, e.g. the view's colour).</summary>
        public static float BaseKm(float3 p, int t, ElevationInputs I, float radiusKm, out int triW, out float3 w)
        {
            float3 q = Warp(p, radiusKm);
            triW = Locate(q, t, I, out w);
            var T = I.tri; var V = I.vertBase; var G = I.baseGrad;
            float4 a = V[T[triW * 3]], b = V[T[triW * 3 + 1]], c = V[T[triW * 3 + 2]];
            float lin = w.x * a.w + w.y * b.w + w.z * c.w;
            float grad = w.x * math.dot(G[T[triW * 3]].xyz, q - a.xyz) + w.y * math.dot(G[T[triW * 3 + 1]].xyz, q - b.xyz)
                       + w.z * math.dot(G[T[triW * 3 + 2]].xyz, q - c.xyz);
            return lin + Blend * grad;
        }
    }
}
