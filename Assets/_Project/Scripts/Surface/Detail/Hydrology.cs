using System.Collections.Generic;
using PlanetGen.Tectonics;
using Unity.Mathematics;

namespace PlanetGen.Surface.Detail
{
    /// <summary>What a closed depression of the drainage graph holds (FINAL_DETAIL_PASS.md §6.3). Stored in detail.bin:
    /// append, never renumber.</summary>
    public enum DepressionKind : byte
    {
        Breached = 0,    // too shallow or small to be a lake at mesh scale: water passes through to the spill point
        Terminal = 1,    // a lake whose evaporation balances its inflow below the spill level (Caspian, Chad)
        Open = 2,        // a lake full to its spill level; the surplus continues downstream
        Dry = 3,         // no water reaches it in the formation climate: a closed basin (salt flat)
        Submerged = 4,   // under today's sea; only matters if the sea falls
    }

    /// <summary>
    /// Coarse hydrology of the final planet (Docs/World/FINAL_DETAIL_PASS.md §6.3 phase A, Experimental): a fixed
    /// drainage graph on the geology mesh, closed depressions, and the formation climate's lakes.
    ///
    /// 1. Sinks: ocean vertices (below-sea components of at least <see cref="MarginErosion.MinOceanShare"/> of the
    ///    surface) deeper than the drainage base, S − <see cref="DrainageBelowSeaKm"/>. Routes run across the shelf
    ///    above it, so they already exist where the sea may retreat.
    /// 2. Priority flood from the sinks gives the filled surface. Each vertex drains to the neighbour of steepest
    ///    descent (by slope) on it. Inside a depression (flooded vertices, one level each), flow follows a
    ///    breadth-first tree to the first vertex the flood reached, which drains to the rim (the outlet).
    ///    Every receiver was popped before its donor, so the graph has no cycles.
    /// 3. Depressions shallower than <see cref="BreachDepthKm"/> or with fewer than <see cref="BreachMinVertices"/>
    ///    vertices are breached (at ~20,000 km² a vertex, every shallow pit would otherwise be a huge lake).
    /// 4. Formation runoff: Budyko–Fu on the formation precipitation and a degree-month potential evaporation
    ///    (<see cref="PetMm"/>); ice-covered land returns all its precipitation.
    /// 5. Lakes from the water balance, upstream first: each depression captures what reaches it and rises through its
    ///    hypsometry until open-water evaporation matches inflow (terminal), or fills to the spill level and passes the
    ///    surplus on (open), or gets nothing (dry).
    /// 6. Version 5, sill incision: an open lake outside a tectonically active basin is breached (its outlet was cut
    ///    down over geological time) and the balance rerun (<see cref="ActiveFaultActivity"/>, <see cref="ActiveBasinMyr"/>).
    /// The surface is <see cref="Elevation"/>: from version 5 the elevation function itself at the vertices, so the
    /// water follows the terrain as drawn.
    ///
    /// Stored: receiver and depression per vertex, and per depression its outlet, spill level, lake level and kind.
    /// Catchment, discharge and trunks are derived (<see cref="Derive"/>). Deterministic: single-threaded, fixed
    /// orders, index tie-breaks. Constants are first guesses (§9 question 7).
    ///
    /// Known simplification: a flooded region is one depression even if it holds several pits; its lake is evaluated
    /// as one water body at one level. Stats count such regions ("nested").
    /// </summary>
    public static class Hydrology
    {
        public const float DrainageBelowSeaKm = MarginErosion.ShelfBreakKm;   // routes reach S − 0.13 km
        public const float TrunkCatchmentKm2 = 1e5f;
        public const float BreachDepthKm = 0.05f;
        public const int BreachMinVertices = 2;
        public const float BudykoW = 2.6f;
        /// <summary>Potential evaporation per month per °C of monthly mean temperature above 0 °C (mm). Earth-calibrated
        /// guess: ~1,600 mm/yr in the humid tropics, ~650 at 10 °C with ±12 °C seasons.</summary>
        public const float PetMmPerDegreeMonth = 5.1f;
        public const float OpenWaterPetFactor = 1.25f;
        /// <summary>Version 5 sill incision: an open lake survives only in a tectonically active basin, one with a vertex
        /// whose faultActivity is at least this, or whose continental thermal age (time since the last orogeny or crust
        /// formation) is below <see cref="ActiveBasinMyr"/>. Elsewhere its outlet was cut down over geological time.</summary>
        public const float ActiveFaultActivity = 0.3f, ActiveBasinMyr = 50f;
        const float KmPerMm = 1e-6f;

        public struct Stats
        {
            public int sinks, depressions, breached, terminal, open, dry, submerged, nested, trunkMouths, sillPasses;
            public float lakeAreaKm2, landAreaKm2, closedLandKm2, runoffKm3Yr, oceanInflowKm3Yr, lakeLossKm3Yr, residualKm3Yr;
            public float largestBasinShare, fiveLargestShare, maxDischargeM3s;
            public long ms;
        }

