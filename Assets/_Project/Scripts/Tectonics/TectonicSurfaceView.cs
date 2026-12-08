using Unity.Collections;
using Unity.Mathematics;

namespace PlanetGen.Tectonics.MeshSim
{
    /// <summary>
    /// Read-only view of the tectonic state for downstream systems (the Surface system). Obtained from
    /// <see cref="PlanetTectonicsMesh.TryGetSurfaceView"/>, valid only while no tectonic jobs are in flight (inside
    /// <see cref="PlanetTectonicsMesh.PreviewUploaded"/>). The arrays are the simulation's own buffers: read them only,
    /// with [ReadOnly] in jobs, and never keep them past the handler.
    ///
    /// Layout: per-vertex arrays have length <see cref="vCap"/>; slots with alive == 0 are unused. Triangles are
    /// <see cref="tCap"/> slots of three corners in <see cref="V"/>; slots with triAlive == 0 are unused.
    /// Units: positions are unit vectors in the planet's local frame; thickness km; volume unit-sphere km
    /// (thickness × dual area on the unit sphere); age Myr; activity fields are indices (see GEOLOGICAL_OUTPUT.md).
    /// Experimental contract (Docs/Surface/SURFACE_COMPOSITION.md §3.2).
    /// </summary>
    public struct TectonicSurfaceView
    {
        public int vCap, tCap;
        public float timeMyr;
        /// <summary>Physical planet radius (km) and the radius the preview is drawn at (scene units).</summary>
        public float physicalRadiusKm, previewRadius;
        /// <summary>Tectonic parameters at this time (reference thicknesses for TMath.ElevationKm / CrustFrac).</summary>
        public TectonicParams P;

        public NativeArray<int> V;
        public NativeArray<byte> triAlive, alive;
        public NativeArray<float3> pos;
        public NativeArray<float> thickness, volume, felsic, age;
        public NativeArray<float> orogeny, arc, extension, hotspot, faultActivity, damage;
        // passive material history
        public NativeArray<float3> matCoord;
        public NativeArray<float4> prov;
        public NativeArray<float> metaGrade;
    }
}
