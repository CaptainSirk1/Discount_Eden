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
                fn = new ElevationFunction(new GeologySampler(planet.FinalSnapshot), terrain,
                                           terrain.version >= 2 ? env.ElevationInputs : null);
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

                if (fn != null && fn.Inputs != null) sb.Append(RunV2(cs, fn, env, count, viewOctaves, freq, terrain));
                // land/water agreement at the view's octaves, on the final planet (version 1)
                else if (fn != null && env != null && !float.IsNaN(env.SeaLevelKm))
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

        /// <summary>Version 2: the shader's height above the base (feature profiles + grain detail) on the GPU vs the CPU
        /// function, the land/water agreement, LOD consistency and the CPU cost.</summary>
        static string RunV2(ComputeShader cs, ElevationFunction fn, PlanetEnvironment env, int count, int viewOctaves,
                            float freq, TerrainSettings terrain)
        {
            var sb = new StringBuilder($"Version 2 (feature profiles, ocean province, grain detail), {count} points on the final planet:\n");
            int kernel = cs.FindKernel("EvalV2");
            var I = fn.Inputs;
            var dir = new float3[count]; var tri = new uint[count]; var g0 = new float4[count]; var g1 = new float4[count];
            var oc = new float4[count];
            var baseKm = new double[count];
            var rng = new System.Random(54321);
            for (int i = 0; i < count; i++)
            {
                double3 d = math.normalize(new double3(Gauss(rng), Gauss(rng), Gauss(rng)));
                fn.Locate(d, out int t, out double3 w);
                fn.Interpolate(t, w, out g0[i], out g1[i], out oc[i]);
                dir[i] = (float3)d; tri[i] = (uint)t; baseKm[i] = fn.BaseKm(t, w);
            }
            var bufs = new[]
            {
                new ComputeBuffer(count, 12), new ComputeBuffer(count, 4), new ComputeBuffer(count, 4),
                new ComputeBuffer(count, 16), new ComputeBuffer(count, 16),
                new ComputeBuffer(I.segA.Length, 16), new ComputeBuffer(I.segB.Length, 16),
                new ComputeBuffer(I.triStart.Length, 4), new ComputeBuffer(math.max(I.triSeg.Length, 1), 4),
                new ComputeBuffer(count, 16),
            };
            try
            {
                bufs[0].SetData(dir); bufs[2].SetData(tri); bufs[3].SetData(g0); bufs[4].SetData(g1);
                bufs[5].SetData(I.segA); bufs[6].SetData(I.segB); bufs[7].SetData(I.triStart);
                if (I.triSeg.Length > 0) bufs[8].SetData(I.triSeg);
                bufs[9].SetData(oc); cs.SetBuffer(kernel, "_Oc", bufs[9]);
                cs.SetBuffer(kernel, "_Points", bufs[0]); cs.SetBuffer(kernel, "_Out", bufs[1]); cs.SetBuffer(kernel, "_Tri", bufs[2]);
                cs.SetBuffer(kernel, "_G0", bufs[3]); cs.SetBuffer(kernel, "_G1", bufs[4]);
                cs.SetBuffer(kernel, "_EvSegA", bufs[5]); cs.SetBuffer(kernel, "_EvSegB", bufs[6]);
                cs.SetBuffer(kernel, "_EvTriStart", bufs[7]); cs.SetBuffer(kernel, "_EvTriSeg", bufs[8]);
                cs.SetFloat("_Freq", freq); cs.SetFloat("_Relief", terrain.detailReliefKm);
                cs.SetFloat("_RadiusKm", (float)fn.RadiusKm); cs.SetInt("_Count", count);
                var gpu = new float[count];
                if (terrain.version >= 3)
                {
                    // version 3: the smooth, warped base on the GPU replaces the linear base in the sums below
                    int kb = cs.FindKernel("EvalBaseV3");
                    var v3 = new[] { new ComputeBuffer(I.vertBase.Length, 16), new ComputeBuffer(I.baseGrad.Length, 16),
                                     new ComputeBuffer(I.tri.Length, 4), new ComputeBuffer(I.triNb.Length, 4) };
                    try
                    {
                        v3[0].SetData(I.vertBase); v3[1].SetData(I.baseGrad); v3[2].SetData(I.tri); v3[3].SetData(I.triNb);
                        cs.SetBuffer(kb, "_EvVertBase", v3[0]); cs.SetBuffer(kb, "_EvBaseGrad", v3[1]);
                        cs.SetBuffer(kb, "_EvTri", v3[2]); cs.SetBuffer(kb, "_EvTriNb", v3[3]);
                        cs.SetBuffer(kb, "_Points", bufs[0]); cs.SetBuffer(kb, "_Out", bufs[1]); cs.SetBuffer(kb, "_Tri", bufs[2]);
                        cs.Dispatch(kb, (count + 63) / 64, 1, 1);
                        bufs[1].GetData(gpu);
                    }
                    finally { foreach (var b in v3) b.Release(); }
                    double maxB = 0, maxLin = 0; int worst = 0;
                    for (int i = 0; i < count; i++)
                    {
                        float cpuB = ElevationV3.BaseKm(dir[i], (int)tri[i], I, (float)fn.RadiusKm, out _, out _);
                        double dB = math.abs(cpuB - gpu[i]) * 1000.0;
                        if (dB > maxB) { maxB = dB; worst = i; }
                        maxLin = math.max(maxLin, math.abs(cpuB - baseKm[i]));
                        baseKm[i] = gpu[i];
                    }
                    ElevationV3.BaseKm(dir[worst], (int)tri[worst], I, (float)fn.RadiusKm, out int tw, out float3 ww);
                    sb.AppendLine($"Version 3 smooth base: GPU vs CPU max {maxB:G3} m (point {worst}, start triangle {tri[worst]}, " +
                                  $"CPU reached {tw} at weights {ww}); differs from the linear base by up to {maxLin:0.00} km.");
                }
                double sea = env.SeaLevelKm;
                // hydrology phase B: each point's water level (the sea, a lake's level, or none in a dry basin), from the
                // triangle the view reads it in (version 3: the warped base's triangle)
                var level = new double[count]; int lakePts = 0, dryPts = 0;
                float[] codes = null;
                if (env.FinalDetail != null && env.FinalDetail.header.hasHydrology)
                {
                    var hb = new float[I.VertexCount];
                    for (int v = 0; v < hb.Length; v++) hb[v] = I.vertBase[v].w;
                    codes = Detail.Hydrology.WaterCodes(env.FinalDetail, I.tri, hb, env.FinalDetail.header.hydroSeaLevelKm);
                }
                for (int i = 0; i < count; i++)
                {
                    level[i] = sea;
                    if (codes == null) continue;
                    int t = (int)tri[i];
                    // hydrology exists from terrain version 4: always the warped base's triangle and weights
                    ElevationV3.BaseKm(dir[i], t, I, (float)fn.RadiusKm, out t, out float3 bw);
                    float ca = codes[I.tri[3 * t]], cb = codes[I.tri[3 * t + 1]], cc = codes[I.tri[3 * t + 2]];
                    level[i] = Detail.Hydrology.WaterLevelKm(ca, cb, cc, bw, (float)sea);
                    if (level[i] <= 0.5 * Detail.Hydrology.DryCode) dryPts++;
                    else if (Detail.Hydrology.IsLake(ca) || Detail.Hydrology.IsLake(cb) || Detail.Hydrology.IsLake(cc)) lakePts++;
                }
                if (codes != null)
                    sb.AppendLine($"Water level (hydrology phase B): {lakePts} points in lake triangles, {dryPts} in dry-basin triangles.");
                sb.AppendLine("octaves | GPU vs CPU: max / rms (m) | land/water differences");
                foreach (int oct in new[] { viewOctaves, 12, 16 })
                {
                    cs.SetInt("_Octaves", oct);
                    cs.Dispatch(kernel, (count + 63) / 64, 1, 1);
                    bufs[1].GetData(gpu);
                    double maxG = 0, sumG = 0; int flips = 0;
                    for (int i = 0; i < count; i++)
                    {
                        double cpu = fn.ElevationKm((double3)dir[i], oct);
                        double g = baseKm[i] + gpu[i];
                        double dG = math.abs(g - cpu) * 1000.0;
                        maxG = math.max(maxG, dG); sumG += dG * dG;
                        if (!float.IsNaN(env.SeaLevelKm) && (cpu < level[i]) != (g < level[i])) flips++;
                    }
                    sb.AppendLine($"{oct,7} | {maxG:G3} / {math.sqrt(sumG / count):G3} | {flips}");
                }
                double maxL = 0; int n = math.min(count, 20000);
                var sw = Stopwatch.StartNew();
                for (int i = 0; i < n; i++)
                {
                    double a = fn.ElevationKm((double3)dir[i], viewOctaves), b = fn.ElevationKm((double3)dir[i], ElevationFunction.MaxOctaves);
                    maxL = math.max(maxL, math.abs(a - b) * 1000.0);
                }
                sw.Stop();
                sb.AppendLine($"View ({viewOctaves} octaves) vs ground ({ElevationFunction.MaxOctaves}): max {maxL:G3} m. " +
                              $"CPU cost: {sw.Elapsed.TotalMilliseconds * 1000.0 / (2 * n):0.0} µs per evaluation (mean of both).");
            }
            finally { foreach (var b in bufs) b.Release(); }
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