        /// <summary>Fills the hydrology of d (needs the formation climate). ei: the elevation inputs of this geology
        /// and d (the surface the climate saw).</summary>
        public static Stats Run(GeologicalSnapshot s, TerrainDescriptors d, ElevationInputs ei, TerrainSettings terrain)
        {
            var sw = System.Diagnostics.Stopwatch.StartNew();
            int n = s.VertexCount;
            float R = s.header.physicalRadiusKm;
            var adj = new MeshAdjacency(s.position, s.triangles);
            var elev = Elevation(s, ei, terrain);
            var area = new float[n];
            for (int i = 0; i < n; i++) area[i] = adj.vertexArea[i] * R * R;
            float S = d.header.climateSeaLevelKm, baseKm = S - DrainageBelowSeaKm;
            var ocean = OceanMask(elev, area, adj, S);

            // ---- 1. sinks and 2. priority flood
            var heap = new MarginErosion.MinHeap();
            var fill = new float[n]; var parent = new int[n]; var pop = new int[n];
            var recv = new int[n];
            int sinks = 0;
            for (int i = 0; i < n; i++) { fill[i] = float.MaxValue; parent[i] = -1; pop[i] = -1; recv[i] = -1; }
            for (int i = 0; i < n; i++) if (ocean[i] && elev[i] < baseKm) { fill[i] = elev[i]; heap.Push(elev[i], i); sinks++; }
            if (sinks == 0)   // no ocean: the lowest vertex is the only sink
            {
                int lo = 0; for (int i = 1; i < n; i++) if (elev[i] < elev[lo]) lo = i;
                fill[lo] = elev[lo]; heap.Push(elev[lo], lo); sinks = 1;
            }
            int popped = 0;
            while (heap.Count > 0)
            {
                heap.Pop(out float lv, out int v);
                if (pop[v] >= 0 || lv > fill[v]) continue;
                pop[v] = popped++;
                for (int k = adj.start[v]; k < adj.start[v + 1]; k++)
                {
                    int u = adj.nb[k];
                    if (pop[u] >= 0) continue;
                    float lu = math.max(elev[u], lv);
                    if (lu < fill[u]) { fill[u] = lu; parent[u] = v; heap.Push(lu, u); }
                }
            }
            bool IsSink(int v) => parent[v] < 0;

            // receivers: steepest descent on the filled surface; flats fall back to the flood parent
            for (int v = 0; v < n; v++)
            {
                if (IsSink(v)) continue;
                int best = -1; float bestSlope = 0f;
                for (int k = adj.start[v]; k < adj.start[v + 1]; k++)
                {
                    int u = adj.nb[k];
                    if (fill[u] >= fill[v]) continue;
                    float slope = (fill[v] - fill[u]) / math.max(EdgeKm(s.position[v], s.position[u], R), 1e-3f);
                    if (slope > bestSlope) { bestSlope = slope; best = u; }
                }
                recv[v] = best >= 0 ? best : parent[v];
            }

            // ---- depressions: connected flooded vertices (one fill level each)
            var dep = new int[n];
            for (int i = 0; i < n; i++) dep[i] = -1;
            var outlet = new List<int>(); var spill = new List<float>(); var kind = new List<byte>();
            var queue = new Queue<int>(); var members = new List<int>();
            int nested = 0, sillPasses = 0;
            for (int i = 0; i < n; i++)
            {
                if (dep[i] >= 0 || IsSink(i) || !(fill[i] > elev[i])) continue;
                int id = outlet.Count;
                members.Clear(); queue.Enqueue(i); dep[i] = id;
                while (queue.Count > 0)
                {
                    int v = queue.Dequeue(); members.Add(v);
                    for (int k = adj.start[v]; k < adj.start[v + 1]; k++)
                    {
                        int u = adj.nb[k];
                        if (dep[u] < 0 && !IsSink(u) && fill[u] > elev[u]) { dep[u] = id; queue.Enqueue(u); }
                    }
                }
                int root = members[0]; float minE = elev[root]; int pits = 0;
                foreach (int v in members)
                {
                    if (pop[v] < pop[root]) root = v;
                    minE = math.min(minE, elev[v]);
                    bool pit = true;
                    for (int k = adj.start[v]; k < adj.start[v + 1]; k++) if (elev[adj.nb[k]] < elev[v]) { pit = false; break; }
                    if (pit) pits++;
                }
                if (pits > 1) nested++;
                // flow inside: breadth-first tree toward the root, which drains to the rim
                queue.Enqueue(root);
                var seen = new HashSet<int> { root };
                while (queue.Count > 0)
                {
                    int v = queue.Dequeue();
                    for (int k = adj.start[v]; k < adj.start[v + 1]; k++)
                    {
                        int u = adj.nb[k];
                        if (dep[u] == id && seen.Add(u)) { recv[u] = v; queue.Enqueue(u); }
                    }
                }
                recv[root] = parent[root];
                outlet.Add(parent[root]); spill.Add(fill[root]);
                kind.Add((byte)(ocean[root] ? DepressionKind.Submerged
                              : fill[root] - minE < BreachDepthKm || members.Count < BreachMinVertices ? DepressionKind.Breached
                              : DepressionKind.Terminal));   // provisional: the balance decides terminal, open or dry
            }

            d.hydroReceiver = recv; d.hydroDepression = dep;
            d.depressionOutlet = outlet.ToArray(); d.depressionSpillKm = spill.ToArray(); d.depressionKind = kind.ToArray();
            d.depressionLakeKm = new float[outlet.Count];
            var h = d.header;
            h.hasHydrology = true; h.hydroSeaLevelKm = S; h.hydroDrainageBaseKm = baseKm; h.hydroTrunkKm2 = TrunkCatchmentKm2;
            h.hydroBreachDepthKm = BreachDepthKm; h.hydroBreachMinVertices = BreachMinVertices; h.hydroBudykoW = BudykoW;
            h.hydroPetMmPerDegreeMonth = PetMmPerDegreeMonth; h.hydroOpenWaterPetFactor = OpenWaterPetFactor;
            h.depressionCount = outlet.Count;

            // ---- 4–5. formation runoff and lakes
            var f = Derive(s, d, ei, terrain, S, adj, elev);
            if (terrain.version >= 5)
            {
                // 6. sill incision: an overflowing lake cuts its outlet down and drains, unless tectonics keeps the
                // basin subsiding (an active boundary or recent deformation nearby). Repeat while kinds change
                // (breaching passes more water downstream).
                var active = new bool[outlet.Count];
                for (int v = 0; v < n; v++)
                {
                    int k = dep[v];
                    if (k < 0) continue;
                    if (s.faultActivity[v] >= ActiveFaultActivity || ContinentalThermal.ThermalAgeMyr(s, v) < ActiveBasinMyr) active[k] = true;
                }
                for (int pass = 0; pass < 4; pass++)
                {
                    bool changed = false;
                    for (int k = 0; k < outlet.Count; k++)
                        if ((DepressionKind)f.kind[k] == DepressionKind.Open && !active[k])
                        {
                            d.depressionKind[k] = (byte)DepressionKind.Breached; changed = true;
                        }
                    if (!changed) break;
                    f = Derive(s, d, ei, terrain, S, adj, elev);
                    sillPasses++;
                }
            }
            for (int k = 0; k < outlet.Count; k++)
            {
                d.depressionKind[k] = f.kind[k];
                d.depressionLakeKm[k] = f.lakeLevelKm[k];
            }

            // ---- stats
            var st = new Stats { sinks = sinks, depressions = outlet.Count, nested = nested, sillPasses = sillPasses };
            foreach (byte k in d.depressionKind)
                switch ((DepressionKind)k)
                {
                    case DepressionKind.Breached: st.breached++; break;
                    case DepressionKind.Terminal: st.terminal++; break;
                    case DepressionKind.Open: st.open++; break;
                    case DepressionKind.Dry: st.dry++; break;
                    case DepressionKind.Submerged: st.submerged++; break;
                }
            var basinArea = new Dictionary<int, double>();
            for (int v = 0; v < n; v++)
            {
                if (f.ocean[v]) continue;
                st.landAreaKm2 += area[v];
                if (f.lake[v]) st.lakeAreaKm2 += area[v];
                if (f.basin[v] >= n) st.closedLandKm2 += area[v];
                basinArea.TryGetValue(f.basin[v], out double a); basinArea[f.basin[v]] = a + area[v];
                if (f.trunk[v] && (recv[v] < 0 || !f.trunk[recv[v]] || f.ocean[recv[v]] || f.captured[recv[v]])) st.trunkMouths++;
                st.maxDischargeM3s = math.max(st.maxDischargeM3s, f.flowKm3Yr[v] * M3sPerKm3Yr);
            }
            var areas = new List<double>(basinArea.Values);
            areas.Sort((a, b) => b.CompareTo(a));
            double top5 = 0; for (int i = 0; i < math.min(5, areas.Count); i++) top5 += areas[i];
            st.largestBasinShare = areas.Count > 0 ? (float)(areas[0] / st.landAreaKm2) : 0f;
            st.fiveLargestShare = (float)(top5 / math.max(st.landAreaKm2, 1f));
            st.runoffKm3Yr = (float)f.runoffKm3Yr; st.oceanInflowKm3Yr = (float)f.oceanInflowKm3Yr;
            st.lakeLossKm3Yr = (float)f.lakeLossKm3Yr;
            st.residualKm3Yr = (float)(f.runoffKm3Yr - f.oceanInflowKm3Yr - f.lakeLossKm3Yr - f.lostKm3Yr);
            st.ms = sw.ElapsedMilliseconds;
            return st;
        }

