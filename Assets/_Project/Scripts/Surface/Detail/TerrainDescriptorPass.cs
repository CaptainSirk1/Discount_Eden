using System.Collections.Generic;
using PlanetGen.Tectonics;
using Unity.Mathematics;

namespace PlanetGen.Surface.Detail
{
    /// <summary>
    /// Final detailing pass, step 2 (Docs/World/FINAL_DETAIL_PASS.md §4, Experimental): rigid plates fitted to the
    /// final velocities, their boundaries as feature polylines (ridges, transforms, fracture zones, trenches, arcs,
    /// collision crests, rifts, strike-slip faults), and per-vertex terrain descriptors. Needs no climate. Runs once
    /// on Proceed; deterministic (single-threaded, fixed iteration orders).
    ///
    /// Relief and style: each candidate style has a weight w and a relief R (km). Relief = max of w·R over candidates,
    /// never below the background (ocean: abyssal hills or plain by age; continents: shield or platform by
    /// metamorphic grade), blended by continental fraction. Style = the candidate with the largest w·R among those with
    /// w ≥ <see cref="MinWeight"/>, else the background.
    /// - Ocean and boundary candidates come from the distance to features (crisp, from the plate fit), not from the
    ///   simulation's per-vertex fault labels, which are diffuse and noisy (§4.2.1 findings).
    /// - Continental belts come from the geology (orogeny, metamorphic grade, time since the last orogeny), which is
    ///   coherent on continents.
    ///
    /// Grain:
    /// - ocean floor: perpendicular to the spreading direction of the nearest ridge (abyssal hills run parallel to
    ///   ridge segments); along the fracture zone or transform within <see cref="FzGrainKm"/> of one;
    /// - near trenches, arcs, collision crests, rifts and strike-slip faults: along the feature;
    /// - elsewhere on continents: the metamorphic-grade structure tensor (old belts run along their long axis).
    /// Strength = the style's base grain × coherence (1 for feature-derived grain).
    ///
    /// All constants are first guesses, to be tuned by inspection (§9, question 7).
    /// </summary>
    public static class TerrainDescriptorPass
    {
        public const float MinWeight = 0.3f;

        // continental belts (geology)
        const float PlumeRef = 50f;              // plume exposure of a clear hotspot track
        const float OrogenyRef = 0.02f;          // current orogeny index of an active belt
        const float MetaBeltLo = 0.01f, MetaBeltSpan = 0.015f;   // metamorphic grade: belt-ness ramps from lo to lo+span
        const float MetaShield = 0.01f;          // above: exposed basement (shield); below: platform
        const float YouthMyr = 150f;             // e-folding time of mountain relief after the last orogeny
        const float PlateauThicknessKm = 55f;
        const float HillAgeMyr = 100f;           // e-folding time of abyssal-hill relief under sediment
        const float MetaGradRef = 0.1f;          // metamorphic grade per radian
        const int AgeSmoothPasses = 3;           // one-ring averages of ocean crust age before the hills/plain choice

        // feature half-widths (km): the weight falls linearly from 1 at the feature to 0 here
        const float RidgeKm = 100f, TransformKm = 60f, FractureKm = 40f, TrenchKm = 80f, ArcKm = 100f,
                    CollisionKm = 250f, RiftKm = 80f, StrikeSlipKm = 40f;
        const float FzGrainKm = 60f, AlongGrainKm = 150f;
        const float FeatureSearchKm = 400f;      // farthest distance tracked to non-ridge features

        /// <summary>Feature specks reset to the background by the last <see cref="Run"/> (diagnostic).</summary>
        public static int SpecksRemoved { get; private set; }

        public static TerrainDescriptors Run(GeologicalSnapshot s) => Run(s, PlateSegmentation.Settings.Default);

