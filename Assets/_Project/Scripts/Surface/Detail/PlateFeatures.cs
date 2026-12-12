using System.Collections.Generic;
using PlanetGen.Tectonics;
using Unity.Mathematics;

namespace PlanetGen.Surface.Detail
{
    /// <summary>Feature splines of the detail pass (Docs/World/FINAL_DETAIL_PASS.md §4.1). Stored in detail.bin: append
    /// new values, never renumber.</summary>
    public enum FeatureType : byte
    {
        RidgeSegment = 1,      // oceanic spreading axis, perpendicular to spreading
        Transform = 2,         // active oceanic transform between ridge segments, parallel to spreading
        FractureZone = 3,      // inactive trace of a transform, continuing off-axis into the plates
        Trench = 4,            // oceanic subduction boundary
        VolcanicArc = 5,       // arc on the overriding plate (island or continental, by the crust beneath)
        CollisionCrest = 6,    // continent–continent convergence: main crest of the orogen
        Rift = 7,              // continental divergent boundary
        StrikeSlipFault = 8,   // continental transform boundary
    }

    /// <summary>One feature polyline: unit-sphere points with a rate per point (mm/yr: full spreading rate on ridges,
    /// transforms and fracture zones; convergence rate on trenches, arcs and crests; boundary speed otherwise).</summary>
    public sealed class TerrainFeature
    {
        public FeatureType type;
        public int plateA, plateB;
        /// <summary>Convergent features: +1 = plate B subducts under A (arc on A's side), −1 = A under B, 0 = collision.</summary>
        public sbyte polarity;
        public List<double3> points = new List<double3>();
        public List<float> rate = new List<float>();
    }

    /// <summary>
    /// Builds feature polylines from the classified plate boundaries (FINAL_DETAIL_PASS.md §4.1.1, Experimental).
    /// Crust on each side is probed <see cref="SideProbeKm"/> from the boundary through the geology sampler.
    /// - Divergent, oceanic: an Earth-style staircase around the plates' relative rotation pole E. Ridge segments run
    ///   along great circles through E (perpendicular to spreading), transforms along small circles about E (parallel
    ///   to it). A segment may depart at most <see cref="RidgeOffsetKm"/> from the boundary, and is at least
    ///   <see cref="MinRidgeSegmentKm"/> long, before a transform offsets it; fracture zones continue each transform
    ///   off-axis for up to <see cref="FractureZoneKm"/> on both sides, over oceanic crust of the same two plates
    ///   (a fracture zone records the pair's past motion, so it stops at continents and at other plates).
    /// - Divergent, continental: rift (the boundary itself). Transform: oceanic transform or continental strike-slip.
    /// - Convergent: one side oceanic → trench at the boundary (moved off continental crust toward the subducting
    ///   side, at most <see cref="SideProbeKm"/>), the oceanic side subducts (both oceanic: the older);
    ///   volcanic arc <see cref="ArcDistanceKm"/> into the overriding plate. Both continental → collision crest.
    /// The crust is classified point by point, so a boundary changes feature where the crust changes (a trench that
    /// reaches a continent becomes a collision there). Runs shorter than <see cref="MinRunPoints"/> samples take their
    /// neighbours' kind.
    /// </summary>
    public static class PlateFeatures
    {
        public const float RidgeOffsetKm = 60f;
        public const float MinRidgeSegmentKm = 150f;
        public const float FractureZoneKm = 3000f;
        public const float SideProbeKm = 150f;
        public const float ArcDistanceKm = 200f;
        public const int MinRunPoints = 3;
        /// <summary>Step, km, when moving a trench point off continental crust toward the subducting side.</summary>
        public const float TrenchShiftStepKm = 10f;

