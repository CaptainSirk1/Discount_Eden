using System;
using System.Collections.Generic;
using Unity.Mathematics;

namespace PlanetGen.Tectonics
{
    /// <summary>All contract fields at one point (Docs/Tectonics/GEOLOGICAL_OUTPUT.md §3), interpolated by
    /// <see cref="GeologySampler"/>. Fields absent from the snapshot (older minor versions) are 0, or as noted.</summary>
    public struct GeologicalSample
    {
        public int triangle;                 // index of the containing triangle (into triangles / 3)
        public float3 weights;               // barycentric weights of its corners, sum 1
        public float crustThicknessKm, felsicFraction, crustAgeMyr;
        public float3 velocityRadPerMyr;     // tangent at the sample point
        public FaultType faultType;
        public float faultActivity;
        public float3 faultStrike;           // unit tangent (sign arbitrary), or 0 where the corners' strikes cancel
        public float damage, orogeny, extension, arcVolcanism, shear, plumeExposure;
        public float3 materialCoord;         // unit vector
        public float4 provenance;            // sums to 1
        public float metamorphicGrade;
        public float lastOrogenyMyr;         // -1 = never (also when the field is absent)
    }

    /// <summary>
    /// The contract's read-only sampler (§2, item 4): finds the spherical triangle containing a direction and
    /// interpolates every field by its rule (§3). Consumers should sample instead of walking the mesh, so its
    /// resolution and layout can change without breaking them.
    ///
    /// Point location: a coarse latitude-longitude grid gives a starting vertex, then a walk across triangle edges
    /// reaches the containing triangle (a few steps). Weights are those of the central projection of the point onto the
    /// triangle's plane, so the interpolation is continuous across edges. Managed code, safe to call from several
    /// threads (no shared mutable state). Experimental (2026-12-11); a Burst-friendly version can follow when an LOD
    /// system needs one.
    /// </summary>
    public sealed class GeologySampler
    {
        readonly GeologicalSnapshot _s;
        readonly int[] _tri;          // 3 per triangle
        readonly int[] _adj;          // 3 per triangle: neighbour across edge (k, k+1), -1 if none
        readonly int[] _vertTri;      // one triangle per vertex
        readonly int[] _grid;         // start vertex per grid cell
        readonly int _gw, _gh;

        public GeologicalSnapshot Snapshot => _s;

        public GeologySampler(GeologicalSnapshot snapshot)
        {
            _s = snapshot ?? throw new ArgumentNullException(nameof(snapshot));
            string err = snapshot.Validate();
            if (err != null) throw new ArgumentException("Snapshot is inconsistent: " + err);
            _tri = snapshot.triangles;
            int nt = _tri.Length / 3, n = snapshot.VertexCount;

            // edge adjacency
            _adj = new int[_tri.Length];
            var edges = new Dictionary<long, int>(_tri.Length);
            for (int c = 0; c < _tri.Length; c++)
            {
                int t = c / 3, a = _tri[c], b = _tri[t * 3 + (c + 1) % 3];
                _adj[c] = -1;
                edges[(long)a * n + b] = c;
            }
            for (int c = 0; c < _tri.Length; c++)
            {
                int t = c / 3, a = _tri[c], b = _tri[t * 3 + (c + 1) % 3];
                if (edges.TryGetValue((long)b * n + a, out int o)) _adj[c] = o / 3;
            }
            _vertTri = new int[n];
            for (int i = 0; i < n; i++) _vertTri[i] = -1;
            for (int c = 0; c < _tri.Length; c++) if (_vertTri[_tri[c]] < 0) _vertTri[_tri[c]] = c / 3;

            // start grid: about one vertex per cell
            _gh = math.clamp((int)math.sqrt(n / 8f), 8, 512); _gw = _gh * 2;   // ~4 vertices per cell
            _grid = new int[_gw * _gh];
            var best = new float[_grid.Length];
            for (int k = 0; k < _grid.Length; k++) { _grid[k] = -1; best[k] = -2f; }
            for (int i = 0; i < n; i++)
            {
                int k = Cell(snapshot.position[i]);
                float3 centre = CellCentre(k);
                float d = math.dot(snapshot.position[i], centre);
                if (d > best[k]) { best[k] = d; _grid[k] = i; }
            }
            // empty cells (small polar cells, sparse meshes) take a neighbour's vertex: only the walk's length depends on
            // the start, never the result. Along each row (wrapping), then whole empty rows from the nearest filled row.
            var rowFilled = new bool[_gh];
            for (int y = 0; y < _gh; y++)
            {
                int last = -1;
                for (int pass = 0; pass < 2; pass++)
                    for (int x = 0; x < _gw; x++)
                    {
                        int k = y * _gw + x;
                        if (_grid[k] >= 0) last = _grid[k]; else if (last >= 0) _grid[k] = last;
                    }
                rowFilled[y] = last >= 0;
            }
            for (int y = 0; y < _gh; y++)
            {
                if (rowFilled[y]) continue;
                int src = -1;
                for (int d = 1; d < _gh && src < 0; d++)
                {
                    if (y - d >= 0 && rowFilled[y - d]) src = y - d;
                    else if (y + d < _gh && rowFilled[y + d]) src = y + d;
                }
                for (int x = 0; x < _gw; x++) _grid[y * _gw + x] = src >= 0 ? _grid[src * _gw + x] : 0;
            }
        }

