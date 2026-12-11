using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Runtime.InteropServices;
using System.Text;
using Unity.Mathematics;
using UnityEngine;

namespace PlanetGen.Tectonics
{
    /// <summary>
    /// Reads and writes a <see cref="GeologicalSnapshot"/> as <c>geology.bin</c> (Docs/Tectonics/GEOLOGICAL_OUTPUT.md
    /// §5.3, layout approved 2026-12-11). Little-endian.
    ///
    /// Layout: magic "DEGEOLOG", int32 format version, int32 section count, then a table of contents with one entry per
    /// section (name, element type, element count, offset, stored and raw length, CRC-32 of the raw bytes), then the
    /// sections, each Deflate-compressed. The "header" section is UTF-8 JSON; "mesh.position" and "mesh.triangles" hold
    /// the mesh; every other section is one per-vertex field, named after it. Readers look sections up by name and
    /// ignore unknown ones, so a field added in a later minor contract version is simply absent from older files.
    /// </summary>
    public static class GeologyFile
    {
        public const int FormatVersion = 1;
        static readonly byte[] Magic = Encoding.ASCII.GetBytes("DEGEOLOG");

        enum ElementType : byte { Utf8 = 0, Float = 1, Float3 = 2, Float4 = 3, Int = 4, Byte = 5 }

        struct Section
        {
            public string name; public ElementType type; public int count;
            public byte[] raw;
        }

        // ------------------------------------------------------------------ write
        public static void Write(string path, GeologicalSnapshot snap)
        {
            string err = snap.Validate();
            if (err != null) throw new InvalidDataException("Geological snapshot is inconsistent: " + err);

            var sections = new List<Section>();
            void Add<T>(string name, ElementType type, T[] data) where T : struct
            {
                if (data == null) return;
                sections.Add(new Section { name = name, type = type, count = data.Length, raw = MemoryMarshal.AsBytes(data.AsSpan()).ToArray() });
            }
            byte[] json = Encoding.UTF8.GetBytes(JsonUtility.ToJson(snap.header, true));
            sections.Add(new Section { name = "header", type = ElementType.Utf8, count = json.Length, raw = json });
            Add("mesh.position", ElementType.Float3, snap.position);
            Add("mesh.triangles", ElementType.Int, snap.triangles);
            Add(nameof(snap.crustThicknessKm), ElementType.Float, snap.crustThicknessKm);
            Add(nameof(snap.felsicFraction), ElementType.Float, snap.felsicFraction);
            Add(nameof(snap.crustAgeMyr), ElementType.Float, snap.crustAgeMyr);
            Add(nameof(snap.velocityRadPerMyr), ElementType.Float3, snap.velocityRadPerMyr);
            Add(nameof(snap.faultType), ElementType.Byte, snap.faultType);
            Add(nameof(snap.faultActivity), ElementType.Float, snap.faultActivity);
            Add(nameof(snap.faultStrike), ElementType.Float3, snap.faultStrike);
            Add(nameof(snap.damage), ElementType.Float, snap.damage);
            Add(nameof(snap.orogeny), ElementType.Float, snap.orogeny);
            Add(nameof(snap.extension), ElementType.Float, snap.extension);
            Add(nameof(snap.arcVolcanism), ElementType.Float, snap.arcVolcanism);
            Add(nameof(snap.shear), ElementType.Float, snap.shear);
            Add(nameof(snap.plumeExposure), ElementType.Float, snap.plumeExposure);
            Add(nameof(snap.materialCoord), ElementType.Float3, snap.materialCoord);
            Add(nameof(snap.provenance), ElementType.Float4, snap.provenance);
            Add(nameof(snap.metamorphicGrade), ElementType.Float, snap.metamorphicGrade);
            Add(nameof(snap.lastOrogenyMyr), ElementType.Float, snap.lastOrogenyMyr);

            var stored = new byte[sections.Count][];
            for (int k = 0; k < sections.Count; k++) stored[k] = Deflate(sections[k].raw);

            // the table's size depends only on the names, so offsets can be computed before writing
            long tableBytes = 0;
            foreach (var s in sections) tableBytes += 1 + Encoding.UTF8.GetByteCount(s.name) + 1 + 4 + 8 + 8 + 8 + 4;
            long offset = Magic.Length + 4 + 4 + tableBytes;

            string tmp = path + ".tmp";
            using (var fs = new FileStream(tmp, FileMode.Create, FileAccess.Write))
            using (var w = new BinaryWriter(fs, Encoding.UTF8))
            {
                w.Write(Magic); w.Write(FormatVersion); w.Write(sections.Count);
                for (int k = 0; k < sections.Count; k++)
                {
                    var s = sections[k];
                    if (Encoding.UTF8.GetByteCount(s.name) > 127) throw new InvalidDataException("section name too long");
                    w.Write(s.name); w.Write((byte)s.type); w.Write(s.count);
                    w.Write(offset); w.Write((long)stored[k].Length); w.Write((long)s.raw.Length); w.Write(Crc32(s.raw));
                    offset += stored[k].Length;
                }
                foreach (var b in stored) w.Write(b);
            }
            if (File.Exists(path)) File.Delete(path);
            File.Move(tmp, path);
        }

