using PlanetGen.Tectonics;
using Unity.Mathematics;

namespace PlanetGen.Surface.Detail
{
    /// <summary>
    /// Per-vertex inputs of the version 2 elevation function (Docs/World/FINAL_DETAIL_PASS.md §4.2.3, Experimental),
    /// derived deterministically from the geology and the terrain descriptors (detail.bin); not saved. The shader gets
    /// them as vertex streams and the CPU function interpolates them with the same barycentric weights, so both evaluate
    /// the same <see cref="ElevationV2"/> formula.
    ///
    /// Feature profiles use the exact great-circle distance to the feature segments, evaluated per pixel (shader) or per
    /// point (CPU) over a per-triangle list of nearby segments, so they are sharp at any resolution even though the
    /// mesh spacing (~150 km) is wider than a trench. (Interpolating per-vertex distances was tried first: it draws
    /// false features wherever the nearest feature changes within a triangle.) The grain and relief are smooth
    /// fields and are interpolated.
    /// </summary>
    public sealed class ElevationInputs
    {
        const int OceanSmoothPasses = 3;

        /// <summary>Base elevation, km: the isostatic elevation (TMath.ElevationKm) with the sea-floor age taken from the
        /// distance to the ridge instead of the simulation's crust age, and the open ocean floor's remaining vertex noise
        /// smoothed. Interpolated, as the version 1 base.</summary>
        public float[] baseKm;
        /// <summary>Version 6 valleys along the drainage (FINAL_DETAIL_PASS.md §4.5): quadratic Bézier pieces, start
        /// (xyz, depth km), control (xyz, 0), end (xyz, depth km), half-widths km (start, end); per triangle, the pieces
        /// near it (chanStart, chanList). Empty when the world has no hydrology.</summary>
        public float4[] chanA, chanB, chanC;
        public float2[] chanW;
        public int[] chanStart, chanList;
        /// <summary>The feature profiles evaluated at each vertex, km: added to the base for the sea level, which is
        /// computed per vertex (the shader evaluates the profiles per pixel).</summary>
        public float[] vertexProfileKm;
        /// <summary>Feature segments on the unit sphere: segA = (start, class × orientation), segB = (end, rate mm/yr).
        /// Class: ElevationV2.ClassOf; a trench's orientation is −1 when its overriding plate is on the right of
        /// start → end.</summary>
        public float4[] segA, segB;
        /// <summary>Per triangle t, the candidate segments are triSeg[triStart[t] .. triStart[t+1]).</summary>
        public int[] triStart, triSeg;
        /// <summary>Grain tensor s·g·gᵀ (g the fabric direction, s its strength) and relief: (xx, yy, zz, relief km).</summary>
        public float4[] fab0;
        /// <summary>(xy, xz, yz, 0).</summary>
        public float4[] fab1;
        /// <summary>Ocean province: (sea-floor age from the ridge distance Myr, ocean fraction 1 − crust fraction, nearest
        /// ridge's spreading rate mm/yr, 0).</summary>
        public float4[] ocean;
        /// <summary>Factor applied to the simulation's spreading rates (time calibration, see Build); 1 = none.</summary>
        public float rateScale = 1f;
        /// <summary>Version 3 (smooth base): per vertex (unit position, base km) and the base's surface gradient (km per
        /// unit of the unit sphere, tangent; least squares over the neighbours); per triangle its vertices (the
        /// snapshot's) and the triangle across the edge opposite each vertex (−1 none), for locating warped points.</summary>
        public float4[] vertBase, baseGrad;
        /// <summary>Version 6: per vertex (ridged, dissection, 0, 0) from the terrain style (ElevationV6.Style).</summary>
        public float4[] style;
        public int[] tri, triNb;

        /// <summary>A measured planet's relief (MeasuredRelief), or null: then baseKm is the measured vertex means and
        /// the elevation function is the raster itself (no profiles, grain detail or generated base).</summary>
        public MeasuredRelief measured;

        public int VertexCount => baseKm.Length;

