using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using PlanetGen.Surface;
using PlanetGen.Surface.Detail;
using PlanetGen.Tectonics;
using PlanetGen.Tectonics.MeshSim;
using Unity.Mathematics;
using UnityEditor;
using UnityEngine;

namespace PlanetGen.World.EditorTools
{
    /// <summary>
    /// Erosion prototype (FINAL_DETAIL_PASS.md §4.6, editor-only experiment, nothing in the game uses it): the shown
    /// final planet's smooth base sampled onto a cube-sphere grid, then landscape evolution on it: stream-power
    /// incision (implicit, Braun and Willett 2013) along steepest-descent routing over an epsilon-filled surface
    /// (priority flood, so every cell drains to the sea), hillslope diffusion, and sediment filling closed basins
    /// toward their spill level. Erodibility and diffusivity by terrain style. Renders the same regions as
    /// TerrainCompare.RenderRegions and roughness statistics by style for comparison with Earth.
    /// Units: km, km², Myr.
    /// </summary>
    public static class ErosionPrototype
    {
        public sealed class Settings
        {
            public int N = 512;                  // cells per cube-face side (512: ~19 km, 1024: ~10 km)
            public int Iterations = 100;
            public float DtMyr = 0.2f;
            public float K = 0.05f;              // stream power: rate = K·A^m·S (km/Myr, A in km²)
            public float M = 0.5f;
            public float D = 3f;                 // hillslope diffusion, km²/Myr (the grid's sub-cell slope processes)
            public float FillPerIteration = 0.05f; // share of a closed basin's depth below spill filled per iteration
            public float NoiseKm = 0.02f;        // initial roughness that seeds the channels
            public uint Seed = 1u;
            public bool Restore = true;          // uplift balancing erosion at the mesh's scale
            public float CapRelief = 0.3f;       // < 0: no cap
            public float BeltK = 1f;             // extra erodibility of active belts (young orogens, arcs, strike-slip)
            public float BeltCap = 1f;           // and of their restoring cap (× CapRelief): room for higher crests
            public bool StyleUplift = true;      // scale that uplift by the terrain style (none on cratons)
            public float FlowExponent = 2f;      // multiple flow directions: share ∝ slope^this (0: steepest descent only)
            public float RainRefMmYr = 700f;     // precipitation at which the discharge equals the drainage area
            public float G = 1f;                 // deposition (Yuan et al. 2019): rate G·Qs/Q; 0 = detachment-limited only
        }

        public sealed class Grid
        {
            public int N, Count;
            public float R;
            public float[] h, h0, area, K, D;
            public float[] cap;       // km: the most restoring may lift a cell to (start + CapRelief × local relief amplitude)
            public float[] U;         // share of the mesh-scale restoring (tectonic uplift) a cell gets: 1 in active belts, 0 on cratons
            public float[] rain;      // runoff weight: formation precipitation / RainRefMmYr (water, not area, cuts valleys)
            public int[] nb;          // 8 per cell
            public int[] cellTri;     // the mesh triangle of each cell (the base's own, at its warped position)
            public float3[] cellW;    // and the cell's barycentric weights in it
            public int[] tri;         // the mesh's triangles (3 per triangle)
            public int vertexCount;
            public float[] nbDist;    // km, 8 per cell
            public float3[] dir;
            public float sea;
            public string log = "";
        }

        static Grid _last;
        public static Grid Last => _last;

        // cube faces: normal, U, V (point = normalize(n + u·U + v·V)), equiangular u = tan(a)
        static readonly float3[] FN = { new(1, 0, 0), new(-1, 0, 0), new(0, 1, 0), new(0, -1, 0), new(0, 0, 1), new(0, 0, -1) };
        static readonly float3[] FU = { new(0, 0, -1), new(0, 0, 1), new(1, 0, 0), new(1, 0, 0), new(1, 0, 0), new(-1, 0, 0) };
        static readonly float3[] FV = { new(0, 1, 0), new(0, 1, 0), new(0, 0, -1), new(0, 0, 1), new(0, 1, 0), new(0, 1, 0) };

        static float3 CellDir(int f, double ci, double cj, int N)
        {
            double a = (math.PI / 4) * (2 * (ci + 0.5) / N - 1), b = (math.PI / 4) * (2 * (cj + 0.5) / N - 1);
            return math.normalize(FN[f] + (float)math.tan(a) * FU[f] + (float)math.tan(b) * FV[f]);
        }

