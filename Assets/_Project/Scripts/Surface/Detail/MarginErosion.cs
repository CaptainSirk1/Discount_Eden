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
    ///    Version 5: closed depressions on land trap what reaches them, in proportion to the runoff reaching them
    ///    (<see cref="DeliveryRunoffMm"/>; the rest of their catchment's erosion does not happen) (filled from the lowest vertex up, at most to
    ///    the spill level; the rest overflows), except active ones (rifts, young belts), which subside as they fill.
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
        // version 5 (FINAL_DETAIL_PASS.md §4.3.1): erosion keeps the continent's long-wavelength shape
        /// <summary>Gaussian scale (km) separating the long-wavelength shape of the land, which erosion lowers slowly
        /// (it is held up by the crust's thickness), from the short-wavelength relief, which it wears down.</summary>
        public const float LongWaveKm = 600f;
        public const float LongTauMyr = 300f;
        /// <summary>Share of the long-wavelength height above sea level that even the oldest crust keeps.</summary>
        public static float LongResidual = 0.2f;
        /// <summary>Version 5: a closed depression with at least this share of its area active (rifting, young crust:
        /// Hydrology's rule per vertex) subsides as fast as it fills and traps no sediment.</summary>
        public const float ActiveBasinShare = 0.25f;
        /// <summary>Version 5: catchment mean runoff (mm/yr) at which a closed basin receives all the sediment its
        /// catchment can give; below it, the share delivered is runoff / this, and the rest of the catchment's erosion
        /// does not happen (dry land erodes little and stores what moves in fans). A first guess (§6.3).</summary>
        public const float DeliveryRunoffMm = 100f;
        /// <summary>Land rises from sea level at the coast over this scale (km): the coastal plain.</summary>
        public const float CoastalPlainKm = 200f;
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
            /// <summary>Version 5: sediment trapped in closed depressions on land (part of depositedKm3), the number of
            /// depressions that received any, and how many of those it filled to their spill level.</summary>
            public double basinKm3, retainedKm3;
            public int basinsFed, basinsFilled;
            public int mouths, evaluations;
            public long ms;
        }

        /// <summary>Fills d.crustChangeKm, d.sedimentKm and d.marginType. inp: the version 3 elevation inputs of this
        /// geology and descriptors (before any erosion).</summary>
        public static Stats Run(GeologicalSnapshot s, TerrainDescriptors d, ElevationInputs inp, float liquidWaterKm3, TerrainSettings terrain,
                                float[] runoffMm = null)
        {
            int terrainVersion = terrain.version;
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
            if (terrainVersion >= 5)
            {
                // the continents' thermal offset (§4.3.3) is a fixed per-vertex term, like the feature profiles
                var thermal = ContinentalThermal.OffsetKm(s, adj.vertexArea);
                for (int i = 0; i < n; i++) prof[i] += thermal[i];
            }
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
            // version 4 read lastOrogenyMyr (a simulation time) as an elapsed time; kept for version 4 worlds,
            // fixed from version 5 (§4.3.3)
            for (int i = 0; i < n; i++)
                quiet[i] = terrainVersion >= 5 ? ContinentalThermal.ThermalAgeMyr(s, i)
                         : s.lastOrogenyMyr[i] >= 0f ? s.lastOrogenyMyr[i] : s.crustAgeMyr[i];

            // version 5: the long-wavelength elevation of the land, smoothed over continental land only (so the coast's
            // drop does not round the continent into a dome)
            float[] longKm = null;
            if (terrainVersion >= 5) longKm = LongWave(e0, cont, st.initialSeaLevelKm, adj, edgeKm, n);

            // version 5: closed depressions trap sediment, except where they subside as fast as they fill (the same
            // activity rule as the hydrology's sill incision, Hydrology.ActiveFaultActivity / ActiveBasinMyr)
            bool[] active = null;
            float[] relief = null;
            if (terrainVersion >= 5)
            {
                active = new bool[n];
                for (int i = 0; i < n; i++)
                    active[i] = s.faultActivity[i] >= Hydrology.ActiveFaultActivity || quiet[i] < Hydrology.ActiveBasinMyr;
                // the hollows the hydrology sees are those of the drawn surface (the elevation function at mesh
                // resolution), not of the base alone: route and fill over base + the function's own relief, taken once
                // from the uneroded surface (it hardly depends on the base)
                relief = Hydrology.Elevation(s, inp, terrain);
                for (int i = 0; i < n; i++) relief[i] -= inp.baseKm[i] + inp.vertexProfileKm[i];
            }

            var ws = new Work(n);
            float Evaluate(float S)
            {
                st.evaluations++;
                ErodeAndDeposit(S, n, adj, edgeKm, area, thick, cont, quiet, margin, d.plate, age, prof, P, longKm, active, relief, runoffMm, ws);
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
            st.basinKm3 = ws.basinKm3; st.retainedKm3 = ws.retainedKm3; st.basinsFed = ws.basinsFed; st.basinsFilled = ws.basinsFilled;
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
            public double erodedKm3, depositedKm3, subductedKm3, lostKm3, basinKm3, retainedKm3;
            public int mouths, basinsFed, basinsFilled;
            public readonly int[] dep, posOf;
            public readonly List<int> basinStart = new List<int>(), basinMembers = new List<int>(), basinHead = new List<int>();
            public readonly List<bool> basinActive = new List<bool>();
            public readonly List<double> basinSed = new List<double>(), basinWater = new List<double>(), basinCatch = new List<double>();
            public readonly List<float> basinDelivery = new List<float>();
            public double[] water, catchKm2;
            public int[] firstBasin;
            public readonly MinHeap heap = new MinHeap();
            public readonly Dictionary<int, float> dist = new Dictionary<int, float>();
            public readonly List<int> visited = new List<int>();
            public Work(int n)
            {
                thick = new float[n]; sed = new float[n]; elev = new float[n]; flux = new float[n]; coastKm = new float[n];
                recv = new int[n]; comp = new int[n]; order = new int[n]; marine = new bool[n];
                dep = new int[n]; posOf = new int[n];
            }
        }

        static void ErodeAndDeposit(float S, int n, MeshAdjacency adj, float[] edgeKm, float[] area, float[] thick0, bool[] cont,
                                    float[] quiet, byte[] margin, int[] plate, float[] age, float[] prof, TectonicParams P,
                                    float[] longKm, bool[] active, float[] relief, float[] runoffMm, Work w)
        {
            w.erodedKm3 = w.depositedKm3 = w.subductedKm3 = w.lostKm3 = w.basinKm3 = w.retainedKm3 = 0;
            w.mouths = w.basinsFed = w.basinsFilled = 0;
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
                float target;
                if (longKm != null)
                {
                    // version 5: long and short wavelengths decay separately; interior lows stay low
                    float L = longKm[i] - S, r = H0 - L;
                    float kS = math.max(math.exp(-quiet[i] / ErosionTauMyr), ResidualRelief);
                    float kL = math.max(math.exp(-quiet[i] / LongTauMyr), LongResidual);
                    float Ht = math.max(0f, kL * L + kS * r) * (1f - math.exp(-dC / CoastalPlainKm));
                    if (H0 <= Ht) continue;
                    target = S + Ht;
                }
                else
                {
                    float Hb = BaseLevelInteriorKm * (1f - math.exp(-dC / BaseLevelScaleKm));
                    if (H0 <= Hb) continue;
                    target = S + Hb + (H0 - Hb) * math.max(math.exp(-quiet[i] / ErosionTauMyr), ResidualRelief);
                }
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
                    float lu = math.max(w.elev[u] + (relief != null ? relief[u] : 0f), lv);
                    w.recv[u] = v; fill[u] = lu; heap.Push(lu, u);
                }
            }
            if (active != null) FindBasins(n, count, adj, area, fill, active, relief, w);
            if (active != null && runoffMm != null)
                LimitByDelivery(n, count, area, thick0, age, prof, P, runoffMm, w);
            for (int q = count - 1; q >= 0; q--)
            {
                int v = w.order[q];
                int c = active != null ? w.dep[v] : -1;
                if (c >= 0)
                {
                    // a closed depression collects everything reaching any of its vertices; its head (the vertex the
                    // flood entered by) is processed last and fills it, the rest overflows from the head
                    w.basinSed[c] += w.flux[v]; w.flux[v] = 0f;
                    if (v != w.basinHead[c]) continue;
                    double V = w.basinSed[c];
                    if (V > 0) V = FillBasin(c, V, fill, area, relief, w);
                    w.flux[v] = (float)V;
                }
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

        /// <summary>Long-wavelength elevation (km): repeated one-ring averages over continental land (at the uneroded
        /// sea level), about a Gaussian of <see cref="LongWaveKm"/>; the pass count follows the mesh spacing (each pass
        /// adds ~3h²/7 of variance per axis). Other vertices keep their own elevation.</summary>
        static float[] LongWave(float[] e0, bool[] cont, float sea, MeshAdjacency adj, float[] edgeKm, int n)
        {
            double hSum = 0; for (int k = 0; k < edgeKm.Length; k++) hSum += edgeKm[k];
            float h = (float)(hSum / math.max(edgeKm.Length, 1));
            int passes = math.max(1, (int)math.round(7f * LongWaveKm * LongWaveKm / (3f * h * h)));
            var mask = new bool[n];
            for (int i = 0; i < n; i++) mask[i] = cont[i] && e0[i] >= sea;
            var a = (float[])e0.Clone(); var b = (float[])e0.Clone();
            for (int p = 0; p < passes; p++)
            {
                for (int i = 0; i < n; i++)
                {
                    if (!mask[i]) continue;
                    float sum = a[i]; int c = 1;
                    for (int k = adj.start[i]; k < adj.start[i + 1]; k++)
                    {
                        int j = adj.nb[k];
                        if (mask[j]) { sum += a[j]; c++; }
                    }
                    b[i] = sum / c;
                }
                (a, b) = (b, a);
            }
            return a;
        }

        /// <summary>Version 5: the closed depressions of the flooded surface (§6.3): connected non-marine vertices below
        /// their flood level (fill), one level per depression. A depression with at least ActiveBasinShare of its area
        /// active subsides as fast as it fills and is skipped (w.dep −1). Its head is its first vertex in flood order.</summary>
        static void FindBasins(int n, int count, MeshAdjacency adj, float[] area, float[] fill, bool[] active, float[] relief, Work w)
        {
            w.basinStart.Clear(); w.basinMembers.Clear(); w.basinHead.Clear(); w.basinActive.Clear(); w.basinSed.Clear();
            for (int i = 0; i < n; i++) { w.dep[i] = -1; w.posOf[i] = int.MaxValue; }
            for (int q = 0; q < count; q++) w.posOf[w.order[q]] = q;
            var stack = new Stack<int>();
            for (int i = 0; i < n; i++)
            {
                if (w.marine[i] || w.dep[i] >= 0 || !(fill[i] > w.elev[i] + relief[i]) || w.posOf[i] == int.MaxValue) continue;
                int c = w.basinHead.Count, head = i; double actA = 0, allA = 0;
                w.basinStart.Add(w.basinMembers.Count);
                w.dep[i] = c; stack.Push(i);
                while (stack.Count > 0)
                {
                    int v = stack.Pop(); w.basinMembers.Add(v);
                    allA += area[v]; if (active[v]) actA += area[v];
                    if (w.posOf[v] < w.posOf[head]) head = v;
                    for (int k = adj.start[v]; k < adj.start[v + 1]; k++)
                    {
                        int u = adj.nb[k];
                        if (w.dep[u] < 0 && !w.marine[u] && fill[u] == fill[i] && fill[u] > w.elev[u] + relief[u]) { w.dep[u] = c; stack.Push(u); }
                    }
                }
                w.basinHead.Add(head); w.basinActive.Add(actA >= ActiveBasinShare * allA); w.basinSed.Add(0);
            }
            w.basinStart.Add(w.basinMembers.Count);
            // active depressions pass their sediment through, as before version 5
            for (int i = 0; i < n; i++) if (w.dep[i] >= 0 && w.basinActive[w.dep[i]]) w.dep[i] = -1;
        }

        /// <summary>Version 5: the share of its catchment's erosion a closed basin receives, from the catchment's mean
        /// formation runoff (water collected like the sediment: everything reaching the basin, including overflow from
        /// basins upstream). Land whose drainage first reaches a basin keeps the undelivered share of its erosion as
        /// crust (its elevation is raised back; the routing found above is kept).</summary>
        static void LimitByDelivery(int n, int count, float[] area, float[] thick0, float[] age, float[] prof,
                                    TectonicParams P, float[] runoffMm, Work w)
        {
            if (w.water == null) { w.water = new double[n]; w.catchKm2 = new double[n]; w.firstBasin = new int[n]; }
            int nb = w.basinHead.Count;
            w.basinWater.Clear(); w.basinCatch.Clear(); w.basinDelivery.Clear();
            for (int c = 0; c < nb; c++) { w.basinWater.Add(0); w.basinCatch.Add(0); w.basinDelivery.Add(1f); }
            for (int i = 0; i < n; i++)
            {
                w.firstBasin[i] = -1;
                bool land = !w.marine[i];
                w.water[i] = land ? math.max(0f, runoffMm[i]) * area[i] : 0; w.catchKm2[i] = land ? area[i] : 0;
            }
            for (int q = count - 1; q >= 0; q--)
            {
                int v = w.order[q], c = w.dep[v];
                if (c >= 0)
                {
                    w.basinWater[c] += w.water[v]; w.basinCatch[c] += w.catchKm2[v]; w.water[v] = w.catchKm2[v] = 0;
                    if (v != w.basinHead[c]) continue;
                    double mean = w.basinCatch[c] > 0 ? w.basinWater[c] / w.basinCatch[c] : 0;
                    w.basinDelivery[c] = math.saturate((float)(mean / DeliveryRunoffMm));
                    w.water[v] = w.basinWater[c]; w.catchKm2[v] = w.basinCatch[c];
                }
                int r = w.recv[v];
                if (r >= 0 && !w.marine[r]) { w.water[r] += w.water[v]; w.catchKm2[r] += w.catchKm2[v]; w.water[v] = w.catchKm2[v] = 0; }
            }
            for (int q = 0; q < count; q++)
            {
                int v = w.order[q], r = w.recv[v];
                w.firstBasin[v] = w.dep[v] >= 0 ? w.dep[v] : r >= 0 ? w.firstBasin[r] : -1;
            }
            for (int i = 0; i < n; i++)
            {
                int c = w.firstBasin[i];
                if (c < 0 || w.flux[i] <= 0f) continue;
                float k = w.basinDelivery[c];
                if (k >= 1f) continue;
                double keep = (thick0[i] - w.thick[i]) * area[i] * (1f - k);
                w.thick[i] += (thick0[i] - w.thick[i]) * (1f - k);
                w.elev[i] = TMath.ElevationKm(w.thick[i], age[i], P) + prof[i];
                w.flux[i] *= k;
                w.erodedKm3 -= keep; w.retainedKm3 += keep;
            }
        }

        /// <summary>Fills depression c from its lowest vertex up with bulk sediment volume V (km³), a flat floor at the
        /// level where it runs out, at most the spill level; returns what overflows.</summary>
        static double FillBasin(int c, double V, float[] fill, float[] area, float[] relief, Work w)
        {
            int a = w.basinStart[c], b = w.basinStart[c + 1];
            float L = fill[w.basinHead[c]];
            double Room(float level)
            {
                double r = 0;
                for (int j = a; j < b; j++) { int v = w.basinMembers[j]; r += math.max(0f, level - w.elev[v] - relief[v]) * area[v]; }
                return r / SedimentUplift;
            }
            w.basinsFed++;
            double cap = Room(L);
            float top = L;
            if (V >= cap) { w.basinsFilled++; }
            else
            {
                float lo = float.MaxValue;
                for (int j = a; j < b; j++) { int v = w.basinMembers[j]; lo = math.min(lo, w.elev[v] + relief[v]); }
                float hi = L;
                for (int it = 0; it < 40; it++)
                {
                    float m = 0.5f * (lo + hi);
                    if (Room(m) < V) lo = m; else hi = m;
                }
                top = lo;
            }
            double put = 0;
            for (int j = a; j < b; j++)
            {
                int v = w.basinMembers[j];
                float dz = math.max(0f, top - w.elev[v] - relief[v]);
                if (dz <= 0f) continue;
                w.sed[v] += dz / SedimentUplift; w.elev[v] += dz;
                put += dz / SedimentUplift * area[v];
            }
            w.depositedKm3 += put; w.basinKm3 += put;
            return math.max(0.0, V - put);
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
        internal sealed class MinHeap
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