        /// <param name="terrainVersion">The world's elevation function version (TerrainSettings.version): which
        /// features draw and how (ElevationV2.ClassOf).</param>
        public static ElevationInputs Build(GeologicalSnapshot s, TerrainDescriptors d, int terrainVersion)
        {
            int n = s.VertexCount;
            var h = s.header;
            var P = new TectonicParams { oceanThick = h.oceanicThicknessKm, contThick = h.continentalThicknessKm };
            var pos = s.position;
            var adj = new MeshAdjacency(pos, s.triangles);
            var geo = new GeologySampler(s);
            float Rk = h.physicalRadiusKm;
            // version 4: crust thickness after margin stretching and erosion, and sediment on top (§4.3)
            bool margins = terrainVersion >= 4 && d.header.hasMargins;
            var thick = s.crustThicknessKm;
            if (margins)
            {
                thick = new float[n];
                for (int i = 0; i < n; i++) thick[i] = s.crustThicknessKm[i] + d.crustChangeKm[i];
            }

            // ---- ocean province: sea-floor age from the distance to the nearest ridge and its spreading rate (replaces
            // the simulation's crust age in the depth, which is noisy at vertex scale; §4.2.4)
            var ridge = FeatureDistance.Of(d.features, f => f.type == FeatureType.RidgeSegment, pos, adj, geo, Rk, float.MaxValue);
            var oceanF = new float4[n];
            for (int i = 0; i < n; i++)
            {
                float rate = ridge.point[i] >= 0 ? ridge.Rate(i) : 0f;
                float age = ridge.point[i] >= 0 ? ElevationV2.RidgeAgeMyr(ridge.km[i], rate) : ElevationV2.AgeCapMyr;
                float cf = TMath.CrustFrac(thick[i], P);
                oceanF[i] = new float4(age, 1f - cf, rate, 0f);
            }
            // time calibration: the simulation's plates spread several times slower than Earth's, which would make most
            // of the ocean floor older than any real sea floor and squeeze every ridge swell into a narrow band. Spreading
            // rates are scaled so the median ocean-floor age is TargetMedianAgeMyr (Earth ~60 Myr); relative rates,
            // and so the pattern of fast and slow ridges, are kept. The scale is applied to the ridge segments too, so
            // the per-pixel terms use the same rates.
            var oceanAges = new System.Collections.Generic.List<float>();
            for (int i = 0; i < n; i++) if (oceanF[i].y > 0.5f && ridge.point[i] >= 0) oceanAges.Add(oceanF[i].x);
            float rateScale = 1f;
            if (oceanAges.Count > 0)
            {
                oceanAges.Sort();
                rateScale = math.clamp(oceanAges[oceanAges.Count / 2] / ElevationV2.TargetMedianAgeMyr, 1f, ElevationV2.MaxRateScale);
            }
            for (int i = 0; i < n; i++)
            {
                float rate = oceanF[i].z * rateScale;
                float age = ridge.point[i] >= 0 ? ElevationV2.RidgeAgeMyr(ridge.km[i], rate) : ElevationV2.AgeCapMyr;
                oceanF[i] = new float4(math.min(age, 10f * ElevationV2.AgeCapMyr), oceanF[i].y, rate, 0f);
            }

            // ---- base: isostatic elevation with the ridge age (the age term only acts on oceanic crust, (1 − cf), so
            // continents are unchanged and margins blend by crust fraction); open-ocean vertices (themselves and all
            // neighbours oceanic) smoothed
            var e = new float[n]; var ocean = new bool[n];
            // version 5: the continents' thermal state (§4.3.3)
            var thermal = terrainVersion >= 5 ? ContinentalThermal.OffsetKm(s, adj.vertexArea) : null;
            for (int i = 0; i < n; i++)
            {
                e[i] = TMath.ElevationKm(thick[i], oceanF[i].x, P) + (margins ? MarginErosion.SedimentUplift * d.sedimentKm[i] : 0f)
                     + (thermal != null ? thermal[i] : 0f);
                ocean[i] = oceanF[i].y > 0.5f;
            }
            var open = new bool[n];
            for (int i = 0; i < n; i++)
            {
                // margin deposits and stretched crust keep their shape (smoothing would flatten shelves into the deep floor)
                bool o = ocean[i] && !(margins && (d.sedimentKm[i] > 0f || d.crustChangeKm[i] != 0f));
                for (int k = adj.start[i]; k < adj.start[i + 1] && o; k++) o = ocean[adj.nb[k]];
                open[i] = o;
            }
            for (int pass = 0; pass < OceanSmoothPasses; pass++)
            {
                var prev = (float[])e.Clone();
                for (int i = 0; i < n; i++)
                {
                    if (!open[i]) continue;
                    float sum = prev[i]; int c = 1;
                    for (int k = adj.start[i]; k < adj.start[i + 1]; k++) { sum += prev[adj.nb[k]]; c++; }
                    e[i] = sum / c;
                }
            }

            var inp = new ElevationInputs
            {
                baseKm = e, vertexProfileKm = new float[n],
                fab0 = new float4[n], fab1 = new float4[n], ocean = oceanF, rateScale = rateScale,
            };

            // ---- grain tensor and relief per vertex
            for (int i = 0; i < n; i++)
            {
                float3 g = d.fabricDirection[i]; float st = d.fabricStrength[i];
                inp.fab0[i] = new float4(st * g.x * g.x, st * g.y * g.y, st * g.z * g.z, d.reliefAmplitudeKm[i]);
                inp.fab1[i] = new float4(st * g.x * g.y, st * g.x * g.z, st * g.y * g.z, 0f);
            }

            // ---- feature segments, with trenches oriented so that positive is the overriding plate's side
            BuildSegments(d, pos, adj, geo, Rk, inp, terrainVersion);
            BuildTriangleLists(s, Rk, inp);

            // profiles at the vertices (any incident triangle has the vertex's candidates)
            var tri = s.triangles; var anyTri = new int[n];
            for (int t = tri.Length / 3 - 1; t >= 0; t--) { anyTri[tri[t * 3]] = t; anyTri[tri[t * 3 + 1]] = t; anyTri[tri[t * 3 + 2]] = t; }
            for (int i = 0; i < n; i++) inp.vertexProfileKm[i] = ElevationV2.ProfilesKm(pos[i], inp, anyTri[i], 0f, Rk, out _, out _);
            var mr = MeasuredRelief.For(s);
            if (mr != null)
            {
                // measured planet (EARTH_BASELINE.md): the measured heights replace the generated base, profiles and detail
                inp.measured = mr;
                var m = mr.VertexMeansKm(pos);
                for (int i = 0; i < n; i++)
                {
                    inp.baseKm[i] = m[i]; inp.vertexProfileKm[i] = 0f;
                    var f = inp.fab0[i]; f.w = 0f; inp.fab0[i] = f;
                }
            }
            if (terrainVersion >= 6 && mr == null) SmoothContinents(inp, adj, BaseSmoothPasses);
            BuildSmoothBase(s, adj, inp);
            BuildValleys(s, d, adj, inp, terrainVersion >= 6 && mr == null);
            // version 6: the terrain style's relief character (measured planets: none; version 7's eroded grid keeps it
            // for the sub-grid noise)
            inp.style = new float4[n];
            if ((mr == null || mr.Generated) && d.terrainStyle != null)
                for (int i = 0; i < n; i++) inp.style[i] = ElevationV6.Style((TerrainStyle)d.terrainStyle[i]);
            return inp;
        }

