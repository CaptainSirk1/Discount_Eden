using System.Collections.Generic;
using PlanetGen.Tectonics;
using Unity.Mathematics;

namespace PlanetGen.Surface.Detail
{
    /// <summary>Kind of continental margin (FINAL_DETAIL_PASS.md §4.3). Stored in detail.bin: append, never renumber.</summary>
    public enum MarginType : byte
    {
        None = 0,        // farther than MarginBandKm from a continent's edge
        Passive = 1,     // continent and neighbouring ocean on one plate (Atlantic): wide shelf
        Active = 2,      // a trench offshore (Chile, Japan): narrow shelf, sediment mostly subducted
        Transform = 3,   // a strike-slip boundary along the coast (California): narrow, steep
        YoungRift = 4,   // a spreading or rift boundary close offshore (Red Sea): narrow, steep
    }

    /// <summary>
    /// Continental erosion and margin building (Docs/World/FINAL_DETAIL_PASS.md §4.3, Experimental; elevation
    /// function version 4). The tectonics simulation has no erosion to sea level and gives continents steep edges, so
    /// continents stand high and have no shelves. This step models the end state of that history, once, at Proceed:
    ///
    /// 1. Margin type of every vertex within <see cref="MarginBandKm"/> of a continent's edge (crust fraction 0.5),
    ///    from the plate features nearby: trench → active, transform or strike-slip → transform, ridge or rift →
    ///    young rift, otherwise passive.
    /// 2. Passive margins: continental crust stretched across the edge. Each oceanic vertex next to the continent on
    ///    the same plate is thickened to <see cref="StretchFraction"/> of the way to its continental neighbours,
    ///    taking the material from them (conserved).
    /// 3. Erosion: land on continental crust loses height above sea level with time since its last mountain building:
    ///    H = Hb + (H₀ − Hb)·max(exp(−t/τ), <see cref="ResidualRelief"/>), where Hb rises from 0 at the coast to
    ///    <see cref="BaseLevelInteriorKm"/> inland (rivers need a gradient). The crust is thinned until the isostatic
    ///    elevation (TMath.ElevationKm) gives H.
    /// 4. Routing: each land vertex drains to the sea along the lowest path (priority flood, so interior basins
    ///    spill); eroded material (as sediment, by mass) is summed down the drainage to river mouths.
    /// 5. Deposition at each mouth by margin type, never past a plate boundary (same plate only):
    ///    passive: shelf filled to the shelf break out to <see cref="ShelfReachKm"/>, then the continental rise, then
    ///    a deep-sea fan; transform and young rift: the mouth's upper slope, then rise and fan; active: a forearc at the
    ///    mouth, the rest subducted (a sink, reported).
    /// 6. Sea level: the steps above depend on it and it depends on them (sediment fills the basins and raises it), so
    ///    it is solved for: bisection on S such that the water volume over the resulting surface gives S.
    ///
    /// Deterministic: single-threaded, fixed orders, index tie-breaks. Constants are first guesses (§9).
    /// </summary>
    public static class MarginErosion
    {
        // margins
        public const float MarginBandKm = 400f;
        const float TrenchMarginKm = 300f, TransformMarginKm = 200f, RiftMarginKm = 300f;
        public const float StretchFraction = 0.35f;
        // erosion
        public const float ErosionTauMyr = 150f;            // e-folding of relief after the last orogeny (TerrainDescriptorPass.YouthMyr)
        public const float BaseLevelInteriorKm = 0.45f, BaseLevelScaleKm = 1000f;
        /// <summary>Share of the relief above base level that even the oldest crust keeps: old cratons are not perfectly
        /// flat, and thicker crust stays higher (so the interior follows the geology rather than the coast distance).</summary>
        public const float ResidualRelief = 0.1f;
        public const float MinContinentalKm = 25f;          // erosion never thins continental crust below this
        // sediment
        public const float CrustDensity = 2.8f, SedimentDensity = 2.4f;
        /// <summary>Rise of the sea floor per km of sediment under water (Airy: (ρm − ρs)/(ρm − ρw), 3.3, 2.4, 1.03).</summary>
        public const float SedimentUplift = 0.4f;
        public const float ShelfBreakKm = 0.13f;            // shelf filled to this depth below sea level
        public const float ShelfReachKm = 350f;             // passive shelf: farthest from the mouth
        public const float NarrowFillDepthKm = 1.0f;        // narrow margins: the mouth vertex filled to this depth
        public const float RiseReachKm = 1200f, RiseTopDepthKm = 1.5f, RiseMaxSedimentKm = 4f;
        public const float FanReachKm = 2500f, FanScaleKm = 800f;
        /// <summary>Below-sea basins smaller than this share of the surface are lakes, not ocean.</summary>
        public const float MinOceanShare = 0.005f;
        const int SeaIterations = 18;
        const float SeaBracketKm = 4f;

