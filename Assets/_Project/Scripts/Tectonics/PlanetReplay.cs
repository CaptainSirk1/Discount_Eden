using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Threading.Tasks;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering;

namespace PlanetGen.Tectonics.MeshSim
{
    // ---------------------------------------------------------------------------------
    // Replay: the planet as it was drawn, recorded every simulation step so a run can be watched again smoothly and at
    // any speed (Docs/Tectonics/TECTONICS.md, "Timeline"; Experimental).
    //
    // What is recorded is the mesh of whichever view drew the planet (the Natural view or the tectonics preview), read
    // back generically: positions, normals, colours, UV1, UV2 and the triangles of submesh 0, plus the float and vector
    // properties of its material (sea level and the other time-dependent uniforms). It is a picture of the run, not
    // simulation data: changing a view setting later does not change the replay.
    //
    // Encoding: positions snorm16 (scaled by a per-group radius), normals octahedral snorm16, colours 8-bit, UV
    // components snorm16 when within [-1, 1] at the group's key frame, else half. Every frame but a key frame stores the
    // difference from the previous frame (vertex slots of the simulation mesh are stable between steps, so most
    // differences are small), split into byte planes and Deflate-compressed on a worker thread. A key frame starts a
    // group every KeyInterval frames, or when the vertex layout changes. Measured 2026-12-08 at ~23k vertices: ~150-220
    // KB per frame against 3.3 MB as floats.
    //
    // Decoding: frames are inflated on worker threads (the frames of a jump in parallel, and a few frames ahead during
    // playback); applying the differences and uploading the mesh run on the main thread (~7 ms per frame at 23k).
    //
    // Memory: frames are kept in memory within a budget. The stride (steps per recorded frame) grows when the
    // projected size of the rest of the run would exceed it.
    // ---------------------------------------------------------------------------------

    public sealed class PlanetReplayTrack : IDisposable
    {
        public const int KeyInterval = 16;

        sealed class Layout
        {
            public int vertexCount, indexCount;
            public bool normals, colors, uv1, uv2;
            public float posScale;
            public uint snorm;              // bit k: component k of uv1 (0..3) / uv2 (4..7) stored as snorm16, else half
            public int channels;            // shorts per vertex

            public bool Same(Layout o) => o != null && o.vertexCount == vertexCount && o.indexCount == indexCount &&
                o.normals == normals && o.colors == colors && o.uv1 == uv1 && o.uv2 == uv2;
        }

        sealed class Frame
        {
            public int step;
            public float timeMyr;
            public bool key;
            public Layout layout;
            public Task<byte[]> data;
            public int rawBytes;
            public Material material;
            public int[] floatIds, vectorIds;
            public float[] floats;
            public Vector4[] vectors;
            public long Bytes => (data.IsCompleted && !data.IsFaulted ? data.Result.Length : rawBytes / 8) + 64
                                 + (floats?.Length ?? 0) * 4 + (vectors?.Length ?? 0) * 16;
        }

        readonly List<Frame> _frames = new List<Frame>();
        readonly Dictionary<Material, (int[] f, int[] v)> _props = new Dictionary<Material, (int[] f, int[] v)>();
        NativeArray<short> _encPrev; NativeArray<int> _encPrevIdx; Layout _encLayout; bool _forceKey = true;
        NativeArray<short> _dec; NativeArray<int> _decIdx; int _decoded = -1;
        readonly Dictionary<int, Task<byte[]>> _inflated = new Dictionary<int, Task<byte[]>>();   // frame index -> raw bytes
        const int Prefetch = 6;
        NativeArray<float3> _outPos, _outNrm; NativeArray<Color32> _outCol; NativeArray<float4> _outUv1, _outUv2;
        Layout _uploaded;
        long _bytes;

        public int Count => _frames.Count;
        public int Stride { get; private set; } = 1;
        public long Bytes => _bytes;
        public int StepAt(int i) => _frames[i].step;
        public float TimeAt(int i) => _frames[i].timeMyr;
        public int LastStep => _frames.Count > 0 ? _frames[_frames.Count - 1].step : -1;