        /// <summary>Taubin λ|μ pass pairs on the version 6 base (FINAL_DETAIL_PASS.md §4.5).</summary>
        public const int BaseSmoothPasses = 5;
        public const float TaubinLambda = 0.5f, TaubinMu = -0.53f;

        /// <summary>Version 6: low-pass the base (Taubin λ|μ passes: removes the one-vertex bumps, which any surface
        /// through them draws as triangles, without shrinking the broad shape). Continents and oceans are smoothed each
        /// within itself: vertices on the boundary between continental and oceanic crust (ocean fraction 0.5; the
        /// continental slope) keep their heights, so the margins stay sharp.</summary>
        static void SmoothContinents(ElevationInputs inp, MeshAdjacency adj, int passes)
        {
            int n = inp.baseKm.Length; var h = inp.baseKm;
            var free = new bool[n];
            for (int i = 0; i < n; i++)
            {
                bool cont = inp.ocean[i].y < 0.5f, f = true;
                for (int k = adj.start[i]; f && k < adj.start[i + 1]; k++) f = (inp.ocean[adj.nb[k]].y < 0.5f) == cont;
                free[i] = f;
            }
            var tmp = new float[n];
            for (int pass = 0; pass < 2 * passes; pass++)
            {
                float f = (pass & 1) == 0 ? TaubinLambda : TaubinMu;
                for (int i = 0; i < n; i++)
                {
                    if (!free[i]) { tmp[i] = h[i]; continue; }
                    double m = 0; int c = adj.start[i + 1] - adj.start[i];
                    for (int k = adj.start[i]; k < adj.start[i + 1]; k++) m += h[adj.nb[k]];
                    tmp[i] = h[i] + f * (float)(m / c - h[i]);
                }
                System.Array.Copy(tmp, h, n);
            }
        }

