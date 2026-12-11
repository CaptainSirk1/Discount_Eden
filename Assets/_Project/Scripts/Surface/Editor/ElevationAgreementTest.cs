using System.Diagnostics;
using System.Text;
using PlanetGen.Tectonics;
using PlanetGen.Tectonics.MeshSim;
using Unity.Mathematics;
using UnityEditor;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace PlanetGen.Surface.EditorTools
{
    /// <summary>
    /// Measures how closely the elevation function agrees across its evaluations (FINAL_DETAIL_PASS.md §3, §9 question 1):
    /// - GPU (the shader's float noise) vs CPU (double lattice), per octave count;
    /// - CPU float vs CPU double, to show where float stops resolving the lattice;
    /// - the view's octaves vs a ground-level evaluation (LOD consistency: how far the orbital coastline is from the
    ///   one on the ground);
    /// - with a final planet shown: how many points change land/water between GPU and CPU.
    /// Results go to the console ([ElevationTest]).
    /// </summary>
    public static class ElevationAgreementTest
    {
        const string ComputePath = "Assets/_Project/Shaders/Surface/ElevationAgreement.compute";

        [MenuItem("Discount Eden/Surface/Elevation Agreement Test")]
        static void Menu() => Debug.Log(Run(100000));

        public static string Run(int count)
        {
            var planet = Object.FindAnyObjectByType<PlanetTectonicsMesh>();
            var env = planet != null ? planet.GetComponent<PlanetEnvironment>() : null;
            TerrainSettings terrain = env != null ? env.Terrain
                : new TerrainSettings { version = ElevationFunction.Version, detailReliefKm = 0.6f, detailWavelengthKm = 1500f };
            double radiusKm = planet != null && planet.IsFinalized ? planet.FinalSnapshot.header.physicalRadiusKm
                : planet != null ? planet.physicalRadiusKm : 6371.0;
            float freq = (float)ElevationFunction.Frequency(radiusKm, terrain.detailWavelengthKm);
            double reliefM = terrain.detailReliefKm * 1000.0;
            int viewOctaves = env != null ? env.detailOctaves : 7;

            var sb = new StringBuilder();
            sb.AppendLine($"[ElevationTest] {count} points, radius {radiusKm:0} km, relief {terrain.detailReliefKm} km, " +
                          $"wavelength {terrain.detailWavelengthKm} km (frequency {freq:0.###}), view octaves {viewOctaves}");

            // material coordinates: from the final planet's function where there is one, else random directions
            ElevationFunction fn = null;
            var mc = new float3[count];
            var baseKm = new double[count];
            var rng = new System.Random(12345);
            if (planet != null && planet.IsFinalized)
                fn = new ElevationFunction(new GeologySampler(planet.FinalSnapshot), terrain);
            for (int i = 0; i < count; i++)
            {
                double3 d = math.normalize(new double3(Gauss(rng), Gauss(rng), Gauss(rng)));
                if (fn != null && fn.Locate(d, out int t, out double3 w))
                {
                    mc[i] = (float3)fn.MaterialCoord(t, w);
                    baseKm[i] = fn.BaseKm(t, w);
                }
                else mc[i] = (float3)d;
            }

            var cs = AssetDatabase.LoadAssetAtPath<ComputeShader>(ComputePath);
            if (cs == null) return sb.Append("compute shader not found: " + ComputePath).ToString();
            int kernel = cs.FindKernel("Eval");
            var pts = new ComputeBuffer(count, 12); var outB = new ComputeBuffer(count, 4);
            pts.SetData(mc);
            var gpu = new float[count];
            try
            {
                cs.SetBuffer(kernel, "_Points", pts); cs.SetBuffer(kernel, "_Out", outB);
                cs.SetFloat("_Freq", freq); cs.SetInt("_Count", count);

                sb.AppendLine("octaves | finest wavelength | GPU vs CPU double: max / rms (m) | CPU float vs double: max (m)");
                foreach (int oct in new[] { viewOctaves, 10, 12, 16, 20, 24 })
                {
                    cs.SetInt("_Octaves", oct);
                    cs.Dispatch(kernel, (count + 63) / 64, 1, 1);
                    outB.GetData(gpu);
                    double maxG = 0, sumG = 0, maxF = 0;
                    for (int i = 0; i < count; i++)
                    {
                        double3 p = (double3)mc[i] * freq;
                        double cpu = SurfaceDetail.FbmAdditive(p, oct, SurfaceDetail.ReliefSalt);
                        double dG = math.abs(gpu[i] - cpu) * reliefM;
                        maxG = math.max(maxG, dG); sumG += dG * dG;
                        double cpuF = SurfaceDetail.FbmAdditive(mc[i] * freq, oct, SurfaceDetail.ReliefSalt);
                        maxF = math.max(maxF, math.abs(cpuF - cpu) * reliefM);
                    }
                    double finestKm = terrain.detailWavelengthKm / math.pow(2.0, oct - 1);
                    sb.AppendLine($"{oct,7} | {Fmt(finestKm)} | {maxG:G3} / {math.sqrt(sumG / count):G3} | {maxF:G3}");
                }

                // LOD consistency: the view's octaves vs a ground-level evaluation (bound: relief × 2^-octaves)
                {
                    int ground = ElevationFunction.MaxOctaves;
                    double maxL = 0;
                    for (int i = 0; i < count; i++)
                    {
                        double3 p = (double3)mc[i] * freq;
                        double a = SurfaceDetail.FbmAdditive(p, viewOctaves, SurfaceDetail.ReliefSalt);
                        double b = SurfaceDetail.FbmAdditive(p, ground, SurfaceDetail.ReliefSalt);
                        maxL = math.max(maxL, math.abs(a - b) * reliefM);
                    }
                    sb.AppendLine($"View ({viewOctaves} octaves) vs ground ({ground} octaves): max {maxL:G3} m " +
                                  $"(bound {reliefM * math.pow(2.0, -viewOctaves):G3} m). Finer octaves only add detail.");
                }

                // land/water agreement at the view's octaves, on the final planet
                if (fn != null && env != null && !float.IsNaN(env.SeaLevelKm))
                {
                    cs.SetInt("_Octaves", viewOctaves);
                    cs.Dispatch(kernel, (count + 63) / 64, 1, 1);
                    outB.GetData(gpu);
                    double sea = env.SeaLevelKm;
                    int flips = 0, coastal = 0;
                    var sw = Stopwatch.StartNew();
                    for (int i = 0; i < count; i++)
                    {
                        double cpu = baseKm[i] + terrain.detailReliefKm * SurfaceDetail.FbmAdditive((double3)mc[i] * freq,
                                         viewOctaves, SurfaceDetail.ReliefSalt);
                        double g = baseKm[i] + terrain.detailReliefKm * gpu[i];
                        if (math.abs(cpu - sea) < 0.05) coastal++;
                        if ((cpu < sea) != (g < sea)) flips++;
                    }
                    sb.AppendLine($"Land/water at {viewOctaves} octaves, sea level {sea:0.###} km: {flips} of {count} points " +
                                  $"differ between GPU and CPU ({coastal} points within 50 m of sea level).");

                    sw.Restart();
                    double sink = 0; int n = math.min(count, 20000);
                    for (int i = 0; i < n; i++) sink += fn.ElevationKm((double3)mc[i], ElevationFunction.MaxOctaves);
                    sw.Stop();
                    sb.AppendLine($"CPU ElevationKm at {ElevationFunction.MaxOctaves} octaves: " +
                                  $"{sw.Elapsed.TotalMilliseconds * 1000.0 / n:0.0} µs per point (single thread, managed)" +
                                  (double.IsNaN(sink) ? " — some points failed to locate" : ""));
                }
                else sb.AppendLine("No final planet shown: land/water agreement and timing skipped (Proceed or Load a planet first).");
            }
            finally { pts.Release(); outB.Release(); }
            return sb.ToString();
        }

        static string Fmt(double km) => km >= 1 ? $"{km:0.#} km" : km >= 0.001 ? $"{km * 1000:0.#} m" : $"{km * 1e5:0.#} cm";

        static double Gauss(System.Random r)
        {
            double u = 1.0 - r.NextDouble(), v = r.NextDouble();
            return math.sqrt(-2.0 * math.log(u)) * math.cos(2.0 * math.PI * v);
        }
    }
}
