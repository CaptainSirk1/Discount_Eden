using System.Threading.Tasks;
using PlanetGen.Tectonics;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace PlanetGen.Surface.Detail
{
    /// <summary>
    /// Grid erosion (FINAL_DETAIL_PASS.md §4.6, elevation function version 7, Experimental): the smooth version 6 base
    /// sampled onto an equiangular cube-sphere grid, then landscape evolution on it:
    /// - stream-power incision (implicit, Braun and Willett 2013) along routing over an epsilon-filled surface (priority
    ///   flood from the sea), with discharge from the formation climate's precipitation and erodibility by terrain style;
    /// - multiple-flow-direction drainage (share ∝ slope²);
    /// - transport-limited deposition (Yuan et al. 2019);
    /// - hillslope diffusion; closed basins filling toward their spill level;
    /// - uplift restoring the mesh-scale mean height, by terrain style (none on cratons), capped above the start.
    /// The result becomes the world's height raster (<see cref="MeasuredRelief"/>, relief.bin), the path the Earth
    /// baseline uses, so the view, climate and hydrology run on the eroded heights. Units: km, km², Myr.
    /// Deterministic: the erosion loop is one serial Burst job; the grid build writes each cell independently.
    /// </summary>
    public static class GridErosion
    {
        public sealed class Settings
        {
            public int N = 1024;                 // cells per cube-face side (1024: ~9.8 km at Earth's radius)
            public int Iterations = 120;
            public float DtMyr = 0.2f;
            public float K = 0.6f;               // stream power: rate = K·Q^m·S (km/Myr, Q in km² of reference runoff)
            public float M = 0.5f;
            public float D = 0.6f;               // hillslope diffusion, km²/Myr, × the style's factor
            public float FillPerIteration = 0.05f;
            public float NoiseKm = 0.02f;        // initial roughness that seeds the channels
            public float CapRelief = 0.3f;       // restoring lifts a cell at most this × the local relief amplitude above its start
            public float FlowExponent = 2f;
            public float RainRefMmYr = 700f;
            public float G = 1f;
            public int RasterRows = 2160;        // the saved raster (5 arc-minutes, as Earth's)
            public bool Profile;                 // complete and time each step (slower; for tuning the code)
        }

        public sealed class Result
        {
            public MeasuredRelief relief;
            public double buildSeconds, erodeSeconds, rasterSeconds;
            public string profile = "";
            public int N;
        }

        // ---- cube-sphere geometry: point = normalize(n + tan(a)·U + tan(b)·V)
        static readonly float3[] FN = { new(1, 0, 0), new(-1, 0, 0), new(0, 1, 0), new(0, -1, 0), new(0, 0, 1), new(0, 0, -1) };
        static readonly float3[] FU = { new(0, 0, -1), new(0, 0, 1), new(1, 0, 0), new(1, 0, 0), new(1, 0, 0), new(-1, 0, 0) };
        static readonly float3[] FV = { new(0, 1, 0), new(0, 1, 0), new(0, 0, -1), new(0, 0, 1), new(0, 1, 0), new(0, 1, 0) };

        static float3 CellDir(int f, double ci, double cj, int N)
        {
            double a = (math.PI / 4) * (2 * (ci + 0.5) / N - 1), b = (math.PI / 4) * (2 * (cj + 0.5) / N - 1);
            return math.normalize(FN[f] + (float)math.tan(a) * FU[f] + (float)math.tan(b) * FV[f]);
        }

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

        static int CellAt(int f, int i, int j, int N)
        {
            if (i >= 0 && i < N && j >= 0 && j < N) return Index(f, i, j, N);
            ToCell(CellDir(f, i, j, N), N, out int f2, out double ci, out double cj);
            return Index(f2, math.clamp((int)math.round(ci), 0, N - 1), math.clamp((int)math.round(cj), 0, N - 1), N);
        }

        static float Sample(float[] h, int N, float3 p)
        {
            ToCell(p, N, out int f, out double ci, out double cj);
            int i0 = (int)math.floor(ci), j0 = (int)math.floor(cj);
            float fx = (float)(ci - i0), fy = (float)(cj - j0);
            float a = h[CellAt(f, i0, j0, N)], b = h[CellAt(f, i0 + 1, j0, N)];
            float c = h[CellAt(f, i0, j0 + 1, N)], e = h[CellAt(f, i0 + 1, j0 + 1, N)];
            return math.lerp(math.lerp(a, b, fx), math.lerp(c, e, fx), fy);
        }

        // ---- terrain style factors
        static float StyleK(TerrainStyle s) => s switch
        {
            TerrainStyle.YoungOrogen => 1f, TerrainStyle.ContinentalArc => 1f, TerrainStyle.IslandArc => 1f,
            TerrainStyle.StrikeSlip => 0.8f, TerrainStyle.Rift => 0.7f, TerrainStyle.OldOrogen => 0.5f,
            TerrainStyle.Plateau => 0.3f, TerrainStyle.Shield => 0.15f, TerrainStyle.Platform => 0.12f, _ => 0.4f,
        };

        static float StyleD(TerrainStyle s) => s switch
        {
            TerrainStyle.YoungOrogen => 0.5f, TerrainStyle.ContinentalArc => 0.6f, TerrainStyle.IslandArc => 0.6f,
            TerrainStyle.StrikeSlip => 0.8f, TerrainStyle.Rift => 0.8f, TerrainStyle.OldOrogen => 2.5f,
            TerrainStyle.Plateau => 1.2f, TerrainStyle.Shield => 2.5f, TerrainStyle.Platform => 3f, _ => 1.5f,
        };

        static float StyleU(TerrainStyle s) => s switch
        {
            TerrainStyle.YoungOrogen => 1f, TerrainStyle.ContinentalArc => 1f, TerrainStyle.IslandArc => 1f,
            TerrainStyle.Plateau => 1f, TerrainStyle.StrikeSlip => 0.7f, TerrainStyle.Rift => 0.6f,
            TerrainStyle.OldOrogen => 0.4f, TerrainStyle.Shield => 0f, TerrainStyle.Platform => 0f, _ => 0.2f,
        };

        /// <summary>Erodes the surface of fn (a version 6 elevation function over inputs I) and returns it as a height
        /// raster. d supplies the terrain styles, relief amplitudes and formation precipitation; seaKm the sea level.</summary>
        public static Result Run(ElevationFunction fn, ElevationInputs I, TerrainDescriptors d, float seaKm, uint seed,
                                 Settings st = null)
        {
            st ??= new Settings();
            var res = new Result { N = st.N };
            var sw = System.Diagnostics.Stopwatch.StartNew();
            int N = st.N, n = 6 * N * N, nv = I.baseKm.Length;
            float R = (float)fn.RadiusKm;
            var dir = new float3[n];
            var h = new NativeArray<float>(n, Allocator.Persistent);
            var h0 = new NativeArray<float>(n, Allocator.Persistent);
            var area = new NativeArray<float>(n, Allocator.Persistent);
            var K = new NativeArray<float>(n, Allocator.Persistent);
            var D = new NativeArray<float>(n, Allocator.Persistent);
            var U = new NativeArray<float>(n, Allocator.Persistent);
            var cap = new NativeArray<float>(n, Allocator.Persistent);
            var rain = new NativeArray<float>(n, Allocator.Persistent);
            var cellTri = new NativeArray<int>(n, Allocator.Persistent);
            var cellW = new NativeArray<float3>(n, Allocator.Persistent);
            var nb = new NativeArray<int>(n * 8, Allocator.Persistent);
            var nbDist = new NativeArray<float>(n * 8, Allocator.Persistent);
            var tri = new NativeArray<int>(I.tri, Allocator.Persistent);
            try
            {
                // managed arrays for the parallel build (NativeArrays can't be captured by a lambda's parallel writes
                // safely in all modes; copy once after)
                var hA = new float[n]; var h0A = new float[n]; var KA = new float[n]; var DA = new float[n]; var UA = new float[n];
                var capA = new float[n]; var rainA = new float[n]; var triA = new int[n]; var wA = new float3[n];
                var nbA = new int[n * 8]; var ndA = new float[n * 8]; var areaA = new float[n];
                Parallel.For(0, 6 * N, row =>
                {
                    int f = row / N, j = row % N;
                    for (int i = 0; i < N; i++)
                    {
                        int c = Index(f, i, j, N);
                        float3 p = CellDir(f, i, j, N);
                        dir[c] = p;
                        fn.Locate((double3)p, out int t, out double3 _);
                        float b = ElevationV6.BaseKm(p, t, I, R, out int tw, out float3 w, out _, out _);
                        int a0 = I.tri[tw * 3], a1 = I.tri[tw * 3 + 1], a2 = I.tri[tw * 3 + 2];
                        int k = w.x >= w.y && w.x >= w.z ? 0 : w.y >= w.z ? 1 : 2;
                        int v = I.tri[tw * 3 + k];
                        triA[c] = tw; wA[c] = w;
                        rainA[c] = d.climatePrecipitationMmYr != null
                            ? math.clamp((w.x * d.climatePrecipitationMmYr[a0] + w.y * d.climatePrecipitationMmYr[a1]
                                          + w.z * d.climatePrecipitationMmYr[a2]) / st.RainRefMmYr, 0.02f, 3f)
                            : 1f;
                        var style = (TerrainStyle)d.terrainStyle[v];
                        KA[c] = st.K * StyleK(style);
                        DA[c] = st.D * StyleD(style);
                        UA[c] = w.x * StyleU((TerrainStyle)d.terrainStyle[a0]) + w.y * StyleU((TerrainStyle)d.terrainStyle[a1])
                                + w.z * StyleU((TerrainStyle)d.terrainStyle[a2]);
                        // seed roughness: hashed white noise, more where the relief is higher
                        uint x = (uint)c * 0x9E3779B1u ^ seed * 0x85EBCA77u;
                        x ^= x >> 15; x *= 0x2C1B3C6Du; x ^= x >> 12; x *= 0x297A2D39u; x ^= x >> 15;
                        float r = (x >> 8) * (1f / 16777216f) - 0.5f;
                        float rel = w.x * d.reliefAmplitudeKm[a0] + w.y * d.reliefAmplitudeKm[a1] + w.z * d.reliefAmplitudeKm[a2];
                        hA[c] = h0A[c] = b > seaKm ? b + st.NoiseKm * (1f + rel) * r : b;
                        capA[c] = h0A[c] + st.CapRelief * rel;
                    }
                });
                Parallel.For(0, 6 * N, row =>
                {
                    int f = row / N, j = row % N;
                    for (int i = 0; i < N; i++)
                    {
                        int c = Index(f, i, j, N);
                        float3 p = dir[c];
                        int k = 0;
                        for (int dj = -1; dj <= 1; dj++)
                            for (int di = -1; di <= 1; di++)
                            {
                                if (di == 0 && dj == 0) continue;
                                int i2 = i + di, j2 = j + dj, o;
                                if (i2 >= 0 && i2 < N && j2 >= 0 && j2 < N) o = Index(f, i2, j2, N);
                                else
                                {
                                    ToCell(CellDir(f, i2, j2, N), N, out int f2, out double ci, out double cj);
                                    o = Index(f2, math.clamp((int)math.round(ci), 0, N - 1), math.clamp((int)math.round(cj), 0, N - 1), N);
                                    if (o == c) o = Index(f, math.clamp(i2, 0, N - 1), math.clamp(j2, 0, N - 1), N);
                                }
                                nbA[c * 8 + k] = o;
                                ndA[c * 8 + k] = math.max(R * math.acos(math.clamp(math.dot(p, dir[o]), -1f, 1f)), 1e-3f);
                                k++;
                            }
                        float di1 = 0.5f * (ndA[c * 8 + 3] + ndA[c * 8 + 4]), dj1 = 0.5f * (ndA[c * 8 + 1] + ndA[c * 8 + 6]);
                        areaA[c] = di1 * dj1;
                    }
                });
                double total = 0; for (int c = 0; c < n; c++) total += areaA[c];
                float scale = (float)(4 * math.PI * R * R / total);
                for (int c = 0; c < n; c++) areaA[c] *= scale;
                h.CopyFrom(hA); h0.CopyFrom(h0A); K.CopyFrom(KA); D.CopyFrom(DA); U.CopyFrom(UA); cap.CopyFrom(capA);
                rain.CopyFrom(rainA); cellTri.CopyFrom(triA); cellW.CopyFrom(wA); nb.CopyFrom(nbA); nbDist.CopyFrom(ndA); area.CopyFrom(areaA);
                res.buildSeconds = sw.Elapsed.TotalSeconds;

                sw.Restart();
                res.profile = Erode(h, h0, area, K, D, U, cap, rain, nb, nbDist, cellTri, cellW, tri, nv, seaKm, R, N, st);
                res.erodeSeconds = sw.Elapsed.TotalSeconds;

                // ---- the raster (row 0 northernmost, as MeasuredRelief.SampleKm reads it)
                sw.Restart();
                h.CopyTo(hA);
                int rows = st.RasterRows, cols = 2 * rows;
                var metres = new short[rows * cols];
                double cell = math.PI / rows;
                Parallel.For(0, rows, y =>
                {
                    double lat = math.PI * 0.5 - (y + 0.5) * cell;
                    for (int x = 0; x < cols; x++)
                    {
                        double lon = (x + 0.5) * cell - math.PI;
                        var p = new float3((float)(math.cos(lat) * math.cos(lon)), (float)math.sin(lat), (float)(math.cos(lat) * math.sin(lon)));
                        metres[y * cols + x] = (short)math.clamp(math.round(Sample(hA, N, p) * 1000f), short.MinValue, short.MaxValue);
                    }
                });
                res.relief = new MeasuredRelief(rows, cols, metres, $"{MeasuredRelief.GeneratedPrefix} v7, {N}² × 6 cells, {st.Iterations} × {st.DtMyr} Myr");
                res.rasterSeconds = sw.Elapsed.TotalSeconds;
                return res;
            }
            finally
            {
                h.Dispose(); h0.Dispose(); area.Dispose(); K.Dispose(); D.Dispose(); U.Dispose(); cap.Dispose(); rain.Dispose();
                cellTri.Dispose(); cellW.Dispose(); nb.Dispose(); nbDist.Dispose(); tri.Dispose();
            }
        }

        /// <summary>The erosion loop: per iteration a serial priority flood and serial routing (downstream order),
        /// and per-cell steps in parallel. Deterministic: the parallel steps write each cell independently.</summary>
        static string Erode(NativeArray<float> h, NativeArray<float> h0, NativeArray<float> area, NativeArray<float> K,
                          NativeArray<float> D, NativeArray<float> U, NativeArray<float> cap, NativeArray<float> rain,
                          NativeArray<int> nb, NativeArray<float> nbDist, NativeArray<int> cellTri, NativeArray<float3> cellW,
                          NativeArray<int> tri, int nv, float sea, float R, int N, Settings st)
        {
            int n = h.Length;
            var hf = new NativeArray<float>(n, Allocator.Persistent);
            var order = new NativeArray<int>(n, Allocator.Persistent);
            var count = new NativeArray<int>(1, Allocator.Persistent);
            var rec = new NativeArray<int>(n, Allocator.Persistent);
            var closed = new NativeArray<bool>(n, Allocator.Persistent);
            var done = new NativeArray<bool>(n, Allocator.Persistent);
            var hk = new NativeArray<float>(n, Allocator.Persistent);
            var hv = new NativeArray<int>(n, Allocator.Persistent);
            var A = new NativeArray<float>(n, Allocator.Persistent);
            var hPrev = new NativeArray<float>(n, Allocator.Persistent);
            var Qs = new NativeArray<float>(n, Allocator.Persistent);
            var lap = new NativeArray<float>(n, Allocator.Persistent);
            var vNum = new NativeArray<float>(nv, Allocator.Persistent);
            var vDen = new NativeArray<float>(nv, Allocator.Persistent);
            try
            {
                float dxMin = R * math.PI / 2 / N * 0.7f;
                float dMax = 0f; for (int c = 0; c < n; c++) dMax = math.max(dMax, D[c]);
                int sub = math.max(1, (int)math.ceil(dMax * st.DtMyr / (0.2f * dxMin * dxMin)));
                float dts = st.DtMyr / sub;
                const int Batch = 4096;
                var flood = new FloodJob { h = h, nb = nb, sea = sea, hf = hf, order = order, count = count, done = done, hk = hk, hv = hv };
                var recv = new ReceiversJob { h = h, hf = hf, nb = nb, nbDist = nbDist, sea = sea, rec = rec, closed = closed };
                var route = new RouteJob
                {
                    h = h, hf = hf, order = order, count = count, rec = rec, closed = closed, nb = nb, nbDist = nbDist, area = area,
                    rain = rain, K = K, A = A, hPrev = hPrev, Qs = Qs, sea = sea, dt = st.DtMyr, m = st.M, fill = st.FillPerIteration,
                    flowExp = st.FlowExponent, G = st.G,
                };
                var lapJob = new LaplacianJob { h = h, nb = nb, nbDist = nbDist, sea = sea, lap = lap };
                var diff = new DiffuseJob { h = h, lap = lap, D = D, sea = sea, dt = dts };
                var sum = new RestoreSumJob { h = h, h0 = h0, cellTri = cellTri, cellW = cellW, tri = tri, sea = sea, vNum = vNum, vDen = vDen };
                var apply = new RestoreApplyJob { h = h, h0 = h0, U = U, cap = cap, cellTri = cellTri, cellW = cellW, tri = tri, sea = sea, vNum = vNum, vDen = vDen };
                if (st.Profile)
                {
                    var t = new double[5]; var w = new System.Diagnostics.Stopwatch();
                    for (int it = 0; it < st.Iterations; it++)
                    {
                        w.Restart(); flood.Run(); t[0] += w.Elapsed.TotalSeconds;
                        w.Restart(); recv.Schedule(n, Batch).Complete(); t[1] += w.Elapsed.TotalSeconds;
                        w.Restart(); route.Run(); t[2] += w.Elapsed.TotalSeconds;
                        w.Restart(); for (int s = 0; s < sub; s++) { lapJob.Schedule(n, Batch).Complete(); diff.Schedule(n, Batch).Complete(); } t[3] += w.Elapsed.TotalSeconds;
                        w.Restart(); sum.Run(); apply.Schedule(n, Batch).Complete(); t[4] += w.Elapsed.TotalSeconds;
                    }
                    return $"flood {t[0]:0.0} s, receivers {t[1]:0.0}, routing {t[2]:0.0}, diffusion {t[3]:0.0} ({sub} substeps), restore {t[4]:0.0}";
                }
                for (int it = 0; it < st.Iterations; it++)
                {
                    var j = flood.Schedule();
                    j = recv.Schedule(n, Batch, j);
                    j = route.Schedule(j);
                    for (int s = 0; s < sub; s++) { j = lapJob.Schedule(n, Batch, j); j = diff.Schedule(n, Batch, j); }
                    j = sum.Schedule(j);
                    j = apply.Schedule(n, Batch, j);
                    j.Complete();
                }
                return "";
            }
            finally
            {
                hf.Dispose(); order.Dispose(); count.Dispose(); rec.Dispose(); closed.Dispose(); done.Dispose(); hk.Dispose(); hv.Dispose();
                A.Dispose(); hPrev.Dispose(); Qs.Dispose(); lap.Dispose(); vNum.Dispose(); vDen.Dispose();
            }
        }

        // synchronous: in the editor Burst otherwise compiles in the background and the first runs are plain C#
        /// <summary>Priority flood from the coast: the epsilon-filled surface and the processing order (downstream
        /// first). The sea is done at its own height; only coastal sea cells seed the flood.</summary>
        [BurstCompile(CompileSynchronously = true, DisableSafetyChecks = true)]
        struct FloodJob : IJob
        {
            [ReadOnly] public NativeArray<float> h;
            [ReadOnly] public NativeArray<int> nb;
            public float sea;
            public NativeArray<float> hf, hk;
            public NativeArray<int> order, count, hv;
            public NativeArray<bool> done;

            public void Execute()
            {
                const float Eps = 1e-5f;   // km per step on filled flats
                int n = h.Length, hn = 0, no = 0;
                for (int c = 0; c < n; c++) { bool s = h[c] <= sea; done[c] = s; if (s) hf[c] = h[c]; }
                for (int c = 0; c < n; c++)
                {
                    if (h[c] > sea) continue;
                    bool coast = false;
                    for (int k = 0; k < 8 && !coast; k++) coast = h[nb[c * 8 + k]] > sea;
                    if (coast) Push(ref hn, h[c], c);
                }
                if (hn == 0)
                {
                    int c0 = 0; for (int c = 1; c < n; c++) if (h[c] < h[c0]) c0 = c;
                    done[c0] = true; hf[c0] = h[c0]; Push(ref hn, h[c0], c0);
                }
                while (hn > 0)
                {
                    int c = Pop(ref hn, out float key);
                    order[no++] = c;
                    for (int k = 0; k < 8; k++)
                    {
                        int o = nb[c * 8 + k];
                        if (done[o]) continue;
                        done[o] = true;
                        hf[o] = math.max(h[o], key + Eps);
                        Push(ref hn, hf[o], o);
                    }
                }
                count[0] = no;
            }

            void Push(ref int n, float key, int val)
            {
                int i = n++;
                while (i > 0) { int p = (i - 1) >> 1; if (hk[p] <= key) break; hk[i] = hk[p]; hv[i] = hv[p]; i = p; }
                hk[i] = key; hv[i] = val;
            }

            int Pop(ref int n, out float key)
            {
                int top = hv[0]; key = hk[0];
                float lk = hk[--n]; int lv = hv[n];
                int i = 0;
                while (true)
                {
                    int a = 2 * i + 1; if (a >= n) break;
                    int b = a + 1; int mi = b < n && hk[b] < hk[a] ? b : a;
                    if (hk[mi] >= lk) break;
                    hk[i] = hk[mi]; hv[i] = hv[mi]; i = mi;
                }
                if (n > 0) { hk[i] = lk; hv[i] = lv; }
                return top;
            }
        }

        /// <summary>Steepest descent on the filled surface (land); the sea drains nowhere.</summary>
        [BurstCompile(CompileSynchronously = true, DisableSafetyChecks = true)]
        struct ReceiversJob : IJobParallelFor
        {
            [ReadOnly] public NativeArray<float> h, hf, nbDist;
            [ReadOnly] public NativeArray<int> nb;
            public float sea;
            public NativeArray<int> rec;
            public NativeArray<bool> closed;

            public void Execute(int c)
            {
                int r = -1; bool cl = false;
                if (h[c] > sea)
                {
                    float best = 0f;
                    for (int k = 0; k < 8; k++)
                    {
                        float s = (hf[c] - hf[nb[c * 8 + k]]) / nbDist[c * 8 + k];
                        if (s > best) { best = s; r = k; }
                    }
                    cl = h[c] < hf[c] - 1e-4f;
                }
                rec[c] = r; closed[c] = cl;
            }
        }

        /// <summary>Discharge (multiple flow directions), stream power (implicit, downstream first; closed basins fill
        /// toward their spill level) and transport-limited deposition, in the flood's order.</summary>
        [BurstCompile(CompileSynchronously = true, DisableSafetyChecks = true)]
        struct RouteJob : IJob
        {
            public NativeArray<float> h, A, hPrev, Qs;
            [ReadOnly] public NativeArray<float> hf, nbDist, area, rain, K;
            [ReadOnly] public NativeArray<int> order, count, rec, nb;
            [ReadOnly] public NativeArray<bool> closed;
            public float sea, dt, m, fill, flowExp, G;

            public void Execute()
            {
                int n = h.Length, no = count[0];
                for (int c = 0; c < n; c++) A[c] = area[c] * rain[c];
                for (int q = no - 1; q >= 0; q--)
                {
                    int c = order[q];
                    if (rec[c] < 0) continue;
                    if (flowExp <= 0f) { A[nb[c * 8 + rec[c]]] += A[c]; continue; }
                    float wsum = 0f;
                    float w0 = 0, w1 = 0, w2 = 0, w3 = 0, w4 = 0, w5 = 0, w6 = 0, w7 = 0;
                    for (int k = 0; k < 8; k++)
                    {
                        float sl = (hf[c] - hf[nb[c * 8 + k]]) / nbDist[c * 8 + k];
                        float wv = sl > 0f ? (flowExp == 2f ? sl * sl : math.pow(sl, flowExp)) : 0f;   // pow is slow; 2 is the default
                        wsum += wv;
                        switch (k) { case 0: w0 = wv; break; case 1: w1 = wv; break; case 2: w2 = wv; break; case 3: w3 = wv; break;
                                     case 4: w4 = wv; break; case 5: w5 = wv; break; case 6: w6 = wv; break; default: w7 = wv; break; }
                    }
                    if (wsum <= 0f) { A[nb[c * 8 + rec[c]]] += A[c]; continue; }
                    float a = A[c] / wsum;
                    if (w0 > 0f) A[nb[c * 8 + 0]] += a * w0; if (w1 > 0f) A[nb[c * 8 + 1]] += a * w1;
                    if (w2 > 0f) A[nb[c * 8 + 2]] += a * w2; if (w3 > 0f) A[nb[c * 8 + 3]] += a * w3;
                    if (w4 > 0f) A[nb[c * 8 + 4]] += a * w4; if (w5 > 0f) A[nb[c * 8 + 5]] += a * w5;
                    if (w6 > 0f) A[nb[c * 8 + 6]] += a * w6; if (w7 > 0f) A[nb[c * 8 + 7]] += a * w7;
                }
                for (int c = 0; c < n; c++) hPrev[c] = h[c];
                for (int q = 0; q < no; q++)
                {
                    int c = order[q];
                    if (rec[c] < 0) continue;
                    if (closed[c]) { h[c] = h[c] + fill * (hf[c] - h[c]); continue; }
                    int r = nb[c * 8 + rec[c]];
                    float hr = h[r];
                    if (h[c] <= hr) continue;
                    float F = K[c] * dt * (m == 0.5f ? math.sqrt(A[c]) : math.pow(A[c], m)) / nbDist[c * 8 + rec[c]];
                    h[c] = math.max((h[c] + F * hr) / (1f + F), sea);
                }
                if (G > 0f)
                {
                    for (int c = 0; c < n; c++) Qs[c] = 0f;
                    for (int q = no - 1; q >= 0; q--)
                    {
                        int c = order[q];
                        if (rec[c] < 0) continue;
                        float eroded = math.max(hPrev[c] - h[c], 0f) * area[c];
                        int r = nb[c * 8 + rec[c]];
                        float dep = 0f;
                        if (h[r] > sea)
                        {
                            dep = math.min(G * Qs[c] / math.max(A[c], 1e-3f), Qs[c] / area[c]);
                            float cp = closed[c] ? hf[c] : hPrev[c];
                            dep = math.min(dep, math.max(cp - h[c], 0f));
                        }
                        h[c] = h[c] + dep;
                        Qs[r] += math.max(Qs[c] + eroded - dep * area[c], 0f);
                    }
                }
            }
        }

        [BurstCompile(CompileSynchronously = true, DisableSafetyChecks = true)]
        struct LaplacianJob : IJobParallelFor
        {
            [ReadOnly] public NativeArray<float> h, nbDist;
            [ReadOnly] public NativeArray<int> nb;
            public float sea;
            public NativeArray<float> lap;

            public void Execute(int c)
            {
                if (h[c] <= sea) { lap[c] = 0f; return; }
                float acc = 0f;
                for (int k = 0; k < 8; k++)
                {
                    float dd = nbDist[c * 8 + k];
                    acc += (h[nb[c * 8 + k]] - h[c]) / (dd * dd);
                }
                lap[c] = acc * 4f / 8f;
            }
        }

        /// <summary>Hillslope diffusion, land only.</summary>
        [BurstCompile(CompileSynchronously = true, DisableSafetyChecks = true)]
        struct DiffuseJob : IJobParallelFor
        {
            public NativeArray<float> h;
            [ReadOnly] public NativeArray<float> lap, D;
            public float sea, dt;

            public void Execute(int c) { if (h[c] > sea) h[c] = math.max(h[c] + D[c] * dt * lap[c], sea); }
        }

        /// <summary>The mean height change per mesh vertex (the cells' barycentric weights); land cells only.</summary>
        [BurstCompile(CompileSynchronously = true, DisableSafetyChecks = true)]
        struct RestoreSumJob : IJob
        {
            [ReadOnly] public NativeArray<float> h, h0;
            [ReadOnly] public NativeArray<int> cellTri, tri;
            [ReadOnly] public NativeArray<float3> cellW;
            public float sea;
            public NativeArray<float> vNum, vDen;

            public void Execute()
            {
                for (int v = 0; v < vNum.Length; v++) { vNum[v] = 0f; vDen[v] = 0f; }
                for (int c = 0; c < h.Length; c++)
                {
                    if (h0[c] <= sea || h[c] <= sea) continue;
                    int t = cellTri[c]; float3 w = cellW[c]; float dh = h0[c] - h[c];
                    int a = tri[t * 3], b = tri[t * 3 + 1], e = tri[t * 3 + 2];
                    vNum[a] += w.x * dh; vDen[a] += w.x; vNum[b] += w.y * dh; vDen[b] += w.y; vNum[e] += w.z * dh; vDen[e] += w.z;
                }
            }
        }

        /// <summary>Uplift restoring the mesh-scale mean, by style, capped above the start.</summary>
        [BurstCompile(CompileSynchronously = true, DisableSafetyChecks = true)]
        struct RestoreApplyJob : IJobParallelFor
        {
            public NativeArray<float> h;
            [ReadOnly] public NativeArray<float> h0, U, cap, vNum, vDen;
            [ReadOnly] public NativeArray<int> cellTri, tri;
            [ReadOnly] public NativeArray<float3> cellW;
            public float sea;

            public void Execute(int c)
            {
                if (h0[c] <= sea || h[c] <= sea) return;
                int t = cellTri[c]; float3 w = cellW[c];
                int a = tri[t * 3], b = tri[t * 3 + 1], e = tri[t * 3 + 2];
                float corr = w.x * (vDen[a] > 0 ? vNum[a] / vDen[a] : 0f) + w.y * (vDen[b] > 0 ? vNum[b] / vDen[b] : 0f)
                             + w.z * (vDen[e] > 0 ? vNum[e] / vDen[e] : 0f);
                float hn2 = h[c] + U[c] * corr;
                h[c] = corr > 0f ? math.max(h[c], math.min(hn2, cap[c])) : hn2;
            }
        }
    }
}