        public struct Stats
        {
            public float seaLevelKm, initialSeaLevelKm;
            public double stretchedKm3, erodedKm3, depositedKm3, subductedKm3, lostKm3;   // sediment volumes are bulk
            public int mouths, evaluations;
            public long ms;
        }

        /// <summary>Fills d.crustChangeKm, d.sedimentKm and d.marginType. inp: the version 3 elevation inputs of this
        /// geology and descriptors (before any erosion).</summary>
        public static Stats Run(GeologicalSnapshot s, TerrainDescriptors d, ElevationInputs inp, float liquidWaterKm3)
        {
            var sw = System.Diagnostics.Stopwatch.StartNew();
            var st = new Stats();
            int n = s.VertexCount;
            var h = s.header;
            float R = h.physicalRadiusKm;
            var P = new TectonicParams { oceanThick = h.oceanicThicknessKm, contThick = h.continentalThicknessKm };
            var pos = s.position;
            var adj = new MeshAdjacency(pos, s.triangles);
            var geo = new GeologySampler(s);
            var area = new float[n];
            for (int i = 0; i < n; i++) area[i] = adj.vertexArea[i] * R * R;
            var edgeKm = new float[adj.nb.Length];
            for (int i = 0; i < n; i++)
                for (int k = adj.start[i]; k < adj.start[i + 1]; k++)
                    edgeKm[k] = R * math.acos(math.clamp(math.dot(pos[i], pos[adj.nb[k]]), -1f, 1f));

            var t0 = s.crustThicknessKm;
            var age = new float[n]; var prof = new float[n];
            for (int i = 0; i < n; i++) { age[i] = inp.ocean[i].x; prof[i] = inp.vertexProfileKm[i]; }
            var cont = new bool[n];
            for (int i = 0; i < n; i++) cont[i] = TMath.CrustFrac(t0[i], P) >= 0.5f;

            // ---- 1. margin types
            var margin = ClassifyMargins(d, pos, adj, edgeKm, geo, R, cont, n);

            // ---- 2. passive margin stretching (once: independent of sea level)
            var thick = (float[])t0.Clone();
            for (int o = 0; o < n; o++)
            {
                if (cont[o] || (MarginType)margin[o] != MarginType.Passive) continue;
                double sumA = 0, sumTA = 0;
                for (int k = adj.start[o]; k < adj.start[o + 1]; k++)
                {
                    int c = adj.nb[k];
                    if (!cont[c] || d.plate[c] != d.plate[o]) continue;
                    sumA += area[c]; sumTA += thick[c] * area[c];
                }
                if (sumA <= 0) continue;
                float target = P.oceanThick + StretchFraction * ((float)(sumTA / sumA) - P.oceanThick);
                double need = (target - thick[o]) * area[o];
                if (need <= 0) continue;
                // take it from the continental neighbours, never below MinContinentalKm
                double avail = 0;
                for (int k = adj.start[o]; k < adj.start[o + 1]; k++)
                {
                    int c = adj.nb[k];
                    if (cont[c] && d.plate[c] == d.plate[o]) avail += math.max(0f, thick[c] - MinContinentalKm) * area[c];
                }
                double take = math.min(need, avail * 0.5);
                if (take <= 0) continue;
                for (int k = adj.start[o]; k < adj.start[o + 1]; k++)
                {
                    int c = adj.nb[k];
                    if (!cont[c] || d.plate[c] != d.plate[o]) continue;
                    double share = math.max(0f, thick[c] - MinContinentalKm) * area[c] / avail;
                    thick[c] -= (float)(take * share / area[c]);
                }
                thick[o] += (float)(take / area[o]);
                st.stretchedKm3 += take;
            }

            float Elev(float t, int i) => TMath.ElevationKm(t, age[i], P) + prof[i];
            var e0 = new float[n];
            for (int i = 0; i < n; i++) e0[i] = Elev(thick[i], i);
            st.initialSeaLevelKm = FormationClimate.SeaLevel(e0, area, liquidWaterKm3);

            // time since the last mountain building (never: the crust's age)
            var quiet = new float[n];
            for (int i = 0; i < n; i++) quiet[i] = s.lastOrogenyMyr[i] >= 0f ? s.lastOrogenyMyr[i] : s.crustAgeMyr[i];

            var ws = new Work(n);
            float Evaluate(float S)
            {
                st.evaluations++;
                ErodeAndDeposit(S, n, adj, edgeKm, area, thick, cont, quiet, margin, d.plate, age, prof, P, ws);
                return FormationClimate.SeaLevel(ws.elev, area, liquidWaterKm3);
            }

            // ---- 3–6. solve the sea level: g(S) = sea(S) − S falls as S rises (less land to erode)
            float lo = st.initialSeaLevelKm, hi = lo + SeaBracketKm;
            if (liquidWaterKm3 > 0f)
            {
                if (Evaluate(lo) <= lo) hi = lo;
                else
                    for (int it = 0; it < SeaIterations; it++)
                    {
                        float mid = 0.5f * (lo + hi);
                        if (Evaluate(mid) > mid) lo = mid; else hi = mid;
                    }
            }
            st.seaLevelKm = 0.5f * (lo + hi);
            Evaluate(st.seaLevelKm);   // final state at the solved level

            d.crustChangeKm = new float[n]; d.sedimentKm = new float[n]; d.marginType = margin;
            for (int i = 0; i < n; i++) { d.crustChangeKm[i] = ws.thick[i] - t0[i]; d.sedimentKm[i] = ws.sed[i]; }
            st.erodedKm3 = ws.erodedKm3; st.depositedKm3 = ws.depositedKm3; st.subductedKm3 = ws.subductedKm3;
            st.lostKm3 = ws.lostKm3; st.mouths = ws.mouths;
            d.header.hasMargins = true;
            d.header.marginSeaLevelKm = st.seaLevelKm;
            d.header.erodedKm3 = (float)st.erodedKm3; d.header.depositedKm3 = (float)st.depositedKm3;
            d.header.subductedKm3 = (float)st.subductedKm3; d.header.stretchedKm3 = (float)st.stretchedKm3;
            st.ms = sw.ElapsedMilliseconds;
            return st;
        }