        // ------------------------------------------------------------------ read
        public static GeologicalSnapshot Read(string path)
        {
            byte[] all = File.ReadAllBytes(path);
            var table = new Dictionary<string, (ElementType type, int count, long offset, long stored, long raw, uint crc)>();
            using (var r = new BinaryReader(new MemoryStream(all), Encoding.UTF8))
            {
                var magic = r.ReadBytes(Magic.Length);
                for (int k = 0; k < Magic.Length; k++)
                    if (k >= magic.Length || magic[k] != Magic[k]) throw new InvalidDataException("not a geology file");
                int version = r.ReadInt32();
                if (version > FormatVersion) throw new InvalidDataException($"geology file format {version} is newer than this build ({FormatVersion})");
                int n = r.ReadInt32();
                for (int k = 0; k < n; k++)
                {
                    string name = r.ReadString();
                    var type = (ElementType)r.ReadByte();
                    int count = r.ReadInt32();
                    long off = r.ReadInt64(), st = r.ReadInt64(), raw = r.ReadInt64();
                    uint crc = r.ReadUInt32();
                    table[name] = (type, count, off, st, raw, crc);
                }
            }

            byte[] Raw(string name, ElementType type)
            {
                if (!table.TryGetValue(name, out var e)) return null;
                if (e.type != type) throw new InvalidDataException($"section {name} has an unexpected type");
                if (e.offset < 0 || e.offset + e.stored > all.Length) throw new InvalidDataException($"section {name} is truncated");
                byte[] raw = Inflate(all, (int)e.offset, (int)e.stored, (int)e.raw);
                if (Crc32(raw) != e.crc) throw new InvalidDataException($"section {name} is corrupt (checksum)");
                return raw;
            }
            T[] Arr<T>(string name, ElementType type) where T : struct
            {
                var raw = Raw(name, type);
                return raw == null ? null : MemoryMarshal.Cast<byte, T>(raw).ToArray();
            }

            var json = Raw("header", ElementType.Utf8);
            if (json == null) throw new InvalidDataException("geology file has no header");
            var snap = new GeologicalSnapshot
            {
                header = JsonUtility.FromJson<GeologicalHeader>(Encoding.UTF8.GetString(json)),
                position = Arr<float3>("mesh.position", ElementType.Float3),
                triangles = Arr<int>("mesh.triangles", ElementType.Int),
            };
            snap.crustThicknessKm = Arr<float>(nameof(snap.crustThicknessKm), ElementType.Float);
            snap.felsicFraction = Arr<float>(nameof(snap.felsicFraction), ElementType.Float);
            snap.crustAgeMyr = Arr<float>(nameof(snap.crustAgeMyr), ElementType.Float);
            snap.velocityRadPerMyr = Arr<float3>(nameof(snap.velocityRadPerMyr), ElementType.Float3);
            snap.faultType = Arr<byte>(nameof(snap.faultType), ElementType.Byte);
            snap.faultActivity = Arr<float>(nameof(snap.faultActivity), ElementType.Float);
            snap.faultStrike = Arr<float3>(nameof(snap.faultStrike), ElementType.Float3);
            snap.damage = Arr<float>(nameof(snap.damage), ElementType.Float);
            snap.orogeny = Arr<float>(nameof(snap.orogeny), ElementType.Float);
            snap.extension = Arr<float>(nameof(snap.extension), ElementType.Float);
            snap.arcVolcanism = Arr<float>(nameof(snap.arcVolcanism), ElementType.Float);
            snap.shear = Arr<float>(nameof(snap.shear), ElementType.Float);
            snap.plumeExposure = Arr<float>(nameof(snap.plumeExposure), ElementType.Float);
            snap.materialCoord = Arr<float3>(nameof(snap.materialCoord), ElementType.Float3);
            snap.provenance = Arr<float4>(nameof(snap.provenance), ElementType.Float4);
            snap.metamorphicGrade = Arr<float>(nameof(snap.metamorphicGrade), ElementType.Float);
            snap.lastOrogenyMyr = Arr<float>(nameof(snap.lastOrogenyMyr), ElementType.Float);

            string err = snap.Validate();
            if (err != null) throw new InvalidDataException("geology file is inconsistent: " + err);
            return snap;
        }

        // ------------------------------------------------------------------ helpers
        static byte[] Deflate(byte[] raw)
        {
            using var ms = new MemoryStream();
            using (var z = new DeflateStream(ms, System.IO.Compression.CompressionLevel.Optimal, true)) z.Write(raw, 0, raw.Length);
            return ms.ToArray();
        }

        static byte[] Inflate(byte[] src, int offset, int length, int rawLength)
        {
            var dst = new byte[rawLength];
            using var z = new DeflateStream(new MemoryStream(src, offset, length), CompressionMode.Decompress);
            int got = 0;
            while (got < rawLength)
            {
                int k = z.Read(dst, got, rawLength - got);
                if (k <= 0) throw new InvalidDataException("section is shorter than its declared size");
                got += k;
            }
            return dst;
        }

        static uint[] _crcTable;
        /// <summary>CRC-32 (IEEE 802.3, as in zip and PNG).</summary>
        public static uint Crc32(byte[] data)
        {
            if (_crcTable == null)
            {
                var t = new uint[256];
                for (uint i = 0; i < 256; i++)
                {
                    uint c = i;
                    for (int k = 0; k < 8; k++) c = (c & 1) != 0 ? 0xEDB88320u ^ (c >> 1) : c >> 1;
                    t[i] = c;
                }
                _crcTable = t;
            }
            uint crc = 0xFFFFFFFFu;
            foreach (byte b in data) crc = _crcTable[(crc ^ b) & 0xFF] ^ (crc >> 8);
            return ~crc;
        }
    }
}
