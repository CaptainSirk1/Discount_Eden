using System;
using Unity.Collections;
using Unity.Mathematics;

namespace PlanetGen.Tectonics.MeshSim
{
    /// <summary>
    /// Serves a <see cref="TectonicSurfaceView"/> from a <see cref="GeologicalSnapshot"/> instead of a live simulation:
    /// the adapter that lets the Surface system recompute a saved planet on load (GEOLOGICAL_OUTPUT.md §3.3, section 7
    /// item 8). Owns its native arrays; every vertex and triangle is alive.
    ///
    /// Volume, which the view carries and the snapshot does not, is rebuilt as thickness × the vertex's dual area on
    /// the unit sphere, with the same area rule as the simulation (<see cref="MeshGeom.DualArea"/>).
    /// </summary>
    public sealed class FinalizedSurfaceView : IDisposable
    {
        public GeologicalSnapshot Snapshot { get; }
        NativeArray<int> _V; NativeArray<byte> _triAlive, _alive; NativeArray<float3> _pos, _matCoord; NativeArray<float4> _prov;
        NativeArray<float> _thickness, _volume, _felsic, _age, _orogeny, _arc, _extension, _hotspot, _faultActivity, _damage, _metaGrade;

        public FinalizedSurfaceView(GeologicalSnapshot snap)
        {
            Snapshot = snap;
            int n = snap.VertexCount, nt = snap.TriangleCount;
            var A = Allocator.Persistent;
            _V = new NativeArray<int>(snap.triangles, A);
            _triAlive = new NativeArray<byte>(nt, A); for (int t = 0; t < nt; t++) _triAlive[t] = 1;
            _alive = new NativeArray<byte>(n, A); for (int i = 0; i < n; i++) _alive[i] = 1;
            _pos = new NativeArray<float3>(snap.position, A);

            // dual area per vertex, as MeshGeom.DualArea: Voronoi share, at least a quarter of the barycentric share
            var vor = new float[n]; var bary = new float[n];
            var tri = snap.triangles; var p = snap.position;
            for (int t = 0; t < tri.Length; t += 3)
            {
                int a = tri[t], b = tri[t + 1], c = tri[t + 2];
                float ba = math.length(math.cross(p[b] - p[a], p[c] - p[a])) * (0.5f / 3f);
                vor[a] += MeshGeom.VoronoiShare(p[a], p[b], p[c]); bary[a] += ba;
                vor[b] += MeshGeom.VoronoiShare(p[b], p[c], p[a]); bary[b] += ba;
                vor[c] += MeshGeom.VoronoiShare(p[c], p[a], p[b]); bary[c] += ba;
            }
            _thickness = Copy(snap.crustThicknessKm, n);
            _volume = new NativeArray<float>(n, A); _felsic = new NativeArray<float>(n, A);
            for (int i = 0; i < n; i++)
            {
                float v = _thickness[i] * math.max(vor[i], 0.25f * bary[i]);
                _volume[i] = v;
                _felsic[i] = v * (snap.felsicFraction != null ? snap.felsicFraction[i] : 0f);
            }
            _age = Copy(snap.crustAgeMyr, n);
            _orogeny = Copy(snap.orogeny, n); _arc = Copy(snap.arcVolcanism, n); _extension = Copy(snap.extension, n);
            _hotspot = Copy(snap.plumeExposure, n); _faultActivity = Copy(snap.faultActivity, n); _damage = Copy(snap.damage, n);
            _metaGrade = Copy(snap.metamorphicGrade, n);
            _matCoord = snap.materialCoord != null ? new NativeArray<float3>(snap.materialCoord, A) : new NativeArray<float3>(snap.position, A);
            _prov = new NativeArray<float4>(n, A);
            for (int i = 0; i < n; i++) _prov[i] = snap.provenance != null ? snap.provenance[i] : new float4(1f, 0f, 0f, 0f);
        }

        static NativeArray<float> Copy(float[] src, int n)
            => src != null ? new NativeArray<float>(src, Allocator.Persistent) : new NativeArray<float>(n, Allocator.Persistent);

        public TectonicSurfaceView View(float previewRadius)
        {
            var h = Snapshot.header;
            return new TectonicSurfaceView
            {
                vCap = Snapshot.VertexCount, tCap = Snapshot.TriangleCount, timeMyr = h.timeMyr,
                physicalRadiusKm = h.physicalRadiusKm, previewRadius = previewRadius,
                // the view's elevation and crust classification need only the reference thicknesses (TMath.CrustFrac)
                P = new TectonicParams { oceanThick = h.oceanicThicknessKm, contThick = h.continentalThicknessKm },
                V = _V, triAlive = _triAlive, alive = _alive, pos = _pos,
                thickness = _thickness, volume = _volume, felsic = _felsic, age = _age,
                orogeny = _orogeny, arc = _arc, extension = _extension, hotspot = _hotspot,
                faultActivity = _faultActivity, damage = _damage,
                matCoord = _matCoord, prov = _prov, metaGrade = _metaGrade
            };
        }

        public void Dispose()
        {
            void D<T>(ref NativeArray<T> a) where T : struct { if (a.IsCreated) a.Dispose(); }
            D(ref _V); D(ref _triAlive); D(ref _alive); D(ref _pos); D(ref _matCoord); D(ref _prov);
            D(ref _thickness); D(ref _volume); D(ref _felsic); D(ref _age); D(ref _orogeny); D(ref _arc); D(ref _extension);
            D(ref _hotspot); D(ref _faultActivity); D(ref _damage); D(ref _metaGrade);
        }
    }
}
