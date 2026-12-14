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

                if (fn != null && fn.Inputs?.measured != null && fn.Inputs.measured.Generated && terrain.version >= 7)
                    sb.Append(RunV7(cs, fn, env, count, viewOctaves, freq, terrain));
                else if (fn != null && fn.Inputs?.measured != null)
                    sb.AppendLine("Measured planet (Earth): the elevation is the raster itself; nothing to compare.");
                else if (fn != null && fn.Inputs != null) sb.Append(RunV2(cs, fn, env, count, viewOctaves, freq, terrain));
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

        /// <summary>Version 7: the eroded raster through the view's relief texture plus the sub-grid noise, GPU vs the
        /// CPU ElevationKm; land/water against the sea level.</summary>
        static string RunV7(ComputeShader cs, ElevationFunction fn, PlanetEnvironment env, int count, int viewOctaves,
                            float freq, TerrainSettings terrain)
        {
            var sb = new StringBuilder($"Version 7 (eroded raster + sub-grid noise), {count} points on the final planet:\n");
            var I = fn.Inputs;
            var rng = new System.Random(777);
            var dir = new float3[count]; var ridged = new float[count];
            for (int i = 0; i < count; i++)
            {
                dir[i] = (float3)math.normalize(new double3(Gauss(rng), Gauss(rng), Gauss(rng)));
                ridged[i] = ElevationV7.StyleAt(fn, I, (double3)dir[i]).x;
            }
            int k = cs.FindKernel("EvalV7");
            var tex = PlanetEnvironment.ReliefTexture(I.measured);
            var pts = new ComputeBuffer(count, 12); var rb = new ComputeBuffer(count, 4); var outB = new ComputeBuffer(count, 4);
            var gpu = new float[count];
            try
            {
                pts.SetData(dir); rb.SetData(ridged);
                cs.SetBuffer(k, "_Points", pts); cs.SetBuffer(k, "_Ridged", rb); cs.SetBuffer(k, "_Out", outB);
                cs.SetTexture(k, "_ReliefTex", tex);
                cs.SetFloat("_Freq", freq); cs.SetInt("_Count", count);
                float sea = env.FinalDetail != null && env.FinalDetail.header.hasHydrology ? env.FinalDetail.header.hydroSeaLevelKm : env.SeaLevelKm;
                sb.AppendLine("octaves | GPU vs CPU: max / rms (m) | land/water vs sea level");
                foreach (var (oct, manual) in new[] { (viewOctaves, 0), (viewOctaves, 1), (10, 0), (12, 0) })
                {
                    cs.SetInt("_Octaves", oct); cs.SetFloat("_Manual", manual);
                    if (manual == 1) sb.Append("(own bilinear, not the texture unit's:)\n");
                    cs.Dispatch(k, (count + 63) / 64, 1, 1);
                    outB.GetData(gpu);
                    double max = 0, sum = 0; int flips = 0, worst = 0;
                    for (int i = 0; i < count; i++)
                    {
                        double cpu = fn.ElevationKm((double3)dir[i], oct);
                        double d = math.abs(gpu[i] - cpu) * 1000.0;
                        if (d > max) { max = d; worst = i; }
                        sum += d * d;
                        if ((cpu < sea) != (gpu[i] < sea)) flips++;
                    }
                    sb.AppendLine($"{oct,7} | {max:G3} / {math.sqrt(sum / count):G3} | {flips} differ");
                    if (oct == viewOctaves && manual == 0)
                    {
                        double3 w = (double3)dir[worst];
                        double lat = math.degrees(math.asin(w.y)), lon = math.degrees(math.atan2(w.z, w.x));
                        sb.AppendLine($"        worst at {lat:F2}°, {lon:F2}°: CPU {fn.ElevationKm(w, oct):F4} km, GPU {gpu[worst]:F4} km, " +
                                      $"raster {I.measured.SampleKm(w):F4} km, amplitude {I.measured.SampleAmplitudeKm(w):F4} km, ridged {ridged[worst]:F2}");
                    }
                }
                sb.AppendLine("(the view's texture stores heights as half floats: ~0.5 m steps at 1 km, ~4 m at 6 km)");
            }
            finally { pts.Release(); rb.Release(); outB.Release(); Object.DestroyImmediate(tex); }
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
                    if (terrain.version >= 6) sb.Append(RunV6Extra(cs, fn, I, bufs, dir, tri, count, freq, terrain));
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
                if (terrain.version < 6) sb.AppendLine("octaves | GPU vs CPU: max / rms (m) | land/water differences");
                // version 6 is checked whole by RunV6Extra (the EvalV2 kernel has no ridged or gully terms)
                if (terrain.version < 6)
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

        /// <summary>Version 6: the whole height (smooth base, grain detail with the ridged share removed, ridged and
        /// gully terms) on the GPU (EvalV6, no footprint fade) vs the CPU ElevationKm, per octave count.</summary>
        static string RunV6Extra(ComputeShader cs, ElevationFunction fn, Detail.ElevationInputs I, ComputeBuffer[] bufs,
                                 float3[] dir, uint[] tri, int count, float freq, TerrainSettings terrain)
        {
            var sb = new StringBuilder();
            int k = cs.FindKernel("EvalV6");
            var extra = new[] { new ComputeBuffer(I.vertBase.Length, 16), new ComputeBuffer(I.baseGrad.Length, 16),
                                new ComputeBuffer(I.tri.Length, 4), new ComputeBuffer(I.triNb.Length, 4),
                                new ComputeBuffer(I.style.Length, 16),
                                new ComputeBuffer(math.max(I.chanA.Length, 1), 16), new ComputeBuffer(math.max(I.chanB.Length, 1), 16),
                                new ComputeBuffer(math.max(I.chanC.Length, 1), 16), new ComputeBuffer(math.max(I.chanW.Length, 1), 8),
                                new ComputeBuffer(I.chanStart.Length, 4), new ComputeBuffer(math.max(I.chanList.Length, 1), 4) };
            try
            {
                extra[0].SetData(I.vertBase); extra[1].SetData(I.baseGrad); extra[2].SetData(I.tri); extra[3].SetData(I.triNb);
                extra[4].SetData(I.style);
                if (I.chanA.Length > 0) { extra[5].SetData(I.chanA); extra[6].SetData(I.chanB); extra[7].SetData(I.chanC); extra[8].SetData(I.chanW); }
                extra[9].SetData(I.chanStart);
                if (I.chanList.Length > 0) extra[10].SetData(I.chanList);
                cs.SetBuffer(k, "_EvChanA", extra[5]); cs.SetBuffer(k, "_EvChanB", extra[6]); cs.SetBuffer(k, "_EvChanC", extra[7]);
                cs.SetBuffer(k, "_EvChanW", extra[8]); cs.SetBuffer(k, "_EvChanStart", extra[9]); cs.SetBuffer(k, "_EvChanList", extra[10]);
                sb.AppendLine($"Valleys: {I.chanA.Length} pieces, {I.chanList.Length / (double)math.max(I.chanStart.Length - 1, 1):0.0} per triangle on average.");
                cs.SetBuffer(k, "_EvVertBase", extra[0]); cs.SetBuffer(k, "_EvBaseGrad", extra[1]);
                cs.SetBuffer(k, "_EvTri", extra[2]); cs.SetBuffer(k, "_EvTriNb", extra[3]); cs.SetBuffer(k, "_EvStyle", extra[4]);
                cs.SetBuffer(k, "_Points", bufs[0]); cs.SetBuffer(k, "_Out", bufs[1]); cs.SetBuffer(k, "_Tri", bufs[2]);
                cs.SetBuffer(k, "_G0", bufs[3]); cs.SetBuffer(k, "_G1", bufs[4]); cs.SetBuffer(k, "_Oc", bufs[9]);
                cs.SetBuffer(k, "_EvSegA", bufs[5]); cs.SetBuffer(k, "_EvSegB", bufs[6]);
                cs.SetBuffer(k, "_EvTriStart", bufs[7]); cs.SetBuffer(k, "_EvTriSeg", bufs[8]);
                var gpu = new float[count];
                sb.AppendLine("Version 6 total height (ridged and gully terms), GPU vs CPU: octaves | max / rms (m) | land/water vs sea level");
                double sea = UnityEngine.Object.FindAnyObjectByType<PlanetEnvironment>().SeaLevelKm;
                foreach (int oct in new[] { 9, 12, 16 })
                {
                    cs.SetInt("_Octaves", oct);
                    cs.Dispatch(k, (count + 63) / 64, 1, 1);
                    bufs[1].GetData(gpu);
                    double maxG = 0, sumG = 0; int flips = 0;
                    for (int i = 0; i < count; i++)
                    {
                        double cpu = fn.ElevationKm((double3)dir[i], oct);
                        double dG = math.abs(gpu[i] - cpu) * 1000.0;
                        maxG = math.max(maxG, dG); sumG += dG * dG;
                        if ((cpu < sea) != (gpu[i] < sea)) flips++;
                    }
                    sb.AppendLine($"{oct,7} | {maxG:G3} / {math.sqrt(sumG / count):G3} | {flips}");
                }
            }
            finally { foreach (var b in extra) b.Release(); }
            return sb.ToString();
        }

        /// <summary>Version 6 base continuity: across random triangle edges, the value and the derivative across the
        /// edge evaluated from each side's own Clough–Tocher patch; and the value at the vertices.</summary>
        public static string CloughTocherCheck(int edges = 2000)
        {
            var env = Object.FindAnyObjectByType<PlanetEnvironment>();
            var I = env.ElevationInputs;
            var T = I.tri; var V = I.vertBase; var G = I.baseGrad;
            var rng = new System.Random(3);
            int ntri = T.Length / 3, n = 0;
            double maxVal = 0, maxJump = 0, sumJump = 0, sumD = 0, maxVert = 0, maxTan = 0;
            float Eval(float3 pt, int t)
            {
                float4 a = V[T[t * 3]], b = V[T[t * 3 + 1]], c = V[T[t * 3 + 2]];
                var w = new float3(math.dot(pt, math.cross(b.xyz, c.xyz)), math.dot(pt, math.cross(c.xyz, a.xyz)),
                                   math.dot(pt, math.cross(a.xyz, b.xyz)));
                w /= math.csum(w);
                return ElevationV6.CloughTocher(w, a, b, c, G[T[t * 3]].xyz, G[T[t * 3 + 1]].xyz, G[T[t * 3 + 2]].xyz, out _);
            }
            for (int v = 0; v < V.Length; v++)
                maxTan = math.max(maxTan, math.abs(math.dot(G[v].xyz, V[v].xyz)) / (math.length(G[v].xyz) + 1e-9));
            for (int k = 0; k < edges; k++)
            {
                int t = rng.Next(ntri), e = rng.Next(3);
                int ia = T[t * 3 + e], ib = T[t * 3 + (e + 1) % 3];
                int t2 = -1;
                for (int j = 0; j < 3; j++)
                {
                    int q = I.triNb[t * 3 + j]; if (q < 0) continue;
                    int c = 0; for (int m = 0; m < 3; m++) { int vv = T[q * 3 + m]; if (vv == ia || vv == ib) c++; }
                    if (c == 2) t2 = q;
                }
                if (t2 < 0) continue;
                float3 A = V[ia].xyz, B = V[ib].xyz;
                float3 M = math.normalize(math.lerp(A, B, (float)(0.15 + 0.7 * rng.NextDouble())));
                float3 nrm = math.normalize(math.cross(math.cross(A, B), M));
                const float h = 3e-4f;
                float3 Pp = math.normalize(M + h * nrm), Pm = math.normalize(M - h * nrm);
                double dA = (Eval(Pp, t) - Eval(Pm, t)) / (2 * h), dB = (Eval(Pp, t2) - Eval(Pm, t2)) / (2 * h);
                maxVal = math.max(maxVal, math.abs(Eval(M, t) - Eval(M, t2)));
                double jump = math.abs(dA - dB);
                maxJump = math.max(maxJump, jump); sumJump += jump; sumD += math.abs(dA); n++;
            }
            for (int t = 0; t < math.min(ntri, 5000); t++)
            {
                float4 a = V[T[t * 3]], b = V[T[t * 3 + 1]], c = V[T[t * 3 + 2]];
                float f = ElevationV6.CloughTocher(new float3(1, 0, 0), a, b, c, G[T[t * 3]].xyz, G[T[t * 3 + 1]].xyz, G[T[t * 3 + 2]].xyz, out _);
                maxVert = math.max(maxVert, math.abs(f - a.w));
            }
            // inside: across the split lines (vertex to centroid), one-sided derivatives (a crease shows as a jump that
            // doesn't shrink with the step)
            double maxIn = 0, sumIn = 0; int nIn = 0;
            for (int k = 0; k < edges; k++)
            {
                int t = rng.Next(ntri), e = rng.Next(3);
                float3 A = V[T[t * 3]].xyz, B = V[T[t * 3 + 1]].xyz, C = V[T[t * 3 + 2]].xyz;
                float3 cen = (A + B + C) / 3f, Pv = e == 0 ? A : e == 1 ? B : C;
                float3 M = math.normalize(math.lerp(Pv, cen, (float)(0.2 + 0.6 * rng.NextDouble())));
                float3 nrm = math.normalize(math.cross(math.cross(Pv, math.normalize(cen)), M));
                const float h = 1e-4f;
                double f0 = Eval(M, t), fp = Eval(math.normalize(M + h * nrm), t), fm = Eval(math.normalize(M - h * nrm), t);
                double fp2 = Eval(math.normalize(M + 2 * h * nrm), t), fm2 = Eval(math.normalize(M - 2 * h * nrm), t);
                // one-sided second-order derivatives from each side
                double dPlus = (-3 * f0 + 4 * fp - fp2) / (2 * h), dMinus = (3 * f0 - 4 * fm + fm2) / (2 * h);
                double j = math.abs(dPlus - dMinus); maxIn = math.max(maxIn, j); sumIn += j; nIn++;
            }
            string inside = $" Across the split lines inside triangles: jump mean {sumIn / nIn:G3}, max {maxIn:G3}.";
            return inside + $"Clough-Tocher base, {n} edges: value mismatch max {maxVal * 1000:G3} m; derivative across the edge " +
                   $"jumps mean {sumJump / n:G3}, max {maxJump:G3} km per unit (mean |derivative| {sumD / n:G3}); " +
                   $"vertex value error max {maxVert * 1000:G3} m; gradient normal component max {maxTan:G3}.";
        }

        static string Fmt(double km) => km >= 1 ? $"{km:0.#} km" : km >= 0.001 ? $"{km * 1000:0.#} m" : $"{km * 1e5:0.#} cm";

        static double Gauss(System.Random r)
        {
            double u = 1.0 - r.NextDouble(), v = r.NextDouble();
            return math.sqrt(-2.0 * math.log(u)) * math.cos(2.0 * math.PI * v);
        }
    }
}