        /// <summary>Version 6 valleys from the stored drainage (receivers): at each land vertex v with a receiver r, one
        /// quadratic Bézier per incoming leg u→v (or from v itself at a source), from the midpoint of u–v through v to
        /// the midpoint of v–r. All the pieces at v end on the same tangent, so tributaries merge into the stem and the
        /// stem continues into r's pieces without a kink. Depth and half-width grow with the catchment (from the stored
        /// receivers; the climate doesn't enter) and depth with the relief; depth is capped by the height above the sea
        /// at each end and is zero in lake basins, so valleys fade out at coasts and lakes keep their levels.</summary>
        static void BuildValleys(GeologicalSnapshot s, TerrainDescriptors d, MeshAdjacency adj, ElevationInputs inp, bool on)
        {
            int n = s.VertexCount, nt = s.triangles.Length / 3;
            inp.chanStart = new int[nt + 1];
            inp.chanA = new float4[0]; inp.chanB = new float4[0]; inp.chanC = new float4[0]; inp.chanW = new float2[0];
            inp.chanList = new int[0];
            if (!on || d.hydroReceiver == null || !d.header.hasHydrology) return;
            float R = s.header.physicalRadiusKm, sea = d.header.hydroSeaLevelKm;
            var recv = d.hydroReceiver; var pos = s.position; var h = inp.baseKm;
            // catchment, km² (upstream first: Kahn order over the receiver forest)
            var indeg = new int[n];
            for (int v = 0; v < n; v++) if (recv[v] >= 0) indeg[recv[v]]++;
            var catchment = new double[n]; var queue = new int[n]; int qh = 0, qt = 0;
            for (int v = 0; v < n; v++) { catchment[v] = adj.vertexArea[v] * R * R; if (indeg[v] == 0) queue[qt++] = v; }
            while (qh < qt)
            {
                int v = queue[qh++], r = recv[v];
                if (r < 0) continue;
                catchment[r] += catchment[v];
                if (--indeg[r] == 0) queue[qt++] = r;
            }
            bool Lake(int v)
            {
                int k = d.hydroDepression != null ? d.hydroDepression[v] : -1;
                return k >= 0 && d.depressionKind[k] != (byte)DepressionKind.Breached;
            }
            // the shape by terrain (FINAL_DETAIL_PASS.md §4.5): mountains (high relief), tablelands (plateaus and platforms:
            // canyons in flat tops), else lowland; each edge's width and depth vary by a hash of the edge, so the ridges
            // between valleys wander and their heights vary
            // platforms: canyons in flat tops; plateaus half that (their edges and high relief are dissected like mountains)
            float Table(int v) => d.terrainStyle[v] == (byte)TerrainStyle.Platform ? 1f : d.terrainStyle[v] == (byte)TerrainStyle.Plateau ? 0.5f : 0f;
            // mountain share by style (old ranges are as densely dissected as young ones, only lower), more where the
            // relief is higher
            float Mount(int v)
            {
                float st = (TerrainStyle)d.terrainStyle[v] switch
                {
                    TerrainStyle.YoungOrogen => 1f, TerrainStyle.ContinentalArc => 0.9f, TerrainStyle.IslandArc => 0.8f,
                    TerrainStyle.OldOrogen => 0.7f, TerrainStyle.StrikeSlip => 0.6f, TerrainStyle.Rift => 0.5f,
                    TerrainStyle.Plateau => 0.8f, TerrainStyle.Shield => 0.2f, _ => 0f,
                };
                float byRelief = math.saturate((d.reliefAmplitudeKm[v] - ElevationV6.ValleyMountainReliefKm) / ElevationV6.ValleyMountainRangeKm);
                return math.max(st * math.saturate(0.5f + d.reliefAmplitudeKm[v]), byRelief) * (1f - Table(v));
            }
            float EdgeHash(int a, int b, uint salt)
            {
                uint x = (uint)math.min(a, b) * 0x9E3779B1u ^ (uint)math.max(a, b) * 0x85EBCA77u ^ salt * 0xC2B2AE3Du;
                x ^= x >> 15; x *= 0x2C1B3C6Du; x ^= x >> 12; x *= 0x297A2D39u; x ^= x >> 15;
                return (x >> 8) * (1f / 16777216f);
            }
            float HalfWidth(int v, int w, double area)
            {
                float a = (float)math.max(area / ElevationV6.ValleyRefKm2, 1.0);
                float low = ElevationV6.ValleyHalfWidthKm(area);
                float canyon = math.min(ElevationV6.ValleyCanyonWidthKm * math.pow(a, 0.3f), ElevationV6.ValleyMaxWidthKm);
                float m = 0.5f * (Mount(v) + Mount(w)), tb = 0.5f * (Table(v) + Table(w));
                float wd = math.lerp(math.lerp(low, math.max(low, ElevationV6.ValleyMountainWidthKm), m), canyon, tb);
                return wd * (1f - 0.5f * ElevationV6.ValleyWidthNoise + ElevationV6.ValleyWidthNoise * EdgeHash(v, w, 1u));
            }
            float Floor(int v)
                => math.lerp(math.lerp(ElevationV6.ValleyLowFloor, 0f, Mount(v)), ElevationV6.ValleyCanyonFloor, Table(v));
            float LevelOf(int v)
            {
                float L = d.hydroDepression != null && d.hydroDepression[v] >= 0 ? d.depressionLakeKm[d.hydroDepression[v]] : sea;
                return float.IsNaN(L) ? h[v] : L;   // a dry basin: its floor
            }
            float Depth(int v, int w, double area, float hEnd, float level)
                => math.min(ElevationV6.ValleyDepthKm(area, 0.5f * (d.reliefAmplitudeKm[v] + d.reliefAmplitudeKm[w]))
                            * (1f - 0.5f * ElevationV6.ValleyDepthNoise + ElevationV6.ValleyDepthNoise * EdgeHash(v, w, 2u)),
                            ElevationV6.ValleyCoast * math.max(hEnd - level, 0f));
            var A = new System.Collections.Generic.List<float4>(); var B = new System.Collections.Generic.List<float4>();
            var C = new System.Collections.Generic.List<float4>(); var W = new System.Collections.Generic.List<float2>();
            var pieceStart = new int[n + 1];
            var ups = new System.Collections.Generic.List<int>[n];
            for (int u = 0; u < n; u++) if (recv[u] >= 0) (ups[recv[u]] ??= new System.Collections.Generic.List<int>()).Add(u);
            for (int v = 0; v < n; v++)
            {
                pieceStart[v] = A.Count;
                int r = recv[v];
                if (r < 0 || h[v] <= sea || Lake(v)) continue;
                float3 pv = pos[v];
                // into a lake: the valley runs on to the lake's vertex (under its water), limited by the lake's level
                // instead of ending halfway, so it reaches the shore
                bool toLake = Lake(r);
                float3 end = toLake ? pos[r] : math.normalize(pv + pos[r]);
                float hEnd = toLake ? h[v] : 0.5f * (h[v] + h[r]);
                float d1 = Depth(v, r, catchment[v], hEnd, toLake ? LevelOf(r) : sea), w1 = HalfWidth(v, r, catchment[v]);
                float fl = Floor(v);
                void Add(float3 start, float d0, float w0)
                {
                    if (math.max(d0, d1) <= 1e-4f) return;
                    A.Add(new float4(start, d0)); B.Add(new float4(pv, fl)); C.Add(new float4(end, d1)); W.Add(new float2(w0, w1));
                }
                // a source: the valley starts from nothing, narrow (wider in mountains, where valleys fill the space)
                if (ups[v] == null) Add(pv, 0f, math.lerp(0.3f, 0.7f, Mount(v)) * w1);
                else foreach (int u in ups[v])
                {
                    if (h[u] <= sea) continue;
                    float hs = 0.5f * (h[u] + h[v]);
                    Add(math.normalize(pos[u] + pv), Lake(u) ? 0f : Depth(u, v, catchment[u], hs, sea), HalfWidth(u, v, catchment[u]));
                }
            }
            pieceStart[n] = A.Count;
            inp.chanA = A.ToArray(); inp.chanB = B.ToArray(); inp.chanC = C.ToArray(); inp.chanW = W.ToArray();
            // per triangle: the pieces whose control vertex is in the triangle's closed one-ring, within reach
            var T = s.triangles; var list = new System.Collections.Generic.List<int>();
            var ring = new System.Collections.Generic.List<int>(); var mark = new int[n];
            for (int v = 0; v < n; v++) mark[v] = -1;
            for (int t = 0; t < nt; t++)
            {
                inp.chanStart[t] = list.Count;
                ring.Clear();
                for (int k = 0; k < 3; k++)
                {
                    int a = T[t * 3 + k];
                    if (mark[a] != t) { mark[a] = t; ring.Add(a); }
                    for (int j = adj.start[a]; j < adj.start[a + 1]; j++) { int b = adj.nb[j]; if (mark[b] != t) { mark[b] = t; ring.Add(b); } }
                }
                float3 pa = pos[T[t * 3]], pb = pos[T[t * 3 + 1]], pc = pos[T[t * 3 + 2]];
                float3 cen = (pa + pb + pc) / 3f;
                float circ = math.max(math.max(math.distance(cen, pa), math.distance(cen, pb)), math.distance(cen, pc));
                ring.Sort();
                foreach (int v in ring)
                    for (int k = pieceStart[v]; k < pieceStart[v + 1]; k++)
                    {
                        float3 ctl = inp.chanB[k].xyz;
                        float rad = math.max(math.distance(ctl, inp.chanA[k].xyz), math.distance(ctl, inp.chanC[k].xyz));
                        float wmax = math.max(inp.chanW[k].x, inp.chanW[k].y) / R;
                        if (math.distance(cen, ctl) <= circ + rad + wmax) list.Add(k);
                    }
            }
            inp.chanStart[nt] = list.Count;
            inp.chanList = list.ToArray();
        }