        int Cell(float3 p)
        {
            float lat = math.asin(math.clamp(p.y, -1f, 1f)), lon = math.atan2(p.z, p.x);
            int x = math.clamp((int)((lon / (2f * math.PI) + 0.5f) * _gw), 0, _gw - 1);
            int y = math.clamp((int)((lat / math.PI + 0.5f) * _gh), 0, _gh - 1);
            return y * _gw + x;
        }

        float3 CellCentre(int k)
        {
            int x = k % _gw, y = k / _gw;
            float lon = ((x + 0.5f) / _gw - 0.5f) * 2f * math.PI, lat = ((y + 0.5f) / _gh - 0.5f) * math.PI;
            return new float3(math.cos(lat) * math.cos(lon), math.sin(lat), math.cos(lat) * math.sin(lon));
        }

        /// <summary>Finds the triangle containing the direction p (any length, not zero) and its barycentric weights.</summary>
        public bool Locate(float3 p, out int triangle, out float3 weights)
        {
            p = math.normalize(p);
            var P = _s.position;
            int t = _vertTri[_grid[Cell(p)]];
            int limit = 64 + (int)math.sqrt(_tri.Length / 3);
            for (int step = 0; step < limit && t >= 0; step++)
            {
                float3 a = P[_tri[t * 3]], b = P[_tri[t * 3 + 1]], c = P[_tri[t * 3 + 2]];
                // signed volumes: >= 0 when p is on the inner side of each edge (CCW from outside)
                float wa = math.dot(p, math.cross(b, c)), wb = math.dot(p, math.cross(c, a)), wc = math.dot(p, math.cross(a, b));
                // leave across the most violated edge (edge k is opposite corner k+2: ab -> c, bc -> a, ca -> b)
                float m = math.min(wa, math.min(wb, wc));
                if (m >= -1e-9f)
                {
                    triangle = t;
                    float sum = wa + wb + wc;
                    weights = sum > 0f ? math.max(new float3(wa, wb, wc), 0f) / sum : new float3(1f / 3f);
                    weights /= math.csum(weights);
                    return true;
                }
                int edge = m == wc ? 0 : m == wa ? 1 : 2;   // ab, bc, ca
                t = _adj[t * 3 + edge];
            }
            return LocateBruteForce(p, out triangle, out weights);
        }

        bool LocateBruteForce(float3 p, out int triangle, out float3 weights)
        {
            var P = _s.position;
            float bestMin = float.MinValue; triangle = -1; weights = default;
            for (int t = 0; t < _tri.Length / 3; t++)
            {
                float3 a = P[_tri[t * 3]], b = P[_tri[t * 3 + 1]], c = P[_tri[t * 3 + 2]];
                if (math.dot(p, a + b + c) <= 0f) continue;   // far side of the sphere
                float wa = math.dot(p, math.cross(b, c)), wb = math.dot(p, math.cross(c, a)), wc = math.dot(p, math.cross(a, b));
                float m = math.min(wa, math.min(wb, wc));
                if (m > bestMin)
                {
                    bestMin = m; triangle = t;
                    float3 w = math.max(new float3(wa, wb, wc), 0f); float s = math.csum(w);
                    weights = s > 0f ? w / s : new float3(1f / 3f);
                }
            }
            return triangle >= 0;
        }