        public static TerrainDescriptors Run(GeologicalSnapshot s, PlateSegmentation.Settings plateSettings)
        {
            int n = s.VertexCount;
            var h = s.header;
            float Rk = h.physicalRadiusKm;
            var P = new TectonicParams { oceanThick = h.oceanicThicknessKm, contThick = h.continentalThicknessKm };
            var pos = s.position; var tri = s.triangles;

            var elev = new float[n]; var cf = new float[n];
            for (int i = 0; i < n; i++)
            {
                elev[i] = TMath.ElevationKm(s.crustThicknessKm[i], s.crustAgeMyr[i], P);
                cf[i] = TMath.CrustFrac(s.crustThicknessKm[i], P);
            }

            // ---- plates, boundaries, features
            var adj = new MeshAdjacency(pos, tri);
            var geo = new GeologySampler(s);
            var seg = PlateSegmentation.Run(pos, s.velocityRadPerMyr, adj, Rk, plateSettings);
            var chains = PlateBoundaries.Extract(pos, tri, seg, Rk);
            var features = PlateFeatures.Build(chains, seg, geo);

            // ---- distance to each feature group
            var ridge = FeatureDistance.Of(features, f => f.type == FeatureType.RidgeSegment, pos, adj, geo, Rk, float.MaxValue);
            var transform = FeatureDistance.Of(features, f => f.type == FeatureType.Transform, pos, adj, geo, Rk, FeatureSearchKm);
            var fracture = FeatureDistance.Of(features, f => f.type == FeatureType.FractureZone, pos, adj, geo, Rk, FeatureSearchKm);
            var trench = FeatureDistance.Of(features, f => f.type == FeatureType.Trench, pos, adj, geo, Rk, FeatureSearchKm);
            var arc = FeatureDistance.Of(features, f => f.type == FeatureType.VolcanicArc, pos, adj, geo, Rk, FeatureSearchKm);
            var collision = FeatureDistance.Of(features, f => f.type == FeatureType.CollisionCrest, pos, adj, geo, Rk, FeatureSearchKm);
            var rift = FeatureDistance.Of(features, f => f.type == FeatureType.Rift, pos, adj, geo, Rk, FeatureSearchKm);
            var strike = FeatureDistance.Of(features, f => f.type == FeatureType.StrikeSlipFault, pos, adj, geo, Rk, FeatureSearchKm);

            // ---- continental grain tensor (metamorphic grade)
            var tensor = new float3x3[n]; var area = new float[n];
            for (int t = 0; t < tri.Length / 3; t++)
            {
                int a = tri[t * 3], b = tri[t * 3 + 1], c = tri[t * 3 + 2];
                if (cf[a] < 0.5f || cf[b] < 0.5f || cf[c] < 0.5f) continue;
                float3 pa = pos[a], pb = pos[b], pc = pos[c];
                float3 N = math.cross(pb - pa, pc - pa);
                float A2 = math.length(N);
                if (A2 < 1e-12f) continue;
                float3 nh = N / A2;
                float3 g = (s.metamorphicGrade[a] * math.cross(nh, pc - pb) + s.metamorphicGrade[b] * math.cross(nh, pa - pc)
                            + s.metamorphicGrade[c] * math.cross(nh, pb - pa)) / A2;
                float belt = math.saturate((s.metamorphicGrade[a] + s.metamorphicGrade[b] + s.metamorphicGrade[c]) / 3f / MetaBeltLo);
                float3x3 T = belt * Outer(g, MetaGradRef) * (0.5f * A2);
                tensor[a] += T; tensor[b] += T; tensor[c] += T;
                area[a] += 0.5f * A2; area[b] += 0.5f * A2; area[c] += 0.5f * A2;
            }

            var d = new TerrainDescriptors
            {
                reliefAmplitudeKm = new float[n], fabricDirection = new float3[n], fabricStrength = new float[n],
                terrainStyle = new byte[n], spreadingRateMmYr = new float[n],
                plate = seg.plate, plateEuler = new float3[seg.PlateCount], features = features,
            };
            for (int k = 0; k < seg.PlateCount; k++) d.plateEuler[k] = (float3)seg.euler[k];
            d.header.vertexCount = n; d.header.geologyStateHash = h.stateHash; d.header.geologyTimeMyr = h.timeMyr;
            d.header.plateCount = seg.PlateCount; d.header.featureCount = features.Count;

            // ocean crust age varies a lot from vertex to vertex (§4.2.1 findings): hill relief uses a smoothed age
            var ageS = (float[])s.crustAgeMyr.Clone();
            for (int pass = 0; pass < AgeSmoothPasses; pass++)
            {
                var prev = (float[])ageS.Clone();
                for (int i = 0; i < n; i++)
                {
                    float sum = prev[i]; int c = 1;
                    for (int k = adj.start[i]; k < adj.start[i + 1]; k++)
                    {
                        int j = adj.nb[k];
                        if (cf[j] < 0.5f) { sum += prev[j]; c++; }
                    }
                    ageS[i] = sum / c;
                }
            }

            var bgStyle = new byte[n]; var bgRelief = new float[n];
            for (int i = 0; i < n; i++)
            {
                float up = math.max(elev[i], 0f);
                float age = ageS[i];
                float W(FeatureDistance f, float halfKm) => math.saturate(1f - f.km[i] / halfKm);
                float ridgeRate = ridge.km[i] < 300f ? ridge.Rate(i) : 0f;
                d.spreadingRateMmYr[i] = ridgeRate;

                // ocean candidates
                float hills = 0.03f + 0.25f * math.exp(-age / HillAgeMyr);
                Pick oc = new Pick(hills > 0.1f ? TerrainStyle.AbyssalHills : TerrainStyle.AbyssalPlain, hills);
                float rateT = math.saturate((ridgeRate - 20f) / 60f);              // 20 mm/yr: slow, 80: fast
                oc.Try(TerrainStyle.SpreadingRidge, W(ridge, RidgeKm), math.lerp(1.2f, 0.25f, rateT));
                oc.Try(TerrainStyle.FractureZone, W(transform, TransformKm), 0.8f);
                oc.Try(TerrainStyle.FractureZone, W(fracture, FractureKm), 0.4f);
                oc.Try(TerrainStyle.Trench, W(trench, TrenchKm), 0.8f);
                oc.Try(TerrainStyle.IslandArc, W(arc, ArcKm), 0.8f);
                oc.Try(TerrainStyle.Seamounts, math.saturate(s.plumeExposure[i] / PlumeRef), 0.6f);

                // continental candidates
                float meta = s.metamorphicGrade[i];
                bool recorded = s.lastOrogenyMyr[i] >= 0f;
                float youth = recorded ? math.exp(-math.max(h.timeMyr - s.lastOrogenyMyr[i], 0f) / YouthMyr) : 0f;
                float belt = math.saturate((meta - MetaBeltLo) / MetaBeltSpan);
                Pick co = new Pick(meta >= MetaShield ? TerrainStyle.Shield : TerrainStyle.Platform, meta >= MetaShield ? 0.15f : 0.08f);
                float young = math.max(math.max(math.saturate(s.orogeny[i] / OrogenyRef), belt * youth), W(collision, CollisionKm));
                co.Try(s.crustThicknessKm[i] >= PlateauThicknessKm ? TerrainStyle.Plateau : TerrainStyle.YoungOrogen,
                       young, 0.2f + 0.65f * up);
                co.Try(TerrainStyle.OldOrogen, belt * (1f - youth), 0.15f + 0.25f * up);
                co.Try(TerrainStyle.ContinentalArc, W(arc, ArcKm), 0.4f + 0.5f * up);
                co.Try(TerrainStyle.Rift, W(rift, RiftKm), 1.0f);
                co.Try(TerrainStyle.StrikeSlip, W(strike, StrikeSlipKm), 0.4f);

                var pick = cf[i] >= 0.5f ? co : oc;
                d.terrainStyle[i] = (byte)pick.style;
                d.reliefAmplitudeKm[i] = math.lerp(oc.relief, co.relief, cf[i]);
                bgStyle[i] = (byte)pick.background;
                bgRelief[i] = math.lerp(oc.backgroundRelief, co.backgroundRelief, cf[i]);
            }

            // ---- clean-up: isolated feature-style vertices fall back to the background; relief smoothed over one ring
            var style = (byte[])d.terrainStyle.Clone();
            int specks = 0;
            for (int i = 0; i < n; i++)
            {
                if (style[i] == bgStyle[i]) continue;
                bool alone = true;
                for (int k = adj.start[i]; k < adj.start[i + 1] && alone; k++) if (style[adj.nb[k]] == style[i]) alone = false;
                if (!alone) continue;
                d.terrainStyle[i] = bgStyle[i]; d.reliefAmplitudeKm[i] = bgRelief[i]; specks++;
            }
            SpecksRemoved = specks;
            var raw = (float[])d.reliefAmplitudeKm.Clone();
            for (int i = 0; i < n; i++)
            {
                int deg = adj.Degree(i);
                if (deg == 0) continue;
                float sum = 0f;
                for (int k = adj.start[i]; k < adj.start[i + 1]; k++) sum += raw[adj.nb[k]];
                d.reliefAmplitudeKm[i] = 0.5f * raw[i] + 0.5f * sum / deg;
            }

            // ---- grain
            for (int i = 0; i < n; i++)
            {
                float3 nrm = math.normalize(pos[i]);
                var st = (TerrainStyle)d.terrainStyle[i];
                float3 dir; float coherence;
                // nearest along-feature within reach: transforms and fracture zones, then line features
                if (cf[i] < 0.5f && math.min(transform.km[i], fracture.km[i]) < FzGrainKm)
                {
                    var fd = transform.km[i] <= fracture.km[i] ? transform : fracture;
                    dir = fd.Tangent(i, nrm); coherence = 1f;
                }
                else if (Nearest(i, out var line, trench, arc, collision, rift, strike) < AlongGrainKm)
                {
                    dir = line.Tangent(i, nrm); coherence = 1f;
                }
                else if (cf[i] < 0.5f && ridge.point[i] >= 0)
                {
                    // abyssal hills: perpendicular to the spreading of the nearest ridge, evaluated here
                    var f = features[ridge.feature[i]];
                    double3 rel = math.cross(seg.euler[f.plateB] - seg.euler[f.plateA], (double3)nrm);
                    float3 r = (float3)(rel - (double3)nrm * math.dot(rel, (double3)nrm));
                    if (math.lengthsq(r) > 1e-20f) { dir = math.normalize(math.cross(nrm, math.normalize(r))); coherence = 1f; }
                    else { dir = Perp(nrm); coherence = 0f; }
                }
                else
                {
                    float3x3 T = area[i] > 0f ? tensor[i] * (1f / area[i]) : float3x3.zero;
                    for (int k = adj.start[i]; k < adj.start[i + 1]; k++) { int j = adj.nb[k]; if (area[j] > 0f) T += tensor[j] * (1f / area[j]); }
                    Grain(T, nrm, out dir, out coherence);
                }
                d.fabricDirection[i] = dir;
                d.fabricStrength[i] = BaseGrain(st) * coherence;
            }
            return d;
        }

