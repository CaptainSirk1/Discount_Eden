using System;
using System.Collections.Generic;
using PlanetGen.Tectonics.MeshSim;
using Unity.Mathematics;
using UnityEngine;

namespace PlanetGen.Tectonics
{
    /// <summary>
    /// Versions of the geological output contract (Docs/Tectonics/GEOLOGICAL_OUTPUT.md, v1 approved 2026-12-11).
    /// </summary>
    public static class GeologicalContract
    {
        /// <summary>Data format and semantics. Major: a breaking field or semantics change; minor: an added field.</summary>
        public const string ContractVersion = "1.0.0";

        /// <summary>
        /// Simulation behaviour (§5.1): bump whenever a code change alters the trajectory for a fixed seed and settings.
        /// Provenance only: saved worlds are never regenerated. The mechanical reference run is not established yet
        /// (Open); until it is, bump by hand with every change that changes state hashes.
        /// </summary>
        public const int GenerationVersion = 1;
    }

    /// <summary>One settings-log entry: the settings in effect from this step on (live tuning, §5.2).</summary>
    [Serializable]
    public struct SettingsLogEntry
    {
        public int step;
        public MeshSettings settings;
    }

    /// <summary>A convection cell at the snapshot time (§4).</summary>
    [Serializable]
    public struct ConvectionCellRecord
    {
        public Vector3 position;       // unit vector
        public float temperature;      // effective, signed: > 0 upwelling, < 0 downwelling (simulation scale)
        public float amplitude;        // 0..1 lifecycle envelope
        public string phase;           // Dormant, Forming, Active, Declining
    }

    /// <summary>Header of a geological snapshot: provenance and global values (§4). Serialised as JSON.</summary>
    [Serializable]
    public class GeologicalHeader
    {
        public string contractVersion = GeologicalContract.ContractVersion;
        public int generationVersion = GeologicalContract.GenerationVersion;

        // provenance
        public int seed;
        public MeshSettings settings;                  // in effect at the snapshot
        public List<SettingsLogEntry> settingsLog = new List<SettingsLogEntry>();
        public string stateHash;                       // MeshMetrics.StateHash, hex

        // the moment
        public float timeMyr;
        public int stepIndex;
        public float dtMyr;

        // scale and reference values
        public float physicalRadiusKm;
        public float oceanicThicknessKm, continentalThicknessKm;
        public float continentalThresholdKm;           // 0.75 × continental reference, as the metrics classify crust

        // planet state
        public float globalThermalAgeMyr;
        public float globalHeat;                       // 0..1, 1 = young hot planet
        public List<ConvectionCellRecord> convectionCells = new List<ConvectionCellRecord>();

        // material ledger, km³
        public float crustVolumeKm3, expectedVolumeKm3, residualKm3;
        public float felsicVolumeKm3, felsicResidualKm3;

        public int vertexCount, triangleCount;
    }

    /// <summary>
    /// The geological snapshot (contract v1): what tectonics hands to every later system. A compact mesh (no dead
    /// slots) plus one array per field in vertex order (§2–3). Arrays of fields added in later minor versions are null
    /// when read from an older file; consumers must tolerate that.
    /// </summary>
    public sealed class GeologicalSnapshot
    {
        public GeologicalHeader header = new GeologicalHeader();

        // mesh
        public float3[] position;     // unit vectors
        public int[] triangles;       // 3 per triangle, counter-clockwise seen from outside

        // §3.1 core physical fields
        public float[] crustThicknessKm;
        public float[] felsicFraction;        // 0..1
        public float[] crustAgeMyr;
        public float3[] velocityRadPerMyr;    // tangent

        // §3.2 structural and history fields
        public byte[] faultType;              // FaultType
        public float[] faultActivity;         // index
        public float3[] faultStrike;          // unit tangent along the boundary, sign arbitrary
        public float[] damage;                // 0..1
        public float[] orogeny, extension, arcVolcanism, shear, plumeExposure;   // indices
        public float3[] materialCoord;        // unit vectors
        public float4[] provenance;           // fractions: primary, arc magmatic, sedimentary/accreted, plume
        public float[] metamorphicGrade;      // orogeny index
        public float[] lastOrogenyMyr;        // simulation time, -1 = never

        public int VertexCount => position?.Length ?? 0;
        public int TriangleCount => triangles != null ? triangles.Length / 3 : 0;

        /// <summary>Checks array lengths and triangle indices. Null when consistent, else the first problem.</summary>
        public string Validate()
        {
            int n = VertexCount;
            if (n < 4) return "fewer than 4 vertices";
            if (triangles == null || triangles.Length % 3 != 0 || triangles.Length == 0) return "bad triangle list";
            foreach (int v in triangles) if (v < 0 || v >= n) return $"triangle index {v} out of range";
            if (header == null) return "no header";
            if (header.vertexCount != n || header.triangleCount != TriangleCount) return "header counts differ from the arrays";
            string Check(Array a, string name) => a != null && a.Length != n ? $"{name}: {a.Length} values for {n} vertices" : null;
            return Check(crustThicknessKm, nameof(crustThicknessKm)) ?? Check(felsicFraction, nameof(felsicFraction))
                ?? Check(crustAgeMyr, nameof(crustAgeMyr)) ?? Check(velocityRadPerMyr, nameof(velocityRadPerMyr))
                ?? Check(faultType, nameof(faultType)) ?? Check(faultActivity, nameof(faultActivity))
                ?? Check(faultStrike, nameof(faultStrike)) ?? Check(damage, nameof(damage))
                ?? Check(orogeny, nameof(orogeny)) ?? Check(extension, nameof(extension))
                ?? Check(arcVolcanism, nameof(arcVolcanism)) ?? Check(shear, nameof(shear))
                ?? Check(plumeExposure, nameof(plumeExposure)) ?? Check(materialCoord, nameof(materialCoord))
                ?? Check(provenance, nameof(provenance)) ?? Check(metamorphicGrade, nameof(metamorphicGrade))
                ?? Check(lastOrogenyMyr, nameof(lastOrogenyMyr))
                ?? (crustThicknessKm == null ? "crustThicknessKm missing" : null);
        }
    }
}