        public const float M3sPerKm3Yr = 1e9f / 3.15576e7f;

        // ---- phase B: the water level the view and ground queries use (FINAL_DETAIL_PASS.md §6.3 phase B)
        /// <summary>Per-vertex water codes: <see cref="SeaCode"/> on the sea (below sea level, not in an inland
        /// depression), <see cref="CoastCode"/> on land next to it, <see cref="LandCode"/> on other land outside inland
        /// depressions, the lake level (km) in a depression holding a lake and on the ring of vertices around it,
        /// <see cref="DryCode"/> in a depression without one (no water, even below sea level).</summary>
        public const float CoastCode = 3e6f, LandCode = 2e6f, SeaCode = 1e6f, DryCode = -1e6f;

        /// <summary>Per-vertex water codes for the view (null without hydrology: the sea everywhere, as before).
        /// tri: the mesh triangles; baseKm: each vertex's elevation in the view (km); seaKm: the sea level.
        /// The lake level reaches one ring past the depression: the drawn terrain has finer detail than the hydrology's,
        /// and dips below the level just outside it; without the ring the shore is cut off along triangle edges.</summary>
        public static float[] WaterCodes(TerrainDescriptors d, int[] tri, float[] baseKm, float seaKm)
        {
            if (d == null || !d.header.hasHydrology || d.hydroDepression == null) return null;
            int n = d.hydroDepression.Length;
            var c = new float[n];
            for (int v = 0; v < n; v++)
            {
                int k = d.hydroDepression[v];
                if (k < 0 || d.depressionKind[k] == (byte)DepressionKind.Submerged) { c[v] = baseKm[v] < seaKm ? SeaCode : LandCode; continue; }
                float L = d.depressionLakeKm[k];
                c[v] = float.IsNaN(L) ? DryCode : L;
            }
            var ring = (float[])c.Clone();
            for (int t = 0; t + 2 < tri.Length; t += 3)
                for (int a = 0; a < 3; a++)
                    if (c[tri[t + a]] == SeaCode)
                        for (int b = 0; b < 3; b++) if (c[tri[t + b]] == LandCode) ring[tri[t + b]] = CoastCode;
            for (int t = 0; t + 2 < tri.Length; t += 3)
                for (int a = 0; a < 3; a++)
                {
                    float L = c[tri[t + a]];
                    if (L <= 0.5f * DryCode || L >= 0.5f * SeaCode) continue;   // not a lake vertex
                    for (int b = 0; b < 3; b++)
                    {
                        int u = tri[t + b];
                        if (c[u] == LandCode && ring[u] != CoastCode) ring[u] = ring[u] == LandCode ? L : math.max(ring[u], L);
                    }
                }
            return ring;
        }

