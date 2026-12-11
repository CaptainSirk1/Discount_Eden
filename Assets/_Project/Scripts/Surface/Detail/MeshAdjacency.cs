using System.Collections.Generic;
using Unity.Mathematics;

namespace PlanetGen.Surface.Detail
{
    /// <summary>Vertex neighbours, edges and vertex areas of a closed triangle mesh on the unit sphere (CSR, sorted
    /// neighbour lists, so iteration order is fixed and results are deterministic).</summary>
    public sealed class MeshAdjacency
    {
        public readonly int vertexCount;
        public readonly int[] start, nb;          // neighbours of v: nb[start[v] .. start[v+1])
        public readonly int2[] edges;             // each undirected edge once, (lower, higher)
        public readonly float[] vertexArea;       // one third of the incident triangles' areas (unit sphere)

        public MeshAdjacency(float3[] pos, int[] tri)
        {
            int n = pos.Length;
            vertexCount = n;
            var sets = new List<int>[n];
            for (int i = 0; i < n; i++) sets[i] = new List<int>(7);
            vertexArea = new float[n];
            for (int t = 0; t < tri.Length / 3; t++)
            {
                int a = tri[t * 3], b = tri[t * 3 + 1], c = tri[t * 3 + 2];
                float A = 0.5f * math.length(math.cross(pos[b] - pos[a], pos[c] - pos[a])) / 3f;
                vertexArea[a] += A; vertexArea[b] += A; vertexArea[c] += A;
                for (int k = 0; k < 3; k++)
                {
                    int u = tri[t * 3 + k], v = tri[t * 3 + (k + 1) % 3];
                    if (!sets[u].Contains(v)) sets[u].Add(v);
                    if (!sets[v].Contains(u)) sets[v].Add(u);
                }
            }
            start = new int[n + 1];
            for (int i = 0; i < n; i++) { sets[i].Sort(); start[i + 1] = start[i] + sets[i].Count; }
            nb = new int[start[n]];
            var e = new List<int2>(start[n] / 2);
            for (int i = 0; i < n; i++)
            {
                sets[i].CopyTo(nb, start[i]);
                foreach (int j in sets[i]) if (j > i) e.Add(new int2(i, j));
            }
            edges = e.ToArray();
        }

        public int Degree(int v) => start[v + 1] - start[v];
    }
}
