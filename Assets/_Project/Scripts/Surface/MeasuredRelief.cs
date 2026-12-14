using System;
using System.IO;
using System.Runtime.CompilerServices;
using PlanetGen.Tectonics;
using Unity.Mathematics;

namespace PlanetGen.Surface
{
    /// <summary>
    /// A measured planet's relief (Docs/World/EARTH_BASELINE.md, Experimental): an equirectangular height raster that
    /// replaces the generated terrain. A planet with one skips the steps that create terrain (erosion and margins, ocean
    /// depth from the ridges, feature profiles, grain detail, continental thermal offset); everything that reads the
    /// terrain (climate, hydrology, the view) runs as usual on the measured heights.
    ///
    /// The mesh vertices take the raster's mean over the area each vertex stands for (<see cref="VertexMeansKm"/>);
    /// the elevation function at a point is the raster itself, bilinear (<see cref="SampleKm"/>). The raster is the
    /// provisional fine height layer: a world stores it as relief.bin beside detail.bin (not part of the geological or
    /// terrain-descriptor contracts).
    ///
    /// Raster layout: rows from north to south, columns from 180° W eastward, cell-centred, metres (int16). Planet
    /// frame: latitude = asin(y), longitude = atan2(z, x) (east is +z at longitude 0).
    /// </summary>
    public sealed class MeasuredRelief
    {
        public const string FileName = "relief.bin";
        const uint Magic = 0x4C524544;   // "DERL"
        const int FormatVersion = 1;

        public readonly int rows, cols;
        /// <summary>Height above the reference level, metres; rows north to south, columns from 180° W eastward.</summary>
        public readonly short[] metres;
        /// <summary>Where the heights come from (credited in the world).</summary>
        public readonly string source;

        public double CellRad => math.PI / rows;

        /// <summary>Source tag of version 7's eroded grid (<see cref="Detail.GridErosion"/>); such a raster gets the
        /// sub-grid noise, a measured one (Earth) does not.</summary>
        public const string GeneratedPrefix = "grid erosion";
        public bool Generated => source.StartsWith(GeneratedPrefix, StringComparison.Ordinal);

        public MeasuredRelief(int rows, int cols, short[] metres, string source)
        {
            if (rows <= 0 || cols != 2 * rows || metres == null || metres.Length != rows * cols)
                throw new ArgumentException("a measured relief needs rows × (2 × rows) heights");
            this.rows = rows; this.cols = cols; this.metres = metres; this.source = source ?? "";
        }

        // ---- the relief belongs to a snapshot (a world's geology); it travels beside it, not inside it
        static readonly ConditionalWeakTable<GeologicalSnapshot, MeasuredRelief> Table = new();

        public static MeasuredRelief For(GeologicalSnapshot s)
            => s != null && Table.TryGetValue(s, out var r) ? r : null;

        public static void Register(GeologicalSnapshot s, MeasuredRelief r)
        {
            Table.Remove(s);
            if (r != null) Table.Add(s, r);
        }

        /// <summary>Raster height at a planet-frame direction, km, bilinear between cell centres.</summary>
        public double SampleKm(double3 direction)
        {
            double3 p = math.normalize(direction);
            double lat = math.asin(math.clamp(p.y, -1.0, 1.0)), lon = math.atan2(p.z, p.x);
            double cell = CellRad;
            double fy = (math.PI * 0.5 - lat) / cell - 0.5, fx = (lon + math.PI) / cell - 0.5;
            int y0 = (int)math.floor(fy), x0 = (int)math.floor(fx);
            double ty = fy - y0, tx = fx - x0;
            double h00 = At(y0, x0), h01 = At(y0, x0 + 1), h10 = At(y0 + 1, x0), h11 = At(y0 + 1, x0 + 1);
            return 0.001 * ((1 - ty) * ((1 - tx) * h00 + tx * h01) + ty * ((1 - tx) * h10 + tx * h11));
        }