        public void Clear()
        {
            _frames.Clear(); _bytes = 0; Stride = 1;
            _forceKey = true; _encLayout = null; _decoded = -1;
            _inflated.Clear();
        }

        public void Dispose()
        {
            Clear();
            if (_encPrev.IsCreated) _encPrev.Dispose();
            if (_encPrevIdx.IsCreated) _encPrevIdx.Dispose();
            if (_dec.IsCreated) _dec.Dispose();
            if (_decIdx.IsCreated) _decIdx.Dispose();
            if (_outPos.IsCreated) _outPos.Dispose();
            if (_outNrm.IsCreated) _outNrm.Dispose();
            if (_outCol.IsCreated) _outCol.Dispose();
            if (_outUv1.IsCreated) _outUv1.Dispose();
            if (_outUv2.IsCreated) _outUv2.Dispose();
        }

        /// <summary>Steps from this one until a frame is due (1 = record this step's result).</summary>
        public int StepsUntilDue(int step) => _frames.Count == 0 ? 1 : math.max(1, LastStep + Stride - step);

        public bool Due(int step) => _frames.Count == 0 || step >= LastStep + Stride;

        /// <summary>Index of the newest frame at or before the time, or -1.</summary>
        public int IndexAt(float timeMyr)
        {
            int lo = 0, hi = _frames.Count - 1, best = -1;
            while (lo <= hi)
            {
                int mid = (lo + hi) >> 1;
                if (_frames[mid].timeMyr <= timeMyr + 1e-4f) { best = mid; lo = mid + 1; } else hi = mid - 1;
            }
            return best;
        }

        /// <summary>Forgets frames after the step (the run is being rewound to it).</summary>
        public void TruncateAfter(int step)
        {
            for (int i = _frames.Count - 1; i >= 0 && _frames[i].step > step; i--) _frames.RemoveAt(i);
            _bytes = 0;
            foreach (var f in _frames) _bytes += f.Bytes;
            _forceKey = true;    // the encoder's previous frame may be gone
            _decoded = -1;       // indices will be reused by new frames
            _inflated.Clear();
        }