        public static List<TerrainFeature> Build(List<BoundaryChain> chains, PlateSegmentation seg, GeologySampler geo)
        {
            var s = geo.Snapshot;
            float R = s.header.physicalRadiusKm, contThick = s.header.continentalThresholdKm;
            var features = new List<TerrainFeature>();
            double step = PlateBoundaries.SpacingKm / R;

            bool Oceanic(double3 p, out float age)
            {
                var g = geo.Sample((float3)p);
                age = g.crustAgeMyr;
                return g.crustThicknessKm < contThick;
            }

            int PlateAt(double3 p)
            {
                if (!geo.Locate((float3)p, out int t, out float3 w)) return -1;
                var T = s.triangles;
                int v = w.x >= w.y && w.x >= w.z ? T[t * 3] : w.y >= w.z ? T[t * 3 + 1] : T[t * 3 + 2];
                return seg.plate[v];
            }

            foreach (var c in chains)
            {
                int m = c.points.Count;
                if (m < 2) continue;
                // the boundary kind first, then, within each kind, the crust on the two sides point by point: a
                // convergent boundary is a trench where either side is oceanic and a collision where both are
                // continental; a divergent or transform boundary is oceanic only where both sides are. So a boundary
                // that runs from the ocean into a continent changes feature where the crust changes, instead of
                // taking the majority's feature along its whole length.
                var kind = new int[m];
                for (int k = 0; k < m; k++) kind[k] = (int)c.points[k].kind;
                AbsorbShortRuns(kind, c.closed);
                double probe = SideProbeKm / R;
                var key = new int[m];
                for (int k = 0; k < m; k++)
                {
                    var q = c.points[k];
                    bool oa = Oceanic(math.normalize(q.position - q.normal * probe), out _);
                    bool ob = Oceanic(math.normalize(q.position + q.normal * probe), out _);
                    bool oceanic = (BoundaryKind)kind[k] == BoundaryKind.Convergent ? oa || ob : oa && ob;
                    key[k] = kind[k] * 2 + (oceanic ? 1 : 0);
                }
                AbsorbShortRuns(key, c.closed);

                int k0 = 0;
                while (k0 < m)
                {
                    int k1 = k0;
                    while (k1 + 1 < m && key[k1 + 1] == key[k0]) k1++;
                    // include the next point so consecutive runs share an end
                    var run = c.points.GetRange(k0, math.min(k1 + 2, m) - k0);
                    EmitRun(c, run, (BoundaryKind)(key[k0] >> 1), (key[k0] & 1) != 0);
                    k0 = k1 + 1;
                }
            }
            TrimToProvinces(features);
            return features;

            void EmitRun(BoundaryChain c, List<BoundaryPoint> run, BoundaryKind kind, bool oceanicRun)
            {
                if (kind == BoundaryKind.Inactive || run.Count < 2) return;
                double probe = SideProbeKm / R;
                int oceanA = 0, oceanB = 0; double ageA = 0, ageB = 0;
                foreach (var q in run)
                {
                    if (Oceanic(math.normalize(q.position - q.normal * probe), out float aa)) { oceanA++; ageA += aa; }
                    if (Oceanic(math.normalize(q.position + q.normal * probe), out float ab)) { oceanB++; ageB += ab; }
                }
                bool oA = oceanA * 2 > run.Count, oB = oceanB * 2 > run.Count;

                if (kind == BoundaryKind.Divergent)
                {
                    if (oceanicRun) Staircase(c, run);
                    else features.Add(Line(FeatureType.Rift, c, run, q => q.openingMmYr));
                }
                else if (kind == BoundaryKind.Transform)
                    features.Add(Line(oceanicRun ? FeatureType.Transform : FeatureType.StrikeSlipFault, c, run, q => math.abs(q.slipMmYr)));
                else // convergent
                {
                    if (!oceanicRun) { var f = Line(FeatureType.CollisionCrest, c, run, q => -q.openingMmYr); f.polarity = 0; features.Add(f); return; }
                    // every point of a trench run has an oceanic side; if neither side is oceanic over most of the
                    // run (the oceanic side alternates), the side that is more often oceanic subducts
                    if (!oA && !oB) { oA = oceanA >= oceanB; oB = !oA; }
                    // subducting side: the oceanic one; both oceanic: the older (denser)
                    bool bSubducts = oB && (!oA || ageB / math.max(oceanB, 1) >= ageA / math.max(oceanA, 1));
                    var trench = Line(FeatureType.Trench, c, run, q => -q.openingMmYr);
                    trench.polarity = (sbyte)(bSubducts ? 1 : -1);
                    // the trench lies where the subducting ocean floor meets the overriding plate's edge: a point on
                    // continental crust (the simulation's boundary can sit up to ~150 km inside the margin) moves
                    // toward the subducting side until it reaches oceanic crust
                    double stepT = TrenchShiftStepKm / R;
                    for (int k = 0; k < run.Count; k++)
                    {
                        double3 q0 = run[k].position, toward = run[k].normal * (bSubducts ? 1.0 : -1.0);
                        if (Oceanic(q0, out _)) continue;
                        for (int j = 1; j * TrenchShiftStepKm <= SideProbeKm; j++)
                        {
                            double3 qj = math.normalize(q0 + toward * (stepT * j));
                            if (Oceanic(qj, out _)) { trench.points[k] = qj; break; }
                        }
                    }
                    features.Add(trench);
                    var arc = new TerrainFeature { type = FeatureType.VolcanicArc, plateA = c.plateA, plateB = c.plateB, polarity = trench.polarity };
                    double off = ArcDistanceKm / R * (bSubducts ? -1 : 1);   // into the overriding plate
                    foreach (var q in run) { arc.points.Add(math.normalize(q.position + q.normal * off)); arc.rate.Add(-q.openingMmYr); }
                    features.Add(arc);
                }
            }

            void Staircase(BoundaryChain c, List<BoundaryPoint> run)
            {
                double3 w = seg.euler[c.plateB] - seg.euler[c.plateA];
                double wl = math.length(w);
                if (wl < 1e-12) return;
                double3 E = w / wl;
                double3 e1 = math.normalize(math.cross(E, math.abs(E.y) < 0.9 ? new double3(0, 1, 0) : new double3(1, 0, 0)));
                double3 e2 = math.cross(E, e1);
                double3 At(double th, double la) => math.sin(th) * (math.cos(la) * e1 + math.sin(la) * e2) + math.cos(th) * E;
                float Rate(double3 p) => (float)(wl * math.length(math.cross(E, p)) * R);

                int n = run.Count;
                var th = new double[n]; var la = new double[n];
                for (int k = 0; k < n; k++)
                {
                    double3 p = run[k].position;
                    th[k] = math.acos(math.clamp(math.dot(p, E), -1.0, 1.0));
                    la[k] = math.atan2(math.dot(p, e2), math.dot(p, e1));
                    if (k > 0) while (la[k] - la[k - 1] > math.PI) la[k] -= 2 * math.PI;
                    if (k > 0) while (la[k] - la[k - 1] < -math.PI) la[k] += 2 * math.PI;
                }
                double segTh = th[0], segLa = la[0];
                for (int k = 1; k < n; k++)
                {
                    double off = (la[k] - segLa) * math.sin(th[k]) * R;
                    double len = math.abs(th[k] - segTh) * R;
                    bool last = k == n - 1;
                    if (!last && !(math.abs(off) > RidgeOffsetKm && len >= MinRidgeSegmentKm)) continue;
                    // ridge segment along the meridian segLa, from segTh to th[k]
                    var ridge = new TerrainFeature { type = FeatureType.RidgeSegment, plateA = c.plateA, plateB = c.plateB };
                    int steps = math.max(1, (int)math.ceil(math.abs(th[k] - segTh) / step));
                    for (int q = 0; q <= steps; q++) { var p = At(math.lerp(segTh, th[k], (double)q / steps), segLa); ridge.points.Add(p); ridge.rate.Add(Rate(p)); }
                    features.Add(ridge);
                    if (last) break;
                    // transform along the small circle th[k], from segLa to la[k]; fracture zones beyond both ends
                    var tf = new TerrainFeature { type = FeatureType.Transform, plateA = c.plateA, plateB = c.plateB };
                    double dLa = step / math.max(math.sin(th[k]), 1e-6);
                    int ts = math.max(1, (int)math.ceil(math.abs(la[k] - segLa) / dLa));
                    for (int q = 0; q <= ts; q++) { var p = At(th[k], math.lerp(segLa, la[k], (double)q / ts)); tf.points.Add(p); tf.rate.Add(Rate(p)); }
                    features.Add(tf);
                    double dir = math.sign(la[k] - segLa);
                    FractureZone(c, th[k], segLa, -dir, dLa, At, Rate);
                    FractureZone(c, th[k], la[k], dir, dLa, At, Rate);
                    segTh = th[k]; segLa = la[k];
                }
            }

            void FractureZone(BoundaryChain c, double th, double la0, double dir, double dLa,
                              System.Func<double, double, double3> At, System.Func<double3, float> Rate)
            {
                var fz = new TerrainFeature { type = FeatureType.FractureZone, plateA = c.plateA, plateB = c.plateB };
                int maxSteps = (int)(FractureZoneKm / PlateBoundaries.SpacingKm);
                for (int q = 0; q <= maxSteps; q++)
                {
                    var p = At(th, la0 + dir * dLa * q);
                    if (q > 0 && !Oceanic(p, out _)) break;
                    if (q > 1) { int pl = PlateAt(p); if (pl != c.plateA && pl != c.plateB) break; }
                    fz.points.Add(p); fz.rate.Add(Rate(p));
                }
                if (fz.points.Count >= 2) features.Add(fz);
            }
        }