        static float Nearest(int i, out FeatureDistance best, params FeatureDistance[] fs)
        {
            best = null; float km = float.MaxValue;
            foreach (var f in fs) if (f.km[i] < km) { km = f.km[i]; best = f; }
            return km;
        }

        static float3 Perp(float3 n) => math.normalize(math.cross(n, math.abs(n.y) < 0.9f ? new float3(0, 1, 0) : new float3(1, 0, 0)));

        /// <summary>Outer product of the unit direction of g, scaled by the confidence |g|/reference (1 if reference is 0).</summary>
        static float3x3 Outer(float3 g, float reference)
        {
            float len = math.length(g);
            if (len < 1e-12f) return float3x3.zero;
            float3 u = g / len;
            float w = reference > 0f ? math.saturate(len / reference) : 1f;
            return w * new float3x3(u * u.x, u * u.y, u * u.z);
        }

        /// <summary>Grain direction (perpendicular to the tensor's dominant direction, in the tangent plane) and coherence.</summary>
        static void Grain(float3x3 T, float3 n, out float3 dir, out float coherence)
        {
            float3 e1 = Perp(n);
            float3 e2 = math.cross(n, e1);
            float a = math.dot(e1, math.mul(T, e1)), b = math.dot(e1, math.mul(T, e2)), c = math.dot(e2, math.mul(T, e2));
            float tr = a + c, det = a * c - b * b;
            float disc = math.sqrt(math.max(tr * tr * 0.25f - det, 0f));
            float l1 = tr * 0.5f + disc, l2 = tr * 0.5f - disc;
            if (tr <= 1e-12f) { dir = e1; coherence = 0f; return; }
            float2 v = math.abs(b) > 1e-12f ? new float2(b, l1 - a) : (a >= c ? new float2(1, 0) : new float2(0, 1));
            v = math.normalize(v);
            float3 across = v.x * e1 + v.y * e2;
            dir = math.normalize(math.cross(n, across));
            coherence = math.saturate((l1 - l2) / (l1 + l2));
        }