        /// <summary>How far (km) a lake's level falls across the triangles just outside its ring, and the sea's away from
        /// the coast, so a shore follows the terrain instead of ending at a triangle edge, and inland dips the hydrology
        /// does not resolve stay dry.</summary>
        public const float ShoreFadeKm = 0.5f;

        /// <summary>Water level (km) at a point of a triangle from its vertices' codes and the point's barycentric weights
        /// w (the shader's twin, SurfaceNatural.shader WaterLevelKm). A triangle touching an inland depression or a
        /// lake's ring has the highest lake level among its vertices, lowered by <see cref="ShoreFadeKm"/> toward vertices
        /// outside the lake and its ring (so the level is continuous), or no water if none holds a lake, but never less
        /// than the sea if it touches the sea. Any other has the sea, lowered the same way toward vertices away from the
        /// coast (dips below sea level inland, too small for the hydrology, stay dry). Water lies where the elevation is
        /// below it.</summary>
        public static float WaterLevelKm(float a, float b, float c, float3 w, float seaKm)
        {
            float L = DryCode; bool inland = false, sea = false;
            Code(a, ref L, ref inland, ref sea); Code(b, ref L, ref inland, ref sea); Code(c, ref L, ref inland, ref sea);
            if (!inland)
                return seaKm - ShoreFadeKm * (1f - ((a >= 0.5f * SeaCode && a != LandCode ? w.x : 0f) + (b >= 0.5f * SeaCode && b != LandCode ? w.y : 0f)
                                                    + (c >= 0.5f * SeaCode && c != LandCode ? w.z : 0f)));
            float m = (IsLake(a) ? w.x : 0f) + (IsLake(b) ? w.y : 0f) + (IsLake(c) ? w.z : 0f);
            // a lake stays level over most of the triangle and drops only near the outside vertex: a tilted surface made
            // a wide band of very shallow, see-through water (a hazy shore)
            float o = 1f - m;
            if (L > 0.5f * DryCode) L -= ShoreFadeKm * o * o * o * o;
            return sea ? math.max(L, seaKm) : L;
        }