        /// <summary>Face and continuous cell coordinates of a direction.</summary>
        static void ToCell(float3 p, int N, out int f, out double ci, out double cj)
        {
            float3 a = math.abs(p);
            f = a.x >= a.y && a.x >= a.z ? (p.x > 0 ? 0 : 1) : a.y >= a.z ? (p.y > 0 ? 2 : 3) : (p.z > 0 ? 4 : 5);
            double dn = math.dot(p, FN[f]);
            double u = math.dot(p, FU[f]) / dn, v = math.dot(p, FV[f]) / dn;
            ci = (math.atan(u) / (math.PI / 4) + 1) * N / 2 - 0.5;
            cj = (math.atan(v) / (math.PI / 4) + 1) * N / 2 - 0.5;
        }

        static int Index(int f, int i, int j, int N) => (f * N + j) * N + i;

        /// <summary>Bilinear height at a direction (km); clamped at face edges.</summary>
        public static float Sample(Grid g, double3 d) => Sample(g, g.h, d);

        public static float SampleInitial(Grid g, double3 d) => Sample(g, g.h0, d);

        static float Sample(Grid g, float[] h, double3 d)
        {
            ToCell((float3)d, g.N, out int f, out double ci, out double cj);
            int i0 = (int)math.floor(ci), j0 = (int)math.floor(cj);
            float fx = (float)(ci - i0), fy = (float)(cj - j0);
            float a = h[CellAt(f, i0, j0, g.N)], b = h[CellAt(f, i0 + 1, j0, g.N)];
            float c = h[CellAt(f, i0, j0 + 1, g.N)], e = h[CellAt(f, i0 + 1, j0 + 1, g.N)];
            return math.lerp(math.lerp(a, b, fx), math.lerp(c, e, fx), fy);
        }

        /// <summary>Cell index of (i, j) on face f, continued onto the neighbouring face beyond the edge (no seam).</summary>
        static int CellAt(int f, int i, int j, int N)
        {
            if (i >= 0 && i < N && j >= 0 && j < N) return Index(f, i, j, N);
            ToCell(CellDir(f, i, j, N), N, out int f2, out double ci, out double cj);
            return Index(f2, math.clamp((int)math.round(ci), 0, N - 1), math.clamp((int)math.round(cj), 0, N - 1), N);
        }

        static float StyleK(TerrainStyle s) => s switch
        {
            // erodibility: young, fractured and uplifting rock cuts fast; old crystalline shields and flat-lying platform
            // strata resist (with their low slopes, why Earth's cratons stay flat)
            TerrainStyle.YoungOrogen => 1f, TerrainStyle.ContinentalArc => 1f, TerrainStyle.IslandArc => 1f,
            TerrainStyle.StrikeSlip => 0.8f, TerrainStyle.Rift => 0.7f, TerrainStyle.OldOrogen => 0.5f,
            TerrainStyle.Plateau => 0.3f, TerrainStyle.Shield => 0.15f, TerrainStyle.Platform => 0.12f, _ => 0.4f,
        };

        static float StyleU(TerrainStyle s) => s switch
        {
            // how much of its erosion a style's crust makes up by uplift: active belts and plateaus keep their height,
            // stable cratons (shields, platforms) are not uplifted and simply wear down; restoring them made every
            // lowland coast, where erosion concentrates, rise into a rim
            TerrainStyle.YoungOrogen => 1f, TerrainStyle.ContinentalArc => 1f, TerrainStyle.IslandArc => 1f,
            TerrainStyle.Plateau => 1f, TerrainStyle.StrikeSlip => 0.7f, TerrainStyle.Rift => 0.6f,
            TerrainStyle.OldOrogen => 0.4f, TerrainStyle.Shield => 0f, TerrainStyle.Platform => 0f, _ => 0.2f,
        };

        static float StyleD(TerrainStyle s) => s switch
        {
            TerrainStyle.YoungOrogen => 0.5f, TerrainStyle.ContinentalArc => 0.6f, TerrainStyle.IslandArc => 0.6f,
            TerrainStyle.StrikeSlip => 0.8f, TerrainStyle.Rift => 0.8f, TerrainStyle.OldOrogen => 2.5f,
            TerrainStyle.Plateau => 1.2f, TerrainStyle.Shield => 2.5f, TerrainStyle.Platform => 3f, _ => 1.5f,
        };

