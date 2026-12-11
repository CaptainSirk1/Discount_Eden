using System.Collections.Generic;
using Unity.Mathematics;

namespace PlanetGen.Surface.Detail
{
    /// <summary>Relative motion across a plate boundary (Docs/World/FINAL_DETAIL_PASS.md §4.1.1).</summary>
    public enum BoundaryKind : byte
    {
        Inactive = 0,      // relative motion below the activity threshold
        Divergent = 1,     // plates move apart (ridge or rift)
        Convergent = 2,    // plates close (trench or collision)
        Transform = 3,     // plates slide past (motion within 30° of the boundary)
    }

    /// <summary>One resampled point of a boundary chain.</summary>
    public struct BoundaryPoint
    {
        public double3 position;      // unit sphere
        public double3 tangent;       // along the chain
        public double3 normal;        // tangent plane, pointing from plate A to plate B
        public float openingMmYr;     // relative motion of B away from A across the boundary (negative = closing)
        public float slipMmYr;        // relative motion along the boundary
        public BoundaryKind kind;
    }

    public sealed class BoundaryChain
    {
        public int plateA, plateB;    // plateA < plateB
        public bool closed;           // a loop (no junction), e.g. a plate inside another
        public List<BoundaryPoint> points = new List<BoundaryPoint>();
    }

    /// <summary>
    /// Plate boundaries as smooth, classified chains (FINAL_DETAIL_PASS.md §4.1.1, Experimental).
    /// 1. Dual graph: each mesh edge between two plates is a segment between the centroids of its two triangles; a
    ///    triangle touching three plates is a triple junction. Chains run between junctions, or close on themselves.
    /// 2. Smoothing: a few passes of Laplacian smoothing (junctions fixed) remove the mesh zigzag; then resampling at
    ///    <see cref="SpacingKm"/>.
    /// 3. Classification from the plates' rigid rotations, smoothed along the chain: obliquity under 30° →
    ///    transform, else divergent or convergent by the sign of the opening; below <see cref="ActiveMmYr"/> → inactive.
    /// </summary>
    public static class PlateBoundaries
    {
        public const float SpacingKm = 80f;
        public const float ActiveMmYr = 2f;
        public const float TransformObliquityDeg = 30f;
        const int SmoothPasses = 6;
        const int ClassWindow = 2;                 // ± samples for smoothing opening and slip