        /// <summary>The amplitude of version 7's sub-grid noise at a direction, km (<see cref="DetailAmplitudeKm"/>),
        /// bilinear like <see cref="SampleKm"/>.</summary>
        public double SampleAmplitudeKm(double3 direction)
        {
            var amp = DetailAmplitudeKm();
            double3 p = math.normalize(direction);
            double lat = math.asin(math.clamp(p.y, -1.0, 1.0)), lon = math.atan2(p.z, p.x);
            double cell = CellRad;
            double fy = (math.PI * 0.5 - lat) / cell - 0.5, fx = (lon + math.PI) / cell - 0.5;
            int y0 = (int)math.floor(fy), x0 = (int)math.floor(fx);
            double ty = fy - y0, tx = fx - x0;
            float A(int y, int x) { y = math.clamp(y, 0, rows - 1); x = ((x % cols) + cols) % cols; return amp[y * cols + x]; }
            return (1 - ty) * ((1 - tx) * A(y0, x0) + tx * A(y0, x0 + 1)) + ty * ((1 - tx) * A(y0 + 1, x0) + tx * A(y0 + 1, x0 + 1));
        }

        float[] _amp;

        /// <summary>Version 7's sub-grid noise amplitude per raster cell, km: a floor plus a share of the raster's
        /// local relief (standard deviation over a box of ±<see cref="ElevationV7.AmplitudeRadiusCells"/> cells), so the
        /// noise is strong where the eroded terrain is rough and faint, never zero, on flats. Float, computed once;
        /// the view's texture carries the same values (agreement between CPU and GPU).</summary>
        public float[] DetailAmplitudeKm()
        {
            if (_amp != null) return _amp;
            int r = ElevationV7.AmplitudeRadiusCells, n = rows * cols;
            var s1 = new double[n]; var s2 = new double[n];
            // along rows (wrapping in longitude)
            System.Threading.Tasks.Parallel.For(0, rows, y =>
            {
                int o = y * cols;
                double a = 0, b = 0;
                for (int k = -r; k <= r; k++) { double h = 0.001 * metres[o + ((k % cols) + cols) % cols]; a += h; b += h * h; }
                for (int x = 0; x < cols; x++)
                {
                    s1[o + x] = a; s2[o + x] = b;
                    double hOut = 0.001 * metres[o + ((x - r) % cols + cols) % cols], hIn = 0.001 * metres[o + (x + r + 1) % cols];
                    a += hIn - hOut; b += hIn * hIn - hOut * hOut;
                }
            });
            var amp = new float[n];
            double norm = 1.0 / ((2 * r + 1) * (2 * r + 1));
            // along columns (clamped at the poles)
            System.Threading.Tasks.Parallel.For(0, cols, x =>
            {
                for (int y = 0; y < rows; y++)
                {
                    double a = 0, b = 0;
                    for (int k = -r; k <= r; k++) { int yy = math.clamp(y + k, 0, rows - 1) * cols + x; a += s1[yy]; b += s2[yy]; }
                    double mean = a * norm, sd = math.sqrt(math.max(b * norm - mean * mean, 0.0));
                    amp[y * cols + x] = (float)(ElevationV7.FloorKm + ElevationV7.ReliefShare * sd);
                }
            });
            return _amp = amp;
        }

        double At(int y, int x)
        {
            y = math.clamp(y, 0, rows - 1);
            x = ((x % cols) + cols) % cols;
            return metres[y * cols + x];
        }

        /// <summary>The raster's mean over a spherical cap around each vertex, km, the cap's area being the vertex's
        /// share of the sphere (4π / n): what the per-vertex base stands for.</summary>
        public float[] VertexMeansKm(float3[] positions) { Caps(positions); return _means; }

        /// <summary>The share of each vertex's cap that is open sea: raster cells below the raster's datum (0 m) and
        /// joined to the world ocean through such cells (8-connected), so a strait narrower than the mesh spacing still
        /// joins the seas on either side, while closed basins below the datum (the Caspian, the Dead Sea) are not sea.</summary>
        public float[] VertexMarineFraction(float3[] positions) { Caps(positions); return _marine; }

        /// <summary>The lowest raster cell of each vertex's cap that isn't open sea, km: the valley floor, which the
        /// drainage follows (a gorge narrower than the mesh spacing still carries its river out).</summary>
        public float[] VertexFloorKm(float3[] positions) { Caps(positions); return _floor; }

        float3[] _capsFor; float[] _means, _marine, _floor; bool[] _sea;