        /// <summary>Builds the grid from the shown final planet (main thread: reads the planet), then erodes it on a
        /// worker thread. Poll <see cref="Last"/>.log, or wait on the returned task.</summary>
        public static Task<Grid> Start(Settings st)
        {
            var planet = Object.FindAnyObjectByType<PlanetTectonicsMesh>();
            var env = planet.GetComponent<PlanetEnvironment>();
            var I = env.ElevationInputs;
            var fn = new ElevationFunction(new GeologySampler(planet.FinalSnapshot), env.Terrain, I);
            var fd = env.FinalDetail;
            // the hydrology's sea level: the environment's may not be updated yet right after a load
            float R = (float)fn.RadiusKm, sea = fd.header.hasHydrology ? fd.header.hydroSeaLevelKm : env.SeaLevelKm;
            return Task.Run(() =>
            {
                var g = Build(st, fn, I, fd, R, sea);
                _last = g;
                Erode(g, st);
                return g;
            });
        }

        static Grid Build(Settings st, ElevationFunction fn, ElevationInputs I, TerrainDescriptors fd, float R, float sea)
        {
            var sw = System.Diagnostics.Stopwatch.StartNew();
            int N = st.N, n = 6 * N * N;
            var g = new Grid
            {
                N = N, Count = n, R = R, sea = sea, h = new float[n], h0 = new float[n], area = new float[n], K = new float[n],
                D = new float[n], nb = new int[n * 8], nbDist = new float[n * 8], dir = new float3[n],
                cellTri = new int[n], cellW = new float3[n], tri = I.tri, vertexCount = I.baseKm.Length, rain = new float[n], U = new float[n], cap = new float[n],
            };
            double total = 0;
            Parallel.For(0, 6 * N, row =>
            {
                int f = row / N, j = row % N;
                for (int i = 0; i < N; i++)
                {
                    int c = Index(f, i, j, N);
                    float3 p = CellDir(f, i, j, N);
                    g.dir[c] = p;
                    fn.Locate((double3)p, out int t, out double3 _);
                    float b = ElevationV6.BaseKm(p, t, I, R, out int tw, out float3 w, out _, out _);
                    int k = w.x >= w.y && w.x >= w.z ? 0 : w.y >= w.z ? 1 : 2;
                    int v = I.tri[tw * 3 + k];
                    g.cellTri[c] = tw; g.cellW[c] = w;
                    if (fd.climatePrecipitationMmYr != null)
                    {
                        float P = w.x * fd.climatePrecipitationMmYr[I.tri[tw * 3]] + w.y * fd.climatePrecipitationMmYr[I.tri[tw * 3 + 1]]
                                  + w.z * fd.climatePrecipitationMmYr[I.tri[tw * 3 + 2]];
                        g.rain[c] = math.clamp(P / st.RainRefMmYr, 0.02f, 3f);
                    }
                    else g.rain[c] = 1f;
                    var style = (TerrainStyle)fd.terrainStyle[v];
                    bool belt = style == TerrainStyle.YoungOrogen || style == TerrainStyle.ContinentalArc
                                || style == TerrainStyle.IslandArc || style == TerrainStyle.StrikeSlip;
                    g.K[c] = st.K * StyleK(style) * (belt ? st.BeltK : 1f);
                    g.D[c] = st.D * StyleD(style);
                    // uplift share interpolated between the vertices (smooth across style boundaries)
                    g.U[c] = w.x * StyleU((TerrainStyle)fd.terrainStyle[I.tri[tw * 3]]) + w.y * StyleU((TerrainStyle)fd.terrainStyle[I.tri[tw * 3 + 1]])
                             + w.z * StyleU((TerrainStyle)fd.terrainStyle[I.tri[tw * 3 + 2]]);
                    // seed roughness: hashed white noise, more where the relief is higher
                    uint x = (uint)c * 0x9E3779B1u ^ st.Seed * 0x85EBCA77u;
                    x ^= x >> 15; x *= 0x2C1B3C6Du; x ^= x >> 12; x *= 0x297A2D39u; x ^= x >> 15;
                    float r = (x >> 8) * (1f / 16777216f) - 0.5f;
                    float rel = w.x * fd.reliefAmplitudeKm[I.tri[tw * 3]] + w.y * fd.reliefAmplitudeKm[I.tri[tw * 3 + 1]]
                                + w.z * fd.reliefAmplitudeKm[I.tri[tw * 3 + 2]];
                    g.h[c] = g.h0[c] = b > sea ? b + st.NoiseKm * (1f + rel) * r : b;
                    g.cap[c] = g.h0[c] + st.CapRelief * (belt ? st.BeltCap : 1f) * rel;
                }
            });
            // neighbours and cell areas
            Parallel.For(0, 6 * N, row =>
            {
                int f = row / N, j = row % N;
                for (int i = 0; i < N; i++)
                {
                    int c = Index(f, i, j, N);
                    float3 p = g.dir[c];
                    int k = 0;
                    for (int dj = -1; dj <= 1; dj++)
                        for (int di = -1; di <= 1; di++)
                        {
                            if (di == 0 && dj == 0) continue;
                            int o;
                            int i2 = i + di, j2 = j + dj;
                            if (i2 >= 0 && i2 < N && j2 >= 0 && j2 < N) o = Index(f, i2, j2, N);
                            else
                            {
                                float3 q = CellDir(f, i2, j2, N);   // beyond the face: re-map the direction
                                ToCell(q, N, out int f2, out double ci, out double cj);
                                int ii = math.clamp((int)math.round(ci), 0, N - 1), jj = math.clamp((int)math.round(cj), 0, N - 1);
                                o = Index(f2, ii, jj, N);
                                if (o == c) o = Index(f, math.clamp(i2, 0, N - 1), math.clamp(j2, 0, N - 1), N);
                            }
                            g.nb[c * 8 + k] = o;
                            g.nbDist[c * 8 + k] = math.max(R * math.acos(math.clamp(math.dot(p, g.dir[o]), -1f, 1f)), 1e-3f);
                            k++;
                        }
                    // area: product of the mean spacings along i and j
                    float di1 = 0.5f * (g.nbDist[c * 8 + 3] + g.nbDist[c * 8 + 4]), dj1 = 0.5f * (g.nbDist[c * 8 + 1] + g.nbDist[c * 8 + 6]);
                    g.area[c] = di1 * dj1;
                }
            });
            foreach (float a in g.area) total += a;
            double scale = 4 * math.PI * R * R / total;
            for (int c = 0; c < n; c++) g.area[c] = (float)(g.area[c] * scale);
            g.log = $"grid {N}² × 6 = {n} cells, ~{R * math.PI / 2 / N:0.0} km; built in {sw.Elapsed.TotalSeconds:0.0} s\n";
            return g;
        }