        /// <summary>Scratch and results of one evaluation at a given sea level.</summary>
        sealed class Work
        {
            public readonly float[] thick, sed, elev, flux, coastKm;
            public readonly int[] recv, comp, order;
            public readonly bool[] marine;
            public double erodedKm3, depositedKm3, subductedKm3, lostKm3;
            public int mouths;
            public readonly MinHeap heap = new MinHeap();
            public readonly Dictionary<int, float> dist = new Dictionary<int, float>();
            public readonly List<int> visited = new List<int>();
            public Work(int n)
            {
                thick = new float[n]; sed = new float[n]; elev = new float[n]; flux = new float[n]; coastKm = new float[n];
                recv = new int[n]; comp = new int[n]; order = new int[n]; marine = new bool[n];
            }
        }

        static void ErodeAndDeposit(float S, int n, MeshAdjacency adj, float[] edgeKm, float[] area, float[] thick0, bool[] cont,
                                    float[] quiet, byte[] margin, int[] plate, float[] age, float[] prof, TectonicParams P, Work w)
        {
            w.erodedKm3 = w.depositedKm3 = w.subductedKm3 = w.lostKm3 = 0; w.mouths = 0;
            for (int i = 0; i < n; i++)
            {
                w.thick[i] = thick0[i]; w.sed[i] = 0f; w.flux[i] = 0f;
                w.elev[i] = TMath.ElevationKm(thick0[i], age[i], P) + prof[i];
            }

            // ---- the ocean: below-sea basins large enough (smaller ones are lakes, drained through like land)
            for (int i = 0; i < n; i++) { w.comp[i] = -1; w.marine[i] = false; }
            var stack = new Stack<int>(); var members = new List<int>();
            double total = 0; for (int i = 0; i < n; i++) total += area[i];
            for (int i = 0, c = 0; i < n; i++)
            {
                if (w.comp[i] >= 0 || w.elev[i] >= S) continue;
                members.Clear(); double A = 0;
                w.comp[i] = c; stack.Push(i);
                while (stack.Count > 0)
                {
                    int v = stack.Pop(); members.Add(v); A += area[v];
                    for (int k = adj.start[v]; k < adj.start[v + 1]; k++)
                    {
                        int u = adj.nb[k];
                        if (w.comp[u] < 0 && w.elev[u] < S) { w.comp[u] = c; stack.Push(u); }
                    }
                }
                if (A >= MinOceanShare * total) foreach (int v in members) w.marine[v] = true;
                c++;
            }

            // ---- coast distance over land (Dijkstra from the ocean)
            var heap = w.heap; heap.Clear();
            for (int i = 0; i < n; i++)
            {
                w.coastKm[i] = w.marine[i] ? 0f : float.MaxValue;
                if (w.marine[i]) heap.Push(0f, i);
            }
            while (heap.Count > 0)
            {
                heap.Pop(out float dv, out int v);
                if (dv > w.coastKm[v]) continue;
                for (int k = adj.start[v]; k < adj.start[v + 1]; k++)
                {
                    int u = adj.nb[k];
                    if (w.marine[u]) continue;
                    float du = dv + edgeKm[k];
                    if (du < w.coastKm[u]) { w.coastKm[u] = du; heap.Push(du, u); }
                }
            }

            // ---- erosion of continental land toward the base level
            for (int i = 0; i < n; i++)
            {
                if (!cont[i] || w.marine[i]) continue;
                float H0 = w.elev[i] - S;
                float dC = w.coastKm[i] == float.MaxValue ? 1e5f : w.coastKm[i];
                float Hb = BaseLevelInteriorKm * (1f - math.exp(-dC / BaseLevelScaleKm));
                if (H0 <= Hb) continue;
                float target = S + Hb + (H0 - Hb) * math.max(math.exp(-quiet[i] / ErosionTauMyr), ResidualRelief);
                float tMin = math.min(thick0[i], MinContinentalKm);
                float tNew;
                if (TMath.ElevationKm(tMin, age[i], P) + prof[i] >= target) tNew = tMin;
                else
                {
                    float a = tMin, b = thick0[i];
                    for (int it = 0; it < 30; it++)
                    {
                        float m = 0.5f * (a + b);
                        if (TMath.ElevationKm(m, age[i], P) + prof[i] < target) a = m; else b = m;
                    }
                    tNew = 0.5f * (a + b);
                }
                if (tNew >= thick0[i]) continue;
                double removed = (thick0[i] - tNew) * area[i];
                w.thick[i] = tNew;
                w.elev[i] = TMath.ElevationKm(tNew, age[i], P) + prof[i];
                w.erodedKm3 += removed;
                w.flux[i] = (float)(removed * CrustDensity / SedimentDensity);   // bulk sediment volume
            }

            // ---- routing: priority flood from the ocean; each land vertex drains to the neighbour it was reached from
            heap.Clear();
            var fill = w.coastKm;   // reused as the flood level
            for (int i = 0; i < n; i++) { w.recv[i] = -1; fill[i] = float.MaxValue; }
            for (int i = 0; i < n; i++) if (w.marine[i]) { fill[i] = S; heap.Push(S, i); }
            int count = 0;
            while (heap.Count > 0)
            {
                heap.Pop(out float lv, out int v);
                if (lv > fill[v]) continue;
                if (!w.marine[v]) w.order[count++] = v;
                for (int k = adj.start[v]; k < adj.start[v + 1]; k++)
                {
                    int u = adj.nb[k];
                    if (w.marine[u] || w.recv[u] >= 0) continue;
                    float lu = math.max(w.elev[u], lv);
                    w.recv[u] = v; fill[u] = lu; heap.Push(lu, u);
                }
            }
            for (int q = count - 1; q >= 0; q--)
            {
                int v = w.order[q];
                if (w.flux[v] > 0f && w.recv[v] >= 0) { w.flux[w.recv[v]] += w.flux[v]; w.flux[v] = 0f; }
            }
            // land that drains nowhere (no ocean reachable): its sediment is not placed
            for (int i = 0; i < n; i++) if (!w.marine[i] && w.flux[i] > 0f) { w.lostKm3 += w.flux[i]; w.flux[i] = 0f; }

            // ---- deposition at the mouths (marine vertices holding sediment), in index order
            for (int m = 0; m < n; m++)
            {
                if (!w.marine[m] || w.flux[m] <= 0f) continue;
                double V = w.flux[m]; w.flux[m] = 0f; w.mouths++;
                var type = (MarginType)margin[m];
                if (type == MarginType.None) type = MarginType.Passive;
                if (type == MarginType.Passive) V = Spread(m, V, S, 0, adj, edgeKm, area, plate, w);
                else V = FillTo(m, S - NarrowFillDepthKm, V, area, w);
                if (V <= 0) continue;
                if (type == MarginType.Active) { w.subductedKm3 += V; continue; }
                V = Spread(m, V, S, 1, adj, edgeKm, area, plate, w);
                if (V > 0) V = Spread(m, V, S, 2, adj, edgeKm, area, plate, w);
                // what the plate's ocean can't hold travels with it to a subduction zone (deep-sea sediment is recycled)
                if (V > 0) w.subductedKm3 += V;
            }
        }