        /// <summary>Version 3 inputs: vertex gradients of the base and triangle neighbours (ElevationV3).</summary>
        static void BuildSmoothBase(GeologicalSnapshot s, MeshAdjacency adj, ElevationInputs inp)
        {
            int n = s.VertexCount; var pos = s.position; var e = inp.baseKm;
            inp.vertBase = new float4[n]; inp.baseGrad = new float4[n];
            for (int i = 0; i < n; i++)
            {
                float3 p = pos[i];
                inp.vertBase[i] = new float4(p, e[i]);
                // tangent basis
                float3 t1 = math.normalize(math.cross(math.abs(p.y) < 0.9f ? new float3(0f, 1f, 0f) : new float3(1f, 0f, 0f), p));
                float3 t2 = math.cross(p, t1);
                double sxx = 0, sxy = 0, syy = 0, bx = 0, by = 0;
                for (int k = adj.start[i]; k < adj.start[i + 1]; k++)
                {
                    int j = adj.nb[k];
                    float3 dp = pos[j] - p;
                    double x = math.dot(dp, t1), y = math.dot(dp, t2), dh = e[j] - e[i];
                    double wgt = 1.0 / math.max(x * x + y * y, 1e-12);   // nearer neighbours count more
                    sxx += wgt * x * x; sxy += wgt * x * y; syy += wgt * y * y; bx += wgt * x * dh; by += wgt * y * dh;
                }
                double det = sxx * syy - sxy * sxy;
                float gx = 0f, gy = 0f;
                if (det > 1e-20) { gx = (float)((syy * bx - sxy * by) / det); gy = (float)((sxx * by - sxy * bx) / det); }
                inp.baseGrad[i] = new float4(gx * t1 + gy * t2, 0f);
            }
            var T = s.triangles; int nt = T.Length / 3;
            inp.tri = (int[])T.Clone();
            inp.triNb = new int[nt * 3];
            var edge = new System.Collections.Generic.Dictionary<long, int>(nt * 3);
            for (int t = 0; t < nt; t++)
                for (int k = 0; k < 3; k++)
                {
                    int a = T[t * 3 + (k + 1) % 3], b = T[t * 3 + (k + 2) % 3];   // edge opposite vertex k
                    edge[(long)a * n + b] = t * 3 + k;
                }
            for (int t = 0; t < nt; t++)
                for (int k = 0; k < 3; k++)
                {
                    int a = T[t * 3 + (k + 1) % 3], b = T[t * 3 + (k + 2) % 3];
                    inp.triNb[t * 3 + k] = edge.TryGetValue((long)b * n + a, out int o) ? o / 3 : -1;
                }
        }