        // binary min-heap of (key, cell)
        sealed class Heap
        {
            float[] k; int[] v; int n;
            public Heap(int cap) { k = new float[cap]; v = new int[cap]; }
            public int Count => n;
            public void Push(float key, int val)
            {
                if (n == k.Length) { System.Array.Resize(ref k, n * 2); System.Array.Resize(ref v, n * 2); }
                int i = n++;
                while (i > 0) { int p = (i - 1) >> 1; if (k[p] <= key) break; k[i] = k[p]; v[i] = v[p]; i = p; }
                k[i] = key; v[i] = val;
            }
            public int Pop(out float key)
            {
                int top = v[0]; key = k[0];
                float lk = k[--n]; int lv = v[n];
                int i = 0;
                while (true)
                {
                    int a = 2 * i + 1; if (a >= n) break;
                    int b = a + 1; int m = b < n && k[b] < k[a] ? b : a;
                    if (k[m] >= lk) break;
                    k[i] = k[m]; v[i] = v[m]; i = m;
                }
                k[i] = lk; v[i] = lv;
                return top;
            }
        }

        static void Erode(Grid g, Settings st)
        {
            var sw = System.Diagnostics.Stopwatch.StartNew();
            int n = g.Count;
            var hf = new float[n]; var order = new int[n]; var rec = new int[n]; var A = new float[n];
            var closed = new bool[n]; var done = new bool[n]; var lap = new float[n];
            var heap = new Heap(n / 4);
            var vNum = new float[g.vertexCount]; var vDen = new float[g.vertexCount];
            var wk = new float[8];
            var hPrev = new float[n]; var Qs = new float[n];
            const float Eps = 1e-5f;   // km per step on filled flats
            for (int it = 0; it < st.Iterations; it++)
            {
                // 1. priority flood from the sea: filled surface, processing order (downstream first), receivers
                System.Array.Clear(done, 0, n);
                int no = 0;
                for (int c = 0; c < n; c++) if (g.h[c] <= g.sea) { done[c] = true; hf[c] = g.h[c]; heap.Push(g.h[c], c); }
                if (heap.Count == 0) { int c0 = 0; for (int c = 1; c < n; c++) if (g.h[c] < g.h[c0]) c0 = c; done[c0] = true; hf[c0] = g.h[c0]; heap.Push(g.h[c0], c0); }
                while (heap.Count > 0)
                {
                    int c = heap.Pop(out float key);
                    order[no++] = c;
                    for (int k = 0; k < 8; k++)
                    {
                        int o = g.nb[c * 8 + k];
                        if (done[o]) continue;
                        done[o] = true;
                        hf[o] = math.max(g.h[o], key + Eps);
                        heap.Push(hf[o], o);
                    }
                }
                // receivers: steepest descent on the filled surface (land); the sea drains nowhere
                Parallel.For(0, n, c =>
                {
                    rec[c] = -1;
                    if (g.h[c] <= g.sea) return;
                    float best = 0f;
                    for (int k = 0; k < 8; k++)
                    {
                        int o = g.nb[c * 8 + k];
                        float s = (hf[c] - hf[o]) / g.nbDist[c * 8 + k];
                        if (s > best) { best = s; rec[c] = k; }
                    }
                    closed[c] = g.h[c] < hf[c] - 1e-4f;
                });
                // 2. drainage area, upstream first, split among all lower neighbours by slope^FlowExponent (multiple
                // flow directions: single steepest-descent routing locks channels onto the grid's 8 directions)
                for (int c = 0; c < n; c++) A[c] = g.area[c] * g.rain[c];   // discharge, in km² of reference runoff
                for (int q = no - 1; q >= 0; q--)
                {
                    int c = order[q];
                    if (rec[c] < 0) continue;
                    if (st.FlowExponent <= 0f) { A[g.nb[c * 8 + rec[c]]] += A[c]; continue; }
                    float wsum = 0f;
                    for (int k = 0; k < 8; k++)
                    {
                        float sl = (hf[c] - hf[g.nb[c * 8 + k]]) / g.nbDist[c * 8 + k];
                        if (sl > 0f) { wk[k] = math.pow(sl, st.FlowExponent); wsum += wk[k]; } else wk[k] = 0f;
                    }
                    if (wsum <= 0f) { A[g.nb[c * 8 + rec[c]]] += A[c]; continue; }
                    for (int k = 0; k < 8; k++) if (wk[k] > 0f) A[g.nb[c * 8 + k]] += A[c] * wk[k] / wsum;
                }
                // 3. stream power, implicit, downstream first; closed basins fill toward their spill level
                System.Array.Copy(g.h, hPrev, n);
                for (int q = 0; q < no; q++)
                {
                    int c = order[q];
                    if (rec[c] < 0) continue;
                    if (closed[c]) { g.h[c] += st.FillPerIteration * (hf[c] - g.h[c]); continue; }
                    int r = g.nb[c * 8 + rec[c]];
                    float hr = g.h[r];
                    if (g.h[c] <= hr) continue;
                    float F = g.K[c] * st.DtMyr * math.pow(A[c], st.M) / g.nbDist[c * 8 + rec[c]];
                    g.h[c] = math.max((g.h[c] + F * hr) / (1f + F), g.sea);
                }
                // 3b. deposition (transport-limited, Yuan et al. 2019): the eroded material travels down the routing and a
                // share G·Qs/Q of it settles per unit time where the discharge is large and the flow slow: plains,
                // floodplains and basin floors aggrade instead of being dissected; it never raises a cell above its
                // filled level (no new pits or dams)
                if (st.G > 0f)
                {
                    System.Array.Clear(Qs, 0, n);
                    for (int q = no - 1; q >= 0; q--)
                    {
                        int c = order[q];
                        if (rec[c] < 0) continue;
                        float eroded = math.max(hPrev[c] - g.h[c], 0f) * g.area[c];      // km³ this step
                        int r = g.nb[c * 8 + rec[c]];
                        float dep = 0f;
                        if (g.h[r] > g.sea)   // at the coast the load goes on to the sea (deltas are not modelled)
                        {
                            dep = math.min(st.G * Qs[c] / math.max(A[c], 1e-3f), Qs[c] / g.area[c]);   // km
                            // a cell aggrades back to at most where it was before this step (no levees or dams); a
                            // closed basin up to its spill level
                            float cap = closed[c] ? hf[c] : hPrev[c];
                            dep = math.min(dep, math.max(cap - g.h[c], 0f));
                        }
                        g.h[c] += dep;
                        Qs[r] += math.max(Qs[c] + eroded - dep * g.area[c], 0f);
                    }
                }
                // 4. hillslope diffusion (explicit, substeps for stability), land only
                float dxMin = g.R * math.PI / 2 / g.N * 0.7f;
                float dMax = 0f; for (int c = 0; c < n; c++) dMax = math.max(dMax, g.D[c]);
                int sub = math.max(1, (int)math.ceil(dMax * st.DtMyr / (0.2f * dxMin * dxMin)));
                float dts = st.DtMyr / sub;
                for (int s = 0; s < sub; s++)
                {
                    Parallel.For(0, n, c =>
                    {
                        if (g.h[c] <= g.sea) { lap[c] = 0f; return; }
                        float acc = 0f, wsum = 0f;
                        for (int k = 0; k < 8; k++)
                        {
                            float d = g.nbDist[c * 8 + k], w = 1f / (d * d);
                            acc += w * (g.h[g.nb[c * 8 + k]] - g.h[c]); wsum += w;
                        }
                        // 8-neighbour Laplacian ≈ 4·Σw(Δh)/Σw / spacing²; spacing² ≈ 8/Σw/ (mixed axial and diagonal)
                        lap[c] = acc * 4f / 8f;
                    });
                    Parallel.For(0, n, c => { if (g.h[c] > g.sea) g.h[c] = math.max(g.h[c] + g.D[c] * dts * lap[c], g.sea); });
                }
                // 5. uplift balancing erosion at the mesh's scale: the mean change per mesh vertex (weighted by the
                // cells' barycentric weights) is put back, so the tectonic surface keeps its shape at ~150 km and
                // erosion only organises the relief below it (valleys, ridges, basins); land cells only
                if (st.Restore)
                {
                    System.Array.Clear(vNum, 0, vNum.Length); System.Array.Clear(vDen, 0, vDen.Length);
                    for (int c = 0; c < n; c++)
                    {
                        // land only, and not cells eroded down to the sea: counting those made the step push their
                        // lost height onto the land beside them (a rim along every coast)
                        if (g.h0[c] <= g.sea || g.h[c] <= g.sea) continue;
                        int t = g.cellTri[c]; float3 w = g.cellW[c]; float dh = g.h0[c] - g.h[c];
                        int a = g.tri[t * 3], b = g.tri[t * 3 + 1], e = g.tri[t * 3 + 2];
                        vNum[a] += w.x * dh; vDen[a] += w.x; vNum[b] += w.y * dh; vDen[b] += w.y; vNum[e] += w.z * dh; vDen[e] += w.z;
                    }
                    Parallel.For(0, n, c =>
                    {
                        if (g.h0[c] <= g.sea || g.h[c] <= g.sea) return;
                        int t = g.cellTri[c]; float3 w = g.cellW[c];
                        int a = g.tri[t * 3], b = g.tri[t * 3 + 1], e = g.tri[t * 3 + 2];
                        float corr = w.x * (vDen[a] > 0 ? vNum[a] / vDen[a] : 0f) + w.y * (vDen[b] > 0 ? vNum[b] / vDen[b] : 0f)
                                     + w.z * (vDen[e] > 0 ? vNum[e] / vDen[e] : 0f);
                        float hn = g.h[c] + (st.StyleUplift ? g.U[c] * corr : corr);
                        // uplift restores the belt's mean height, but does not build crests far above the tectonic surface:
                        // without a cap a narrow coastal belt grew a sharp crest twice its height while its flanks were cut
                        g.h[c] = st.CapRelief >= 0f && corr > 0f ? math.max(g.h[c], math.min(hn, g.cap[c])) : hn;
                    });
                }
                if (it % 10 == 0 || it == st.Iterations - 1)
                    g.log += $"iteration {it + 1}/{st.Iterations}: {sw.Elapsed.TotalSeconds:0.0} s\n";
            }
            g.log += $"eroded in {sw.Elapsed.TotalSeconds:0.0} s\n";
        }