        /// <summary>Depth (km) of the salt pan above a dry basin's lowest vertex: the floor that ephemeral floods level
        /// and evaporation crusts (Uyuni, the Bonneville flats). At ~150 km spacing a vertex's height is already an
        /// average over the basin floor, so the pan is shallow.</summary>
        public const float SaltPanDepthKm = 0.1f;
        /// <summary>Runoff factor of the wetter climate that sets a terminal lake's high stand: the level its salt flats
        /// reach (the floor it floods in wet periods and leaves crusted as it shrinks, like Lake Bonneville's floor
        /// around the Great Salt Lake). Twice the formation runoff (Experimental).</summary>
        public const float HighStandRunoffFactor = 2f;

        /// <summary>Per depression, the lake level (km) under <see cref="HighStandRunoffFactor"/> times the formation
        /// runoff, by the same balance as the lakes (NaN where none). Costs one elevation evaluation per vertex.</summary>
        public static float[] HighStandKm(GeologicalSnapshot s, TerrainDescriptors d, ElevationInputs ei, TerrainSettings terrain)
        {
            if (d == null || !d.header.hasHydrology) return null;
            return Derive(s, d, ei, terrain, d.header.hydroSeaLevelKm, runoffScale: HighStandRunoffFactor).lakeLevelKm;
        }

        /// <summary>Per-vertex salt-pan level (km) for the view (FINAL_DETAIL_PASS.md §6.3 phase B, salt flats). Salt
        /// gathers only where water leaves by evaporation: around a terminal lake, up to its high stand (highStandKm, per
        /// depression; the lake's own level without it); in a dry depression, its lowest vertex's height plus
        /// <see cref="SaltPanDepthKm"/>. Both at most the spill level. Open lakes are fresh: no pan. Elsewhere
        /// <see cref="DryCode"/>. Null without hydrology. baseKm: each vertex's elevation in the view.</summary>
        public static float[] SaltLevels(TerrainDescriptors d, float[] baseKm, float[] highStandKm)
        {
            if (d == null || !d.header.hasHydrology || d.hydroDepression == null) return null;
            int n = d.hydroDepression.Length, D = d.depressionKind.Length;
            var level = new float[D];
            for (int k = 0; k < D; k++)
            {
                float L = d.depressionLakeKm[k], H = highStandKm != null && k < highStandKm.Length ? highStandKm[k] : float.NaN;
                level[k] = d.depressionKind[k] == (byte)DepressionKind.Terminal ? (float.IsNaN(H) ? L : math.max(L, H))
                         : d.depressionKind[k] == (byte)DepressionKind.Dry ? float.MaxValue : DryCode;
            }
            for (int v = 0; v < n; v++)
            {
                int k = d.hydroDepression[v];
                if (k >= 0 && d.depressionKind[k] == (byte)DepressionKind.Dry) level[k] = math.min(level[k], baseKm[v] + SaltPanDepthKm);
            }
            var s = new float[n];
            for (int v = 0; v < n; v++)
            {
                int k = d.hydroDepression[v];
                s[v] = k >= 0 && level[k] > 0.5f * DryCode ? math.min(level[k], d.depressionSpillKm[k]) : DryCode;
            }
            return s;
        }

        /// <summary>Salt-pan level (km) at a point of a triangle (the shader's twin, SurfaceNatural.shader SaltLevelKm):
        /// the highest pan level among its vertices, falling by <see cref="ShoreFadeKm"/> toward vertices outside the
        /// basin; <see cref="DryCode"/> if none. The pan lies where the elevation is below it.</summary>
        public static float SaltLevelKm(float a, float b, float c, float3 w)
        {
            float L = math.max(a, math.max(b, c));
            if (L <= 0.5f * DryCode) return DryCode;
            float m = (a > 0.5f * DryCode ? w.x : 0f) + (b > 0.5f * DryCode ? w.y : 0f) + (c > 0.5f * DryCode ? w.z : 0f);
            return L - ShoreFadeKm * (1f - m);
        }

        /// <summary>Whether a water code is a lake level (a lake's depression or its ring).</summary>
        public static bool IsLake(float x) => x > 0.5f * DryCode && x < 0.5f * SeaCode;

        static void Code(float x, ref float L, ref bool inland, ref bool sea)
        {
            if (x == SeaCode) sea = true;
            else if (x != LandCode && x != CoastCode) { inland = true; L = math.max(L, x); }
        }