        public static List<BoundaryChain> Extract(float3[] pos, int[] tri, PlateSegmentation seg, float radiusKm)
        {
            int nt = tri.Length / 3;
            int[] plate = seg.plate;
            // edge → the two triangles sharing it
            var edgeTris = new Dictionary<long, int2>();
            for (int t = 0; t < nt; t++)
                for (int k = 0; k < 3; k++)
                {
                    int a = tri[t * 3 + k], b = tri[t * 3 + (k + 1) % 3];
                    if (plate[a] == plate[b]) continue;
                    long key = Key(a, b);
                    edgeTris[key] = edgeTris.TryGetValue(key, out var e) ? new int2(e.x, t) : new int2(t, -1);
                }
            // boundary edges per triangle
            var triEdges = new Dictionary<int, List<long>>();
            foreach (var kv in edgeTris)
                foreach (int t in new[] { kv.Value.x, kv.Value.y })
                {
                    if (t < 0) continue;
                    if (!triEdges.TryGetValue(t, out var l)) triEdges[t] = l = new List<long>(3);
                    l.Add(kv.Key);
                }
            foreach (var l in triEdges.Values) l.Sort();

            double3 Centroid(int t) => math.normalize((double3)pos[tri[t * 3]] + pos[tri[t * 3 + 1]] + pos[tri[t * 3 + 2]]);
            bool IsJunction(int t) => triEdges[t].Count == 3;

            var used = new HashSet<long>();
            var chains = new List<BoundaryChain>();
            var keys = new List<long>(edgeTris.Keys); keys.Sort();
            var starts = new List<int>(); foreach (var t in triEdges.Keys) if (IsJunction(t)) starts.Add(t);
            starts.Sort();

            // open chains from junctions, then closed loops from any unused edge
            foreach (int j in starts)
                foreach (long e in triEdges[j])
                    if (!used.Contains(e)) chains.Add(Walk(j, e, false));
            foreach (long e in keys)
                if (!used.Contains(e)) chains.Add(Walk(edgeTris[e].x, e, true));

            foreach (var c in chains) Finish(c);
            return chains;

            BoundaryChain Walk(int t0, long e0, bool loop)
            {
                var nodes = new List<double3> { Centroid(t0) };
                var c = new BoundaryChain { closed = loop };
                int a = (int)(e0 >> 32), b = (int)(e0 & 0xffffffff);
                int pa = plate[a], pb = plate[b];
                c.plateA = math.min(pa, pb); c.plateB = math.max(pa, pb);
                // orientation: the normal points from A's vertex to B's vertex of the first edge
                int va = pa == c.plateA ? a : b, vb = va == a ? b : a;
                double3 firstAB = (double3)pos[vb] - pos[va];
                int t = t0; long e = e0;
                while (true)
                {
                    used.Add(e);
                    var tt = edgeTris[e];
                    int next = tt.x == t ? tt.y : tt.x;
                    if (next < 0) break;
                    nodes.Add(Centroid(next));
                    t = next;
                    if (IsJunction(t)) break;
                    long ne = -1;
                    foreach (long x in triEdges[t]) if (x != e) { ne = x; break; }
                    if (ne < 0 || used.Contains(ne)) break;   // loop closed
                    e = ne;
                }
                // smooth (endpoints fixed unless closed)
                int m = nodes.Count;
                for (int pass = 0; pass < SmoothPasses && m > 2; pass++)
                {
                    var sm = new List<double3>(nodes);
                    for (int k = 0; k < m; k++)
                    {
                        bool end = k == 0 || k == m - 1;
                        if (end && !loop) continue;
                        double3 prev = nodes[(k - 1 + m) % m], nxt = nodes[(k + 1) % m];
                        sm[k] = math.normalize(nodes[k] + 0.5 * (0.5 * (prev + nxt) - nodes[k]));
                    }
                    nodes = sm;
                }
                // resample
                double step = SpacingKm / radiusKm;
                var pts = Resample(nodes, step, loop);
                // tangent, normal
                for (int k = 0; k < pts.Count; k++)
                {
                    double3 p = pts[k];
                    double3 prev = k > 0 ? pts[k - 1] : (loop ? pts[pts.Count - 1] : p);
                    double3 nxt = k < pts.Count - 1 ? pts[k + 1] : (loop ? pts[0] : p);
                    double3 tg = nxt - prev; tg -= p * math.dot(tg, p);
                    tg = math.normalizesafe(tg, math.normalize(math.cross(p, new double3(0, 1, 0.1))));
                    double3 nr = math.cross(p, tg);
                    c.points.Add(new BoundaryPoint { position = p, tangent = tg, normal = nr });
                }
                // orient normals A → B
                if (c.points.Count > 0 && math.dot(c.points[0].normal, firstAB) < 0)
                    for (int k = 0; k < c.points.Count; k++) { var q = c.points[k]; q.normal = -q.normal; c.points[k] = q; }
                return c;
            }

            void Finish(BoundaryChain c)
            {
                int m = c.points.Count;
                var open = new float[m]; var slip = new float[m];
                for (int k = 0; k < m; k++)
                {
                    var q = c.points[k];
                    double3 rel = seg.Velocity(c.plateB, q.position) - seg.Velocity(c.plateA, q.position);
                    open[k] = (float)(math.dot(rel, q.normal) * radiusKm);
                    slip[k] = (float)(math.dot(rel, q.tangent) * radiusKm);
                }
                for (int k = 0; k < m; k++)
                {
                    float so = 0f, ss = 0f; int cnt = 0;
                    for (int d = -ClassWindow; d <= ClassWindow; d++)
                    {
                        int j = k + d;
                        if (c.closed) j = (j % m + m) % m; else if (j < 0 || j >= m) continue;
                        so += open[j]; ss += slip[j]; cnt++;
                    }
                    so /= cnt; ss /= cnt;
                    var q = c.points[k];
                    q.openingMmYr = open[k]; q.slipMmYr = slip[k];
                    float speed = math.sqrt(so * so + ss * ss);
                    float obliq = math.degrees(math.atan2(math.abs(so), math.abs(ss)));
                    q.kind = speed < ActiveMmYr ? BoundaryKind.Inactive
                           : obliq < TransformObliquityDeg ? BoundaryKind.Transform
                           : so > 0f ? BoundaryKind.Divergent : BoundaryKind.Convergent;
                    c.points[k] = q;
                }
            }
        }

        static long Key(int a, int b) => a < b ? ((long)a << 32) | (uint)b : ((long)b << 32) | (uint)a;

        static List<double3> Resample(List<double3> nodes, double step, bool loop)
        {
            var outp = new List<double3>();
            if (nodes.Count == 0) return outp;
            var path = new List<double3>(nodes);
            if (loop) path.Add(nodes[0]);
            outp.Add(path[0]);
            double carry = 0;
            for (int k = 0; k + 1 < path.Count; k++)
            {
                double3 a = path[k], b = path[k + 1];
                double len = math.acos(math.clamp(math.dot(a, b), -1.0, 1.0));
                double s = step - carry;
                while (s <= len)
                {
                    double f = len > 0 ? s / len : 0;
                    outp.Add(Slerp(a, b, f, len));
                    s += step;
                }
                carry = len - (s - step);
            }
            if (!loop && math.lengthsq(outp[outp.Count - 1] - path[path.Count - 1]) > 1e-18) outp.Add(path[path.Count - 1]);
            if (loop && outp.Count > 1 && math.acos(math.clamp(math.dot(outp[outp.Count - 1], outp[0]), -1.0, 1.0)) < 0.3 * step)
                outp.RemoveAt(outp.Count - 1);
            return outp;
        }

        static double3 Slerp(double3 a, double3 b, double f, double angle)
        {
            if (angle < 1e-9) return a;
            double s = math.sin(angle);
            return math.normalize(a * (math.sin((1 - f) * angle) / s) + b * (math.sin(f * angle) / s));
        }
    }
}
