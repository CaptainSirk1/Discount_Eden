using System.Collections.Generic;
using System.Text;
using PlanetGen.Surface.Detail;
using PlanetGen.Tectonics;

namespace PlanetGen.Surface.EditorTools
{
    /// <summary>
    /// Drainage structure of a surface, climate-free (FINAL_DETAIL_PASS.md §4.3.1–4.3.3, §9 question 11): area-only
    /// routing from the ocean (priority flood, steepest descent on the filled surface), basins by mouth. Reports land
    /// area, the largest and five largest basins as shares of the land (Earth ~4.7% and ~14%), land flooded deeper than
    /// 50 m (closed depressions), land height percentiles, and mean land height by distance from the coast in mesh
    /// steps (a dome rises steadily inland). For tuning from scripts; nothing is changed.
    /// </summary>
    public static class DrainageMetrics
    {
        public static string Measure(GeologicalSnapshot s, float[] elevKm, float seaKm) => Measure(s, elevKm, seaKm, null);

        /// <param name="basinOut">If given (length = vertex count), receives each vertex's basin id (the ocean vertex its
        /// water reaches; an ocean vertex is its own) for <see cref="RenderBasins"/>.</param>
        public static string Measure(GeologicalSnapshot s, float[] elevKm, float seaKm, int[] basinOut)
        {
            int n = s.VertexCount; float R = s.header.physicalRadiusKm;
            var adj = new MeshAdjacency(s.position, s.triangles);
            var area = new float[n];
            for (int i = 0; i < n; i++) area[i] = adj.vertexArea[i] * R * R;
            var e = elevKm;
            var ocean = Hydrology.OceanMask(e, area, adj, seaKm);
            var fill = new float[n]; var recv = new int[n]; var done = new bool[n]; var order = new List<int>(n);
            var heap = new SortedSet<(float, int)>();
            for (int i = 0; i < n; i++) { fill[i] = float.MaxValue; recv[i] = -1; if (ocean[i]) { fill[i] = e[i]; heap.Add((e[i], i)); } }
            while (heap.Count > 0)
            {
                var top = heap.Min; heap.Remove(top); int v = top.Item2;
                if (done[v]) continue;
                done[v] = true; order.Add(v);
                for (int k = adj.start[v]; k < adj.start[v + 1]; k++)
                {
                    int u = adj.nb[k];
                    if (done[u]) continue;
                    float lu = System.Math.Max(e[u], fill[v]);
                    if (lu < fill[u]) { if (fill[u] != float.MaxValue) heap.Remove((fill[u], u)); fill[u] = lu; recv[u] = v; heap.Add((lu, u)); }
                }
            }
            foreach (int v in order)
            {
                if (ocean[v]) continue;
                float best = 0f;
                for (int k = adj.start[v]; k < adj.start[v + 1]; k++)
                {
                    int u = adj.nb[k];
                    if (fill[u] >= fill[v]) continue;
                    if (fill[v] - fill[u] > best) { best = fill[v] - fill[u]; recv[v] = u; }
                }
            }
            var basin = new int[n]; double land = 0; var ba = new Dictionary<int, double>();
            foreach (int v in order)
            {
                basin[v] = ocean[v] || recv[v] < 0 ? v : basin[recv[v]];
                if (ocean[v]) continue;
                land += area[v];
                ba.TryGetValue(basin[v], out double a); ba[basin[v]] = a + area[v];
            }
            if (basinOut != null) for (int i = 0; i < n; i++) basinOut[i] = ocean[i] ? -1 : basin[i];
            var l = new List<double>(ba.Values); l.Sort((a, b) => b.CompareTo(a));
            double t5 = 0; for (int i = 0; i < System.Math.Min(5, l.Count); i++) t5 += l[i];
            var lh = new List<float>(); double flooded = 0;
            for (int i = 0; i < n; i++)
            {
                if (ocean[i]) continue;
                lh.Add(e[i] - seaKm);
                if (fill[i] - e[i] > 0.05f) flooded += area[i];
            }
            lh.Sort();
            var hop = new int[n]; var q = new Queue<int>();
            for (int i = 0; i < n; i++) { hop[i] = ocean[i] ? 0 : -1; if (ocean[i]) q.Enqueue(i); }
            while (q.Count > 0)
            {
                int v = q.Dequeue();
                for (int k = adj.start[v]; k < adj.start[v + 1]; k++) { int u = adj.nb[k]; if (hop[u] < 0) { hop[u] = hop[v] + 1; q.Enqueue(u); } }
            }
            var hs = new double[12]; var hc = new int[12];
            for (int i = 0; i < n; i++) if (hop[i] > 0) { int b = System.Math.Min(hop[i], 11); hs[b] += e[i] - seaKm; hc[b]++; }
            var sb = new StringBuilder();
            sb.Append($"land {land:0.00e0} km², largest basin {100 * l[0] / land:0.0}%, five largest {100 * t5 / land:0.0}%, " +
                      $"flooded >50 m {100 * flooded / land:0.0}%, height p10/50/90 {lh[lh.Count / 10]:0.00}/{lh[lh.Count / 2]:0.00}/" +
                      $"{lh[lh.Count * 9 / 10]:0.00} km; by steps from the coast:");
            for (int b = 1; b < 12; b++) if (hc[b] > 0) sb.Append($" {hs[b] / hc[b]:0.00}");
            return sb.ToString();
        }

