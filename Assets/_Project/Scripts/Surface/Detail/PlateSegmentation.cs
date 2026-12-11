using System.Collections.Generic;
using Unity.Mathematics;

namespace PlanetGen.Surface.Detail
{
    /// <summary>
    /// Rigid plates fitted to the final velocity field (Docs/World/FINAL_DETAIL_PASS.md §4.1.1, option (b) of
    /// question 9; Experimental). The tectonics simulation deforms in broad zones; the detail pass places crisp
    /// boundaries inside those zones, between rigid plates, so ocean features can follow Earth's geometry. The plates
    /// elaborate on the simulation: they come from its velocities, and their boundaries lie where its strain is high.
    ///
    /// 1. Strain rate per vertex: mean |Δv| / length over its edges, smoothed over one ring.
    /// 2. Watershed: seeds at local strain minima; flood in order of strain, so regions meet on high-strain zones.
    /// 3. Merge: repeatedly merge the adjacent pair whose fitted rigid rotations move least relative to each other
    ///    along their shared boundary, while that is below <see cref="Settings.mergeMmYr"/>; then merge plates
    ///    smaller than <see cref="Settings.minPlateAreaFraction"/> into their most similar neighbour.
    /// 4. Each plate's Euler vector ω (rad/Myr) is the least-squares fit of v = ω × p over its vertices.
    /// Deterministic: fixed orders and index tie-breaks throughout.
    /// </summary>
    public sealed class PlateSegmentation
    {
        public struct Settings
        {
            public float mergeMmYr;              // merge neighbours whose relative motion is below this, mm/yr
            public float minPlateAreaFraction;   // plates smaller than this share of the surface are merged
            public static Settings Default => new Settings { mergeMmYr = 10f, minPlateAreaFraction = 0.004f };
        }

        public int[] plate;            // per vertex, 0 .. PlateCount-1
        public double3[] euler;        // per plate, rad/Myr
        public float[] area;           // per plate, share of the surface
        public float[] rmsMisfitMmYr;  // per plate: RMS of |v − ω × p|
        public int PlateCount => euler.Length;
        public int initialRegions;

