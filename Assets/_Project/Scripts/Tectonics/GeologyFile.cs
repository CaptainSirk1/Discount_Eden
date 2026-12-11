using System.IO;
using System.Text;
using Unity.Mathematics;
using UnityEngine;

namespace PlanetGen.Tectonics
{
    /// <summary>
    /// Reads and writes a <see cref="GeologicalSnapshot"/> as <c>geology.bin</c> (Docs/Tectonics/GEOLOGICAL_OUTPUT.md
    /// §5.3, layout approved 2026-12-11). Little-endian.
    ///
    /// Container: <see cref="SectionWriter"/> with magic "DEGEOLOG". The "header" section is UTF-8 JSON; "mesh.position" and "mesh.triangles" hold
    /// the mesh; every other section is one per-vertex field, named after it. Readers look sections up by name and
    /// ignore unknown ones, so a field added in a later minor contract version is simply absent from older files.
    /// </summary>
    public static class GeologyFile
    {
        public const int FormatVersion = 1;
        static readonly byte[] Magic = Encoding.ASCII.GetBytes("DEGEOLOG");

        // ------------------------------------------------------------------ write
        public static void Write(string path, GeologicalSnapshot snap)
        {
            string err = snap.Validate();
            if (err != null) throw new InvalidDataException("Geological snapshot is inconsistent: " + err);

            var w = new SectionWriter();
            w.AddUtf8("header", JsonUtility.ToJson(snap.header, true));
            w.Add("mesh.position", SectionType.Float3, snap.position);
            w.Add("mesh.triangles", SectionType.Int, snap.triangles);
            w.Add(nameof(snap.crustThicknessKm), SectionType.Float, snap.crustThicknessKm);
            w.Add(nameof(snap.felsicFraction), SectionType.Float, snap.felsicFraction);
            w.Add(nameof(snap.crustAgeMyr), SectionType.Float, snap.crustAgeMyr);
            w.Add(nameof(snap.velocityRadPerMyr), SectionType.Float3, snap.velocityRadPerMyr);
            w.Add(nameof(snap.faultType), SectionType.Byte, snap.faultType);
            w.Add(nameof(snap.faultActivity), SectionType.Float, snap.faultActivity);
            w.Add(nameof(snap.faultStrike), SectionType.Float3, snap.faultStrike);
            w.Add(nameof(snap.damage), SectionType.Float, snap.damage);
            w.Add(nameof(snap.orogeny), SectionType.Float, snap.orogeny);
            w.Add(nameof(snap.extension), SectionType.Float, snap.extension);
            w.Add(nameof(snap.arcVolcanism), SectionType.Float, snap.arcVolcanism);
            w.Add(nameof(snap.shear), SectionType.Float, snap.shear);
            w.Add(nameof(snap.plumeExposure), SectionType.Float, snap.plumeExposure);
            w.Add(nameof(snap.materialCoord), SectionType.Float3, snap.materialCoord);
            w.Add(nameof(snap.provenance), SectionType.Float4, snap.provenance);
            w.Add(nameof(snap.metamorphicGrade), SectionType.Float, snap.metamorphicGrade);
            w.Add(nameof(snap.lastOrogenyMyr), SectionType.Float, snap.lastOrogenyMyr);
            w.Write(path, Magic, FormatVersion);
        }

        // ------------------------------------------------------------------ read
        public static GeologicalSnapshot Read(string path)
        {
            var r = new SectionReader(path, Magic, FormatVersion, "geology file");
            string json = r.Utf8("header");
            if (json == null) throw new InvalidDataException("geology file has no header");
            var snap = new GeologicalSnapshot
            {
                header = JsonUtility.FromJson<GeologicalHeader>(json),
                position = r.Get<float3>("mesh.position", SectionType.Float3),
                triangles = r.Get<int>("mesh.triangles", SectionType.Int),
            };
            snap.crustThicknessKm = r.Get<float>(nameof(snap.crustThicknessKm), SectionType.Float);
            snap.felsicFraction = r.Get<float>(nameof(snap.felsicFraction), SectionType.Float);
            snap.crustAgeMyr = r.Get<float>(nameof(snap.crustAgeMyr), SectionType.Float);
            snap.velocityRadPerMyr = r.Get<float3>(nameof(snap.velocityRadPerMyr), SectionType.Float3);
            snap.faultType = r.Get<byte>(nameof(snap.faultType), SectionType.Byte);
            snap.faultActivity = r.Get<float>(nameof(snap.faultActivity), SectionType.Float);
            snap.faultStrike = r.Get<float3>(nameof(snap.faultStrike), SectionType.Float3);
            snap.damage = r.Get<float>(nameof(snap.damage), SectionType.Float);
            snap.orogeny = r.Get<float>(nameof(snap.orogeny), SectionType.Float);
            snap.extension = r.Get<float>(nameof(snap.extension), SectionType.Float);
            snap.arcVolcanism = r.Get<float>(nameof(snap.arcVolcanism), SectionType.Float);
            snap.shear = r.Get<float>(nameof(snap.shear), SectionType.Float);
            snap.plumeExposure = r.Get<float>(nameof(snap.plumeExposure), SectionType.Float);
            snap.materialCoord = r.Get<float3>(nameof(snap.materialCoord), SectionType.Float3);
            snap.provenance = r.Get<float4>(nameof(snap.provenance), SectionType.Float4);
            snap.metamorphicGrade = r.Get<float>(nameof(snap.metamorphicGrade), SectionType.Float);
            snap.lastOrogenyMyr = r.Get<float>(nameof(snap.lastOrogenyMyr), SectionType.Float);

            string err = snap.Validate();
            if (err != null) throw new InvalidDataException("geology file is inconsistent: " + err);
            return snap;
        }

        /// <summary>CRC-32 (IEEE 802.3, as in zip and PNG).</summary>
        public static uint Crc32(byte[] data) => SectionFile.Crc32(data);
    }
}