        /// <summary>Equirectangular PNG (1024×512) of the basins from <see cref="Measure"/>'s basinOut (−1 = ocean),
        /// shaded by height above sea level; for comparing surfaces from scripts.</summary>
        public static void RenderBasins(GeologicalSnapshot s, float[] elevKm, float seaKm, int[] basin, string path)
        {
            const int W = 1024, H = 512;
            var sampler = new GeologySampler(s);
            var tri = s.triangles;
            var px = new UnityEngine.Color32[W * H];
            var sea = new UnityEngine.Color(0.1f, 0.16f, 0.3f);
            for (int y = 0; y < H; y++)
            {
                float lat = ((y + 0.5f) / H - 0.5f) * Unity.Mathematics.math.PI;
                for (int x = 0; x < W; x++)
                {
                    float lon = ((x + 0.5f) / W) * 2f * Unity.Mathematics.math.PI - Unity.Mathematics.math.PI;
                    var p = new Unity.Mathematics.float3(Unity.Mathematics.math.cos(lat) * Unity.Mathematics.math.cos(lon),
                        Unity.Mathematics.math.sin(lat), Unity.Mathematics.math.cos(lat) * Unity.Mathematics.math.sin(lon));
                    int k = y * W + x;
                    if (!sampler.Locate(p, out int t, out var w)) { px[k] = new UnityEngine.Color32(255, 0, 255, 255); continue; }
                    int a = tri[t * 3], b = tri[t * 3 + 1], c = tri[t * 3 + 2];
                    int v = w.x >= w.y && w.x >= w.z ? a : w.y >= w.z ? b : c;
                    if (basin[v] < 0) { px[k] = sea; continue; }
                    uint h = (uint)basin[v] * 2654435761u; h ^= h >> 15; h *= 2246822519u; h ^= h >> 13;
                    var col = UnityEngine.Color.HSVToRGB((h & 1023) / 1023f, 0.45f, 0.85f);
                    float e = w.x * elevKm[a] + w.y * elevKm[b] + w.z * elevKm[c] - seaKm;
                    px[k] = UnityEngine.Color.Lerp(col * 0.55f, col, Unity.Mathematics.math.saturate(e / 1.5f));
                }
            }
            var tex = new UnityEngine.Texture2D(W, H, UnityEngine.TextureFormat.RGBA32, false);
            tex.SetPixels32(px); tex.Apply();
            System.IO.File.WriteAllBytes(path, UnityEngine.ImageConversion.EncodeToPNG(tex));
            UnityEngine.Object.DestroyImmediate(tex);
        }
    }
}