        /// <summary>Ridge provinces: each fracture zone is cut where it leaves the province of its own ridge, the sea floor
        /// nearer to a ridge of its plate pair than to any other ridge. Without this, fracture zones of different plate
        /// pairs run on across each other's sea floor and draw a grid; on Earth a stretch of sea floor carries the
        /// fracture zones of the one ridge that made it.</summary>
        static void TrimToProvinces(List<TerrainFeature> features)
        {
            var rp = new List<double3>(); var rpair = new List<long>();
            foreach (var f in features)
                if (f.type == FeatureType.RidgeSegment)
                    foreach (var q in f.points) { rp.Add(q); rpair.Add(Pair(f.plateA, f.plateB)); }
            if (rp.Count == 0) return;
            foreach (var f in features)
            {
                if (f.type != FeatureType.FractureZone) continue;
                long own = Pair(f.plateA, f.plateB);
                for (int q = 2; q < f.points.Count; q++)
                {
                    double best = -2.0; long pair = own;
                    for (int r = 0; r < rp.Count; r++)
                    {
                        double c = math.dot(f.points[q], rp[r]);
                        if (c > best) { best = c; pair = rpair[r]; }
                    }
                    if (pair != own)
                    {
                        f.points.RemoveRange(q, f.points.Count - q); f.rate.RemoveRange(q, f.rate.Count - q);
                        break;
                    }
                }
            }
            features.RemoveAll(f => f.type == FeatureType.FractureZone && f.points.Count < 2);

            static long Pair(int a, int b) => a < b ? ((long)a << 32) | (uint)b : ((long)b << 32) | (uint)a;
        }