        // ------------------------------------------------------------------ recording
        /// <summary>Records the mesh as drawn (submesh 0) and its material's properties. remainingSteps and budgetBytes
        /// set the stride. Returns false if nothing was recorded.</summary>
        public bool Record(Mesh mesh, Material material, int step, float timeMyr, int remainingSteps, long budgetBytes)
        {
            if (mesh == null || material == null || !Due(step)) return false;
            using (var mda = Mesh.AcquireReadOnlyMeshData(mesh))
            {
                var md = mda[0];
                int n = md.vertexCount;
                if (n == 0 || md.subMeshCount == 0) return false;
                int m = md.GetSubMesh(0).indexCount;
                var lay = new Layout
                {
                    vertexCount = n, indexCount = m,
                    normals = md.HasVertexAttribute(VertexAttribute.Normal), colors = md.HasVertexAttribute(VertexAttribute.Color),
                    uv1 = md.HasVertexAttribute(VertexAttribute.TexCoord1), uv2 = md.HasVertexAttribute(VertexAttribute.TexCoord2)
                };
                lay.channels = 3 + (lay.normals ? 2 : 0) + (lay.colors ? 4 : 0) + (lay.uv1 ? 4 : 0) + (lay.uv2 ? 4 : 0);

                const Allocator T = Allocator.TempJob;
                var pos = new NativeArray<Vector3>(n, T, NativeArrayOptions.UninitializedMemory);
                var nrm = new NativeArray<Vector3>(lay.normals ? n : 1, T);
                var col = new NativeArray<Color32>(lay.colors ? n : 1, T);
                var uv1 = new NativeArray<Vector4>(lay.uv1 ? n : 1, T);
                var uv2 = new NativeArray<Vector4>(lay.uv2 ? n : 1, T);
                var idx = new NativeArray<int>(m, T, NativeArrayOptions.UninitializedMemory);
                md.GetVertices(pos);
                if (lay.normals) md.GetNormals(nrm);
                if (lay.colors) md.GetColors(col);
                if (lay.uv1) md.GetUVs(1, uv1);
                if (lay.uv2) md.GetUVs(2, uv2);
                md.GetIndices(idx, 0);

                bool key = _forceKey || !lay.Same(_encLayout) || FramesSinceKey() >= KeyInterval;
                var flags = new NativeArray<int>(1, T);
                var range = new NativeArray<float>(9, T);
                if (key) Range(pos, uv1, uv2, lay, range);
                if (!key) { lay.posScale = _encLayout.posScale; lay.snorm = _encLayout.snorm; }
                else SetScales(lay, range);

                var cur = new NativeArray<short>(n * lay.channels, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
                var outBytes = new NativeArray<byte>(n * lay.channels * 2 + m * 4, T, NativeArrayOptions.UninitializedMemory);
                var job = new ReplayEncodeJob
                {
                    n = n, m = m, channels = lay.channels, key = key, normals = lay.normals, colors = lay.colors,
                    uv1On = lay.uv1, uv2On = lay.uv2, posScale = lay.posScale, snorm = lay.snorm,
                    pos = pos.Reinterpret<float3>(), nrm = nrm.Reinterpret<float3>(), col = col,
                    uv1 = uv1.Reinterpret<float4>(), uv2 = uv2.Reinterpret<float4>(), idx = idx,
                    prev = key ? cur : _encPrev, prevIdx = key ? idx : _encPrevIdx,
                    cur = cur, bytes = outBytes, flags = flags
                };
                job.Run();
                if (!key && flags[0] != 0)
                {
                    // out of the group's range: start a new group with this frame
                    key = true;
                    Range(pos, uv1, uv2, lay, range);
                    SetScales(lay, range);
                    job.key = true; job.posScale = lay.posScale; job.snorm = lay.snorm; job.prev = cur; job.prevIdx = idx;
                    job.Run();
                }

                if (_encPrev.IsCreated) _encPrev.Dispose();
                _encPrev = cur;
                if (_encPrevIdx.IsCreated) _encPrevIdx.Dispose();
                _encPrevIdx = new NativeArray<int>(idx, Allocator.Persistent);
                _encLayout = lay;
                _forceKey = false;

                byte[] raw = outBytes.ToArray();
                pos.Dispose(); nrm.Dispose(); col.Dispose(); uv1.Dispose(); uv2.Dispose(); idx.Dispose();
                flags.Dispose(); range.Dispose(); outBytes.Dispose();

                var f = new Frame
                {
                    step = step, timeMyr = timeMyr, key = key, layout = lay, rawBytes = raw.Length, material = material,
                    data = Task.Run(() => Pack(raw))
                };
                CaptureProperties(f, material);
                _frames.Add(f);
                _bytes += f.Bytes;   // provisional; settled in Settle()
                if (key) Settle(remainingSteps, budgetBytes);
                return true;
            }
        }

        int FramesSinceKey()
        {
            int k = 0;
            for (int i = _frames.Count - 1; i >= 0 && !_frames[i].key; i--) k++;
            return k + 1;
        }

        static void Range(NativeArray<Vector3> pos, NativeArray<Vector4> uv1, NativeArray<Vector4> uv2, Layout lay, NativeArray<float> range)
        {
            new ReplayRangeJob
            {
                n = lay.vertexCount, uv1On = lay.uv1, uv2On = lay.uv2,
                pos = pos.Reinterpret<float3>(), uv1 = uv1.Reinterpret<float4>(), uv2 = uv2.Reinterpret<float4>(), range = range
            }.Run();
        }

        static void SetScales(Layout lay, NativeArray<float> range)
        {
            lay.posScale = math.max(range[0], 1e-6f) * 1.25f;   // margin for relief changes within the group
            uint mask = 0;
            for (int k = 0; k < 8; k++) if (range[1 + k] <= 1f) mask |= 1u << k;
            lay.snorm = mask;
        }

        void CaptureProperties(Frame f, Material mat)
        {
            if (!_props.TryGetValue(mat, out var ids))
            {
                var fn = mat.GetPropertyNames(MaterialPropertyType.Float);
                var vn = mat.GetPropertyNames(MaterialPropertyType.Vector);
                ids = (Array.ConvertAll(fn, Shader.PropertyToID), Array.ConvertAll(vn, Shader.PropertyToID));
                _props[mat] = ids;
            }
            f.floatIds = ids.f; f.vectorIds = ids.v;
            f.floats = new float[ids.f.Length];
            for (int i = 0; i < ids.f.Length; i++) f.floats[i] = mat.GetFloat(ids.f[i]);
            f.vectors = new Vector4[ids.v.Length];
            for (int i = 0; i < ids.v.Length; i++) f.vectors[i] = mat.GetVector(ids.v[i]);
        }

        /// <summary>Recounts the size with finished compressions and sets the stride so that the rest of the run fits.</summary>
        void Settle(int remainingSteps, long budgetBytes)
        {
            long total = 0, done = 0; int doneCount = 0;
            foreach (var f in _frames)
            {
                total += f.Bytes;
                if (f.data.IsCompleted) { done += f.Bytes; doneCount++; }
            }
            _bytes = total;
            if (doneCount < 8) return;
            double perFrame = done / (double)doneCount;
            long left = budgetBytes - _bytes;
            if (left <= 0) { Stride = math.min(Stride * 2, 1 << 12); return; }
            int need = (int)math.ceil(remainingSteps * perFrame / left);
            Stride = math.clamp(math.max(Stride, need), 1, 1 << 12);
        }

        static byte[] Pack(byte[] raw)
        {
            using (var ms = new MemoryStream())
            {
                using (var ds = new DeflateStream(ms, System.IO.Compression.CompressionLevel.Fastest, true)) ds.Write(raw, 0, raw.Length);
                return ms.ToArray();
            }
        }

        static byte[] Unpack(byte[] packed, int rawBytes)
        {
            var buf = new byte[rawBytes];
            using (var ds = new DeflateStream(new MemoryStream(packed), CompressionMode.Decompress))
            {
                int o = 0;
                while (o < buf.Length) { int k = ds.Read(buf, o, buf.Length - o); if (k <= 0) break; o += k; }
                if (o != buf.Length) throw new InvalidDataException("replay frame is truncated");
            }
            return buf;
        }

        /// <summary>Starts inflating frame k on a worker thread (no-op if started or out of range).</summary>
        void StartInflate(int k)
        {
            if (k < 0 || k >= _frames.Count || _inflated.ContainsKey(k)) return;
            var f = _frames[k];
            _inflated[k] = Task.Run(() => Unpack(f.data.Result, f.rawBytes));
        }

        // ------------------------------------------------------------------ playback
        /// <summary>Decodes frame i into the mesh and the property block; returns its material (null on failure).</summary>
        public Material Decode(int i, Mesh mesh, MaterialPropertyBlock mpb)
        {
            if (i < 0 || i >= _frames.Count) return null;
            int start = i;
            while (start > 0 && !_frames[start].key) start--;
            int from = (_decoded >= start && _decoded <= i) ? _decoded + 1 : start;
            if (_decoded == i) from = i + 1;   // already decoded: just upload
            var lay = _frames[i].layout;
            // inflate the frames to apply (in parallel) and the next few (for playback), drop stale ones
            for (int k = from; k <= i + Prefetch; k++) StartInflate(k);
            if (_inflated.Count > 4 * (KeyInterval + Prefetch))
            {
                var stale = new List<int>();
                foreach (var key in _inflated.Keys) if (key < from || key > i + Prefetch) stale.Add(key);
                foreach (var key in stale) _inflated.Remove(key);
            }
            for (int k = from; k <= i; k++) DecodeStep(k);
            Upload(lay, mesh);
            var f = _frames[i];
            mpb.Clear();
            for (int k = 0; k < f.floatIds.Length; k++) mpb.SetFloat(f.floatIds[k], f.floats[k]);
            for (int k = 0; k < f.vectorIds.Length; k++) mpb.SetVector(f.vectorIds[k], f.vectors[k]);
            return f.material;
        }

        void DecodeStep(int k)
        {
            var f = _frames[k];
            var lay = f.layout;
            int n = lay.vertexCount, m = lay.indexCount;
            // grow-only; planes are strided by this frame's n, so a larger buffer is fine.
            // A delta frame always has the same layout as the frame before it (a change forces a key frame).
            Ensure(ref _dec, n * lay.channels);
            Ensure(ref _decIdx, m);
            StartInflate(k);
            byte[] buf = _inflated[k].Result;
            _inflated.Remove(k);
            var raw = new NativeArray<byte>(buf, Allocator.TempJob);
            new ReplayApplyJob { n = n, m = m, channels = lay.channels, key = f.key, bytes = raw, cur = _dec, idx = _decIdx }.Schedule(n * lay.channels + m, 4096).Complete();
            raw.Dispose();
            _decoded = k;
        }

        void Upload(Layout lay, Mesh mesh)
        {
            int n = lay.vertexCount;
            Ensure(ref _outPos, n); Ensure(ref _outNrm, n); Ensure(ref _outCol, n); Ensure(ref _outUv1, n); Ensure(ref _outUv2, n);
            new ReplayDequantizeJob
            {
                n = n, normals = lay.normals, colors = lay.colors, uv1On = lay.uv1, uv2On = lay.uv2,
                posScale = lay.posScale, snorm = lay.snorm, cur = _dec,
                pos = _outPos, nrm = _outNrm, col = _outCol.Reinterpret<uint>(), uv1 = _outUv1, uv2 = _outUv2
            }.Schedule(n, 1024).Complete();
            const MeshUpdateFlags fl = MeshUpdateFlags.DontRecalculateBounds | MeshUpdateFlags.DontValidateIndices;
            // clearing reallocates the mesh buffers: only when the layout changes
            if (!lay.Same(_uploaded) || mesh.vertexCount != n) mesh.Clear(false);
            _uploaded = lay;
            mesh.SetVertices(_outPos, 0, n, fl);
            if (lay.normals) mesh.SetNormals(_outNrm, 0, n, fl);
            if (lay.colors) mesh.SetColors(_outCol, 0, n, fl);
            if (lay.uv1) mesh.SetUVs(1, _outUv1, 0, n, fl);
            if (lay.uv2) mesh.SetUVs(2, _outUv2, 0, n, fl);
            mesh.SetIndices(_decIdx, 0, lay.indexCount, MeshTopology.Triangles, 0, false, 0);
            mesh.bounds = new Bounds(Vector3.zero, Vector3.one * (lay.posScale * 2f));
        }

        static void Ensure<T>(ref NativeArray<T> a, int n) where T : struct
        {
            // grow-only with headroom: the vertex count changes almost every frame (remeshing)
            if (a.IsCreated && a.Length >= n) return;
            if (a.IsCreated) a.Dispose();
            a = new NativeArray<T>(n + n / 4, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
        }
    }

    // ---------------------------------------------------------------------- codec jobs
    // The codec jobs disable Burst safety checks: they are simple, bounds-known loops, and the editor's
    // per-access checks made them ~20x slower (dequantize 6.6 -> 0.35 ms at 40.5k vertices).
    // Player builds have no safety checks either way.
    static class ReplayCodec
    {
        public static short Snorm(float x) => (short)math.clamp((int)math.round(x * 32767f), -32767, 32767);
        public static float Unsnorm(short s) => s / 32767f;
        public static short Half(float x) => unchecked((short)(ushort)math.f32tof16(x));
        public static float Unhalf(short s) => math.f16tof32((uint)(ushort)s);

        public static float2 Oct(float3 v)
        {
            float s = math.abs(v.x) + math.abs(v.y) + math.abs(v.z);
            if (s < 1e-20f) return float2.zero;
            float2 p = v.xy / s;
            if (v.z < 0f) p = (1f - math.abs(p.yx)) * math.select(new float2(-1f), new float2(1f), p >= 0f);
            return p;
        }

        public static float3 Unoct(float2 e)
        {
            float3 v = new float3(e.x, e.y, 1f - math.abs(e.x) - math.abs(e.y));
            float t = math.saturate(-v.z);
            v.xy += math.select(new float2(t), new float2(-t), v.xy >= 0f);
            return math.normalizesafe(v);
        }
    }

    [BurstCompile(DisableSafetyChecks = true)]
    struct ReplayRangeJob : IJob
    {
        public int n; public bool uv1On, uv2On;
        [ReadOnly] public NativeArray<float3> pos;
        [ReadOnly] public NativeArray<float4> uv1, uv2;
        public NativeArray<float> range;   // [0] max |pos| component, [1..4] max |uv1|, [5..8] max |uv2|

        public void Execute()
        {
            float r = 0f; float4 a = 0f, b = 0f;
            for (int i = 0; i < n; i++)
            {
                r = math.max(r, math.cmax(math.abs(pos[i])));
                if (uv1On) a = math.max(a, math.abs(uv1[i]));
                if (uv2On) b = math.max(b, math.abs(uv2[i]));
            }
            range[0] = r;
            for (int k = 0; k < 4; k++) { range[1 + k] = uv1On ? a[k] : 0f; range[5 + k] = uv2On ? b[k] : 0f; }
        }
    }

    /// <summary>Quantizes one frame into cur and writes (cur - prev) as byte planes (key: cur itself).
    /// flags[0] = 1 if a value fell outside the group's range (the caller then starts a new group).</summary>
    [BurstCompile(DisableSafetyChecks = true)]
    struct ReplayEncodeJob : IJob
    {
        public int n, m, channels; public bool key, normals, colors, uv1On, uv2On; public float posScale; public uint snorm;
        [ReadOnly] public NativeArray<float3> pos, nrm;
        [ReadOnly] public NativeArray<Color32> col;
        [ReadOnly] public NativeArray<float4> uv1, uv2;
        [ReadOnly] public NativeArray<int> idx;
        [ReadOnly, Unity.Collections.LowLevel.Unsafe.NativeDisableContainerSafetyRestriction] public NativeArray<short> prev;
        [ReadOnly, Unity.Collections.LowLevel.Unsafe.NativeDisableContainerSafetyRestriction] public NativeArray<int> prevIdx;
        [Unity.Collections.LowLevel.Unsafe.NativeDisableContainerSafetyRestriction] public NativeArray<short> cur;
        [WriteOnly] public NativeArray<byte> bytes;
        public NativeArray<int> flags;

        short Uv(float x, int comp, ref bool bad)
        {
            if ((snorm & (1u << comp)) != 0) { if (math.abs(x) > 1f) bad = true; return ReplayCodec.Snorm(x); }
            return ReplayCodec.Half(x);
        }

        public void Execute()
        {
            bool bad = false;
            float inv = 1f / posScale;
            for (int i = 0; i < n; i++)
            {
                int c = 0;
                float3 p = pos[i] * inv;
                if (math.cmax(math.abs(p)) > 1f) bad = true;
                cur[c++ * n + i] = ReplayCodec.Snorm(p.x); cur[c++ * n + i] = ReplayCodec.Snorm(p.y); cur[c++ * n + i] = ReplayCodec.Snorm(p.z);
                if (normals) { float2 o = ReplayCodec.Oct(nrm[i]); cur[c++ * n + i] = ReplayCodec.Snorm(o.x); cur[c++ * n + i] = ReplayCodec.Snorm(o.y); }
                if (colors) { var k = col[i]; cur[c++ * n + i] = k.r; cur[c++ * n + i] = k.g; cur[c++ * n + i] = k.b; cur[c++ * n + i] = k.a; }
                if (uv1On) { float4 u = uv1[i]; for (int k = 0; k < 4; k++) cur[c++ * n + i] = Uv(u[k], k, ref bad); }
                if (uv2On) { float4 u = uv2[i]; for (int k = 0; k < 4; k++) cur[c++ * n + i] = Uv(u[k], 4 + k, ref bad); }
            }
            flags[0] = bad ? 1 : 0;
            if (bad && !key) return;

            int L = n * channels;
            for (int j = 0; j < L; j++)
            {
                short d = key ? cur[j] : (short)(cur[j] - prev[j]);
                bytes[j] = (byte)d; bytes[L + j] = (byte)(d >> 8);
            }
            int o0 = 2 * L;
            for (int j = 0; j < m; j++)
            {
                int d = key ? idx[j] : idx[j] - prevIdx[j];
                bytes[o0 + j] = (byte)d; bytes[o0 + m + j] = (byte)(d >> 8);
                bytes[o0 + 2 * m + j] = (byte)(d >> 16); bytes[o0 + 3 * m + j] = (byte)(d >> 24);
            }
        }
    }

    /// <summary>Applies one frame's byte planes to the decoded state (key: replaces it).</summary>
    [BurstCompile(DisableSafetyChecks = true)]
    struct ReplayApplyJob : IJobParallelFor
    {
        public int n, m, channels; public bool key;
        [ReadOnly] public NativeArray<byte> bytes;
        public NativeArray<short> cur;
        [NativeDisableParallelForRestriction] public NativeArray<int> idx;

        /// <summary>Element j: values first (j &lt; n·channels), then indices.</summary>
        public void Execute(int j)
        {
            int L = n * channels;
            if (j < L)
            {
                short d = (short)(bytes[j] | (bytes[L + j] << 8));
                cur[j] = key ? d : (short)(cur[j] + d);
                return;
            }
            j -= L;
            int o0 = 2 * L;
            int e = bytes[o0 + j] | (bytes[o0 + m + j] << 8) | (bytes[o0 + 2 * m + j] << 16) | (bytes[o0 + 3 * m + j] << 24);
            idx[j] = key ? e : idx[j] + e;
        }
    }

    [BurstCompile(DisableSafetyChecks = true)]
    struct ReplayDequantizeJob : IJobParallelFor
    {
        public int n; public bool normals, colors, uv1On, uv2On; public float posScale; public uint snorm;
        [ReadOnly] public NativeArray<short> cur;
        [WriteOnly] public NativeArray<float3> pos, nrm;
        [WriteOnly] public NativeArray<uint> col;   // Color32 viewed as packed RGBA
        [WriteOnly] public NativeArray<float4> uv1, uv2;

        float Ch(int c, int i) => cur[c * n + i];
        float Uv(int c, int i, int comp)
        {
            short s = cur[c * n + i];
            return (snorm & (1u << comp)) != 0 ? s * (1f / 32767f) : math.f16tof32((uint)(ushort)s);
        }

        public void Execute(int i)
        {
            const float k = 1f / 32767f;
            pos[i] = new float3(Ch(0, i), Ch(1, i), Ch(2, i)) * (k * posScale);
            int c = 3;
            if (normals) { nrm[i] = ReplayCodec.Unoct(new float2(Ch(c, i), Ch(c + 1, i)) * k); c += 2; }
            if (colors)
            {
                col[i] = (uint)(byte)cur[c * n + i] | ((uint)(byte)cur[(c + 1) * n + i] << 8)
                       | ((uint)(byte)cur[(c + 2) * n + i] << 16) | ((uint)(byte)cur[(c + 3) * n + i] << 24);
                c += 4;
            }
            if (uv1On) { uv1[i] = new float4(Uv(c, i, 0), Uv(c + 1, i, 1), Uv(c + 2, i, 2), Uv(c + 3, i, 3)); c += 4; }
            if (uv2On) { uv2[i] = new float4(Uv(c, i, 4), Uv(c + 1, i, 5), Uv(c + 2, i, 6), Uv(c + 3, i, 7)); }
        }
    }
}