        /// <summary>Renders the three showcase regions (initial base, eroded grid, the current version 6 function) and
        /// the roughness statistics by style of the eroded grid and of version 6. Main thread, after the task ends.</summary>
        public static string Report(Grid g, string folder, (float lat, float lon)[] centres, int octaves = 12)
        {
            Directory.CreateDirectory(folder);
            var planet = Object.FindAnyObjectByType<PlanetTectonicsMesh>();
            var env = planet.GetComponent<PlanetEnvironment>();
            var fn = new ElevationFunction(new GeologySampler(planet.FinalSnapshot), env.Terrain, env.ElevationInputs);
            System.Func<double3, float>[] modes =
            {
                d => SampleInitial(g, d),
                d => Sample(g, d),
                d => (float)fn.ElevationKm(d, octaves),
            };
            TerrainCompare.RenderPanels(Path.Combine(folder, "regions.png"), centres, modes, g.R, g.sea, 400, 6f);

            var s = planet.FinalSnapshot; var fd = env.FinalDetail; var I = env.ElevationInputs;
            var sb = new StringBuilder("source,patch,lat,lon,heightSdKm,d8Km,d32Km,d128Km,hurst,meanSlopeDeg,landShare\n");
            var tilesE = new List<Color32[]>(); var tilesV = new List<Color32[]>();
            foreach (var st in TerrainCompare.Styles)
            {
                var cand = new List<int>();
                for (int i = 0; i < s.VertexCount; i++)
                    if (fd.terrainStyle[i] == (byte)st && I.baseKm[i] > g.sea) cand.Add(i);
                cand.Sort((a, b) => fd.reliefAmplitudeKm[a].CompareTo(fd.reliefAmplitudeKm[b]));
                if (cand.Count == 0) continue;
                var c = math.normalize((double3)s.position[cand[(int)(0.75f * (cand.Count - 1))]]);
                sb.AppendLine(TerrainCompare.PatchStats("eroded", st.ToString(), c, g.R, d => Sample(g, d), g.sea, out var te));
                sb.AppendLine(TerrainCompare.PatchStats("v6", st.ToString(), c, g.R, d => (float)fn.ElevationKm(d, octaves), g.sea, out var tv));
                tilesE.Add(te); tilesV.Add(tv);
            }
            TerrainCompare.SaveSheet(tilesE, Path.Combine(folder, "styles_eroded.png"));
            TerrainCompare.SaveSheet(tilesV, Path.Combine(folder, "styles_v6.png"));
            File.WriteAllText(Path.Combine(folder, "stats.csv"), sb.ToString());
            File.WriteAllText(Path.Combine(folder, "log.txt"), g.log);
            return g.log + sb;
        }