        static double FillTo(int v, float levelKm, double V, float[] area, Work w)
        {
            double cap = math.max(0f, levelKm - w.elev[v]) / SedimentUplift * area[v];
            double take = math.min(cap, V);
            if (take <= 0) return V;
            float dz = (float)(take / area[v]);
            w.sed[v] += dz; w.elev[v] += SedimentUplift * dz; w.depositedKm3 += take;
            return V - take;
        }

        /// <summary>Spreads sediment from mouth m over marine vertices of its plate, nearest first. stage 0: shelf
        /// (to the shelf break, within ShelfReachKm); 1: continental rise (to RiseTopDepthKm below sea and at most
        /// RiseMaxSedimentKm thick, within RiseReachKm); 2: deep-sea fan (in proportion to area × exp(−d/FanScaleKm),
        /// within FanReachKm, never above RiseTopDepthKm below sea; repeated while it still places material). Returns
        /// what is left.</summary>
        static double Spread(int m, double V, float S, int stage, MeshAdjacency adj, float[] edgeKm, float[] area, int[] plate, Work w)
        {
            float reach = stage == 0 ? ShelfReachKm : stage == 1 ? RiseReachKm : FanReachKm;
            int pl = plate[m];
            var dist = w.dist; dist.Clear(); var visited = w.visited; visited.Clear();
            var heap = w.heap; heap.Clear();
            dist[m] = 0f; heap.Push(0f, m);
            while (heap.Count > 0)
            {
                heap.Pop(out float dv, out int v);
                if (dv > dist[v]) continue;
                visited.Add(v);
                for (int k = adj.start[v]; k < adj.start[v + 1]; k++)
                {
                    int u = adj.nb[k];
                    if (!w.marine[u] || plate[u] != pl) continue;
                    float du = dv + edgeKm[k];
                    if (du > reach) continue;
                    if (!dist.TryGetValue(u, out float old) || du < old) { dist[u] = du; heap.Push(du, u); }
                }
            }
            if (stage == 0)
            {
                foreach (int v in visited) { V = FillTo(v, S - ShelfBreakKm, V, area, w); if (V <= 0) break; }
                return V;
            }
            if (stage == 1)
            {
                foreach (int v in visited)
                {
                    float level = math.min(S - RiseTopDepthKm, w.elev[v] + SedimentUplift * math.max(0f, RiseMaxSedimentKm - w.sed[v]));
                    V = FillTo(v, level, V, area, w);
                    if (V <= 0) break;
                }
                return V;
            }
            for (int pass = 0; pass < 8 && V > 0; pass++)
            {
                double wsum = 0;
                foreach (int v in visited) if (w.elev[v] < S - RiseTopDepthKm) wsum += area[v] * math.exp(-dist[v] / FanScaleKm);
                if (wsum <= 0) break;
                double placed = 0, offer = V;
                foreach (int v in visited)
                {
                    if (w.elev[v] >= S - RiseTopDepthKm) continue;
                    double want = offer * area[v] * math.exp(-dist[v] / FanScaleKm) / wsum;
                    double left = FillTo(v, S - RiseTopDepthKm, want, area, w);
                    placed += want - left;
                }
                V -= placed;
                if (placed <= 1e-6 * offer) break;
            }
            return math.max(V, 0);
        }

