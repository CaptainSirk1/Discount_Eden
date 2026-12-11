using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Runtime.InteropServices;
using System.Text;

namespace PlanetGen.Tectonics
{
    /// <summary>Element type of a section in a <see cref="SectionWriter"/> file.</summary>
    public enum SectionType : byte { Utf8 = 0, Float = 1, Float3 = 2, Float4 = 3, Int = 4, Byte = 5 }

    /// <summary>
    /// The sectioned container shared by the world's binary files (geology.bin, detail.bin; layout approved
    /// 2026-12-11, Docs/Tectonics/GEOLOGICAL_OUTPUT.md §5.3). Little-endian.
    ///
    /// Layout: an 8-byte magic, int32 format version, int32 section count, then a table of contents with one entry per
    /// section (name, element type, element count, offset, stored and raw length, CRC-32 of the raw bytes), then the
    /// sections, each Deflate-compressed. Readers look sections up by name and ignore unknown ones.
    /// </summary>
    public sealed class SectionWriter
    {
        struct Section { public string name; public SectionType type; public int count; public byte[] raw; }
        readonly List<Section> _sections = new List<Section>();

        public void AddUtf8(string name, string text)
        {
            byte[] b = Encoding.UTF8.GetBytes(text);
            _sections.Add(new Section { name = name, type = SectionType.Utf8, count = b.Length, raw = b });
        }

        /// <summary>Adds an array section; null arrays are skipped (an absent field).</summary>
        public void Add<T>(string name, SectionType type, T[] data) where T : struct
        {
            if (data == null) return;
            _sections.Add(new Section { name = name, type = type, count = data.Length, raw = MemoryMarshal.AsBytes(data.AsSpan()).ToArray() });
        }

        /// <summary>Writes the file atomically (to path.tmp, then moved into place).</summary>
        public void Write(string path, byte[] magic, int formatVersion)
        {
            if (magic.Length != 8) throw new ArgumentException("magic must be 8 bytes");
            var stored = new byte[_sections.Count][];
            for (int k = 0; k < _sections.Count; k++) stored[k] = SectionFile.Deflate(_sections[k].raw);

            // the table's size depends only on the names, so offsets can be computed before writing
            long tableBytes = 0;
            foreach (var s in _sections) tableBytes += 1 + Encoding.UTF8.GetByteCount(s.name) + 1 + 4 + 8 + 8 + 8 + 4;
            long offset = magic.Length + 4 + 4 + tableBytes;

            string tmp = path + ".tmp";
            using (var fs = new FileStream(tmp, FileMode.Create, FileAccess.Write))
            using (var w = new BinaryWriter(fs, Encoding.UTF8))
            {
                w.Write(magic); w.Write(formatVersion); w.Write(_sections.Count);
                for (int k = 0; k < _sections.Count; k++)
                {
                    var s = _sections[k];
                    if (Encoding.UTF8.GetByteCount(s.name) > 127) throw new InvalidDataException("section name too long");
                    w.Write(s.name); w.Write((byte)s.type); w.Write(s.count);
                    w.Write(offset); w.Write((long)stored[k].Length); w.Write((long)s.raw.Length); w.Write(SectionFile.Crc32(s.raw));
                    offset += stored[k].Length;
                }
                foreach (var b in stored) w.Write(b);
            }
            if (File.Exists(path)) File.Delete(path);
            File.Move(tmp, path);
        }
    }

    /// <summary>Reads a file written by <see cref="SectionWriter"/>.</summary>
    public sealed class SectionReader
    {
        readonly byte[] _all;
        readonly Dictionary<string, (SectionType type, int count, long offset, long stored, long raw, uint crc)> _table =
            new Dictionary<string, (SectionType, int, long, long, long, uint)>();

        public int Version { get; }

        /// <param name="what">Name of the file kind, for error messages ("geology file").</param>
        public SectionReader(string path, byte[] magic, int maxVersion, string what)
        {
            _all = File.ReadAllBytes(path);
            using var r = new BinaryReader(new MemoryStream(_all), Encoding.UTF8);
            var m = r.ReadBytes(magic.Length);
            for (int k = 0; k < magic.Length; k++)
                if (k >= m.Length || m[k] != magic[k]) throw new InvalidDataException($"not a {what}");
            Version = r.ReadInt32();
            if (Version > maxVersion) throw new InvalidDataException($"{what} format {Version} is newer than this build ({maxVersion})");
            int n = r.ReadInt32();
            for (int k = 0; k < n; k++)
            {
                string name = r.ReadString();
                var type = (SectionType)r.ReadByte();
                int count = r.ReadInt32();
                long off = r.ReadInt64(), st = r.ReadInt64(), raw = r.ReadInt64();
                uint crc = r.ReadUInt32();
                _table[name] = (type, count, off, st, raw, crc);
            }
        }

        public bool Has(string name) => _table.ContainsKey(name);

        /// <summary>The raw bytes of a section, checked; null if absent.</summary>
        public byte[] Raw(string name, SectionType type)
        {
            if (!_table.TryGetValue(name, out var e)) return null;
            if (e.type != type) throw new InvalidDataException($"section {name} has an unexpected type");
            if (e.offset < 0 || e.offset + e.stored > _all.Length) throw new InvalidDataException($"section {name} is truncated");
            byte[] raw = SectionFile.Inflate(_all, (int)e.offset, (int)e.stored, (int)e.raw);
            if (SectionFile.Crc32(raw) != e.crc) throw new InvalidDataException($"section {name} is corrupt (checksum)");
            return raw;
        }

        public string Utf8(string name)
        {
            var b = Raw(name, SectionType.Utf8);
            return b == null ? null : Encoding.UTF8.GetString(b);
        }

        public T[] Get<T>(string name, SectionType type) where T : struct
        {
            var raw = Raw(name, type);
            return raw == null ? null : MemoryMarshal.Cast<byte, T>(raw).ToArray();
        }
    }

    public static class SectionFile
    {
        internal static byte[] Deflate(byte[] raw)
        {
            using var ms = new MemoryStream();
            using (var z = new DeflateStream(ms, CompressionLevel.Optimal, true)) z.Write(raw, 0, raw.Length);
            return ms.ToArray();
        }

        internal static byte[] Inflate(byte[] src, int offset, int length, int rawLength)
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