        /// <summary>Derived hydrology: the stored graph run with a climate's runoff (FINAL_DETAIL_PASS.md §6.1).</summary>
        public sealed class Field
        {
            public float[] elevKm, runoffMmYr, catchmentKm2, flowKm3Yr;
            public bool[] ocean, captured, lake, trunk;
            /// <summary>Upstream first.</summary>
            public int[] order;
            /// <summary>Where a vertex's water ends: the ocean vertex it reaches, or n + depression for a closed one.</summary>
            public int[] basin;
            public float[] lakeLevelKm;   // per depression, NaN = no lake
            public byte[] kind;           // per depression, as the balance found it
            public double runoffKm3Yr, oceanInflowKm3Yr, lakeLossKm3Yr, lostKm3Yr;
        }

        /// <summary>Runs the formation climate's water over the stored graph at sea level seaKm.</summary>
        public static Field Derive(GeologicalSnapshot s, TerrainDescriptors d, ElevationInputs ei, TerrainSettings terrain, float seaKm,
                                   MeshAdjacency adj = null, float[] elevKm = null, float runoffScale = 1f)
        {
            int n = s.VertexCount;
            float R = s.header.physicalRadiusKm;
            adj ??= new MeshAdjacency(s.position, s.triangles);
            var f = new Field { elevKm = elevKm ?? Elevation(s, ei, terrain) };
            var elev = f.elevKm;
            var area = new float[n];
            for (int i = 0; i < n; i++) area[i] = adj.vertexArea[i] * R * R;
            var recv = d.hydroReceiver; var dep = d.hydroDepression;
            int D = d.header.depressionCount;
            f.ocean = OceanMask(elev, area, adj, seaKm);
            f.order = UpstreamOrder(recv);
            var h = d.header;

            // runoff and open-water net evaporation (mm/yr)
            f.runoffMmYr = new float[n];
            var lakeNet = new float[n];
            for (int i = 0; i < n; i++)
            {
                if (f.ocean[i]) continue;
                float T = d.climateTemperatureK[i] - 273.15f;
                float Tw = d.climateWarmestMonthK != null ? d.climateWarmestMonthK[i] - 273.15f : T;
                float Tc = d.climateColdestMonthK != null ? d.climateColdestMonthK[i] - 273.15f : T;
                float P = math.max(d.climatePrecipitationMmYr[i], 0f);
                float pet = PetMm(T, Tw, Tc, h.hydroPetMmPerDegreeMonth, terrain.version >= 5);
                float q = Runoff(P, pet, h.hydroBudykoW);
                float ice = d.climateIceFraction != null ? d.climateIceFraction[i] : 0f;
                f.runoffMmYr[i] = runoffScale * math.lerp(q, P, math.saturate(ice));
                lakeNet[i] = h.hydroOpenWaterPetFactor * pet - P;
            }

            // which depressions capture water (breached and submerged pass it on)
            var capt = new bool[D];
            for (int k = 0; k < D; k++)
            {
                var kd = (DepressionKind)d.depressionKind[k];
                capt[k] = kd != DepressionKind.Breached && kd != DepressionKind.Submerged;
            }
            f.captured = new bool[n];
            for (int v = 0; v < n; v++) f.captured[v] = dep[v] >= 0 && capt[dep[v]] && !f.ocean[v];

            // members of each capturing depression, by elevation (for the hypsometry)
            var mem = new List<int>[D];
            for (int v = 0; v < n; v++) if (f.captured[v]) (mem[dep[v]] ??= new List<int>()).Add(v);
            var remaining = new int[D]; var inflow = new double[D];
            for (int k = 0; k < D; k++)
                if (mem[k] != null)
                {
                    remaining[k] = mem[k].Count;
                    mem[k].Sort((a, b) => elev[a] != elev[b] ? elev[a].CompareTo(elev[b]) : a.CompareTo(b));
                }

            f.lakeLevelKm = new float[D]; f.kind = (byte[])d.depressionKind.Clone();
            for (int k = 0; k < D; k++) f.lakeLevelKm[k] = float.NaN;
            f.flowKm3Yr = new float[n]; f.catchmentKm2 = new float[n];
            var flow = new double[n]; var catchment = new double[n];
            foreach (int v in f.order)
            {
                catchment[v] += area[v];
                if (!f.ocean[v]) { double q = f.runoffMmYr[v] * KmPerMm * area[v]; flow[v] += q; f.runoffKm3Yr += q; }
                int r = recv[v];
                if (r >= 0) catchment[r] += catchment[v];
                if (f.ocean[v]) { f.oceanInflowKm3Yr += flow[v]; f.flowKm3Yr[v] = (float)flow[v]; continue; }
                if (f.captured[v])
                {
                    int k = dep[v];
                    inflow[k] += flow[v];
                    f.flowKm3Yr[v] = (float)flow[v];
                    flow[v] = 0;
                    if (--remaining[k] > 0) continue;
                    double over = Balance(k, inflow[k], mem[k], elev, area, f.runoffMmYr, lakeNet, d.depressionSpillKm[k], f);
                    f.lakeLossKm3Yr += inflow[k] - over;
                    int o = d.depressionOutlet[k];
                    if (o >= 0) flow[o] += over; else f.lostKm3Yr += over;
                    continue;
                }
                f.flowKm3Yr[v] = (float)flow[v];
                if (r >= 0) flow[r] += flow[v]; else f.lostKm3Yr += flow[v];
            }
            for (int v = 0; v < n; v++) f.catchmentKm2[v] = (float)catchment[v];

            f.lake = new bool[n];
            for (int v = 0; v < n; v++) f.lake[v] = f.captured[v] && elev[v] < f.lakeLevelKm[dep[v]];
            f.trunk = new bool[n];
            for (int v = 0; v < n; v++) f.trunk[v] = !f.ocean[v] && catchment[v] >= h.hydroTrunkKm2;

            // basins, downstream first
            f.basin = new int[n];
            for (int q = n - 1; q >= 0; q--)
            {
                int v = f.order[q];
                var kd = dep[v] >= 0 ? (DepressionKind)f.kind[dep[v]] : DepressionKind.Breached;
                f.basin[v] = f.ocean[v] ? v
                           : f.captured[v] && kd != DepressionKind.Open ? n + dep[v]
                           : recv[v] >= 0 ? f.basin[recv[v]] : v;
            }
            return f;
        }