        static byte[] ClassifyMargins(TerrainDescriptors d, float3[] pos, MeshAdjacency adj, float[] edgeKm, GeologySampler geo,
                                      float R, bool[] cont, int n)
        {
            // distance to the continent's edge (both sides), over the mesh
            var band = new float[n];
            var heap = new MinHeap();
            for (int i = 0; i < n; i++)
            {
                band[i] = float.MaxValue;
                for (int k = adj.start[i]; k < adj.start[i + 1]; k++)
                    if (cont[adj.nb[k]] != cont[i]) { band[i] = 0f; heap.Push(0f, i); break; }
            }
            while (heap.Count > 0)
            {
                heap.Pop(out float dv, out int v);
                if (dv > band[v]) continue;
                for (int k = adj.start[v]; k < adj.start[v + 1]; k++)
                {
                    int u = adj.nb[k]; float du = dv + edgeKm[k];
                    if (du <= MarginBandKm && du < band[u]) { band[u] = du; heap.Push(du, u); }
                }
            }
            var F = d.features;
            var trench = FeatureDistance.Of(F, f => f.type == FeatureType.Trench, pos, adj, geo, R, TrenchMarginKm);
            var transform = FeatureDistance.Of(F, f => f.type == FeatureType.Transform || f.type == FeatureType.StrikeSlipFault,
                                               pos, adj, geo, R, TransformMarginKm);
            var rift = FeatureDistance.Of(F, f => f.type == FeatureType.RidgeSegment || f.type == FeatureType.Rift, pos, adj, geo, R, RiftMarginKm);
            var m = new byte[n];
            for (int i = 0; i < n; i++)
            {
                if (band[i] > MarginBandKm) continue;
                m[i] = (byte)(trench.km[i] <= TrenchMarginKm ? MarginType.Active
                            : transform.km[i] <= TransformMarginKm ? MarginType.Transform
                            : rift.km[i] <= RiftMarginKm ? MarginType.YoungRift
                            : MarginType.Passive);
            }
            return m;
        }