        static TerrainFeature Line(FeatureType t, BoundaryChain c, List<BoundaryPoint> run, System.Func<BoundaryPoint, float> rate)
        {
            var f = new TerrainFeature { type = t, plateA = c.plateA, plateB = c.plateB };
            foreach (var q in run) { f.points.Add(q.position); f.rate.Add(rate(q)); }
            return f;
        }

        /// <summary>Runs shorter than MinRunPoints take the kind of the longer neighbouring run (repeated until stable).</summary>
        static void AbsorbShortRuns(int[] kind, bool closed)
        {
            int m = kind.Length;
            for (int iter = 0; iter < 8; iter++)
            {
                bool changed = false;
                int k0 = 0;
                while (k0 < m)
                {
                    int k1 = k0;
                    while (k1 + 1 < m && kind[k1 + 1] == kind[k0]) k1++;
                    int len = k1 - k0 + 1;
                    if (len < MinRunPoints && len < m)
                    {
                        int before = k0 > 0 ? k0 - 1 : (closed ? m - 1 : -1);
                        int after = k1 + 1 < m ? k1 + 1 : (closed ? 0 : -1);
                        int to = before >= 0 ? kind[before] : kind[after];
                        if (before >= 0 && after >= 0 && kind[after] != kind[before])
                            to = RunLength(kind, after) > RunLength(kind, before) ? kind[after] : kind[before];
                        if (to != kind[k0]) { for (int k = k0; k <= k1; k++) kind[k] = to; changed = true; }
                    }
                    k0 = k1 + 1;
                }
                if (!changed) break;
            }
        }

        static int RunLength(int[] kind, int at)
        {
            int a = at, b = at;
            while (a > 0 && kind[a - 1] == kind[at]) a--;
            while (b + 1 < kind.Length && kind[b + 1] == kind[at]) b++;
            return b - a + 1;
        }
    }
}
