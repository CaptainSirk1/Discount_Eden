using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using PlanetGen.Surface;
using PlanetGen.Surface.Detail;
using PlanetGen.Surface.EditorTools;
using PlanetGen.Tectonics;
using PlanetGen.Tectonics.MeshSim;
using UnityEditor;
using UnityEngine;

namespace PlanetGen.World.EditorTools
{
    /// <summary>
    /// Seed survey (FINAL_DETAIL_PASS.md §6.3): runs whole planets through the simulation and "Proceed with this Planet",
    /// one per editor update, under several environment configurations, and writes per-planet metrics (land, climate,
    /// drainage, lakes) and the hydrology map views to TectonicsRuns/SeedSurvey_&lt;time&gt;/. Each planet is saved as a
    /// world ("Survey …") so it can be loaded and inspected. Uses the Planet in the open scene; its seed, environment
    /// settings and timeline recording are restored afterwards, and the world shown before is loaded again.
    /// Each simulation blocks the editor for its whole run (minutes).
    /// </summary>
    public static class SeedSurvey
    {
        /// <summary>One configuration: a label, seeds, and changes to the scene's environment settings.</summary>
        public sealed class Config
        {
            public string label;
            public int[] seeds;
            public Action<PlanetEnvironment> apply;
        }

        /// <summary>The default survey: Earth-like (the scene's settings), a dry cold world and a wet hot fast spinner.</summary>
        public static List<Config> Default() => new List<Config>
        {
            new Config { label = "Earth-like", seeds = new[] { 2718, 1618 }, apply = e => { } },
            new Config
            {
                label = "Dry cold", seeds = new[] { 4242, 9021 },
                apply = e =>
                {
                    e.waterInventoryEarthOceans = 0.35f; e.overrideEquilibrium = true; e.equilibriumSurfaceTemperatureC = -2f;
                    e.axialTiltDeg = 45f; e.dayLengthHours = 40f;
                }
            },
            new Config
            {
                label = "Wet hot fast spin", seeds = new[] { 1337, 7777 },
                apply = e =>
                {
                    e.waterInventoryEarthOceans = 1.8f; e.overrideEquilibrium = true; e.equilibriumSurfaceTemperatureC = 26f;
                    e.axialTiltDeg = 5f; e.dayLengthHours = 10f;
                }
            },
        };

        public static bool IsRunning => _jobs != null;
        public static string Folder { get; private set; }
        public static string Status { get; private set; } = "idle";

        static Queue<(Config cfg, int seed)> _jobs;
        static (Config cfg, int seed) _job;
        static int _phase, _done, _total;
        static PlanetTectonicsMesh _planet;
        static PlanetEnvironment _env;
        static string _origEnvJson, _origWorld;
        static int _origSeed;
        static float _origTotalMyr;
        static bool _origRecord;
        static double _simSeconds;
        static StringBuilder _csv;

        [MenuItem("Discount Eden/World/Seed Survey (default configurations, 2000 Myr)")]
        static void MenuStart() => Start(Default(), 2000f);