        static void BuildSegments(TerrainDescriptors d, float3[] pos, MeshAdjacency adj, GeologySampler geo, float Rk, ElevationInputs inp,
                                  int terrainVersion)
        {
            var F = d.features;
            // trench orientation (+ = overriding side, left of p0 → p1): from the trench's own volcanic arc, which
            // PlateFeatures emits right after it, point for point, offset into the overriding plate. A plate-membership
            // vote was used before; its side test had the opposite sign to SegmentAngle's, which put every outer rise
            // on the arc side.
            var orient = new float[F.Count];
            for (int fi = 0; fi < F.Count; fi++)
            {
                orient[fi] = 1f;
                if (F[fi].type != FeatureType.Trench || fi + 1 >= F.Count) continue;
                var tr = F[fi]; var arc = F[fi + 1];
                if (arc.type != FeatureType.VolcanicArc || arc.points.Count != tr.points.Count) continue;
                double sum = 0.0;
                for (int k = 0; k + 1 < tr.points.Count; k++)
                    sum += math.dot(arc.points[k], math.cross(tr.points[k], tr.points[k + 1]));
                orient[fi] = sum >= 0.0 ? 1f : -1f;
            }
            var a = new System.Collections.Generic.List<float4>(); var b = new System.Collections.Generic.List<float4>();
            for (int fi = 0; fi < F.Count; fi++)
            {
                var f = F[fi];
                int cls = ElevationV2.ClassOf(f.type, terrainVersion);
                if (cls == 0) continue;
                float sign = cls == ElevationV2.TrenchClass ? orient[fi] : 1f;
                float rs = cls == ElevationV2.RidgeClass ? inp.rateScale : 1f;
                // trenches, arcs and (version 3) rifts taper toward their ends: the segment carries the taper at both
                // ends in place of the rate, which these classes don't use (ElevationV2.EncodeTaper)
                bool tapered = ElevationV2.Tapered(cls);
                double total = 0.0;
                if (tapered) for (int k = 0; k + 1 < f.points.Count; k++) total += math.distance(f.points[k], f.points[k + 1]) * Rk;
                double along = 0.0;
                for (int k = 0; k + 1 < f.points.Count; k++)
                {
                    float3 p0 = math.normalize((float3)f.points[k]), p1 = math.normalize((float3)f.points[k + 1]);
                    double len = math.distance(f.points[k], f.points[k + 1]) * Rk;
                    if (math.lengthsq(p1 - p0) < 1e-14f) { along += len; continue; }
                    a.Add(new float4(p0, sign * cls));
                    float w = tapered
                        ? ElevationV2.EncodeTaper(ElevationV2.Taper((float)along, (float)total), ElevationV2.Taper((float)(along + len), (float)total))
                        : rs * 0.5f * (f.rate[k] + f.rate[k + 1]);
                    b.Add(new float4(p1, w));
                    along += len;
                }
            }
            inp.segA = a.ToArray(); inp.segB = b.ToArray();
        }