        public static PlateSegmentation Run(float3[] pos, float3[] vel, MeshAdjacency adj, float radiusKm, Settings set)
        {
            int n = pos.Length;
            // ---- 1. strain rate
            var strain = new float[n];
            for (int i = 0; i < n; i++)
            {
                float sum = 0f; int c = 0;
                for (int k = adj.start[i]; k < adj.start[i + 1]; k++)
                {
                    int j = adj.nb[k];
                    float len = math.distance(pos[i], pos[j]);
                    if (len > 1e-9f) { sum += math.length(vel[i] - vel[j]) / len; c++; }
                }
                strain[i] = c > 0 ? sum / c : 0f;
            }
            var sm = new float[n];
            for (int i = 0; i < n; i++)
            {
                float sum = strain[i]; int c = 1;
                for (int k = adj.start[i]; k < adj.start[i + 1]; k++) { sum += strain[adj.nb[k]]; c++; }
                sm[i] = sum / c;
            }

            // ---- 2. watershed from local minima
            var label = new int[n];
            for (int i = 0; i < n; i++) label[i] = -1;
            int regions = 0;
            var queue = new SortedSet<(float h, int v)>();
            for (int i = 0; i < n; i++)
            {
                bool min = true;
                for (int k = adj.start[i]; k < adj.start[i + 1] && min; k++)
                {
                    int j = adj.nb[k];
                    if (sm[j] < sm[i] || (sm[j] == sm[i] && j < i)) min = false;
                }
                if (!min) continue;
                label[i] = regions++;
                queue.Add((sm[i], i));
            }
            while (queue.Count > 0)
            {
                var top = queue.Min; queue.Remove(top);
                int v = top.v;
                for (int k = adj.start[v]; k < adj.start[v + 1]; k++)
                {
                    int j = adj.nb[k];
                    if (label[j] >= 0) continue;
                    label[j] = label[v];
                    queue.Add((math.max(sm[j], top.h), j));
                }
            }

            // ---- 3. merge (union-find over regions; least-squares sums per region)
            var parent = new int[regions];
            var A = new double3x3[regions]; var B = new double3[regions]; var ar = new double[regions];
            for (int r = 0; r < regions; r++) parent[r] = r;
            for (int i = 0; i < n; i++)
            {
                double3 p = pos[i];
                int r = label[i];
                double w = adj.vertexArea[i];
                A[r] += w * (double3x3.identity - Outer(p, p));
                B[r] += w * math.cross(p, (double3)vel[i]);
                ar[r] += w;
            }
            int Find(int r) { while (parent[r] != r) { parent[r] = parent[parent[r]]; r = parent[r]; } return r; }
            double3 Omega(int r) => Solve(A[r], B[r], ar[r]);

            double total = 0; for (int r = 0; r < regions; r++) total += ar[r];
            double mergeRad = set.mergeMmYr / radiusKm;   // mm/yr = km/Myr → rad/Myr
            while (true)
            {
                // relative motion per adjacent pair: mean |(ωa − ωb) × m| over shared edges
                var pairs = new Dictionary<long, (double sum, int count)>();
                var om = new Dictionary<int, double3>();
                foreach (var e in adj.edges)
                {
                    int ra = Find(label[e.x]), rb = Find(label[e.y]);
                    if (ra == rb) continue;
                    if (!om.TryGetValue(ra, out var wa)) om[ra] = wa = Omega(ra);
                    if (!om.TryGetValue(rb, out var wb)) om[rb] = wb = Omega(rb);
                    double3 m = math.normalize((double3)pos[e.x] + pos[e.y]);
                    double rel = math.length(math.cross(wa - wb, m));
                    long key = ra < rb ? ((long)ra << 32) | (uint)rb : ((long)rb << 32) | (uint)ra;
                    pairs.TryGetValue(key, out var acc);
                    pairs[key] = (acc.sum + rel, acc.count + 1);
                }
                long best = -1; double bestRel = double.MaxValue;
                foreach (var kv in pairs)
                {
                    double rel = kv.Value.sum / kv.Value.count;
                    if (rel < bestRel || (rel == bestRel && kv.Key < best)) { bestRel = rel; best = kv.Key; }
                }
                if (best < 0 || bestRel >= mergeRad) break;
                // merge everything below the threshold this round, smallest first, each region at most once
                var order = new List<(double rel, long key)>();
                foreach (var kv in pairs) { double rel = kv.Value.sum / kv.Value.count; if (rel < mergeRad) order.Add((rel, kv.Key)); }
                order.Sort();
                var touched = new HashSet<int>();
                foreach (var (_, key) in order)
                {
                    int ra = (int)(key >> 32), rb = (int)(key & 0xffffffff);
                    if (!touched.Add(ra) || !touched.Add(rb)) continue;
                    Union(ra, rb);
                }
            }
            // small plates into the most similar neighbour
            while (true)
            {
                int small = -1; double smallArea = double.MaxValue;
                for (int r = 0; r < regions; r++)
                    if (Find(r) == r && ar[r] / total < set.minPlateAreaFraction && ar[r] < smallArea) { small = r; smallArea = ar[r]; }
                if (small < 0) break;
                var ws = Omega(small);
                int bestN = -1; double bestRel = double.MaxValue;
                foreach (var e in adj.edges)
                {
                    int ra = Find(label[e.x]), rb = Find(label[e.y]);
                    if (ra == rb || (ra != small && rb != small)) continue;
                    int other = ra == small ? rb : ra;
                    double rel = math.length(math.cross(ws - Omega(other), math.normalize((double3)pos[e.x] + pos[e.y])));
                    if (rel < bestRel || (rel == bestRel && other < bestN)) { bestRel = rel; bestN = other; }
                }
                if (bestN < 0) break;
                Union(small, bestN);
            }

            // ---- 4. compact labels, fit
            var id = new Dictionary<int, int>();
            var seg = new PlateSegmentation { plate = new int[n], initialRegions = regions };
            for (int i = 0; i < n; i++)
            {
                int r = Find(label[i]);
                if (!id.TryGetValue(r, out int k)) { k = id.Count; id[r] = k; }
                seg.plate[i] = k;
            }
            seg.euler = new double3[id.Count]; seg.area = new float[id.Count]; seg.rmsMisfitMmYr = new float[id.Count];
            foreach (var kv in id) { seg.euler[kv.Value] = Omega(kv.Key); seg.area[kv.Value] = (float)(ar[kv.Key] / total); }
            var mis = new double[id.Count]; var wsum = new double[id.Count];
            for (int i = 0; i < n; i++)
            {
                int k = seg.plate[i];
                double3 d = math.cross(seg.euler[k], (double3)pos[i]) - vel[i];
                mis[k] += adj.vertexArea[i] * math.lengthsq(d); wsum[k] += adj.vertexArea[i];
            }
            for (int k = 0; k < id.Count; k++) seg.rmsMisfitMmYr[k] = (float)(math.sqrt(mis[k] / math.max(wsum[k], 1e-30)) * radiusKm);
            return seg;

            void Union(int a, int b)
            {
                a = Find(a); b = Find(b);
                if (a == b) return;
                if (b < a) (a, b) = (b, a);
                parent[b] = a; A[a] += A[b]; B[a] += B[b]; ar[a] += ar[b];
            }
        }

        static double3x3 Outer(double3 a, double3 b) => new double3x3(a * b.x, a * b.y, a * b.z);

        /// <summary>Least-squares Euler vector: (Σ w(I − ppᵀ)) ω = Σ w p × v, lightly regularised for small regions.</summary>
        static double3 Solve(double3x3 A, double3 b, double area)
        {
            double eps = 1e-6 * math.max(area, 1e-12);
            return math.mul(math.inverse(A + eps * double3x3.identity), b);
        }

        /// <summary>Velocity of plate k at p (rad/Myr, tangent).</summary>
        public double3 Velocity(int k, double3 p) => math.cross(euler[k], p);
    }
}