        /// <summary>Water balance of one capturing depression: the lake rises through its members (sorted by
        /// elevation) until open-water loss meets inflow. Sets the lake level and kind; returns the overflow.</summary>
        static double Balance(int k, double total, List<int> m, float[] elev, float[] area, float[] runoffMm, float[] lakeNetMm,
                              float spillKm, Field f)
        {
            if (total <= 0) { f.kind[k] = (byte)DepressionKind.Dry; return 0; }
            double deficit = total;   // inflow not yet evaporated, with members j < i under water
            for (int i = 0; i < m.Count; i++)
            {
                int v = m[i];
                // flooding v: its land runoff (already in total) is replaced by open-water loss
                double cost = (runoffMm[v] + lakeNetMm[v]) * KmPerMm * area[v];
                float next = i + 1 < m.Count ? elev[m[i + 1]] : spillKm;
                if (cost >= deficit && cost > 0)
                {
                    float frac = (float)(deficit / cost);
                    f.lakeLevelKm[k] = elev[v] + frac * (next - elev[v]);
                    f.kind[k] = (byte)DepressionKind.Terminal;
                    return 0;
                }
                deficit -= cost;
            }
            f.lakeLevelKm[k] = spillKm;
            f.kind[k] = (byte)DepressionKind.Open;
            return deficit;
        }

        /// <summary>Budyko–Fu runoff, mm/yr.</summary>
        /// <summary>Formation runoff (mm/yr) per vertex from a climate result, by this step's rule (Budyko–Fu, ice
        /// sheds all precipitation), ignoring the ocean mask. For MarginErosion's delivery to closed basins.</summary>
        public static float[] RunoffMm(FormationClimate.Result c, int terrainVersion)
        {
            int n = c.temperatureK.Length;
            var r = new float[n];
            for (int i = 0; i < n; i++)
            {
                float T = c.temperatureK[i] - 273.15f;
                float Tw = c.warmestMonthK != null ? c.warmestMonthK[i] - 273.15f : T;
                float Tc = c.coldestMonthK != null ? c.coldestMonthK[i] - 273.15f : T;
                float P = math.max(c.precipitationMmYr[i], 0f);
                float q = Runoff(P, PetMm(T, Tw, Tc, PetMmPerDegreeMonth, terrainVersion >= 5), BudykoW);
                float ice = c.iceFraction != null ? c.iceFraction[i] : 0f;
                r[i] = math.lerp(q, P, math.saturate(ice));
            }
            return r;
        }

        public static float Runoff(float P, float pet, float w)
        {
            if (P <= 0f) return 0f;
            if (pet <= 0f) return P;
            float phi = pet / P;
            float eOverP = 1f + phi - math.pow(1f + math.pow(phi, w), 1f / w);
            return P * (1f - math.saturate(eOverP));
        }

        /// <summary>Potential evaporation, mm/yr, from positive monthly means (a sinusoidal year between the coldest
        /// and warmest month around the annual mean).</summary>
        /// <param name="sublimation">Version 5: months below 0 °C add the climate's sublimation of snow and ice
        /// (FormationClimate.SublimationMmYr0 × e^(0.07·T) per year, ~65 mm/yr at −12 °C), so cold dry land does not
        /// return nearly all its precipitation as runoff.</param>
        public static float PetMm(float meanC, float warmC, float coldC, float perDegreeMonth, bool sublimation = false)
        {
            float amp = 0.5f * math.max(warmC - coldC, 0f), sum = 0f, sub = 0f;
            for (int m = 0; m < 12; m++)
            {
                float T = meanC + amp * math.cos(2f * math.PI * (m + 0.5f) / 12f);
                sum += math.max(0f, T);
                if (sublimation && T < 0f) sub += FormationClimate.SublimationMmYr0 / 12f * math.exp(0.07f * T);
            }
            return sum * perDegreeMonth + sub;
        }