        /// <summary>Binary min-heap of (key, vertex), ties broken by vertex index (deterministic).</summary>
        sealed class MinHeap
        {
            readonly List<(float k, int v)> _a = new List<(float, int)>();
            public int Count => _a.Count;
            public void Clear() => _a.Clear();
            static bool Less((float k, int v) x, (float k, int v) y) => x.k < y.k || (x.k == y.k && x.v < y.v);
            public void Push(float k, int v)
            {
                _a.Add((k, v));
                int i = _a.Count - 1;
                while (i > 0) { int p = (i - 1) >> 1; if (!Less(_a[i], _a[p])) break; (_a[i], _a[p]) = (_a[p], _a[i]); i = p; }
            }
            public void Pop(out float k, out int v)
            {
                (k, v) = _a[0];
                int last = _a.Count - 1;
                _a[0] = _a[last]; _a.RemoveAt(last);
                int i = 0, c = _a.Count;
                while (true)
                {
                    int l = 2 * i + 1, r = l + 1, s = i;
                    if (l < c && Less(_a[l], _a[s])) s = l;
                    if (r < c && Less(_a[r], _a[s])) s = r;
                    if (s == i) break;
                    (_a[i], _a[s]) = (_a[s], _a[i]); i = s;
                }
            }
        }
    }
}