        /// <summary>Saves the shown planet with the eroded grid as its height raster (a "measured planet", as the
        /// Earth baseline: EARTH_BASELINE.md), so the view, climate and hydrology run on the eroded heights. A preview
        /// of what a stored erosion layer would give; the raster has no detail finer than its cells. Main thread.</summary>
        public static string SaveAsWorld(Grid g, string name, int rows = 2160)
        {
            var planet = Object.FindAnyObjectByType<PlanetTectonicsMesh>();
            var env = planet.GetComponent<PlanetEnvironment>();
            int cols = 2 * rows; var metres = new short[rows * cols];
            double cell = math.PI / rows;
            Parallel.For(0, rows, y =>
            {
                double lat = math.PI * 0.5 - (y + 0.5) * cell;
                for (int x = 0; x < cols; x++)
                {
                    double lon = (x + 0.5) * cell - math.PI;
                    var d = new double3(math.cos(lat) * math.cos(lon), math.sin(lat), math.cos(lat) * math.sin(lon));
                    metres[y * cols + x] = (short)math.clamp(math.round(Sample(g, d) * 1000.0), short.MinValue, short.MaxValue);
                }
            });
            var geology = planet.FinalSnapshot;
            MeasuredRelief.Register(geology, new MeasuredRelief(rows, cols, metres, $"erosion prototype, {g.N}² × 6 cells"));
            var world = new WorldData { geology = geology, environmentJson = env.ExportSettingsJson(), terrainJson = env.ExportTerrainJson() };
            var sw = System.Diagnostics.Stopwatch.StartNew();
            FinalDetailPass.Run(world, env);
            string folder = WorldStore.Create(name, world);
            return $"{name}: saved, detail pass {sw.Elapsed.TotalSeconds:0.0} s";
        }

