using System;
using Unity.Mathematics;
using UnityEngine;

namespace PlanetGen.Tectonics
{
    public enum FaultType : byte
    {
        None = 0,
        Divergent = 1,   // ridge / rift
        Subduction = 2,  // trench + volcanic arc
        Collision = 3,   // crumple zone / orogen
        Transform = 4    // strike-slip
    }

    /// <summary>Lifecycle phase of a convection cell slot (Experimental, Phase 1 step 1).</summary>
    public enum ConvPhase : byte
    {
        Dormant = 0,    // amplitude 0; waits, then respawns elsewhere
        Forming = 1,    // amplitude ramps 0 -> 1
        Active = 2,     // amplitude 1
        Declining = 3   // amplitude ramps 1 -> 0
    }

    /// <summary>A sparse convection point on the unit sphere. temp > 0 = upwelling (surface flow away),
    /// temp &lt; 0 = downwelling (surface flow toward). With the lifecycle off, every cell stays Active with
    /// amplitude 1, strength 0 and generation 0 (the immortal cells of the original model).</summary>
    public struct Convection
    {
        public float3 pos;
        public float temp;      // effective temperature used by the drive job (already scaled by amplitude)
        public float baseTemp;  // slow random walk, mean-reverting toward strength
        public float feedback;  // contribution from continental insulation / subduction cooling

        // ---- lifecycle ----
        public float amplitude;   // 0..1 envelope of this lifetime
        public float strength;    // intrinsic temperature of this lifetime (signed); baseTemp relaxes toward it
        public float phaseStart;  // Myr, absolute time the current phase began
        public float phaseEnd;    // Myr, absolute time the current phase ends
        public ConvPhase phase;
        public uint generation;   // lifetimes this slot has had; seeds the slot's RNG
    }

    /// <summary>Blittable bag of every tunable the jobs need. Built by PlanetTectonics.</summary>
    public struct TectonicParams
    {
        // time / grid
        public float dt, spacing, interactR, minDist, collDist, gapDist, holeClear, sepStrength;
        public float invCell; public int gridDim; public int capacity; public uint seed;
        public float maxSpeed;

        // convection
        public float convRadius, convStrength, plumeThreshold, plumeRadius, convDrift, convMinSep;
        public float tempNoise, insulationHeat, subductionCool, feedbackRelax;

        // resistance / coupling
        public float ageResist, ageRef, velTau, couple, slabPull;

        // subduction / divergence
        public float subductThickness, subductDensity, subductRate, closeThreshold, openThreshold;
        public float riftStiffness, riftBlend, thinRate;

        // crumple / terrain-facing accumulators
        public float crumpleThick, overThick, orogenyGain, orogenyDecay, erosion, maxThickness, arcGain, arcDecay;

        // fault classification
        public float faultThreshold, faultMemory, velRef, transformDominance;

        // crust constants (km)
        public float oceanThick, contThick;

        // gravity cap: convergence stalls once crust can no longer thicken
        public float lockStart, lockMargin, lockStrength;
        // trenches: subducting points this close to the overriding plate are consumed
        public float consumeDist;

        // void filling
        public float expectNeighbors;   // neighbours within interactR on an even lattice
        public float voidFill;          // crowding below this proposes a spawn (0 = off)
        public float voidBias;          // |mean neighbour direction| above this = hole edge
        public float invSpawnCell;      // 1 / spawn-hash cell size
    }

    public static class TMath
    {
        /// <summary>0 = oceanic crust thickness, 1 = normal continental thickness.</summary>
        public static float CrustFrac(float thickness, in TectonicParams p)
        {
            return math.saturate((thickness - p.oceanThick) / math.max(1e-3f, p.contThick - p.oceanThick));
        }

        /// <summary>Rough isostatic elevation in km. Shared by the extractor and the live preview.</summary>
        public static float ElevationKm(float thickness, float age, in TectonicParams p)
        {
            float cf = CrustFrac(thickness, p);
            return -2.5f + 0.118f * (thickness - p.oceanThick)
                   - 0.25f * math.sqrt(math.min(age, 150f)) * (1f - cf);
        }

        /// <summary>g/cm3-ish. Oceanic crust densifies as it cools (age); continental is light.</summary>
        public static float Density(float thickness, float age, in TectonicParams p)
        {
            float cf = CrustFrac(thickness, p);
            float ocean = 2.9f + 0.35f * math.saturate(age / 200f);
            return math.lerp(ocean, 2.75f, cf);
        }

        /// <summary>0..1. Continental and old = stiff. Recently active faults are weakened.</summary>
        public static float Stiffness(float thickness, float age, float faultActivity, in TectonicParams p)
        {
            float cf = CrustFrac(thickness, p);
            float ageF = math.saturate(age / p.ageRef);
            float s = math.lerp(0.2f, 0.6f, cf) + 0.3f * ageF;
            return math.saturate(s * (1f - 0.5f * math.saturate(faultActivity)));
        }

        /// <summary>Resistance to convective drive: denser and older = harder to move.</summary>
        public static float Resistance(float density, float age, in TectonicParams p)
        {
            return (density / 2.9f) * (1f + p.ageResist * math.saturate(age / p.ageRef));
        }

        public static uint Hash(uint x)
        {
            x ^= x >> 16; x *= 0x7feb352du;
            x ^= x >> 15; x *= 0x846ca68bu;
            x ^= x >> 16;
            return x;
        }