        /// <summary>How linear each style's terrain is when the grain is coherent.</summary>
        public static float BaseGrain(TerrainStyle s) => s switch
        {
            TerrainStyle.AbyssalPlain => 0.2f, TerrainStyle.AbyssalHills => 0.8f, TerrainStyle.SpreadingRidge => 0.9f,
            TerrainStyle.FractureZone => 0.9f, TerrainStyle.Trench => 0.9f, TerrainStyle.IslandArc => 0.5f,
            TerrainStyle.Seamounts => 0.1f, TerrainStyle.Shield => 0.3f, TerrainStyle.Platform => 0.15f,
            TerrainStyle.YoungOrogen => 0.8f, TerrainStyle.Plateau => 0.4f, TerrainStyle.OldOrogen => 0.6f,
            TerrainStyle.ContinentalArc => 0.5f, TerrainStyle.Rift => 0.8f, TerrainStyle.StrikeSlip => 0.9f,
            _ => 0f,
        };

        struct Pick
        {
            public TerrainStyle style, background; public float relief, backgroundRelief; float score;
            public Pick(TerrainStyle bg, float r) { style = background = bg; relief = backgroundRelief = r; score = r; }
            public void Try(TerrainStyle s, float w, float r)
            {
                if (w <= 0f) return;
                relief = math.max(relief, w * r);
                if (w >= MinWeight && w * r > score) { score = w * r; style = s; }
            }
        }
    }

