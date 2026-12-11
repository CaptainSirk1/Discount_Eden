using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Threading.Tasks;
using UnityEngine;

namespace PlanetGen.Tectonics.MeshSim
{
    // ---------------------------------------------------------------------------------
    // Checkpoints: complete copies of the simulation state, so a run can be resumed from an earlier step and
    // re-simulated to any later one (Docs/Tectonics/TECTONICS.md, "Timeline"; Experimental).
    //
    // A checkpoint is every array of SphereMeshState (SphereMeshState.CopyStateTo, scratch arrays included, so nothing
    // that affects later steps can be missed) plus the run's step index and settings. The bytes are Deflate-compressed
    // on a worker thread. Resuming from a checkpoint is bit-exact: the simulation is deterministic for a fixed batching
    // (verified by state hashes, see the doc), so re-simulating to a step gives exactly the state the run had there,
    // provided the settings are the same. Settings changed during the run (live tuning) are logged per step
    // (MeshSettingsLog) and replayed.
    //
    // In memory only. Not a save format: it depends on the array layout of this version of SphereMeshState.
    // ---------------------------------------------------------------------------------

    public sealed class MeshCheckpoint
    {
        public int Step { get; private set; }
        public float TimeMyr { get; private set; }
        public MeshSettings Settings { get; private set; }
        public long RawBytes { get; private set; }
        Task<byte[]> _packed;

        /// <summary>Compressed size (the raw size until compression has finished).</summary>
        public long Bytes => _packed.IsCompleted && !_packed.IsFaulted ? _packed.Result.Length : RawBytes;

        /// <summary>Copies the run's complete state. Call with no simulation jobs in flight.</summary>
        public static MeshCheckpoint Capture(MeshRun run)
        {
            var raw = new byte[run.State.StateBytes];
            run.State.CopyStateTo(raw);
            return new MeshCheckpoint
            {
                Step = run.StepIndex, TimeMyr = run.TimeMyr, Settings = run.Settings, RawBytes = raw.LongLength,
                _packed = Task.Run(() => Pack(raw))
            };
        }

        /// <summary>Puts the run back to this checkpoint (same run: capacities, step size and seed are unchanged).
        /// Call with no simulation jobs in flight.</summary>
        public void RestoreInto(MeshRun run)
        {
            run.State.CopyStateFrom(Unpack(_packed.Result, RawBytes));
            run.Settings = Settings;
            run.StepIndex = Step;
        }

        static byte[] Pack(byte[] raw)
        {
            using (var ms = new MemoryStream())
            {
                using (var ds = new DeflateStream(ms, System.IO.Compression.CompressionLevel.Fastest, true)) ds.Write(raw, 0, raw.Length);
                return ms.ToArray();
            }
        }

        static byte[] Unpack(byte[] packed, long rawBytes)
        {
            var raw = new byte[rawBytes];
            using (var ds = new DeflateStream(new MemoryStream(packed), CompressionMode.Decompress))
            {
                int o = 0;
                while (o < raw.Length) { int n = ds.Read(raw, o, raw.Length - o); if (n <= 0) break; o += n; }
                if (o != raw.Length) throw new InvalidDataException("checkpoint is truncated");
            }
            return raw;
        }
    }

    /// <summary>The checkpoints of one run, oldest first, within a memory budget: past it, every other checkpoint is
    /// dropped (the first is kept) and the interval doubles. Checkpoints are independent, so dropping one is free.</summary>
    public sealed class MeshCheckpointStore
    {
        readonly List<MeshCheckpoint> _list = new List<MeshCheckpoint>();
        public float IntervalMyr { get; private set; } = 50f;
        public int Count => _list.Count;
        public MeshCheckpoint this[int i] => _list[i];
        public long Bytes { get { long n = 0; foreach (var c in _list) n += c.Bytes; return n; } }

        public void Reset(float intervalMyr) { _list.Clear(); IntervalMyr = Mathf.Max(intervalMyr, 1e-3f); }

        public bool Due(float timeMyr, float stepMyr)
            => _list.Count == 0 || timeMyr >= _list[_list.Count - 1].TimeMyr + IntervalMyr - 0.5f * stepMyr;

        public void Add(MeshCheckpoint c, long budgetBytes)
        {
            if (_list.Count > 0 && c.Step <= _list[_list.Count - 1].Step) return;
            _list.Add(c);
            while (Bytes > budgetBytes && _list.Count > 2)
            {
                for (int i = _list.Count - 1; i >= 1; i--) if (i % 2 == 1) _list.RemoveAt(i);
                IntervalMyr *= 2f;
            }
        }

        /// <summary>The newest checkpoint at or before the step, or null.</summary>
        public MeshCheckpoint AtOrBefore(int step)
        {
            for (int i = _list.Count - 1; i >= 0; i--) if (_list[i].Step <= step) return _list[i];
            return null;
        }

        /// <summary>Forgets checkpoints after the step (the run is being rewound to it).</summary>
        public void TruncateAfter(int step) { _list.RemoveAll(c => c.Step > step); }
    }

    /// <summary>The settings in effect from each step on, recorded whenever they change (live tuning), so a re-simulation
    /// applies the same settings at the same steps as the original run.</summary>
    public sealed class MeshSettingsLog
    {
        readonly List<int> _steps = new List<int>();
        readonly List<MeshSettings> _settings = new List<MeshSettings>();
        string _lastJson;

        public int Count => _steps.Count;

        /// <summary>Every logged change in step order: the settings in effect from that step on.</summary>
        public IEnumerable<(int step, MeshSettings settings)> Entries
        { get { for (int i = 0; i < _steps.Count; i++) yield return (_steps[i], _settings[i]); } }

        public void Clear() { _steps.Clear(); _settings.Clear(); _lastJson = null; }

        /// <summary>Records the settings a batch starting at this step is scheduled with, if they changed.</summary>
        public void Record(int step, in MeshSettings s)
        {
            string json = JsonUtility.ToJson(s);
            if (json == _lastJson) return;
            while (_steps.Count > 0 && _steps[_steps.Count - 1] >= step) { _steps.RemoveAt(_steps.Count - 1); _settings.RemoveAt(_settings.Count - 1); }
            _steps.Add(step); _settings.Add(s); _lastJson = json;
        }

        /// <summary>The settings in effect at the step (false if none were recorded at or before it).</summary>
        public bool TryAt(int step, out MeshSettings s)
        {
            for (int i = _steps.Count - 1; i >= 0; i--) if (_steps[i] <= step) { s = _settings[i]; return true; }
            s = default; return false;
        }

        /// <summary>The first step after this one at which the settings change, or int.MaxValue.</summary>
        public int NextChangeAfter(int step)
        {
            foreach (int k in _steps) if (k > step) return k;
            return int.MaxValue;
        }

        public void TruncateAfter(int step)
        {
            while (_steps.Count > 0 && _steps[_steps.Count - 1] > step) { _steps.RemoveAt(_steps.Count - 1); _settings.RemoveAt(_settings.Count - 1); }
            _lastJson = _settings.Count > 0 ? JsonUtility.ToJson(_settings[_settings.Count - 1]) : null;
        }
    }
}