        /// <summary>Rebuilds saved worlds with the current detail pass at the given terrain version (the geology and
        /// environment unchanged) and saves each as a new world named by replacing oldTag with newTag. One world per
        /// editor tick; the editor is blocked during each world's pass. Progress in logPath; restores the shown world.</summary>
        public static void RebuildWorlds(string[] worldNames, int version, string oldTag, string newTag, string logPath)
        {
            var planet = Object.FindAnyObjectByType<PlanetTectonicsMesh>();
            string previous = planet.IsFinalized ? planet.finalSource : null;
            File.WriteAllText(logPath, "running\n");
            int next = -1, frames = 0;
            void Tick()
            {
                try
                {
                    if (frames == 0)
                    {
                        if (++next >= worldNames.Length)
                        {
                            EditorApplication.update -= Tick;
                            if (previous != null) PlanetFinalizer.Load(planet, previous);
                            File.AppendAllText(logPath, "done\n");
                            return;
                        }
                        PlanetFinalizer.Load(planet, Path.Combine(WorldStore.Root, worldNames[next]));
                    }
                    if (++frames < 3) return;   // the environment settles after a load
                    frames = 0;
                    var env = planet.GetComponent<PlanetEnvironment>();
                    var t = env.Terrain; t.version = version; env.LockTerrain(t);
                    var sw = System.Diagnostics.Stopwatch.StartNew();
                    var world = new WorldData { geology = planet.FinalSnapshot, environmentJson = env.ExportSettingsJson(), terrainJson = env.ExportTerrainJson() };
                    FinalDetailPass.Run(world, env);
                    string name = worldNames[next].Replace(oldTag, newTag);
                    WorldStore.Create(name, world);
                    File.AppendAllText(logPath, $"{name}: detail pass {sw.Elapsed.TotalSeconds:0.0} s\n");
                }
                catch (System.Exception e)
                {
                    frames = 0;
                    File.AppendAllText(logPath, $"{(next < worldNames.Length ? worldNames[next] : "?")}: FAILED {e.Message}\n");
                    Debug.LogException(e);
                }
            }
            EditorApplication.update += Tick;
        }

