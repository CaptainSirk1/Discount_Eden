using System.Collections.Generic;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace PlanetGen.Surface
{
    /// <summary>
    /// Geography for the cloud overlay (Docs/Surface/CLOUDS.md §4.1, step 3; Experimental): a small equirectangular map
    /// per moment of the run, so the clouds can follow land, sea and mountains also while the timeline replays (the
    /// replayed mesh carries no elevation: the Natural view lights relief instead of displacing it).
    ///
    /// Map: Width × Height texels, longitude atan2(z, x) from −π (column 0) to π, latitude asin(y) from −π/2 (row 0) to
    /// π/2, in the planet's own frame (the flat map's convention). Each texel (half4):
    ///   x  elevation above sea level, km (negative = sea floor below the surface; with no ocean, the raw elevation)
    ///   y  water depth, km (0 on land)
    ///   z  surface temperature, K
    ///   w  1 where the texel had data, else filled from its neighbours
    /// Built by averaging the live vertices that fall in each texel, then filling empty texels (small polar ones) from
    /// their row and then from neighbouring rows.
    /// </summary>
    public static class GeographyMap
    {
        public const int Width = 128, Height = 64, Texels = Width * Height;
        public static int Bytes => Texels * 8;

        public static int TexelOf(float3 p)
        {
            float lon = math.atan2(p.z, p.x), lat = math.asin(math.clamp(p.y, -1f, 1f));
            int x = math.clamp((int)((lon + math.PI) / (2f * math.PI) * Width), 0, Width - 1);
            int y = math.clamp((int)((lat + 0.5f * math.PI) / math.PI * Height), 0, Height - 1);
            return y * Width + x;
        }
    }

    [BurstCompile]
    public struct GeographyMapJob : IJob
    {
        public int vCap;
        [ReadOnly] public NativeArray<byte> alive;
        [ReadOnly] public NativeArray<float3> pos;
        [ReadOnly] public NativeArray<float> elev, waterDepth, tempK;
        [ReadOnly] public NativeArray<float> sea;   // [0] sea level km (< −1e5: no ocean)
        public NativeArray<float4> acc;   // Texels scratch: sums (x, y, z) and count (w)
        public NativeArray<half4> map;    // Texels

        public void Execute()
        {
            for (int i = 0; i < acc.Length; i++) acc[i] = float4.zero;
            float seaLevelKm = sea[0];
            bool wet = seaLevelKm > -1e5f;
            for (int v = 0; v < vCap; v++)
            {
                if (alive[v] == 0) continue;
                int t = GeographyMap.TexelOf(pos[v]);
                float h = wet ? elev[v] - seaLevelKm : elev[v];
                acc[t] += new float4(h, waterDepth[v], tempK[v], 1f);
            }
            // fill empty texels: along the row first (nearest filled texel, longitude wraps), then from the nearest row
            for (int y = 0; y < GeographyMap.Height; y++)
            {
                int row = y * GeographyMap.Width;
                for (int x = 0; x < GeographyMap.Width; x++)
                {
                    float4 a = acc[row + x];
                    if (a.w > 0f) { map[row + x] = new half4(new float4(a.xyz / a.w, 1f)); continue; }
                    float4 f = float4.zero;
                    for (int d = 1; d <= GeographyMap.Width / 2 && f.w == 0f; d++)
                    {
                        float4 l = acc[row + (x - d + GeographyMap.Width) % GeographyMap.Width];
                        float4 r = acc[row + (x + d) % GeographyMap.Width];
                        f = l + r;
                    }
                    map[row + x] = f.w > 0f ? new half4(new float4(f.xyz / f.w, 0f)) : new half4(new float4(0f, 0f, 0f, -1f));
                }
            }
            for (int y = 0; y < GeographyMap.Height; y++)
            {
                int row = y * GeographyMap.Width;
                if ((float)map[row].w >= 0f) continue;   // the row had data
                for (int d = 1; d < GeographyMap.Height; d++)
                {
                    int src = -1;
                    if (y - d >= 0 && (float)map[(y - d) * GeographyMap.Width].w >= 0f) src = y - d;
                    else if (y + d < GeographyMap.Height && (float)map[(y + d) * GeographyMap.Width].w >= 0f) src = y + d;
                    if (src < 0) continue;
                    for (int x = 0; x < GeographyMap.Width; x++)
                    {
                        float4 s = map[src * GeographyMap.Width + x];
                        map[row + x] = new half4(new float4(s.xyz, 0f));
                    }
                    break;
                }
            }
        }
    }

    /// <summary>
    /// Geography maps over the run, keyed by simulated time. A map is kept every <see cref="IntervalMyr"/> (geography
    /// moves less than a texel in that time), plus the newest one as the head. Lookups blend the two maps around a
    /// time. When the simulation goes back (rewind, restart), maps after it are dropped. In memory only, like the
    /// replay; changing an environment setting later does not change the stored maps.
    /// </summary>
    public sealed class GeographyTrack
    {
        public const float IntervalMyr = 10f;
        readonly List<float> _times = new List<float>();
        readonly List<half4[]> _maps = new List<half4[]>();
        bool _headIsTemporary;   // the last entry is the head (newer than the last kept map), overwritten by the next

        public int Count => _times.Count;
        public long Bytes => (long)_maps.Count * GeographyMap.Bytes;
        public float NewestTimeMyr => _times.Count > 0 ? _times[_times.Count - 1] : float.NaN;

        public void Clear() { _times.Clear(); _maps.Clear(); _headIsTemporary = false; }

        /// <summary>Records the map of the newest simulated time (copied).</summary>
        public void Record(float timeMyr, NativeArray<half4> map)
        {
            // the simulation went back: drop what is after it (a temporary head included); the last dropped array is reused
            half4[] copy = null;
            while (_times.Count > 0 && _times[_times.Count - 1] > timeMyr + 1e-4f) copy = RemoveLast();
            if (_headIsTemporary) copy = RemoveLast();
            if (_times.Count > 0 && Mathf.Abs(_times[_times.Count - 1] - timeMyr) <= 1e-4f) copy = RemoveLast();
            // keep it if it is the first or IntervalMyr past the last kept map; otherwise it is a temporary head
            bool keep = _times.Count == 0 || timeMyr - _times[_times.Count - 1] >= IntervalMyr - 1e-4f;
            copy ??= new half4[GeographyMap.Texels];
            map.CopyTo(copy);
            _times.Add(timeMyr); _maps.Add(copy);
            _headIsTemporary = !keep;
        }

        half4[] RemoveLast()
        {
            var m = _maps[_maps.Count - 1];
            _times.RemoveAt(_times.Count - 1); _maps.RemoveAt(_maps.Count - 1);
            _headIsTemporary = false;
            return m;
        }

        /// <summary>The two maps around a time and the blend weight of the second (0 = first only). False when empty.</summary>
        public bool Find(float timeMyr, out half4[] a, out half4[] b, out float w)
        {
            a = b = null; w = 0f;
            int n = _times.Count;
            if (n == 0) return false;
            if (timeMyr <= _times[0]) { a = b = _maps[0]; return true; }
            if (timeMyr >= _times[n - 1]) { a = b = _maps[n - 1]; return true; }
            int lo = 0, hi = n - 1;
            while (hi - lo > 1) { int m = (lo + hi) >> 1; if (_times[m] <= timeMyr) lo = m; else hi = m; }
            a = _maps[lo]; b = _maps[hi];
            w = (timeMyr - _times[lo]) / math.max(_times[hi] - _times[lo], 1e-6f);
            return true;
        }
    }
}