        /// <param name="totalTimeMyr">Simulation length for the survey (restored afterwards); 0 = the planet's own.
        /// 2000 Myr is long enough for testing (user, 2026-12-12).</param>
        public static void Start(List<Config> configs, float totalTimeMyr = 0f)
        {
            if (IsRunning) { Debug.LogWarning("[SeedSurvey] already running"); return; }
            _planet = UnityEngine.Object.FindAnyObjectByType<PlanetTectonicsMesh>();
            _env = _planet != null ? _planet.GetComponent<PlanetEnvironment>() : null;
            if (_planet == null || _env == null) { Debug.LogError("[SeedSurvey] no Planet with a PlanetEnvironment in the scene"); return; }
            _origEnvJson = _env.ExportSettingsJson(); _origSeed = _planet.seed; _origRecord = _planet.recordTimeline;
            _origTotalMyr = _planet.totalTimeMyr;
            if (totalTimeMyr > 0f) _planet.totalTimeMyr = totalTimeMyr;
            _origWorld = _planet.IsFinalized ? _planet.finalSource : null;
            _jobs = new Queue<(Config, int)>();
            foreach (var c in configs) foreach (int s in c.seeds) _jobs.Enqueue((c, s));
            _total = _jobs.Count; _done = 0; _phase = 0; _job = default;
            string root = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "TectonicsRuns"));
            Folder = Path.Combine(root, "SeedSurvey_" + DateTime.Now.ToString("yyyyMMdd_HHmmss"));
            Directory.CreateDirectory(Folder);
            _csv = new StringBuilder("config,seed,timeMyr,vertices,landShare,seaLevelKm,meanTempC,landTempC,landPrecipMmYr,landIceShare," +
                                     "depressions,terminal,open,dry,breached,lakes,lakeAreaKm2,largestLakeKm2,closedLandShare," +
                                     "largestBasinShare,fiveLargestShare,trunkMouths,maxDischargeM3s,runoffRatio,simSeconds,proceedSeconds\n");
            File.WriteAllText(Path.Combine(Folder, "report.md"), $"# Seed survey {DateTime.Now:yyyy-MM-dd HH:mm}\n\n" +
                $"Scene planet: {_planet.targetVertexCount} target vertices, {_planet.totalTimeMyr} Myr; terrain version " +
                $"{ElevationFunction.Version}. Earth: largest basin ~4.7% of land, five largest ~14%, closed basins ~18–20%, " +
                "land 29%, land precipitation ~800 mm/yr, runoff ratio ~0.35–0.4.\n\n");
            SetStatus("starting");
            _planet.recordTimeline = false;   // memory and time: the survey never replays
            EditorApplication.update -= Update;
            EditorApplication.update += Update;
        }

        static void SetStatus(string s)
        {
            Status = s;
            File.WriteAllText(Path.Combine(Folder, "status.txt"), $"{DateTime.Now:HH:mm:ss} {_done}/{_total} {s}\n");
            Debug.Log("[SeedSurvey] " + s);
        }

        static void Update()
        {
            try
            {
                if (_phase == 0)
                {
                    if (_jobs.Count == 0) { Finish(); return; }
                    _job = _jobs.Dequeue();
                    SetStatus($"simulating {_job.cfg.label} seed {_job.seed}");
                    _phase = 1;   // next update runs it, so the status is written first
                }
                else if (_phase == 1)
                {
                    _env.ImportSettingsJson(_origEnvJson);
                    _job.cfg.apply(_env);
                    _planet.Clear();
                    _planet.seed = _job.seed;
                    var sw = System.Diagnostics.Stopwatch.StartNew();
                    _planet.Generate();
                    _simSeconds = sw.Elapsed.TotalSeconds;
                    SetStatus($"proceeding {_job.cfg.label} seed {_job.seed} (simulation {_simSeconds:0} s)");
                    _phase = 2;
                }
                else if (_phase == 2)
                {
                    var sw = System.Diagnostics.Stopwatch.StartNew();
                    string name = $"Survey {_job.cfg.label} seed {_job.seed} at {_planet.CurrentTimeMyr:0} Myr";
                    if (!PlanetFinalizer.Proceed(_planet, name, out _, out string err)) throw new Exception(err);
                    double proceedSeconds = sw.Elapsed.TotalSeconds;
                    Measure(_job.cfg.label, _job.seed, _simSeconds, proceedSeconds);
                    _done++;
                    _phase = 0;
                }
            }
            catch (Exception e)
            {
                Debug.LogException(e);
                File.AppendAllText(Path.Combine(Folder, "report.md"), $"\n**{_job.cfg?.label} seed {_job.seed} FAILED:** {e.Message}\n");
                _done++; _phase = 0;
            }
        }

        static void Measure(string label, int seed, double simS, double proceedS)
        {
            var s = _planet.FinalSnapshot;
            var d = _env.FinalDetail;
            var ei = _env.ElevationInputs;
            int n = s.VertexCount; float R = s.header.physicalRadiusKm;
            float sea = d.header.hydroSeaLevelKm;
            var st = Hydrology.Run(s, d, ei, _env.Terrain);   // deterministic: rewrites the same hydrology, returns its statistics
            var f = Hydrology.Derive(s, d, ei, _env.Terrain, sea);
            var adj = new MeshAdjacency(s.position, s.triangles);
            double total = 0, land = 0, tAll = 0, tLand = 0, pLand = 0, iceLand = 0;
            var lakeArea = new Dictionary<int, double>();
            for (int i = 0; i < n; i++)
            {
                double a = adj.vertexArea[i] * R * R;
                total += a; tAll += a * d.climateTemperatureK[i];
                if (f.ocean[i]) continue;
                land += a; tLand += a * d.climateTemperatureK[i]; pLand += a * d.climatePrecipitationMmYr[i];
                if (d.climateIceFraction != null) iceLand += a * d.climateIceFraction[i];
                if (f.lake[i])
                {
                    int dep = d.hydroDepression[i];
                    lakeArea.TryGetValue(dep, out double la); lakeArea[dep] = la + a;
                }
            }
            double largestLake = 0; foreach (var v in lakeArea.Values) largestLake = Math.Max(largestLake, v);
            double runoffRatio = pLand > 0 ? st.runoffKm3Yr / (pLand * 1e-6) : 0;   // mm·km² → km³
            var ci = System.Globalization.CultureInfo.InvariantCulture;
            string row = string.Format(ci,
                "{0},{1},{2:0},{3},{4:0.000},{5:0.000},{6:0.0},{7:0.0},{8:0},{9:0.000},{10},{11},{12},{13},{14},{15},{16:0},{17:0},{18:0.000}," +
                "{19:0.000},{20:0.000},{21},{22:0},{23:0.00},{24:0},{25:0}",
                label, seed, s.header.timeMyr, n, land / total, sea, tAll / total - 273.15, tLand / Math.Max(land, 1) - 273.15,
                pLand / Math.Max(land, 1), iceLand / Math.Max(land, 1), st.depressions, st.terminal, st.open, st.dry, st.breached,
                lakeArea.Count, st.lakeAreaKm2, largestLake, st.closedLandKm2 / Math.Max(st.landAreaKm2, 1f),
                st.largestBasinShare, st.fiveLargestShare, st.trunkMouths, st.maxDischargeM3s, runoffRatio, simS, proceedS);
            _csv.AppendLine(row);
            File.WriteAllText(Path.Combine(Folder, "summary.csv"), _csv.ToString());

            string stem = $"{label.Replace(' ', '_')}_{seed}";
            var tex = HydrologyMapViews.Build(s, d, ei, _env.Terrain);
            string[] names = { "basins", "rivers", "runoff" };
            for (int k = 0; k < tex.Length && k < names.Length; k++)
            {
                File.WriteAllBytes(Path.Combine(Folder, $"{stem}_{names[k]}.png"), tex[k].EncodeToPNG());
                UnityEngine.Object.DestroyImmediate(tex[k]);
            }
            var sb = new StringBuilder();
            sb.AppendLine($"## {label}, seed {seed} ({s.header.timeMyr:0} Myr, {n} vertices)\n");
            sb.AppendLine($"- Land {100 * land / total:0.0}% of the surface; sea level {sea:0.00} km; mean temperature {tAll / total - 273.15:0.0} °C " +
                          $"(land {tLand / Math.Max(land, 1) - 273.15:0.0} °C); land precipitation {pLand / Math.Max(land, 1):0} mm/yr; " +
                          $"runoff ratio {runoffRatio:0.00}; land under ice {100 * iceLand / Math.Max(land, 1):0.0}%.");
            sb.AppendLine($"- Drainage: largest basin {100 * st.largestBasinShare:0.0}% of land, five largest {100 * st.fiveLargestShare:0.0}%; " +
                          $"closed basins {100 * st.closedLandKm2 / Math.Max(st.landAreaKm2, 1f):0.0}% of land; {st.trunkMouths} trunk mouths; " +
                          $"max discharge {st.maxDischargeM3s:0} m³/s.");
            sb.AppendLine($"- Depressions {st.depressions}: {st.terminal} terminal, {st.open} open, {st.dry} dry, {st.breached} breached, " +
                          $"{st.submerged} submerged; {st.sillPasses} sill-incision passes. Lakes {lakeArea.Count}, {st.lakeAreaKm2:0.###e0} km², largest {largestLake:0.###e0} km².");
            sb.AppendLine($"- Water balance residual {st.residualKm3Yr:0.###e0} km³/yr. Simulation {simS:0} s, Proceed {proceedS:0.0} s.");
            sb.AppendLine("\n```\n" + DrainageMetrics.Measure(s, f.elevKm, sea) + "\n```\n");
            File.AppendAllText(Path.Combine(Folder, "report.md"), sb.ToString());
        }

        /// <summary>Recomputes the whole final detail pass (erosion, climate, hydrology) of each saved world in memory with
        /// the current code (saves are unchanged), one world per editor tick, appending Rehydrate's summary and the
        /// erosion statistics to outDir/redetail.txt and writing maps to outDir. Restores the world that was shown.</summary>
        public static void Redetail(string[] worldNames, string outDir, bool restore = true)
        {
            var planet = UnityEngine.Object.FindAnyObjectByType<PlanetTectonicsMesh>();
            string previous = planet.IsFinalized ? planet.finalSource : null;
            Directory.CreateDirectory(outDir);
            string log = Path.Combine(outDir, "redetail.txt");
            File.WriteAllText(log, "");
            int next = 0;
            void Tick()
            {
                if (next >= worldNames.Length)
                {
                    EditorApplication.update -= Tick;
                    if (restore && previous != null) PlanetFinalizer.Load(planet, previous);
                    File.AppendAllText(log, "done\n");
                    return;
                }
                string name = worldNames[next++];
                try
                {
                    var env = planet.GetComponent<PlanetEnvironment>();
                    PlanetFinalizer.Load(planet, Path.Combine(WorldStore.Root, name));
                    var sw = System.Diagnostics.Stopwatch.StartNew();
                    var d = FinalDetailPass.Compute(planet.FinalSnapshot, env);
                    env.SetFinalDetail(d);
                    File.AppendAllText(log, $"{Rehydrate(name, outDir, reload: false)}; detail pass {sw.Elapsed.TotalSeconds:0.0} s; " +
                                            $"eroded {d.header.erodedKm3:0.###e0}, deposited {d.header.depositedKm3:0.###e0} km³\n");
                }
                catch (Exception e) { File.AppendAllText(log, $"{name}: FAILED {e.Message}\n"); Debug.LogException(e); }
            }
            EditorApplication.update += Tick;
        }

        /// <summary>Loads a saved world, reruns its hydrology in memory with the current code (the save is unchanged),
        /// writes the basin and river maps to pngDir and returns a one-line summary. For checking hydrology changes
        /// against survey worlds without re-simulating.</summary>
        public static string Rehydrate(string worldName, string pngDir, bool reload = true)
        {
            var planet = UnityEngine.Object.FindAnyObjectByType<PlanetTectonicsMesh>();
            var env = planet.GetComponent<PlanetEnvironment>();
            if (reload) PlanetFinalizer.Load(planet, Path.Combine(WorldStore.Root, worldName));
            var s = planet.FinalSnapshot; var d = env.FinalDetail; var ei = env.ElevationInputs;
            var st = Hydrology.Run(s, d, ei, env.Terrain);
            var f = Hydrology.Derive(s, d, ei, env.Terrain, d.header.hydroSeaLevelKm);
            var adj = new MeshAdjacency(s.position, s.triangles);
            float R = s.header.physicalRadiusKm;
            var lakeArea = new Dictionary<int, double>();
            for (int i = 0; i < s.VertexCount; i++)
                if (f.lake[i]) { int k = d.hydroDepression[i]; lakeArea.TryGetValue(k, out double a); lakeArea[k] = a + adj.vertexArea[i] * R * R; }
            double largest = 0; foreach (var v in lakeArea.Values) largest = Math.Max(largest, v);
            string stem = Path.Combine(pngDir, worldName.Replace(' ', '_'));
            var tex = HydrologyMapViews.Build(s, d, ei, env.Terrain);
            File.WriteAllBytes(stem + "_basins.png", tex[0].EncodeToPNG());
            File.WriteAllBytes(stem + "_rivers.png", tex[1].EncodeToPNG());
            foreach (var t in tex) UnityEngine.Object.DestroyImmediate(t);
            return $"{worldName}: depressions {st.depressions} ({st.terminal} terminal, {st.open} open, {st.dry} dry, {st.breached} breached, " +
                   $"{st.sillPasses} sill passes); lakes {lakeArea.Count}, {st.lakeAreaKm2:0.###e0} km², largest {largest:0.###e0}; closed " +
                   $"{100 * st.closedLandKm2 / Math.Max(st.landAreaKm2, 1f):0.0}%; basins {100 * st.largestBasinShare:0.0}% / " +
                   $"{100 * st.fiveLargestShare:0.0}%; trunk mouths {st.trunkMouths}; max Q {st.maxDischargeM3s:0}; residual " +
                   $"{st.residualKm3Yr:0.##e0}; {st.ms} ms";
        }

        /// <summary>Equirectangular PNG (1024×512) of the upper ocean's salinity (blue 33 … red 37 psu), the overturning's
        /// sinking sites in magenta, land in grey.</summary>
        public static void RenderSalinity(GeologicalSnapshot s, float[] elev, FormationClimate.Result c, string path)
        {
            const int W = 1024, H = 512;
            var sampler = new GeologySampler(s);
            var tri = s.triangles; var ot = c.overturning;
            var px = new Color32[W * H];
            for (int y = 0; y < H; y++)
            {
                float lat = ((y + 0.5f) / H - 0.5f) * Mathf.PI;
                for (int x = 0; x < W; x++)
                {
                    float lon = ((x + 0.5f) / W) * 2f * Mathf.PI - Mathf.PI;
                    var p = new Unity.Mathematics.float3(Mathf.Cos(lat) * Mathf.Cos(lon), Mathf.Sin(lat), Mathf.Cos(lat) * Mathf.Sin(lon));
                    int k = y * W + x;
                    if (!sampler.Locate(p, out int t, out var w)) { px[k] = new Color32(255, 0, 255, 255); continue; }
                    int a = tri[t * 3], b = tri[t * 3 + 1], d = tri[t * 3 + 2];
                    float e = w.x * elev[a] + w.y * elev[b] + w.z * elev[d];
                    if (e >= c.seaLevelKm) { float g = Mathf.Clamp01(0.45f + 0.1f * (e - c.seaLevelKm)); px[k] = new Color(g, g, g); continue; }
                    int v = w.x >= w.y && w.x >= w.z ? a : w.y >= w.z ? b : d;
                    if (ot.sinkingM3s[v] > 0f) { px[k] = new Color32(255, 0, 255, 255); continue; }
                    float sal = w.x * ot.salinityPsu[a] + w.y * ot.salinityPsu[b] + w.z * ot.salinityPsu[d];
                    px[k] = Color.HSVToRGB(Mathf.Lerp(0.66f, 0f, Mathf.InverseLerp(33f, 37f, sal)), 0.6f, 0.85f);
                }
            }
            var tex = new Texture2D(W, H, TextureFormat.RGBA32, false);
            tex.SetPixels32(px); tex.Apply();
            File.WriteAllBytes(path, ImageConversion.EncodeToPNG(tex));
            UnityEngine.Object.DestroyImmediate(tex);
        }

        /// <summary>Equirectangular PNG (1024×512) of the climate's ocean: sea-surface temperature (blue −2 °C … red
        /// 30 °C), the gyres' streamlines (contours of the transport streamfunction every 3 Sv, dark clockwise, light
        /// anticlockwise) and land in grey.</summary>
        public static void RenderCurrents(GeologicalSnapshot s, float[] elev, FormationClimate.Result c, string path)
        {
            const int W = 1024, H = 512;
            var sampler = new GeologySampler(s);
            var tri = s.triangles;
            var px = new Color32[W * H];
            var psi = new float[W * H];
            var isSea = new bool[W * H];
            for (int y = 0; y < H; y++)
            {
                float lat = ((y + 0.5f) / H - 0.5f) * Mathf.PI;
                for (int x = 0; x < W; x++)
                {
                    float lon = ((x + 0.5f) / W) * 2f * Mathf.PI - Mathf.PI;
                    var p = new Unity.Mathematics.float3(Mathf.Cos(lat) * Mathf.Cos(lon), Mathf.Sin(lat), Mathf.Cos(lat) * Mathf.Sin(lon));
                    int k = y * W + x;
                    if (!sampler.Locate(p, out int t, out var w)) { px[k] = new Color32(255, 0, 255, 255); continue; }
                    int a = tri[t * 3], b = tri[t * 3 + 1], d = tri[t * 3 + 2];
                    float e = w.x * elev[a] + w.y * elev[b] + w.z * elev[d];
                    if (e >= c.seaLevelKm) { float g = Mathf.Clamp01(0.45f + 0.1f * (e - c.seaLevelKm)); px[k] = new Color(g, g, g); continue; }
                    isSea[k] = true;
                    float sst = w.x * c.seaSurfaceK[a] + w.y * c.seaSurfaceK[b] + w.z * c.seaSurfaceK[d] - 273.15f;
                    float ice = w.x * c.seaIceFraction[a] + w.y * c.seaIceFraction[b] + w.z * c.seaIceFraction[d];
                    var col = Color.HSVToRGB(Mathf.Lerp(0.66f, 0f, Mathf.InverseLerp(-2f, 30f, sst)), 0.6f, 0.8f);
                    px[k] = Color.Lerp(col, Color.white, Mathf.Clamp01((ice - 0.15f) / 0.55f) * 0.8f);
                    psi[k] = (w.x * c.gyreStreamM3s[a] + w.y * c.gyreStreamM3s[b] + w.z * c.gyreStreamM3s[d]) / 3e6f;
                }
            }
            for (int y = 0; y < H - 1; y++)
                for (int x = 0; x < W - 1; x++)
                {
                    int k = y * W + x;
                    if (!isSea[k] || !isSea[k + 1] || !isSea[k + W]) continue;
                    float f = Mathf.Floor(psi[k]);
                    if (Mathf.Floor(psi[k + 1]) != f || Mathf.Floor(psi[k + W]) != f)
                        px[k] = psi[k] < 0f ? new Color32(20, 20, 40, 255) : new Color32(235, 235, 255, 255);
                }
            var tex = new Texture2D(W, H, TextureFormat.RGBA32, false);
            tex.SetPixels32(px); tex.Apply();
            File.WriteAllBytes(path, ImageConversion.EncodeToPNG(tex));
            UnityEngine.Object.DestroyImmediate(tex);
        }

        /// <summary>Reruns the formation climate of the shown final planet in memory and returns, per 10° spin-frame
        /// latitude band, the mean ocean air and sea-surface temperature and land temperature (°C) and the sea-ice
        /// concentration as the Natural view draws it (from the climate's sea ice), then per hemisphere the ice edge (lowest |latitude| with
        /// concentration above 0.5) in twelve 30° longitude sectors, and the land precipitation (mm/yr).</summary>
        public static string ClimateZonal(string currentsPng = null)
        {
            var planet = UnityEngine.Object.FindAnyObjectByType<PlanetTectonicsMesh>();
            var env = planet.GetComponent<PlanetEnvironment>();
            var s = planet.FinalSnapshot; var ei = env.ElevationInputs; int n = s.VertexCount;
            var elev = new float[n]; for (int i = 0; i < n; i++) elev[i] = ei.baseKm[i] + ei.vertexProfileKm[i];
            var inp = env.FormationClimateInputsAt(s.header.timeMyr);
            var sw = System.Diagnostics.Stopwatch.StartNew();
            var c = FormationClimate.Run(s, elev, inp);
            long ms = sw.ElapsedMilliseconds;
            double[] to = new double[18], no = new double[18], tl = new double[18], nl = new double[18], ic = new double[18], ss = new double[18];
            var F = inp.orbit.SpinFrame();
            var edgeN = new float[12]; var edgeS = new float[12];
            for (int k = 0; k < 12; k++) { edgeN[k] = 90; edgeS[k] = 90; }
            double Pl = 0, Al = 0;
            for (int i = 0; i < n; i++)
            {
                var q = s.position[i];
                float lat = Mathf.Asin(Mathf.Clamp(Unity.Mathematics.math.dot(q, F.c1), -1f, 1f)) * Mathf.Rad2Deg;
                int b = Math.Min(17, (int)((lat + 90) / 10));
                float lon = Mathf.Atan2(Unity.Mathematics.math.dot(q, F.c2), Unity.Mathematics.math.dot(q, F.c0)) * Mathf.Rad2Deg + 180f;
                int sct = Math.Min(11, (int)(lon / 30));
                float m = c.temperatureK[i] - 273.15f, w = c.warmestMonthK[i] - 273.15f, amp = Math.Max(w - m, 0.5f);
                double f = c.seaIceFraction != null ? c.seaIceFraction[i] : 1 - Math.Acos(Math.Max(-1, Math.Min(1, (-1.8 - m) / amp))) / Math.PI;
                double conc = Math.Max(0, Math.Min(1, (f - 0.15) / 0.55));
                if (elev[i] < c.seaLevelKm)
                {
                    to[b] += m; ic[b] += conc; no[b]++; if (c.seaSurfaceK != null) ss[b] += c.seaSurfaceK[i] - 273.15;
                    if (conc > 0.5) { if (lat > 0) edgeN[sct] = Math.Min(edgeN[sct], lat); else edgeS[sct] = Math.Min(edgeS[sct], -lat); }
                }
                else { tl[b] += m; nl[b]++; Pl += c.precipitationMmYr[i]; Al++; }
            }
            var sb = new StringBuilder($"{ms} ms; land P {Pl / Math.Max(Al, 1):0}; ");
            for (int b = 0; b < 18; b++)
                sb.Append($"{b * 10 - 90}: sea air {(no[b] > 0 ? to[b] / no[b] : double.NaN):0.0} sst {(no[b] > 0 ? ss[b] / no[b] : double.NaN):0.0} ice {(no[b] > 0 ? ic[b] / no[b] : double.NaN):0.00} " +
                          $"land {(nl[b] > 0 ? tl[b] / nl[b] : double.NaN):0.0}; ");
            sb.Append(" edgeN " + string.Join(",", Array.ConvertAll(edgeN, v => v.ToString("0"))));
            if (c.oceanCurrentMs != null)
            {
                float maxPsi = 0f, maxU = 0f; double meanU = 0; int no2 = 0;
                for (int i = 0; i < n; i++)
                {
                    maxPsi = Math.Max(maxPsi, Math.Abs(c.gyreStreamM3s[i]));
                    float u = Unity.Mathematics.math.length(c.oceanCurrentMs[i]);
                    if (elev[i] < c.seaLevelKm) { maxU = Math.Max(maxU, u); meanU += u; no2++; }
                }
                if (currentsPng != null) RenderCurrents(s, elev, c, currentsPng);
                var ot = c.overturning;
                if (ot != null)
                {
                    var F2 = inp.orbit.SpinFrame();
                    double[] sb2 = new double[18], na = new double[18], sk = new double[18];
                    double eo = 0, po = 0, ao = 0;
                    for (int i = 0; i < n; i++)
                    {
                        if (elev[i] >= c.seaLevelKm) continue;
                        float lat2 = Mathf.Asin(Mathf.Clamp(Unity.Mathematics.math.dot(s.position[i], F2.c1), -1f, 1f)) * Mathf.Rad2Deg;
                        int b2 = Math.Min(17, (int)((lat2 + 90) / 10));
                        sb2[b2] += ot.salinityPsu[i]; na[b2]++; sk[b2] += ot.sinkingM3s[i] / 1e6;
                        eo += c.evaporationMmYr[i]; po += c.precipitationMmYr[i]; ao++;
                    }
                    sb.Append($"; overturning {ot.totalSv:0.0} Sv ({ot.ms} ms), abyss {ot.abyssK - 273.15f:0.0} C {ot.abyssPsu:0.00} psu, ocean E {eo / ao:0} P {po / ao:0} mm/yr; salinity/sinking by band:");
                    for (int b2 = 0; b2 < 18; b2++) if (na[b2] > 0) sb.Append($" {b2 * 10 - 90}:{sb2[b2] / na[b2]:0.0}/{sk[b2]:0.0}");
                    if (currentsPng != null) RenderSalinity(s, elev, c, currentsPng.Replace(".png", "_salinity.png"));
                }
                sb.Append($"; gyres {c.gyreMs} ms, max |psi| {maxPsi / 1e6f:0.0} Sv, current mean {meanU / Math.Max(no2, 1):0.000} max {maxU:0.00} m/s, Courant {c.gyreCourant:0.0}");
            }
            sb.Append(" edgeS " + string.Join(",", Array.ConvertAll(edgeS, v => v.ToString("0"))));
            return sb.ToString();
        }

        /// <summary>Loads a saved world (unless it is shown already), reruns the formation climate in memory with the
        /// current code and returns its precipitation summary: global, ocean and land means, land on the coast, the
        /// land 99th percentile and maximum (mm/yr), and the share of land wetter than 4,000 mm/yr.</summary>
        public static string ClimateCheck(string worldName)
        {
            var planet = UnityEngine.Object.FindAnyObjectByType<PlanetTectonicsMesh>();
            var env = planet.GetComponent<PlanetEnvironment>();
            string folder = Path.Combine(WorldStore.Root, worldName);
            if (!planet.IsFinalized || Path.GetFullPath(planet.finalSource) != Path.GetFullPath(folder)) PlanetFinalizer.Load(planet, folder);
            var s = planet.FinalSnapshot; var ei = env.ElevationInputs;
            int n = s.VertexCount;
            var elev = new float[n];
            for (int i = 0; i < n; i++) elev[i] = ei.baseKm[i] + ei.vertexProfileKm[i];
            var c = FormationClimate.Run(s, elev, env.FormationClimateInputsAt(s.header.timeMyr));
            var adj = new MeshAdjacency(s.position, s.triangles);
            double A = 0, P = 0, Ao = 0, Po = 0, Al = 0, Pl = 0, Ac = 0, Pc = 0, wet = 0;
            var landP = new List<float>();
            for (int i = 0; i < n; i++)
            {
                double a = adj.vertexArea[i], p = c.precipitationMmYr[i];
                A += a; P += a * p;
                if (elev[i] < c.seaLevelKm) { Ao += a; Po += a * p; continue; }
                Al += a; Pl += a * p; landP.Add((float)p);
                if (p > 4000) wet += a;
                bool coast = false;
                for (int k = adj.start[i]; k < adj.start[i + 1]; k++) if (elev[adj.nb[k]] < c.seaLevelKm) { coast = true; break; }
                if (coast) { Ac += a; Pc += a * p; }
            }
            landP.Sort();
            return $"{worldName}: global {P / A:0}, ocean {Po / Math.Max(Ao, 1e-9):0}, land {Pl / Math.Max(Al, 1e-9):0} (coast " +
                   $"{Pc / Math.Max(Ac, 1e-9):0}), land p99 {landP[landP.Count * 99 / 100]:0}, max {landP[landP.Count - 1]:0}, land > 4000 mm " +
                   $"{100 * wet / Math.Max(Al, 1e-9):0.0}%; scale {c.rainScale:0}";
        }

        static void Finish()
        {
            EditorApplication.update -= Update;
            _jobs = null;
            try
            {
                _env.ImportSettingsJson(_origEnvJson);
                _planet.seed = _origSeed; _planet.recordTimeline = _origRecord; _planet.totalTimeMyr = _origTotalMyr;
                if (!string.IsNullOrEmpty(_origWorld) && Directory.Exists(_origWorld)) PlanetFinalizer.Load(_planet, _origWorld);
            }
            catch (Exception e) { Debug.LogException(e); }
            SetStatus("done: " + Folder);
        }
    }
}
