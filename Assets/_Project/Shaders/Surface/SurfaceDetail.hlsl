// Sub-vertex detail noise. Must stay identical to PlanetGen.Surface.SurfaceDetail (Scripts/Surface/SurfaceDetail.cs),
// which is the authoritative CPU definition (Docs/Surface/SURFACE_COMPOSITION.md §7.1). The only addition here is the
// antialiasing fade of octaves finer than the pixel (footprint = material-space size of a pixel, lattice units).
#ifndef SURFACE_DETAIL_INCLUDED
#define SURFACE_DETAIL_INCLUDED

#define SD_SALT 0x9E3779B9u

uint3 SD_Pcg3d(uint3 v)
{
    v = v * 1664525u + 1013904223u;
    v.x += v.y * v.z; v.y += v.z * v.x; v.z += v.x * v.y;
    v ^= v >> 16u;
    v.x += v.y * v.z; v.y += v.z * v.x; v.z += v.x * v.y;
    return v;
}

float SD_Corner(int3 c, uint salt) { return (SD_Pcg3d(asuint(c) + salt).x >> 8) * (2.0 / 16777216.0) - 1.0; }

float SD_Value(float3 p, uint salt)
{
    float3 i = floor(p), f = p - i;
    float3 u = f * f * f * (f * (f * 6.0 - 15.0) + 10.0);
    int3 c = int3(i);
    float x00 = lerp(SD_Corner(c, salt),              SD_Corner(c + int3(1, 0, 0), salt), u.x);
    float x10 = lerp(SD_Corner(c + int3(0, 1, 0), salt), SD_Corner(c + int3(1, 1, 0), salt), u.x);
    float x01 = lerp(SD_Corner(c + int3(0, 0, 1), salt), SD_Corner(c + int3(1, 0, 1), salt), u.x);
    float x11 = lerp(SD_Corner(c + int3(0, 1, 1), salt), SD_Corner(c + int3(1, 1, 1), salt), u.x);
    return lerp(lerp(x00, x10, u.y), lerp(x01, x11, u.y), u.z);
}

float3 SD_Corner3(int3 c, uint salt) { return float3(SD_Pcg3d(asuint(c) + salt) >> 8) * (2.0 / 16777216.0) - 1.0; }

// Three independent value noises from one lattice (SurfaceDetail.Value3)
float3 SD_Value3(float3 p, uint salt)
{
    float3 i = floor(p), f = p - i;
    float3 u = f * f * f * (f * (f * 6.0 - 15.0) + 10.0);
    int3 c = int3(i);
    float3 x00 = lerp(SD_Corner3(c, salt),              SD_Corner3(c + int3(1, 0, 0), salt), u.x);
    float3 x10 = lerp(SD_Corner3(c + int3(0, 1, 0), salt), SD_Corner3(c + int3(1, 1, 0), salt), u.x);
    float3 x01 = lerp(SD_Corner3(c + int3(0, 0, 1), salt), SD_Corner3(c + int3(1, 0, 1), salt), u.x);
    float3 x11 = lerp(SD_Corner3(c + int3(0, 1, 1), salt), SD_Corner3(c + int3(1, 1, 1), salt), u.x);
    return lerp(lerp(x00, x10, u.y), lerp(x01, x11, u.y), u.z);
}

// footprint: size of a pixel in units of the base lattice (octave o has 2^o times that). Octaves are faded out
// between 0.25 and 0.5 cycles per pixel; the normalisation keeps all octaves, so faded detail tends to the mean (0).
float SD_Fbm(float3 p, int octaves, uint salt, float footprint)
{
    float sum = 0.0, amp = 1.0, norm = 0.0, f = 1.0;
    [loop] for (int o = 0; o < octaves; o++)
    {
        float w = saturate(2.0 - 4.0 * footprint * f);
        if (w > 0.0) sum += w * amp * SD_Value(p * f, SD_SALT + salt + (uint)o);
        norm += amp; amp *= 0.5; f *= 2.0;
    }
    return norm > 0.0 ? sum / norm : 0.0;
}

// Additive fbm: normalised by the amplitude of infinitely many octaves (SurfaceDetail.AdditiveNorm = 2), so adding
// octaves never rescales the coarser ones. Used for the relief (the elevation function, ElevationFunction.cs). Faded
// octaves contribute 0 (the mean), as in SD_Fbm.
#define SD_ADDITIVE_NORM 2.0
float SD_FbmAdditive(float3 p, int octaves, uint salt, float footprint)
{
    float sum = 0.0, amp = 1.0, f = 1.0;
    [loop] for (int o = 0; o < octaves; o++)
    {
        float w = saturate(2.0 - 4.0 * footprint * f);
        if (w > 0.0) sum += w * amp * SD_Value(p * f, SD_SALT + salt + (uint)o);
        amp *= 0.5; f *= 2.0;
    }
    return sum / SD_ADDITIVE_NORM;
}

float2 SD_Worley(float3 p, uint salt)
{
    float3 i = floor(p);
    int3 c = int3(i);
    float f1 = 9.0, f2 = 9.0;
    [unroll] for (int z = -1; z <= 1; z++)
    [unroll] for (int y = -1; y <= 1; y++)
    [unroll] for (int x = -1; x <= 1; x++)
    {
        int3 cc = c + int3(x, y, z);
        uint3 h = SD_Pcg3d(asuint(cc) + (SD_SALT + salt));
        float3 fp = float3(cc) + float3(h >> 8) * (1.0 / 16777216.0);
        float d = length(fp - p);
        if (d < f1) { f2 = f1; f1 = d; } else if (d < f2) f2 = d;
    }
    return float2(f1, f2);
}

#endif