    /// <summary>
    /// Approximate distance from every vertex to the nearest point of a group of features: a Dijkstra-like flood over
    /// the mesh that carries the nearest feature point and keys on the true great-circle distance to it (a discrete
    /// Voronoi; exact near the features, within a fraction of an edge elsewhere). Deterministic.
    /// </summary>
    public sealed class FeatureDistance
    {
        public float[] km;          // per vertex; MaxValue beyond the search radius
        public int[] point;         // index into pts, or −1
        public int[] feature;       // index into the features list, or −1
        readonly List<double3> _pts = new List<double3>(), _tan = new List<double3>();
        readonly List<float> _rate = new List<float>();

        public float Rate(int v) => point[v] >= 0 ? _rate[point[v]] : 0f;
        /// <summary>The nearest feature point to vertex v (unit sphere); only where point[v] ≥ 0.</summary>
        public double3 NearestPoint(int v) => _pts[point[v]];
        /// <summary>The feature's unit direction at that point (along the polyline, in point order).</summary>
        public double3 NearestTangent(int v) => _tan[point[v]];

        /// <summary>The feature's direction at its point nearest to vertex v, projected into v's tangent plane.</summary>
        public float3 Tangent(int v, float3 n)
        {
            double3 t = _tan[point[v]];
            float3 f = (float3)t - n * math.dot((float3)t, n);
            return math.lengthsq(f) > 1e-20f ? math.normalize(f) : math.normalize(math.cross(n, new float3(0, 1, 0.1f)));
        }

        public static FeatureDistance Of(List<TerrainFeature> features, System.Func<TerrainFeature, bool> filter,
                                         float3[] pos, MeshAdjacency adj, GeologySampler geo, float radiusKm, float maxKm)
        {
            int n = pos.Length;
            var fd = new FeatureDistance { km = new float[n], point = new int[n], feature = new int[n] };
            var owner = new List<int>();
            for (int i = 0; i < n; i++) { fd.km[i] = float.MaxValue; fd.point[i] = -1; fd.feature[i] = -1; }
            for (int fi = 0; fi < features.Count; fi++)
            {
                var f = features[fi];
                if (!filter(f)) continue;
                for (int k = 0; k < f.points.Count; k++)
                {
                    double3 p = f.points[k];
                    double3 a = f.points[math.max(k - 1, 0)], b = f.points[math.min(k + 1, f.points.Count - 1)];
                    fd._pts.Add(p); fd._tan.Add(math.normalizesafe(b - a)); fd._rate.Add(f.rate[k]); owner.Add(fi);
                }
            }
            var queue = new SortedSet<(float d, int v)>();
            var tri = geo.Snapshot.triangles;
            for (int q = 0; q < fd._pts.Count; q++)
            {
                if (!geo.Locate((float3)fd._pts[q], out int t, out _)) continue;
                for (int c = 0; c < 3; c++) Relax(tri[t * 3 + c], q);
            }
            while (queue.Count > 0)
            {
                var top = queue.Min; queue.Remove(top);
                int v = top.v, q = fd.point[v];
                if (top.d > fd.km[v]) continue;
                for (int k = adj.start[v]; k < adj.start[v + 1]; k++) Relax(adj.nb[k], q);
            }
            for (int i = 0; i < n; i++) fd.feature[i] = fd.point[i] >= 0 ? owner[fd.point[i]] : -1;
            return fd;

            void Relax(int v, int q)
            {
                float d = (float)(math.acos(math.clamp(math.dot((double3)pos[v], fd._pts[q]), -1.0, 1.0)) * radiusKm);
                if (d > maxKm) return;
                if (d < fd.km[v] || (d == fd.km[v] && q < fd.point[v]))
                {
                    if (fd.point[v] >= 0) queue.Remove((fd.km[v], v));
                    fd.km[v] = d; fd.point[v] = q;
                    queue.Add((d, v));
                }
            }
        }
    }
}