        void Caps(float3[] positions)
        {
            if (ReferenceEquals(positions, _capsFor)) return;   // the pipeline asks several times per pass
            _sea ??= OpenSea();
            int n = positions.Length;
            var e = new float[n]; var f = new float[n]; var lo = new float[n];
            double cell = CellRad;
            double capR = math.sqrt(4.0 / n);                       // cap of area 4π / n: π r² = 4π / n
            double cosR = math.cos(capR);
            for (int i = 0; i < n; i++)
            {
                double3 p = math.normalize((double3)positions[i]);
                double lat = math.asin(math.clamp(p.y, -1.0, 1.0));
                double lonC = math.atan2(p.z, p.x);
                int r0 = math.max(0, (int)math.floor((math.PI * 0.5 - (lat + capR)) / cell));
                int r1 = math.min(rows - 1, (int)math.floor((math.PI * 0.5 - (lat - capR)) / cell));
                double sum = 0, wsum = 0, wsea = 0; int floorM = int.MaxValue;
                for (int y = r0; y <= r1; y++)
                {
                    double cl = math.PI * 0.5 - (y + 0.5) * cell, cosL = math.cos(cl), sinL = math.sin(cl);
                    // cells of this row inside the cap: angular test on each (the row's longitude span first)
                    double span = cosL > 1e-6 ? math.min(math.PI, capR / cosL + cell) : math.PI;
                    int x0 = (int)math.floor((lonC - span + math.PI) / cell), x1 = (int)math.floor((lonC + span + math.PI) / cell);
                    if (x1 - x0 >= cols) { x0 = 0; x1 = cols - 1; }
                    for (int x = x0; x <= x1; x++)
                    {
                        double cx = -math.PI + (x + 0.5) * cell;
                        double3 q = new double3(cosL * math.cos(cx), sinL, cosL * math.sin(cx));
                        if (math.dot(p, q) < cosR) continue;
                        int xi = ((x % cols) + cols) % cols;
                        sum += cosL * metres[y * cols + xi]; wsum += cosL;     // cell area ∝ cos latitude
                        if (_sea[y * cols + xi]) wsea += cosL;
                        else floorM = math.min(floorM, metres[y * cols + xi]);
                    }
                }
                e[i] = wsum > 0 ? (float)(0.001 * sum / wsum) : (float)SampleKm(p);
                f[i] = wsum > 0 ? (float)(wsea / wsum) : 0f;
                lo[i] = floorM != int.MaxValue ? 0.001f * floorM : e[i];
            }
            _means = e; _marine = f; _floor = lo; _capsFor = positions;
        }

        /// <summary>Cells below 0 m joined (8-connected, wrapping in longitude) to the lowest cell: the world ocean.</summary>
        bool[] OpenSea()
        {
            int N = rows * cols, seed = 0;
            for (int k = 1; k < N; k++) if (metres[k] < metres[seed]) seed = k;
            var sea = new bool[N];
            var stack = new int[N]; int top = 0;
            sea[seed] = true; stack[top++] = seed;
            while (top > 0)
            {
                int c = stack[--top], y = c / cols, x = c - y * cols;
                for (int dy = -1; dy <= 1; dy++)
                {
                    int yy = y + dy;
                    if (yy < 0 || yy >= rows) continue;
                    for (int dx = -1; dx <= 1; dx++)
                    {
                        int xx = x + dx; if (xx < 0) xx += cols; else if (xx >= cols) xx -= cols;
                        int k = yy * cols + xx;
                        if (sea[k] || metres[k] >= 0) continue;
                        sea[k] = true; stack[top++] = k;
                    }
                }
            }
            return sea;
        }

        // ---- file

        public void Write(string path)
        {
            using var w = new BinaryWriter(File.Create(path));
            w.Write(Magic); w.Write(FormatVersion); w.Write(rows); w.Write(cols); w.Write(source);
            var bytes = new byte[metres.Length * 2];
            Buffer.BlockCopy(metres, 0, bytes, 0, bytes.Length);
            w.Write(bytes);
        }

        public static MeasuredRelief Read(string path)
        {
            using var r = new BinaryReader(File.OpenRead(path));
            if (r.ReadUInt32() != Magic) throw new InvalidDataException($"{path} is not a measured relief");
            int v = r.ReadInt32();
            if (v != FormatVersion) throw new InvalidDataException($"{path}: measured relief format {v}, this build reads {FormatVersion}");
            int rows = r.ReadInt32(), cols = r.ReadInt32(); string src = r.ReadString();
            var bytes = r.ReadBytes(rows * cols * 2);
            if (bytes.Length != rows * cols * 2) throw new InvalidDataException($"{path} is truncated");
            var m = new short[rows * cols];
            Buffer.BlockCopy(bytes, 0, m, 0, bytes.Length);
            return new MeasuredRelief(rows, cols, m, src);
        }
    }
}
