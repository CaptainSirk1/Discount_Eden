using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace PlanetGen.Surface
{
    /// <summary>
    /// Natural view vertices: position on the preview sphere and the sphere normal. Colours come from
    /// <see cref="CompositionColourJob"/>. Slot vCap is the dead vertex (at the origin) that unused triangle slots point at.
    /// </summary>
    [BurstCompile]
    public struct SurfaceViewVertexJob : IJobParallelFor
    {
        public int vCap;
        public float radius;
        [ReadOnly] public NativeArray<byte> alive;
        [ReadOnly] public NativeArray<float3> pos;
        [WriteOnly] public NativeArray<float3> verts, normals;

        public void Execute(int i)
        {
            if (i >= vCap || alive[i] == 0)
            {
                verts[i] = float3.zero; normals[i] = new float3(0f, 1f, 0f);
                return;
            }
            float3 n = math.normalize(pos[i]);
            verts[i] = n * radius;
            normals[i] = n;
        }
    }

    /// <summary>Triangle indices: live triangles as they are, unused slots collapsed onto the dead vertex.</summary>
    [BurstCompile]
    public struct SurfaceViewIndexJob : IJobParallelFor
    {
        public int deadVertex;
        [ReadOnly] public NativeArray<int> V;
        [ReadOnly] public NativeArray<byte> triAlive;
        [WriteOnly, NativeDisableParallelForRestriction] public NativeArray<int> tris;

        public void Execute(int t)
        {
            int b = t * 3;
            bool on = triAlive[t] == 1;
            tris[b] = on ? V[b] : deadVertex;
            tris[b + 1] = on ? V[b + 1] : deadVertex;
            tris[b + 2] = on ? V[b + 2] : deadVertex;
        }
    }
}