        public static float Rand01(uint x)
        {
            return (Hash(x) & 0xFFFFFFu) / 16777216f;
        }

        public static uint HashCell(int3 c)
        {
            return Hash((uint)c.x * 73856093u ^ (uint)c.y * 19349663u ^ (uint)c.z * 83492791u);
        }

        /// <summary>Continuous tangent frame used by the preview quads and the Velocity view.</summary>
        public static void TangentFrame(float3 n, out float3 t, out float3 bt)
        {
            float3 up = math.abs(n.y) < 0.99f ? new float3(0f, 1f, 0f) : new float3(1f, 0f, 0f);
            t = math.normalize(math.cross(up, n));
            bt = math.cross(n, t);
        }

        public static int Cell(float3 p, in TectonicParams P)
        {
            int3 c = (int3)math.floor((p + 1f) * P.invCell);
            c = math.clamp(c, new int3(0), new int3(P.gridDim - 1));
            return c.x + P.gridDim * (c.y + P.gridDim * c.z);
        }
    }

    /// <summary>Per-point result handed to terrain generation.</summary>
    [Serializable]
    public struct PlanetPoint
    {
        public Vector3 position;      // unit sphere
        public Vector3 velocity;      // tangent, radians / Myr
        public float thickness;       // crust km
        public float density;
        public float age;             // Myr since this crust formed
        public float stiffness;
        public FaultType faultType;   // dominant (possibly fossil) fault behaviour
        public float faultActivity;   // 0..~1+, decays over faultMemory
        public Vector3 faultDir;      // unit tangent ALONG the boundary
        public float orogeny;         // decaying accumulated compression
        public float extension;       // accumulated continental stretching
        public float arc;             // decaying subduction-arc volcanism
        public float shear;           // decaying accumulated transform shear
        public float hotspot;         // accumulated plume exposure
        public float crowding;        // local point density, 1 = even lattice
        public float elevationKm;     // rough isostatic starting point, replace freely
        public float felsic;          // mesh sim: differentiated (continental-type) share of the crust, 0..1
        public float damage;          // mesh sim: fracture damage 0..1 (active or recent faulting)
        // passive material history (Docs/Surface/SURFACE_COMPOSITION.md §3.1; Experimental)
        public Vector3 materialCoord; // unit vector fixed to the crust; index procedural detail with it
        public Vector4 provenance;    // column fractions: x primary, y arc magmatic, z sedimentary/accreted, w plume (reserved, 0)
        public float metamorphicGrade;// peak orogeny index experienced (never decays)
        public float lastOrogenyMyr;  // simulation time of the last active orogeny; -1 = never (OrogenyRecord)
    }

    /// <summary>
    /// The last-orogeny record (Docs/Tectonics/GEOLOGICAL_OUTPUT.md §3.2, contract v1; Experimental). Passive: the
    /// mechanics never read it, so it doesn't change the trajectory. The state keeps an age per vertex (Myr since the
    /// column last had active mountain building), which follows the crust like any vertex attribute; export converts it
    /// to a time. It is a record of the column, not of its material: erosion, deposition and magma don't change it.
    /// </summary>
    public static class OrogenyRecord
    {
        /// <summary>Age meaning "never in active orogeny" (seeded crust, rift and ridge crust).</summary>
        public const float Never = 1e9f;

        /// <summary>Active orogeny: the recorded orogeny rate (index / Myr) at or above this. The recorded rate is the
        /// orogeny gain with overriding-plate thickening weighted by how continental the crust is, so intra-oceanic
        /// arcs don't count (MeshMaterialJob). Chosen on seed 52341, ~23k vertices: 1e-4 keeps the main belts and drops
        /// the faint compression of subduction margins. Tunable without changing the trajectory.</summary>
        public const float ActiveRate = 1e-4f;

        public static bool Has(float age) => age < 0.5f * Never;

        /// <summary>The next age after a step: 0 if active, otherwise older by dt ("never" stays never).</summary>
        public static float Advance(float age, float orogenyRate, float dt)
            => orogenyRate >= ActiveRate ? 0f : (Has(age) ? age + dt : Never);

        /// <summary>Blends two ages, w = weight of b. Two records are interpolated; with one record, the one carrying
        /// most of the weight decides (a record is never spread onto crust that is mostly without one).</summary>
        public static float Blend(float a, float b, float w)
        {
            bool ha = Has(a), hb = Has(b);
            if (ha && hb) return math.lerp(a, b, w);
            if (ha) return w < 0.5f ? a : Never;
            if (hb) return w >= 0.5f ? b : Never;
            return Never;
        }

        /// <summary>Weighted blend of four ages (weights g): the mean of the recorded ones if they carry at least
        /// half the weight, otherwise never.</summary>
        public static float Blend4(float4 ages, float4 g)
        {
            float4 has = math.select(float4.zero, new float4(1f), ages < 0.5f * Never);
            float wHas = math.csum(g * has), wAll = math.csum(g);
            if (wAll <= 0f || wHas < 0.5f * wAll) return Never;
            return math.csum(ages * g * has) / wHas;
        }

        /// <summary>Contract value: simulation time of the last active orogeny (Myr), or -1 if never.</summary>
        public static float LastOrogenyMyr(float age, float timeMyr) => Has(age) ? math.max(timeMyr - age, 0f) : -1f;
    }

    [Serializable]
    public struct FaultSample
    {
        public Vector3 position;
        public Vector3 tangent;
        public FaultType type;
        public float activity;
        public float thickness;
    }
}