        /// <summary>Runs several settings one after another on the shown planet and writes each one's Report to
        /// outRoot/&lt;label&gt;; progress and summaries in outRoot/variants.txt. For tuning.</summary>
        public static void RunVariants((string label, Settings st)[] variants, string outRoot, (float lat, float lon)[] centres)
        {
            Directory.CreateDirectory(outRoot);
            string log = Path.Combine(outRoot, "variants.txt");
            File.WriteAllText(log, "running\n");
            int next = -1; Task<Grid> task = null;
            void Tick()
            {
                try
                {
                    if (task == null)
                    {
                        if (++next >= variants.Length) { EditorApplication.update -= Tick; File.AppendAllText(log, "done\n"); return; }
                        task = Start(variants[next].st);
                        return;
                    }
                    if (!task.IsCompleted) return;
                    var t = task; task = null;
                    if (t.IsFaulted) { File.AppendAllText(log, $"{variants[next].label}: FAILED {t.Exception?.InnerException?.Message}\n"); return; }
                    string r = Report(t.Result, Path.Combine(outRoot, variants[next].label), centres);
                    File.AppendAllText(log, $"== {variants[next].label}\n{r}\n");
                }
                catch (System.Exception e) { File.AppendAllText(log, $"FAILED {e.Message}\n"); Debug.LogException(e); task = null; }
            }
            EditorApplication.update += Tick;
        }

        /// <summary>For each saved world: load it, erode it, save the result as "&lt;name&gt; (erosion preview)". One world at a
        /// time (the erosion runs on a worker thread; the editor stays usable except during loading and the detail pass).
        /// Progress in logPath. Restores the shown world at the end.</summary>
        public static void BuildPreviews(string[] worldNames, Settings st, string logPath, string suffix = " (erosion preview)")
        {
            var planet = Object.FindAnyObjectByType<PlanetTectonicsMesh>();
            string previous = planet.IsFinalized ? planet.finalSource : null;
            File.WriteAllText(logPath, "running\n");
            int next = -1, frames = 0; Task<Grid> task = null;
            void Tick()
            {
                try
                {
                    if (task == null)
                    {
                        if (frames == 0)
                        {
                            if (++next >= worldNames.Length)
                            {
                                EditorApplication.update -= Tick;
                                if (previous != null) PlanetFinalizer.Load(planet, previous);
                                File.AppendAllText(logPath, "done\n");
                                return;
                            }
                            PlanetFinalizer.Load(planet, Path.Combine(WorldStore.Root, worldNames[next]));
                        }
                        if (++frames < 3) return;   // the environment settles its sea level after a load
                        task = Start(st);
                        return;
                    }
                    if (!task.IsCompleted) return;
                    var t = task; task = null; frames = 0;
                    if (t.IsFaulted) { File.AppendAllText(logPath, $"{worldNames[next]}: FAILED {t.Exception?.InnerException?.Message}\n"); return; }
                    string nm = worldNames[next].Replace(" (terrain v6)", "") + suffix;
                    File.AppendAllText(logPath, $"{t.Result.log.Split('\n')[0]}; {t.Result.log.TrimEnd().Split('\n')[^1]}; {SaveAsWorld(t.Result, nm)}\n");
                }
                catch (System.Exception e) { File.AppendAllText(logPath, $"{(next >= 0 && next < worldNames.Length ? worldNames[next] : "?")}: FAILED {e.Message}\n"); Debug.LogException(e); task = null; frames = 0; }
            }
            EditorApplication.update += Tick;
        }
    }
}