        /// <summary>Every contract field at the direction p (§3 interpolation rules).</summary>
        public GeologicalSample Sample(float3 p)
        {
            var r = new GeologicalSample { lastOrogenyMyr = -1f };
            if (!Locate(p, out int t, out float3 w)) return r;
            p = math.normalize(p);
            int a = _tri[t * 3], b = _tri[t * 3 + 1], c = _tri[t * 3 + 2];
            r.triangle = t; r.weights = w;
            var s = _s;

            float L(float[] f) => f == null ? 0f : f[a] * w.x + f[b] * w.y + f[c] * w.z;
            float3 L3(float3[] f) => f == null ? float3.zero : f[a] * w.x + f[b] * w.y + f[c] * w.z;
            float3 Tangent(float3 v) => v - math.dot(v, p) * p;

            r.crustThicknessKm = L(s.crustThicknessKm);
            r.felsicFraction = L(s.felsicFraction);
            r.crustAgeMyr = L(s.crustAgeMyr);
            r.velocityRadPerMyr = Tangent(L3(s.velocityRadPerMyr));
            r.faultActivity = L(s.faultActivity);
            r.damage = L(s.damage); r.orogeny = L(s.orogeny); r.extension = L(s.extension);
            r.arcVolcanism = L(s.arcVolcanism); r.shear = L(s.shear); r.plumeExposure = L(s.plumeExposure);
            r.metamorphicGrade = L(s.metamorphicGrade);

            // fault type: from the corner with the highest fault activity
            if (s.faultType != null)
            {
                int k = a; float fa = s.faultActivity != null ? s.faultActivity[a] : 0f;
                if (s.faultActivity != null)
                {
                    if (s.faultActivity[b] > fa) { k = b; fa = s.faultActivity[b]; }
                    if (s.faultActivity[c] > fa) { k = c; }
                }
                r.faultType = (FaultType)s.faultType[k];
            }
            // fault strike: sign-aligned to the heaviest corner, averaged, re-projected, normalised
            if (s.faultStrike != null)
            {
                int h = w.x >= w.y && w.x >= w.z ? a : w.y >= w.z ? b : c;
                float3 refS = s.faultStrike[h], sum = 0f;
                sum += Align(s.faultStrike[a], refS) * w.x; sum += Align(s.faultStrike[b], refS) * w.y; sum += Align(s.faultStrike[c], refS) * w.z;
                sum = Tangent(sum);
                float len = math.length(sum);
                r.faultStrike = len > 1e-6f ? sum / len : float3.zero;
            }
            // material coordinate: normalised lerp
            r.materialCoord = s.materialCoord != null ? math.normalizesafe(L3(s.materialCoord), p) : p;
            // provenance: linear, renormalised
            if (s.provenance != null)
            {
                float4 pr = s.provenance[a] * w.x + s.provenance[b] * w.y + s.provenance[c] * w.z;
                float sp = math.csum(pr);
                r.provenance = sp > 0f ? pr / sp : new float4(1f, 0f, 0f, 0f);
            }
            else r.provenance = new float4(1f, 0f, 0f, 0f);
            // last orogeny: linear between recorded corners; -1 when most of the weight is unrecorded
            if (s.lastOrogenyMyr != null)
            {
                float3 lo = new float3(s.lastOrogenyMyr[a], s.lastOrogenyMyr[b], s.lastOrogenyMyr[c]);
                float3 has = math.select(float3.zero, new float3(1f), lo >= 0f);
                float wh = math.csum(w * has);
                r.lastOrogenyMyr = wh >= 0.5f ? math.csum(lo * w * has) / wh : -1f;
            }
            return r;
        }

        static float3 Align(float3 v, float3 reference) => math.dot(v, reference) < 0f ? -v : v;
    }
}
