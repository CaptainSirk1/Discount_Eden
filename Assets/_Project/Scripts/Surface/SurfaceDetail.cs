using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace PlanetGen.Surface
{
    /// <summary>
    /// Sub-vertex detail noise (Docs/Surface/SURFACE_COMPOSITION.md §7.1, Experimental). The definition is shared with
    /// the shader (<c>Shaders/Surface/SurfaceDetail.hlsl</c>); the two must stay identical, so a later LOD terrain can
    /// rebuild on the CPU what the view shows. Indexed by the material coordinate (a unit vector fixed to the crust),
    /// so the detail travels with the crust instead of sliding under it.
    ///
    /// Hash: pcg3d (Jarzynski and Olano 2020) on the integer lattice; integer arithmetic, so it is bit-exact across
    /// CPU and GPU. The float parts (interpolation, sums) can differ in the last bits: cosmetic only.
    /// Value noise: quintic-interpolated lattice values in [−1, 1]. Fbm: octaves of doubling frequency and halving
    /// amplitude, each with its own salt, normalised by the total amplitude (range about [−1, 1], sd ≈ 0.3).
    /// Worley: distances to the nearest and second-nearest feature point (one per lattice cell).
    /// The shader additionally fades octaves finer than the pixel (antialiasing); unfiltered here.
    /// Seed: a fixed salt. Deriving it from the world seed is Open (CLAUDE.md).
    /// </summary>
    public static class SurfaceDetail
    {
        public const uint Salt = 0x9E3779B9u;
        /// <summary>Salts of the separate fields (added to <see cref="Salt"/>).</summary>
        public const uint ReliefSalt = 0u, AlbedoSalt = 101u, CrackSalt = 202u, MagmaSalt = 303u;

        public static uint3 Pcg3d(uint3 v)
        {
            v = v * 1664525u + 1013904223u;
            v.x += v.y * v.z; v.y += v.z * v.x; v.z += v.x * v.y;
            v ^= v >> 16;
            v.x += v.y * v.z; v.y += v.z * v.x; v.z += v.x * v.y;
            return v;
        }

        static float Corner(int3 c, uint salt) => (Pcg3d((uint3)c + salt).x >> 8) * (2f / 16777216f) - 1f;

        /// <summary>Value noise in [−1, 1].</summary>
        public static float Value(float3 p, uint salt)
        {
            float3 i = math.floor(p);
            return Lattice((int3)i, p - i, salt);
        }

        /// <summary>Value noise with the lattice position in double precision: the cell index is exact up to ~2e9
        /// lattice units and the fraction is exact to float precision at any depth. Same values as
        /// <see cref="Value(float3, uint)"/> wherever float can still resolve the position.</summary>
        public static float Value(double3 p, uint salt)
        {
            double3 i = math.floor(p);
            return Lattice((int3)i, (float3)(p - i), salt);
        }

        static float Lattice(int3 c, float3 f, uint salt)
        {
            float3 u = f * f * f * (f * (f * 6f - 15f) + 10f);
            float x00 = math.lerp(Corner(c, salt), Corner(c + new int3(1, 0, 0), salt), u.x);
            float x10 = math.lerp(Corner(c + new int3(0, 1, 0), salt), Corner(c + new int3(1, 1, 0), salt), u.x);
            float x01 = math.lerp(Corner(c + new int3(0, 0, 1), salt), Corner(c + new int3(1, 0, 1), salt), u.x);
            float x11 = math.lerp(Corner(c + new int3(0, 1, 1), salt), Corner(c + new int3(1, 1, 1), salt), u.x);
            return math.lerp(math.lerp(x00, x10, u.y), math.lerp(x01, x11, u.y), u.z);
        }

        static float3 Corner3(int3 c, uint salt) => (float3)(Pcg3d((uint3)c + salt) >> 8) * (2f / 16777216f) - 1f;

        /// <summary>Three independent value noises in [−1, 1] from one lattice (the three hash outputs per corner):
        /// a third of the cost of three <see cref="Value(float3, uint)"/> calls.</summary>
        public static float3 Value3(float3 p, uint salt)
        {
            float3 i = math.floor(p), f = p - i;
            int3 c = (int3)i;
            float3 u = f * f * f * (f * (f * 6f - 15f) + 10f);
            float3 x00 = math.lerp(Corner3(c, salt), Corner3(c + new int3(1, 0, 0), salt), u.x);
            float3 x10 = math.lerp(Corner3(c + new int3(0, 1, 0), salt), Corner3(c + new int3(1, 1, 0), salt), u.x);
            float3 x01 = math.lerp(Corner3(c + new int3(0, 0, 1), salt), Corner3(c + new int3(1, 0, 1), salt), u.x);
            float3 x11 = math.lerp(Corner3(c + new int3(0, 1, 1), salt), Corner3(c + new int3(1, 1, 1), salt), u.x);
            return math.lerp(math.lerp(x00, x10, u.y), math.lerp(x01, x11, u.y), u.z);
        }

        /// <summary>Fractal sum of <paramref name="octaves"/> value-noise octaves, normalised by the total amplitude.</summary>
        public static float Fbm(float3 p, int octaves, uint salt)
        {
            float sum = 0f, amp = 1f, norm = 0f, f = 1f;
            for (int o = 0; o < octaves; o++)
            {
                sum += amp * Value(p * f, Salt + salt + (uint)o);
                norm += amp; amp *= 0.5f; f *= 2f;
            }
            return norm > 0f ? sum / norm : 0f;
        }

        /// <summary>
        /// Normaliser of the additive fbm: the total amplitude of infinitely many octaves (1 + 1/2 + 1/4 + …).
        /// Unlike <see cref="Fbm"/>, which divides by the amplitude of the octaves drawn, this never changes with the
        /// octave count, so a finer LOD only adds octaves and never rescales the coarser ones. Range within (−1, 1).
        /// </summary>
        public const float AdditiveNorm = 2f;

        /// <summary>Additive fbm (see <see cref="AdditiveNorm"/>), float lattice. Matches the shader's SD_FbmAdditive
        /// with no footprint fade. Loses precision past ~16 octaves at planetary frequencies; use the double version
        /// there.</summary>
        public static float FbmAdditive(float3 p, int octaves, uint salt)
        {
            float sum = 0f, amp = 1f, f = 1f;
            for (int o = 0; o < octaves; o++)
            {
                sum += amp * Value(p * f, Salt + salt + (uint)o);
                amp *= 0.5f; f *= 2f;
            }
            return sum / AdditiveNorm;
        }

        /// <summary>Additive fbm with the lattice position in double precision: the CPU reference at any depth
        /// (octave o has lattice frequency 2^o, exact in double).</summary>
        public static double FbmAdditive(double3 p, int octaves, uint salt)
        {
            double sum = 0.0, amp = 1.0, f = 1.0;
            for (int o = 0; o < octaves; o++)
            {
                sum += amp * Value(p * f, Salt + salt + (uint)o);
                amp *= 0.5; f *= 2.0;
            }
            return sum / AdditiveNorm;
        }

        /// <summary>Worley distances (F1, F2) in lattice units; one feature point per cell.</summary>
        public static float2 Worley(float3 p, uint salt)
        {
            float3 i = math.floor(p);
            int3 c = (int3)i;
            float f1 = 9f, f2 = 9f;
            for (int z = -1; z <= 1; z++)
            for (int y = -1; y <= 1; y++)
            for (int x = -1; x <= 1; x++)
            {
                int3 cc = c + new int3(x, y, z);
                uint3 h = Pcg3d((uint3)cc + (Salt + salt));
                float3 fp = (float3)cc + (float3)(h >> 8) * (1f / 16777216f);
                float d = math.length(fp - p);
                if (d < f1) { f2 = f1; f1 = d; } else if (d < f2) f2 = d;
            }
            return new float2(f1, f2);
        }

        /// <summary>Roughness of the crack pattern: fbm at 4× the crack cell frequency (4 octaves).</summary>
        public static float CrackRough(float3 p) => Fbm(p * 4f, 4, RoughSalt);

        /// <summary>Distance to the nearest crack in cell units: Worley F2 − F1 (0 on a cell border), frayed by the
        /// roughness. A point is in a crack of width w where this is below w.</summary>
        public static float CrackDistance(float3 p, float rough)
        {
            float2 F = Worley(p, CrackSalt);
            return F.y - F.x + RoughAmp * rough;
        }

        public const uint RoughSalt = 222u;
        public const float RoughAmp = 0.12f;

        // Relief detail: see ElevationFunction (the shared, versioned elevation function).
    }

    /// <summary>Per vertex: the detail channel the shader interpolates, (material coordinate, elevation km).
    /// Slot vCap is the dead vertex.</summary>
    [BurstCompile]
    public struct SurfaceDetailJob : IJobParallelFor
    {
        public int vCap;
        [ReadOnly] public NativeArray<byte> alive;
        [ReadOnly] public NativeArray<float3> matCoord;
        [ReadOnly] public NativeArray<float> elev;
        [WriteOnly] public NativeArray<float4> detail;   // vCap + 1

        public void Execute(int i)
        {
            if (i >= vCap || alive[i] == 0) { detail[i] = new float4(0f, 0f, 1f, 0f); return; }
            detail[i] = new float4(math.normalizesafe(matCoord[i], new float3(0f, 0f, 1f)), elev[i]);
        }
    }
}