        /// <summary>Per triangle, the segments within <see cref="ElevationV2.ReachKm"/> of any point of it (centroid
        /// distance ≤ circumradius + reach), via a latitude-longitude grid of segment caps.</summary>
        static void BuildTriangleLists(GeologicalSnapshot s, float Rk, ElevationInputs inp)
        {
            const int NLat = 90, NLon = 180;
            float cell = math.PI / NLat;
            var grid = new System.Collections.Generic.List<int>[NLat * NLon];
            int S = inp.segA.Length;
            void Cells(float3 c, float rad, System.Action<int> visit)
            {
                float lat = math.asin(math.clamp(c.y, -1f, 1f)), lon = math.atan2(c.z, c.x);
                int y0 = math.max(0, (int)math.floor((lat - rad + math.PI / 2) / cell)), y1 = math.min(NLat - 1, (int)math.floor((lat + rad + math.PI / 2) / cell));
                for (int y = y0; y <= y1; y++)
                {
                    float la = math.max(math.abs(-math.PI / 2 + y * cell), math.abs(-math.PI / 2 + (y + 1) * cell));
                    float cosL = math.cos(math.min(la, math.PI / 2 - 1e-4f));
                    float dl = rad / math.max(cosL, 1e-4f);
                    if (dl >= math.PI || la > math.PI / 2 - 0.02f) { for (int x = 0; x < NLon; x++) visit(y * NLon + x); continue; }
                    int x0 = (int)math.floor((lon - dl + math.PI) / cell), x1 = (int)math.floor((lon + dl + math.PI) / cell);
                    for (int x = x0; x <= x1; x++) visit(y * NLon + ((x % NLon) + NLon) % NLon);
                }
            }
            for (int k = 0; k < S; k++)
            {
                float3 p0 = inp.segA[k].xyz, p1 = inp.segB[k].xyz;
                float3 mid = math.normalize(p0 + p1);
                float half = 2f * math.asin(math.min(0.5f * math.length(p1 - p0), 1f)) * 0.5f;
                int kk = k;
                Cells(mid, half + 1e-3f, c => (grid[c] ??= new System.Collections.Generic.List<int>()).Add(kk));
            }
            var P = s.position; var T = s.triangles; int nt = T.Length / 3;
            float reach = ElevationV2.ReachKm / Rk;
            var start = new int[nt + 1]; var list = new System.Collections.Generic.List<int>();
            var stamp = new int[S]; for (int k = 0; k < S; k++) stamp[k] = -1;
            for (int t = 0; t < nt; t++)
            {
                start[t] = list.Count;
                float3 a = P[T[t * 3]], b = P[T[t * 3 + 1]], c = P[T[t * 3 + 2]];
                float3 cen = math.normalize(a + b + c);
                float circ = math.max(math.max(Ang(cen, a), Ang(cen, b)), Ang(cen, c));
                float lim = circ + reach;
                int tt = t;
                Cells(cen, lim, cellIdx =>
                {
                    var g = grid[cellIdx];
                    if (g == null) return;
                    foreach (int k in g)
                    {
                        if (stamp[k] == tt) continue;
                        stamp[k] = tt;
                        if (ElevationV2.SegmentAngle(cen, inp.segA[k].xyz, inp.segB[k].xyz, out _) <= lim) list.Add(k);
                    }
                });
                // deterministic order within a triangle (the visit order above is already fixed; sort for clarity)
                list.Sort(start[t], list.Count - start[t], null);
            }
            start[nt] = list.Count;
            inp.triStart = start; inp.triSeg = list.ToArray();
        }

        static float Ang(float3 a, float3 b) => 2f * math.asin(math.min(0.5f * math.length(a - b), 1f));
    }
}