        /// <summary>Measured planets: the share of a vertex's area that must be open sea in the raster for the vertex
        /// to count as sea in the routing, and the height it then takes (km, just below the raster's datum).</summary>
        public static float MeasuredMarineShare = 0.3f;
        const float MeasuredSeaKm = -0.01f;

        /// <summary>The surface the water flows over, at each vertex, km. Version 5: the elevation function itself (base,
        /// profiles and grain detail) evaluated at the vertex with the detail octaves the mesh resolves (finest wavelength
        /// ≈ 2 × the vertex spacing), so rivers follow the terrain as drawn: on worn-down continents the grain's long
        /// octaves (~100 m) decide the drainage, and without them the per-vertex base drains radially (FINAL_DETAIL_PASS.md
        /// §6.3, seed survey). Version 4: the per-vertex base plus profiles.</summary>
        public static float[] Elevation(GeologicalSnapshot s, ElevationInputs ei, TerrainSettings terrain)
        {
            var e = new float[ei.VertexCount];
            if (ei.measured != null)
            {
                // a measured planet: water runs along the valley floors the raster resolves, so each land vertex routes
                // at its area's lowest cell (a gorge narrower than the mesh spacing, as the Yangtze's, still drains its
                // basin), and a vertex whose area is largely open sea lies at sea (seas joined to the ocean by straits
                // narrower than the mesh spacing, as the Red Sea, aren't closed lakes)
                var f = ei.measured.VertexMarineFraction(s.position);
                var lo = ei.measured.VertexFloorKm(s.position);
                for (int i = 0; i < e.Length; i++)
                    e[i] = f[i] >= MeasuredMarineShare ? math.min(ei.baseKm[i], MeasuredSeaKm) : lo[i];
                return e;
            }
            if (terrain.version < 5)
            {
                for (int i = 0; i < e.Length; i++) e[i] = ei.baseKm[i] + ei.vertexProfileKm[i];
                return e;
            }
            var ef = new ElevationFunction(new GeologySampler(s), terrain, ei);
            float R = s.header.physicalRadiusKm;
            int oct = ef.OctavesFor(R * math.sqrt(4f * math.PI / e.Length));
            for (int i = 0; i < e.Length; i++)
            {
                double v = ef.ElevationKm((double3)s.position[i], oct);
                e[i] = double.IsNaN(v) ? ei.baseKm[i] + ei.vertexProfileKm[i] : (float)v;
            }
            return e;
        }

        /// <summary>Below-sea components large enough to be ocean (same rule as MarginErosion).</summary>
        public static bool[] OceanMask(float[] elev, float[] area, MeshAdjacency adj, float seaKm)
        {
            int n = elev.Length;
            var comp = new int[n]; var ocean = new bool[n];
            for (int i = 0; i < n; i++) comp[i] = -1;
            double total = 0; for (int i = 0; i < n; i++) total += area[i];
            var stack = new Stack<int>(); var members = new List<int>();
            for (int i = 0, c = 0; i < n; i++)
            {
                if (comp[i] >= 0 || elev[i] >= seaKm) continue;
                members.Clear(); double A = 0;
                comp[i] = c; stack.Push(i);
                while (stack.Count > 0)
                {
                    int v = stack.Pop(); members.Add(v); A += area[v];
                    for (int k = adj.start[v]; k < adj.start[v + 1]; k++)
                    {
                        int u = adj.nb[k];
                        if (comp[u] < 0 && elev[u] < seaKm) { comp[u] = c; stack.Push(u); }
                    }
                }
                if (A >= MarginErosion.MinOceanShare * total) foreach (int v in members) ocean[v] = true;
                c++;
            }
            return ocean;
        }

        /// <summary>Topological order of the receiver forest, upstream first (Kahn, ties by index).</summary>
        public static int[] UpstreamOrder(int[] recv)
        {
            int n = recv.Length;
            var donors = new int[n];
            for (int v = 0; v < n; v++) if (recv[v] >= 0) donors[recv[v]]++;
            var order = new int[n]; int head = 0, tail = 0;
            for (int v = 0; v < n; v++) if (donors[v] == 0) order[tail++] = v;
            while (head < tail)
            {
                int v = order[head++], r = recv[v];
                if (r >= 0 && --donors[r] == 0) order[tail++] = r;
            }
            if (tail != n) throw new System.InvalidOperationException($"drainage graph has a cycle ({n - tail} vertices unordered)");
            return order;
        }

        static float EdgeKm(float3 a, float3 b, float R) => R * math.acos(math.clamp(math.dot(a, b), -1f, 1f));
    }
}
