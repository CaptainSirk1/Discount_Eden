using System;
using PlanetGen.Tectonics;
using Unity.Mathematics;

namespace PlanetGen.Surface
{
    /// <summary>
    /// The terrain-defining settings of a world, saved with it as terrain.json (Docs/World/FINAL_DETAIL_PASS.md §3).
    /// Fixed once the planet is final: unlike the environment settings, changing them would move coastlines and
    /// mountains, not just the climate.
    /// </summary>
    [Serializable]
    public struct TerrainSettings
    {
        /// <summary><see cref="ElevationFunction.Version"/> the world was made with. The version also fixes the noise
        /// salt (deriving it from the world seed is Open, CLAUDE.md).</summary>
        public int version;
        /// <summary>Amplitude of the relief detail, km (sd ≈ 0.3 × this at the view's octave count).</summary>
        public float detailReliefKm;
        /// <summary>Largest wavelength of the relief detail, km. Each further octave halves it.</summary>
        public float detailWavelengthKm;
    }

    /// <summary>
    /// The shared elevation function (Docs/World/FINAL_DETAIL_PASS.md §3, Experimental): what every LOD evaluates, from
    /// the orbital view (the Natural view shader) to ground level (later CPU terrain).
    ///
    ///   elevation(direction, octaves) = base + detail
    ///   base   = the per-vertex isostatic elevation (TMath.ElevationKm) interpolated with the barycentric weights of
    ///            the mesh triangle containing the direction. The weights are gnomonic (central projection onto the
    ///            flat triangle), which is also what the rasteriser does when it draws that flat triangle.
    ///   detail = detailReliefKm × additive fbm of the material coordinate (interpolated the same way, then
    ///            normalised) × radius / detailWavelengthKm.
    ///
    /// Later steps of the detailing pass add terms (features, erosion, fabric). Each change of the function's output
    /// for the same inputs must bump <see cref="Version"/>.
    ///
    /// LOD: more octaves only add finer detail (the fbm is normalised by a constant, SurfaceDetail.AdditiveNorm), so
    /// a coarse LOD is the fine one truncated. Precision: positions and lattice coordinates are double; the stored
    /// vertex data is float. Agreement with the shader (float lattice) is measured by Discount Eden → Surface →
    /// Elevation Agreement Test.
    /// </summary>
    public sealed class ElevationFunction
    {
        /// <summary>1: base + additive relief detail (2026-12-11).</summary>
        public const int Version = 1;

        /// <summary>Most octaves the CPU function evaluates: the lattice index stays within int range for planetary
        /// frequencies, and at 1500 km × 2^-27 the finest wavelength is ~1 cm.</summary>
        public const int MaxOctaves = 28;

        public GeologySampler Sampler { get; }
        public TerrainSettings Settings { get; }
        public double RadiusKm { get; }

        readonly float[] _vertexElevationKm;
        readonly double _frequency;   // lattice units per unit of material coordinate

        public ElevationFunction(GeologySampler sampler, TerrainSettings settings)
        {
            if (settings.version > Version)
                throw new InvalidOperationException($"terrain settings version {settings.version} is newer than this build ({Version})");
            Sampler = sampler;
            Settings = settings;
            var s = sampler.Snapshot;
            RadiusKm = s.header.physicalRadiusKm;
            _vertexElevationKm = VertexElevationsKm(s);
            _frequency = Frequency(RadiusKm, settings.detailWavelengthKm);
        }

        /// <summary>Lattice frequency of the base octave, as the shader's _DetailFreq.</summary>
        public static double Frequency(double radiusKm, double wavelengthKm) => radiusKm / math.max(wavelengthKm, 1.0);

        /// <summary>Per-vertex isostatic elevation, km: the same formula and parameters the Surface view uses.</summary>
        public static float[] VertexElevationsKm(GeologicalSnapshot s)
        {
            var P = new TectonicParams { oceanThick = s.header.oceanicThicknessKm, contThick = s.header.continentalThicknessKm };
            var e = new float[s.VertexCount];
            for (int i = 0; i < e.Length; i++) e[i] = TMath.ElevationKm(s.crustThicknessKm[i], s.crustAgeMyr[i], P);
            return e;
        }

        /// <summary>Containing triangle and its gnomonic barycentric weights, in double precision.</summary>
        public bool Locate(double3 direction, out int triangle, out double3 weights)
        {
            double3 p = math.normalize(direction);
            weights = default;
            if (!Sampler.Locate((float3)p, out triangle, out _)) return false;
            var P = Sampler.Snapshot.position; var T = Sampler.Snapshot.triangles;
            double3 a = P[T[triangle * 3]], b = P[T[triangle * 3 + 1]], c = P[T[triangle * 3 + 2]];
            double3 w = new double3(math.dot(p, math.cross(b, c)), math.dot(p, math.cross(c, a)), math.dot(p, math.cross(a, b)));
            w = math.max(w, 0.0);   // the float walk may land on a neighbour within rounding; clamp to its edge
            double sum = math.csum(w);
            weights = sum > 0.0 ? w / sum : new double3(1.0 / 3.0);
            return true;
        }

        public double BaseKm(int triangle, double3 w)
        {
            var T = Sampler.Snapshot.triangles; var e = _vertexElevationKm;
            return w.x * e[T[triangle * 3]] + w.y * e[T[triangle * 3 + 1]] + w.z * e[T[triangle * 3 + 2]];
        }

        /// <summary>Interpolated material coordinate, normalised (as the shader's normalize(i.detail.xyz)).</summary>
        public double3 MaterialCoord(int triangle, double3 w)
        {
            var T = Sampler.Snapshot.triangles; var m = Sampler.Snapshot.materialCoord;
            double3 a = math.normalizesafe((double3)m[T[triangle * 3]]);
            double3 b = math.normalizesafe((double3)m[T[triangle * 3 + 1]]);
            double3 c = math.normalizesafe((double3)m[T[triangle * 3 + 2]]);
            return math.normalizesafe(w.x * a + w.y * b + w.z * c, new double3(0, 0, 1));
        }

        /// <summary>Relief detail at a material coordinate, km.</summary>
        public double DetailKm(double3 materialCoord, int octaves)
            => Settings.detailReliefKm * SurfaceDetail.FbmAdditive(materialCoord * _frequency,
                   math.clamp(octaves, 0, MaxOctaves), SurfaceDetail.ReliefSalt);

        /// <summary>Elevation above the planet's reference level, km, with <paramref name="octaves"/> octaves of detail.
        /// NaN if the direction can't be located.</summary>
        public double ElevationKm(double3 direction, int octaves)
        {
            if (!Locate(direction, out int t, out double3 w)) return double.NaN;
            return BaseKm(t, w) + DetailKm(MaterialCoord(t, w), octaves);
        }

        /// <summary>Octaves needed for detail down to <paramref name="resolutionKm"/> (finest wavelength ≈ 2 × it).</summary>
        public int OctavesFor(double resolutionKm)
        {
            double finest = 2.0 * math.max(resolutionKm, 1e-6);
            int o = 1 + (int)math.ceil(math.log2(math.max(Settings.detailWavelengthKm / finest, 1.0)));
            return math.clamp(o, 1, MaxOctaves);
        }
    }
}
