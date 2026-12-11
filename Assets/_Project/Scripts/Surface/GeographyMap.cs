using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace PlanetGen.Surface
{
    /// <summary>
    /// Geography map of the simulation state (Experimental; first written for the cloud overlay, CLOUDS.md §4.1): a
    /// small equirectangular map of land, sea, relief and temperature for later climate and weather systems. Built on
    /// demand (<see cref="PlanetEnvironment.TryBuildGeography"/>), for example once when the player has chosen the
    /// planet; nothing is recorded over the run (user decision 2026-12-10).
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
}
