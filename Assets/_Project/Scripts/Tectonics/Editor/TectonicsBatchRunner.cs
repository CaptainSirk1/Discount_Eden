using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace PlanetGen.Tectonics.MeshSim.EditorTools
{
    /// <summary>Settings of one batch. Plain data so it can also be built from code (e.g. through the Unity MCP).</summary>
    [Serializable]
    public class TectonicsBatchConfig
    {
        public string label = "baseline";
        public int firstSeed = 1, seedCount = 5;
        [Tooltip("Take the advanced settings from the PlanetTectonicsMesh in the open scene. Off: MeshSettings.D.")]
        public bool useScenePlanetSettings = true;
        [Tooltip("0 = keep the settings' value.")]
        public int targetVertexCount = 0;
        [Tooltip("0 = keep the settings' value.")]
        public float totalTimeMyr = 0f;
        public float sampleIntervalMyr = 50f;
        [Tooltip("Comma-separated Myr. Samples nearest these times go into the report tables and run the topology validator.")]
        public string checkpointsMyr = "500,1000,2000,3000,4000";
        [Tooltip("History metrics ignore samples before this (continents still differentiating).")]
        public float spinUpMyr = 500f;
        public float recurrenceGapMyr = 400f;
        public string lagsMyr = "100,250,500,1000";
        public bool validateAtCheckpoints = true;
        /// <summary>Scripting only (not shown in the window): edits the settings after scene / default selection and the
        /// overrides above, e.g. for A/B runs without touching the scene.</summary>
        [NonSerialized] public Func<MeshSettings, MeshSettings> adjust;

        public float[] Checkpoints() => ParseList(checkpointsMyr);
        public float[] Lags() => ParseList(lagsMyr);

        static float[] ParseList(string s) => (s ?? "").Split(new[] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries)
            .Select(x => float.TryParse(x, NumberStyles.Float, CultureInfo.InvariantCulture, out var v) ? v : float.NaN)
            .Where(v => !float.IsNaN(v)).OrderBy(v => v).ToArray();
    }

    /// <summary>
    /// Runs the tectonics simulation headlessly (no preview, no component) for a list of seeds, a slice of simulated
    /// time per editor update so the editor stays responsive. Uses MeshRun, i.e. exactly the Burst job pipeline the
    /// component runs. Writes to &lt;project&gt;/TectonicsRuns/&lt;timestamp&gt;_&lt;label&gt;/:
    ///   samples.csv    one MeshSnapshot row per seed per sample interval
    ///   summary.csv    one MeshHistorySummary row per seed, with wall time
    ///   settings.json  the MeshSettings used (seed / resolution / time overridden per run)
    ///   report.md      checkpoint tables aggregated over seeds
    /// The determinism check runs one seed twice with different batch sizes and compares state hashes per sample.
    /// </summary>
    public static class TectonicsBatch
    {
        public const string LogPrefix = "[TectonicsBatch] ";

        enum Mode { Idle, Batch, Determinism }

        sealed class Job
        {
            public int seed, chunk;
            public MeshRun run;
            public int totalSteps, stepsPerSample, nextSampleStep;
            public readonly List<MeshSnapshot> samples = new List<MeshSnapshot>();
            public System.Diagnostics.Stopwatch timer;
        }

        static Mode _mode;
        static TectonicsBatchConfig _cfg;
        static MeshSettings _base;
        static readonly Queue<(int seed, int chunk)> _queue = new Queue<(int, int)>();
        static Job _job;
        static readonly List<(int seed, List<MeshSnapshot> samples, MeshHistorySummary summary, float wall, int steps, float dt)> _done =
            new List<(int, List<MeshSnapshot>, MeshHistorySummary, float, int, float)>();
        static string _outDir;
        static int _totalJobs;
        static float[] _checkpoints, _lags;
        static System.Diagnostics.Stopwatch _batchTimer;

        public static bool IsRunning => _mode != Mode.Idle;
        public static string Status { get; private set; } = "Idle";
        public static float Progress { get; private set; }
        public static string LastOutputDir { get; private set; }
        public static string LastResult { get; private set; } = "";

        // ================================================================== entry points
        public static void StartBatch(TectonicsBatchConfig cfg)
        {
            if (IsRunning) { Debug.LogWarning(LogPrefix + "already running"); return; }
            _pending.Clear(); _queueTotal = 1;
            BeginBatch(cfg);
        }

        /// <summary>Runs several batches back to back (e.g. a parameter sweep), each into its own output folder.
        /// Reloads stay locked between batches so an editor refresh cannot drop the rest of the queue.</summary>
        public static void StartQueue(IEnumerable<TectonicsBatchConfig> cfgs)
        {
            if (IsRunning) { Debug.LogWarning(LogPrefix + "already running"); return; }
            _pending.Clear();
            foreach (var c in cfgs) _pending.Enqueue(c);
            _queueTotal = _pending.Count;
            if (_pending.Count == 0) return;
            Debug.Log(LogPrefix + $"queue: {_queueTotal} batches");
            BeginBatch(_pending.Dequeue());
        }

        static readonly Queue<TectonicsBatchConfig> _pending = new Queue<TectonicsBatchConfig>();
        static int _queueTotal;
        /// <summary>Batches still waiting in a StartQueue run (not counting the current one).</summary>
        public static int PendingBatches => _pending.Count;

        static void BeginBatch(TectonicsBatchConfig cfg)
        {
            Begin(cfg, Mode.Batch);
            for (int k = 0; k < Mathf.Max(1, cfg.seedCount); k++) _queue.Enqueue((cfg.firstSeed + k, 16));
            _totalJobs = _queue.Count;
            Debug.Log(LogPrefix + $"batch '{cfg.label}': {_totalJobs} seeds from {cfg.firstSeed}, {_base.totalTimeMyr} Myr, ~{_base.targetVertexCount} verts -> {_outDir}");
        }

        /// <summary>Same seed twice: once one step per batch, once 37 steps per batch. Every sample's state hash must match.</summary>
        public static void StartDeterminismCheck(TectonicsBatchConfig cfg)
        {
            if (IsRunning) { Debug.LogWarning(LogPrefix + "already running"); return; }
            Begin(cfg, Mode.Determinism);
            _queue.Enqueue((cfg.firstSeed, 1));
            _queue.Enqueue((cfg.firstSeed, 37));
            _totalJobs = 2;
            Debug.Log(LogPrefix + $"determinism check: seed {cfg.firstSeed}, {_base.totalTimeMyr} Myr, ~{_base.targetVertexCount} verts");
        }

        public static void Cancel()
        {
            if (!IsRunning) return;
            Debug.LogWarning(LogPrefix + "cancelled");
            if (_mode == Mode.Batch && _done.Count > 0) WriteBatchOutput(partial: true);
            _pending.Clear();
            Stop("Cancelled");
        }

        // ================================================================== state machine
        static void Begin(TectonicsBatchConfig cfg, Mode mode)
        {
            _cfg = cfg; _mode = mode;
            _checkpoints = cfg.Checkpoints(); _lags = cfg.Lags();
            _base = MeshSettings.D;
            if (cfg.useScenePlanetSettings)
            {
                var planet = UnityEngine.Object.FindAnyObjectByType<PlanetTectonicsMesh>();
                if (planet != null) _base = planet.Settings();
                else Debug.LogWarning(LogPrefix + "no PlanetTectonicsMesh in the scene; using MeshSettings.D");
            }
            if (cfg.targetVertexCount > 0) _base.targetVertexCount = cfg.targetVertexCount;
            if (cfg.totalTimeMyr > 0f) _base.totalTimeMyr = cfg.totalTimeMyr;
            if (cfg.adjust != null) _base = cfg.adjust(_base);
            _queue.Clear(); _done.Clear(); _job = null;
            _batchTimer = System.Diagnostics.Stopwatch.StartNew();
            string stamp = DateTime.Now.ToString("yyyyMMdd_HHmmss", CultureInfo.InvariantCulture);
            string label = string.Concat((cfg.label ?? "run").Select(ch => char.IsLetterOrDigit(ch) || ch == '-' || ch == '_' ? ch : '_'));
            _outDir = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "TectonicsRuns",
                $"{stamp}_{(mode == Mode.Determinism ? "determinism" : label)}"));
            Progress = 0f; Status = "Starting";
            EditorApplication.update -= Update;
            EditorApplication.update += Update;
            AssemblyReloadEvents.beforeAssemblyReload -= OnBeforeReload;
            AssemblyReloadEvents.beforeAssemblyReload += OnBeforeReload;
            EditorApplication.playModeStateChanged -= OnPlayMode;
            EditorApplication.playModeStateChanged += OnPlayMode;
            // Focusing Unity can trigger a refresh + domain reload, which would kill the run. Hold reloads until Stop:
            // scripts still compile, the reload is applied afterwards.
            if (!_reloadLocked) { EditorApplication.LockReloadAssemblies(); _reloadLocked = true; }
        }

        static bool _reloadLocked;

        static void OnPlayMode(PlayModeStateChange change)
        {
            if (change != PlayModeStateChange.ExitingEditMode || !IsRunning) return;
            Debug.LogWarning(LogPrefix + "entering Play mode during a run; stopping. Completed seeds are written as partial output.");
            if (_mode == Mode.Batch && _done.Count > 0) WriteBatchOutput(partial: true);
            Stop("Interrupted by Play mode");
        }

        /// <summary>A script recompile or entering Play mode reloads the domain and would silently drop the run and
        /// leak its native buffers: write what is finished and dispose instead.</summary>
        static void OnBeforeReload()
        {
            if (!IsRunning) return;
            Debug.LogWarning(LogPrefix + $"domain reload during a run ({Status}); stopping. Completed seeds are written as partial output.");
            if (_mode == Mode.Batch && _done.Count > 0) WriteBatchOutput(partial: true);
            Stop("Interrupted by domain reload");
        }

        static void Stop(string status)
        {
            AssemblyReloadEvents.beforeAssemblyReload -= OnBeforeReload;
            EditorApplication.playModeStateChanged -= OnPlayMode;
            EditorApplication.update -= Update;
            if (_reloadLocked) { _reloadLocked = false; EditorApplication.UnlockReloadAssemblies(); }
            _job?.run?.Dispose(); _job = null;
            _queue.Clear(); _pending.Clear();
            _mode = Mode.Idle; Status = status;
        }

        static void Update()
        {
            try
            {
                var frame = System.Diagnostics.Stopwatch.StartNew();
                // large slice: editor updates are throttled while Unity is unfocused, so small slices waste most of the time
                while (frame.ElapsedMilliseconds < 250)
                {
                    if (_job == null)
                    {
                        if (_queue.Count == 0) { Finish(); return; }
                        var (seed, chunk) = _queue.Dequeue();
                        _job = StartJob(seed, chunk);
                        continue;
                    }
                    var j = _job;
                    if (j.run.StepIndex >= j.totalSteps) { EndJob(j); _job = null; continue; }
                    int target = Math.Min(j.nextSampleStep, j.totalSteps);
                    int n = Math.Min(j.chunk, target - j.run.StepIndex);
                    j.run.ScheduleSteps(n, default).Complete();
                    if (j.run.StepIndex >= target) TakeSample(j);
                }
                int doneJobs = _totalJobs - _queue.Count - (_job != null ? 1 : 0);
                float inJob = _job != null && _job.totalSteps > 0 ? _job.run.StepIndex / (float)_job.totalSteps : 0f;
                Progress = (doneJobs + inJob) / Mathf.Max(1, _totalJobs);
                if (_job != null)
                    Status = (_pending.Count > 0 || _queueTotal > 1 ? $"[{_cfg.label}, {_pending.Count} queued] " : "") +
                             $"{(_mode == Mode.Determinism ? "Determinism" : "Batch")} {doneJobs + 1}/{_totalJobs}: seed {_job.seed}, " +
                             $"{_job.run.TimeMyr:F0}/{_base.totalTimeMyr:F0} Myr";
            }
            catch (Exception e)
            {
                Debug.LogException(e);
                Stop("Failed: " + e.Message);
            }
        }

        static Job StartJob(int seed, int chunk)
        {
            var s = _base; s.seed = seed;
            var j = new Job { seed = seed, chunk = Math.Max(1, chunk), run = new MeshRun(), timer = System.Diagnostics.Stopwatch.StartNew() };
            j.run.Begin(s);
            float dt = j.run.Dt;
            j.totalSteps = Mathf.Max(1, Mathf.CeilToInt(s.totalTimeMyr / dt));
            j.stepsPerSample = Mathf.Max(1, Mathf.RoundToInt(_cfg.sampleIntervalMyr / dt));
            j.nextSampleStep = 0;
            TakeSample(j);   // t = 0
            return j;
        }

        static void TakeSample(Job j)
        {
            var run = j.run;
            var M = run.CurrentParams;
            var d = run.Diagnostics();
            var prev = j.samples.Count > 0 ? j.samples[j.samples.Count - 1] : null;
            var snap = MeshMetrics.Compute(run.State, M, d, run.StepIndex, MeshMetricsConfig.Default, prev);
            if (_cfg.validateAtCheckpoints && IsCheckpoint(j, run.StepIndex, run.Dt))
            {
                string err = run.State.Validate(0f, out int inverted);
                snap.invertedTriangles = inverted;
                snap.validation = err ?? "ok";
                if (err != null) Debug.LogError(LogPrefix + $"seed {j.seed} topology FAILED at {run.TimeMyr:F0} Myr:\n{err}");
            }
            j.samples.Add(snap);
            j.nextSampleStep = run.StepIndex + j.stepsPerSample;
        }

        /// <summary>The sample nearest each checkpoint (and the last one) is a checkpoint.</summary>
        static bool IsCheckpoint(Job j, int step, float dt)
        {
            if (step >= j.totalSteps) return true;
            float t = step * dt, half = 0.5f * j.stepsPerSample * dt;
            foreach (var c in _checkpoints) if (t > c - half && t <= c + half) return true;
            return false;
        }

        static void EndJob(Job j)
        {
            if (j.samples.Count == 0 || j.samples[j.samples.Count - 1].step != j.run.StepIndex) TakeSample(j);
            float wall = (float)j.timer.Elapsed.TotalSeconds;
            var summary = MeshHistorySummary.Compute(j.samples, _cfg.spinUpMyr, _cfg.recurrenceGapMyr, _lags, _cfg.sampleIntervalMyr);
            _done.Add((j.seed, j.samples, summary, wall, j.run.StepIndex, j.run.Dt));
            var last = j.samples[j.samples.Count - 1];
            Debug.Log(LogPrefix + $"seed {j.seed} (chunk {j.chunk}) done: {j.run.StepIndex} steps @ {j.run.Dt:F3} Myr in {wall:F1} s " +
                      $"({j.run.TimeMyr / Mathf.Max(wall, 1e-3f):F0} Myr/s). Final: continental {last.continentalAreaFrac * 100f:F1}%, " +
                      $"{last.continentCount} continents + {last.fragmentCount} fragments, largest {last.largestFrac * 100f:F1}%, " +
                      $"turnover {summary.turnover:F2}, recurrence {summary.recurrence:F2}, hash {last.stateHash:X16}");
            j.run.Dispose();
        }

        static void Finish()
        {
            if (_mode == Mode.Batch) WriteBatchOutput(partial: false);
            else WriteDeterminismOutput();
            if (_mode == Mode.Batch && _pending.Count > 0)
            {
                Debug.Log(LogPrefix + $"queue: {_queueTotal - _pending.Count}/{_queueTotal} done");
                BeginBatch(_pending.Dequeue());   // reloads stay locked; Begin re-registers the callbacks
                return;
            }
            Stop("Done: " + LastResult);
        }

        // ================================================================== output
        static void WriteBatchOutput(bool partial)
        {
            Directory.CreateDirectory(_outDir);
            LastOutputDir = _outDir;

            var samples = new StringBuilder(MeshSnapshot.CsvHeader).Append('\n');
            foreach (var r in _done) foreach (var s in r.samples) samples.Append(s.ToCsv(r.seed)).Append('\n');
            File.WriteAllText(Path.Combine(_outDir, "samples.csv"), samples.ToString());

            var summary = new StringBuilder(MeshHistorySummary.CsvHeader(_lags)).Append('\n');
            foreach (var r in _done)
                summary.Append(r.summary.ToCsv(r.seed, r.wall, r.steps * r.dt / Mathf.Max(r.wall, 1e-3f), r.steps, r.dt)).Append('\n');
            File.WriteAllText(Path.Combine(_outDir, "summary.csv"), summary.ToString());

            var inv = CultureInfo.InvariantCulture;
            var curve = new StringBuilder("seed,lagMyr,occupancyCorr,velocityCorr\n");
            foreach (var r in _done)
                if (r.summary.curveLagMyr != null)
                    for (int k = 0; k < r.summary.curveLagMyr.Length; k++)
                        curve.Append(r.seed.ToString(inv)).Append(',').Append(r.summary.curveLagMyr[k].ToString("0", inv)).Append(',')
                             .Append(r.summary.occCurve[k].ToString("G4", inv)).Append(',').Append(r.summary.velCurve[k].ToString("G4", inv)).Append('\n');
            File.WriteAllText(Path.Combine(_outDir, "lagcurve.csv"), curve.ToString());

            File.WriteAllText(Path.Combine(_outDir, "settings.json"), JsonUtility.ToJson(_base, true));
            File.WriteAllText(Path.Combine(_outDir, "report.md"), BuildReport(partial));

            float totalWall = (float)_batchTimer.Elapsed.TotalSeconds;
            LastResult = $"{_done.Count} seeds in {totalWall:F0} s -> {_outDir}";
            Debug.Log(LogPrefix + (partial ? "partial output: " : "finished: ") + LastResult);
        }

        static string BuildReport(bool partial)
        {
            var inv = CultureInfo.InvariantCulture;
            var sb = new StringBuilder();
            sb.Append($"# Tectonics batch: {_cfg.label}{(partial ? " (PARTIAL, cancelled)" : "")}\n\n");
            sb.Append($"- Date: {DateTime.Now.ToString("yyyy-MM-dd HH:mm", inv)}\n");
            sb.Append($"- Seeds: {string.Join(", ", _done.Select(r => r.seed))}\n");
            sb.Append($"- Settings: {(_cfg.useScenePlanetSettings ? "scene PlanetTectonicsMesh" : "MeshSettings.D")}; ~{_base.targetVertexCount} target vertices, " +
                      $"{_base.totalTimeMyr} Myr, {_base.convectionPointCount} convection cells, physical radius {_base.physicalRadiusKm} km, erosion {_base.erosionDiffusivityKm2PerMyr} km²/Myr\n");
            if (_done.Count > 0) sb.Append($"- Step: {_done[0].dt:F3} Myr; sample interval {_cfg.sampleIntervalMyr} Myr\n");
            sb.Append($"- Continent = continental region >= {MeshMetricsConfig.Default.continentMinSurfaceFrac * 100f:F1}% of the surface; " +
                      $"fragment = smaller, >= {MeshMetricsConfig.Default.fragmentMinVertices} vertices\n\n");

            // checkpoint table: mean +- sd (min..max) over seeds
            var metrics = new (string name, Func<MeshSnapshot, float> get, string fmt)[]
            {
                ("continental area %", s => s.continentalAreaFrac * 100f, "F1"),
                ("felsic area %", s => s.felsicAreaFrac * 100f, "F1"),
                ("continents", s => s.continentCount, "F1"),
                ("fragments", s => s.fragmentCount, "F1"),
                ("largest region % of surface", s => s.largestFrac * 100f, "F1"),
                ("largest share of continental %", s => s.largestShare * 100f, "F0"),
                ("aggregation", s => s.aggregation, "F2"),
                ("continental thickness km", s => s.contThickness, "F1"),
                ("oceanic thickness km", s => s.oceanThickness, "F1"),
                ("elevation contrast km", s => s.contElevation - s.oceanElevation, "F2"),
                ("continental age Myr", s => s.contAge, "F0"),
                ("oceanic age Myr", s => s.oceanAge, "F0"),
                ("continental speed / velRef", s => s.contSpeed / Mathf.Max(_base.velocityReference, 1e-9f), "F2"),
                ("|ledger residual|", s => Mathf.Abs(s.relResidual), "E1"),
                ("live convection cells", s => s.liveCells, "F1"),
                ("cell temp jitter / step", s => s.convJitter, "F3"),
                ("cell hot↔cold flips / cell / Gyr", s => s.convFlipsPerCellGyr, "F1"),
                ("cell births (cumulative)", s => (float)s.diagBirths, "F0"),
            };
            var cps = _checkpoints.Where(c => c <= _base.totalTimeMyr + 1e-3f).ToList();
            if (cps.Count == 0 || cps[cps.Count - 1] < _base.totalTimeMyr - 1e-3f) cps.Add(_base.totalTimeMyr);

            sb.Append("## Checkpoints (mean ± sd, min..max over seeds)\n\n| metric |");
            foreach (var c in cps) sb.Append($" {c:0} Myr |");
            sb.Append("\n|---|").Append(string.Concat(Enumerable.Repeat("---|", cps.Count))).Append('\n');
            foreach (var m in metrics)
            {
                sb.Append("| ").Append(m.name).Append(" |");
                foreach (var c in cps)
                {
                    var vals = _done.Select(r => Nearest(r.samples, c)).Where(s => s != null).Select(m.get).ToList();
                    sb.Append(' ').Append(Stat(vals, m.fmt)).Append(" |");
                }
                sb.Append('\n');
            }

            sb.Append($"\n## History (after {_cfg.spinUpMyr} Myr spin-up)\n\n");
            sb.Append("turnover = ever-covered / mean coverage (1 = static). recurrence = mean best correlation with any arrangement ≥ " +
                      $"{_cfg.recurrenceGapMyr} Myr earlier (high = static or repeating). lag correlations should fall with lag; a rise at long lag means oscillation.\n\n");
            sb.Append("| seed | turnover | recurrence |");
            foreach (var l in _lags) sb.Append($" corr@{l:0} |");
            sb.Append(" mean aggr | max aggr | mean continents | mean fragments | validator | wall s | Myr/s |\n|");
            sb.Append(string.Concat(Enumerable.Repeat("---|", 10 + _lags.Length))).Append('\n');
            foreach (var r in _done)
            {
                var h = r.summary;
                bool valid = r.samples.All(s => string.IsNullOrEmpty(s.validation) || s.validation == "ok");
                sb.Append($"| {r.seed} | {h.turnover:F2} | {h.recurrence:F2} |");
                foreach (var v in h.lagCorrelation) sb.Append($" {v:F2} |");
                sb.Append($" {h.meanAggregation:F2} | {h.maxAggregation:F2} | {h.meanContinents:F1} | {h.meanFragments:F1} | {(valid ? "ok" : "**FAILED**")} | {r.wall:F0} | {r.steps * r.dt / Mathf.Max(r.wall, 1e-3f):F0} |\n");
            }
            if (_done.Count > 1)
            {
                sb.Append($"| **mean** | {_done.Average(r => r.summary.turnover):F2} | {_done.Average(r => r.summary.recurrence):F2} |");
                for (int k = 0; k < _lags.Length; k++) sb.Append($" {_done.Average(r => r.summary.lagCorrelation[k]):F2} |");
                sb.Append($" {_done.Average(r => r.summary.meanAggregation):F2} | {_done.Average(r => r.summary.maxAggregation):F2} | " +
                          $"{_done.Average(r => r.summary.meanContinents):F1} | {_done.Average(r => r.summary.meanFragments):F1} | | | |\n");
            }

            // full lag curves, mean over seeds
            var withCurve = _done.Where(r => r.summary.curveLagMyr != null && r.summary.curveLagMyr.Length > 0).ToList();
            if (withCurve.Count > 0)
            {
                int K = withCurve.Min(r => r.summary.curveLagMyr.Length);
                sb.Append("\n## Lag curves (mean over seeds)\n\n");
                sb.Append("occupancy = where continents are; velocity = which way they move (cosine of binned continental velocity). " +
                          "Back-and-forth motion: velocity negative at half the period and positive again at the full period. " +
                          "Steady reorganisation: both decay toward 0 and stay there.\n\n");
                sb.Append("| seed | velocity min (lag) | velocity max after min (lag) |\n|---|---|---|\n");
                foreach (var r in withCurve)
                {
                    var v = r.summary.velCurve; int iMin = 0;
                    for (int k = 1; k < v.Length; k++) if (v[k] < v[iMin]) iMin = k;
                    int iMax = -1;
                    for (int k = iMin + 1; k < v.Length; k++) if (iMax < 0 || v[k] > v[iMax]) iMax = k;
                    sb.Append($"| {r.seed} | {v[iMin]:F2} ({r.summary.curveLagMyr[iMin]:0} Myr) | " +
                              (iMax >= 0 ? $"{v[iMax]:F2} ({r.summary.curveLagMyr[iMax]:0} Myr)" : "–") + " |\n");
                }
                sb.Append("\n| lag Myr | occupancy | velocity |\n|---|---|---|\n");
                for (int k = 0; k < K; k++)
                {
                    float o = withCurve.Average(r => r.summary.occCurve[k]), vv = withCurve.Average(r => r.summary.velCurve[k]);
                    sb.Append($"| {withCurve[0].summary.curveLagMyr[k]:0} | {o:F2} | {vv:F2} |\n");
                }
            }

            sb.Append("\n## Final region sizes (% of surface, largest first)\n\n");
            foreach (var r in _done)
            {
                var last = r.samples[r.samples.Count - 1];
                sb.Append($"- seed {r.seed}: ").Append(string.Join(", ", last.regionFracs.Take(12).Select(f => (f * 100f).ToString("F1", inv))));
                if (last.regionFracs.Length > 12) sb.Append($", … ({last.regionFracs.Length} regions)");
                sb.Append('\n');
            }
            return sb.ToString();
        }

        static void WriteDeterminismOutput()
        {
            Directory.CreateDirectory(_outDir);
            LastOutputDir = _outDir;
            var sb = new StringBuilder("# Determinism check\n\n");
            if (_done.Count < 2) { LastResult = "incomplete"; return; }
            var a = _done[0].samples; var b = _done[1].samples;
            int n = Math.Min(a.Count, b.Count), firstDiff = -1;
            for (int i = 0; i < n; i++) if (a[i].stateHash != b[i].stateHash) { firstDiff = i; break; }
            bool ok = firstDiff < 0 && a.Count == b.Count;
            sb.Append($"- Seed {_done[0].seed}, {_base.totalTimeMyr} Myr, ~{_base.targetVertexCount} target vertices, dt {_done[0].dt:F3} Myr\n");
            sb.Append($"- Run A: 1 step per batch, {_done[0].wall:F1} s. Run B: 37 steps per batch, {_done[1].wall:F1} s.\n");
            sb.Append($"- Samples compared: {n}\n");
            sb.Append(ok ? "- **Result: identical** (every sample's state hash matches)\n"
                         : $"- **Result: DIVERGED** at sample {firstDiff} (t = {a[Math.Max(firstDiff, 0)].timeMyr:F0} Myr)\n");
            sb.Append("\n| step | Myr | hash A | hash B |\n|---|---|---|---|\n");
            for (int i = 0; i < n; i++) sb.Append($"| {a[i].step} | {a[i].timeMyr:F0} | {a[i].stateHash:X16} | {b[i].stateHash:X16} |\n");
            File.WriteAllText(Path.Combine(_outDir, "determinism.md"), sb.ToString());
            LastResult = ok ? $"deterministic ({n} samples identical)" : $"DIVERGED at t = {a[Math.Max(firstDiff, 0)].timeMyr:F0} Myr";
            if (ok) Debug.Log(LogPrefix + "determinism: " + LastResult + " -> " + _outDir);
            else Debug.LogError(LogPrefix + "determinism: " + LastResult + " -> " + _outDir);
        }

        static MeshSnapshot Nearest(List<MeshSnapshot> s, float t)
        {
            MeshSnapshot best = null; float bd = float.MaxValue;
            foreach (var x in s) { float dd = Mathf.Abs(x.timeMyr - t); if (dd < bd) { bd = dd; best = x; } }
            return best;
        }

        static string Stat(List<float> v, string fmt)
        {
            if (v.Count == 0) return "–";
            var inv = CultureInfo.InvariantCulture;
            float mean = v.Average();
            if (v.Count == 1) return mean.ToString(fmt, inv);
            float sd = Mathf.Sqrt(v.Sum(x => (x - mean) * (x - mean)) / (v.Count - 1));
            return $"{mean.ToString(fmt, inv)} ± {sd.ToString(fmt, inv)} ({v.Min().ToString(fmt, inv)}..{v.Max().ToString(fmt, inv)})";
        }
    }

    /// <summary>Window for TectonicsBatch: Discount Eden / Tectonics / Batch Runner.</summary>
    public class TectonicsBatchWindow : EditorWindow
    {
        [SerializeField] TectonicsBatchConfig _cfg = new TectonicsBatchConfig();
        SerializedObject _so;

        [MenuItem("Discount Eden/Tectonics/Batch Runner")]
        static void Open() => GetWindow<TectonicsBatchWindow>("Tectonics Batch");

        void OnEnable() { _so = new SerializedObject(this); }
        void OnInspectorUpdate() { if (TectonicsBatch.IsRunning) Repaint(); }

        void OnGUI()
        {
            _so.Update();
            var p = _so.FindProperty("_cfg");
            p.isExpanded = true;
            using (new EditorGUI.DisabledScope(TectonicsBatch.IsRunning))
                EditorGUILayout.PropertyField(p, new GUIContent("Configuration"), true);
            _so.ApplyModifiedProperties();

            EditorGUILayout.Space();
            using (new EditorGUILayout.HorizontalScope())
            {
                using (new EditorGUI.DisabledScope(TectonicsBatch.IsRunning))
                {
                    if (GUILayout.Button("Run Batch", GUILayout.Height(26))) TectonicsBatch.StartBatch(_cfg);
                    if (GUILayout.Button(new GUIContent("Determinism Check", "Runs the first seed twice with different batch sizes and compares state hashes."), GUILayout.Height(26)))
                        TectonicsBatch.StartDeterminismCheck(_cfg);
                }
                using (new EditorGUI.DisabledScope(!TectonicsBatch.IsRunning))
                    if (GUILayout.Button("Cancel", GUILayout.Height(26), GUILayout.Width(70))) TectonicsBatch.Cancel();
            }
            var r = EditorGUILayout.GetControlRect(false, 18);
            EditorGUI.ProgressBar(r, TectonicsBatch.Progress, TectonicsBatch.Status);
            if (TectonicsBatch.IsRunning)
                EditorGUILayout.HelpBox("Script reloads are held until the batch finishes or is cancelled. Entering Play mode stops the batch.", MessageType.Info);
            if (!string.IsNullOrEmpty(TectonicsBatch.LastResult)) EditorGUILayout.HelpBox(TectonicsBatch.LastResult, MessageType.None);
            if (!string.IsNullOrEmpty(TectonicsBatch.LastOutputDir) && GUILayout.Button("Open output folder"))
                EditorUtility.RevealInFinder(TectonicsBatch.LastOutputDir);
        }
    }
}
