using System;
using System.Collections.Generic;
using System.IO;
using PlanetGen.Surface;
using PlanetGen.Tectonics;
using PlanetGen.Tectonics.MeshSim;
using Unity.Mathematics;
using UnityEditor;
using UnityEngine;

namespace PlanetGen.World.EditorTools
{
    /// <summary>
    /// Earth baseline, step 1 (Docs/World/EARTH_BASELINE.md, Experimental): builds a saved world from measured Earth
    /// data instead of a simulation. The mesh is the simulation's starting geodesic sphere (frequency 50, 25,002
    /// vertices, ~150 km apart); the relief is NOAA ETOPO 2022 at 5 arc-minutes, kept whole as the world's measured
    /// relief (MeasuredRelief, relief.bin) and averaged per vertex for the mesh; oceanic crust and its age come from
    /// Seton et al. 2020; continental crust thickness is inverted from the measured height through the game's isostasy
    /// (TMath.ElevationKm), and compared with CRUST1.0 in the log. Plates, faults and orogeny (step 2) and a check of
    /// the climate against Earth's (step 3) come later.
    ///
    /// Inputs: Tools/EarthImport/out, written by Tools/EarthImport/prepare.py (datasets not in git).
    /// </summary>
    public static class EarthImport
    {
        public const int GeodesicFrequency = 50;
        public const float ContinentalAgeMyr = 1500f;   // placeholder until step 2 (geological provinces)

        static string OutFolder => Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Tools", "EarthImport", "out"));

        [MenuItem("Discount Eden/World/Build Earth (measured baseline)")]
        static void Menu()
        {
            var planet = UnityEngine.Object.FindAnyObjectByType<PlanetTectonicsMesh>();
            if (planet == null) { EditorUtility.DisplayDialog("Build Earth", "No planet in the scene.", "OK"); return; }
            if (!EditorUtility.DisplayDialog("Build Earth",
                    "Builds the Earth baseline world from the prepared datasets and shows it. Any simulation on the planet is " +
                    "cleared and the planet's environment settings are set to Earth's. The detail pass takes about a minute.",
                    "Build", "Cancel")) return;
            try { Build(planet, out _); }
            catch (Exception e) { Debug.LogException(e); EditorUtility.DisplayDialog("Build Earth", e.Message, "OK"); }
        }

        /// <summary>Builds, saves and shows the Earth world. Returns its folder.</summary>
        public static string Build(PlanetTectonicsMesh planet, out string log)
        {
            var sw = System.Diagnostics.Stopwatch.StartNew();
            var env = planet.GetComponent<PlanetEnvironment>();
            if (env == null) throw new InvalidOperationException("the planet has no PlanetEnvironment");
            var relief = ReadRelief();
            var (ageRows, ageCols, age) = ReadGrid("earth_age_6m.f32", 1800, 3600, 1);
            var (_, _, crust1) = ReadGrid("earth_crust_1deg.f32", 180, 360, 3);

            // ---- mesh: the simulation's starting sphere
            var verts = new List<float3>(); var tris = new List<int>();
            SphereMeshState.BuildGeodesic(GeodesicFrequency, verts, tris);
            int n = verts.Count, nt = tris.Count / 3;
            var pos = verts.ToArray();
            var meanKm = relief.VertexMeansKm(pos);

            var M = MeshSettings.D;
            float oT = 7f, cT = 35f;
            var P = new TectonicParams { oceanThick = oT, contThick = cT };
            var s = new GeologicalSnapshot
            {
                position = pos, triangles = tris.ToArray(),
                crustThicknessKm = new float[n], felsicFraction = new float[n], crustAgeMyr = new float[n],
                velocityRadPerMyr = new float3[n], faultType = new byte[n], faultActivity = new float[n],
                faultStrike = new float3[n], damage = new float[n], orogeny = new float[n], extension = new float[n],
                arcVolcanism = new float[n], shear = new float[n], plumeExposure = new float[n],
                materialCoord = new float3[n], provenance = new float4[n], metamorphicGrade = new float[n],
                lastOrogenyMyr = new float[n],
            };
            int oceanic = 0; double dSum = 0, dAbs = 0; int dN = 0;
            for (int i = 0; i < n; i++)
            {
                float3 p = pos[i];
                float lat = math.degrees(math.asin(math.clamp(p.y, -1f, 1f))), lon = math.degrees(math.atan2(p.z, p.x));
                float a = Cell(age, ageRows, ageCols, lat, lon, 0);
                bool isOcean = !float.IsNaN(a);
                float th, ag;
                if (isOcean) { th = oT; ag = math.max(a, 0f); oceanic++; }
                else
                {
                    th = InvertThickness(meanKm[i], ContinentalAgeMyr, P);
                    ag = ContinentalAgeMyr;
                    float c1 = Cell(crust1, 180, 360, lat, lon, 0);
                    if (!float.IsNaN(c1) && meanKm[i] > -0.2f) { dSum += th - c1; dAbs += math.abs(th - c1); dN++; }
                }
                s.crustThicknessKm[i] = th; s.crustAgeMyr[i] = ag;
                s.felsicFraction[i] = TMath.CrustFrac(th, P);
                s.materialCoord[i] = p;
                s.provenance[i] = new float4(1f, 0f, 0f, 0f);
                s.lastOrogenyMyr[i] = -1f;
            }
            var h = s.header;
            h.seed = 0;
            h.settings = M;
            h.timeMyr = 4500f; h.stepIndex = 0; h.dtMyr = 0f;
            h.physicalRadiusKm = 6371f;
            h.oceanicThicknessKm = oT; h.continentalThicknessKm = cT; h.continentalThresholdKm = 0.75f * cT;
            h.globalThermalAgeMyr = 4500f; h.globalHeat = 0f;
            h.vertexCount = n; h.triangleCount = nt;
            h.stateHash = Hash(s).ToString("X16");
            string err = s.Validate();
            if (err != null) throw new InvalidDataException("Earth snapshot is inconsistent: " + err);
            MeasuredRelief.Register(s, relief);

            // ---- environment: Earth's
            planet.Clear();   // no simulation and no locked terrain: the detail pass uses the current function version
            ApplyEarthEnvironment(env);
            planet.physicalRadiusKm = h.physicalRadiusKm;
            var world = new WorldData { geology = s, environmentJson = env.ExportSettingsJson(), terrainJson = env.ExportTerrainJson() };
            FinalDetailPass.Run(world, env);
            string folder = WorldStore.Create("Earth (measured baseline)", world);
            PlanetFinalizer.Load(planet, folder);

            // ---- checks
            var d = world.detail;
            float sea = d.header.climateSeaLevelKm;
            double land = 0; for (int i = 0; i < n; i++) if (meanKm[i] > sea) land++;
            log = $"[Earth] {n} vertices ({oceanic} on oceanic crust, {100.0 * oceanic / n:0.0}%); relief {relief.rows}×{relief.cols}; " +
                  $"climate sea level {sea * 1000f:0} m; land {100.0 * land / n:0.0}% of vertices (Earth ~29%); " +
                  $"continental thickness from isostasy − CRUST1.0: mean {(dN > 0 ? dSum / dN : 0):0.0} km, mean |Δ| {(dN > 0 ? dAbs / dN : 0):0.0} km " +
                  $"over {dN} land vertices; {sw.ElapsedMilliseconds} ms. Saved to {folder}.";
            Debug.Log(log);
            return folder;
        }

        /// <summary>Earth's orbit, spin and water; the present climate's mean surface temperature.</summary>
        public static void ApplyEarthEnvironment(PlanetEnvironment e)
        {
            e.surfaceGravity = 1f; e.dayLengthHours = 23.934f; e.axialTiltDeg = 23.44f; e.retrogradeSpin = false;
            e.yearLengthDays = 365.25f; e.eccentricity = 0.0167f; e.periapsisSolarLongitudeDeg = 283f;
            e.poleLatitudeDeg = 90f; e.poleLongitudeDeg = 0f; e.facingLongitudeDeg = 0f;
            e.waterInventoryEarthOceans = 1f;
            e.starFlux = 1f; e.planetAlbedo = 0.3f;
            e.overrideEquilibrium = true; e.equilibriumSurfaceTemperatureC = 14f;
            e.ImportSettingsJson(e.ExportSettingsJson());   // marks the climate history dirty and redraws
        }

        /// <summary>Continental thickness whose isostatic elevation (TMath.ElevationKm) is the measured height.</summary>
        static float InvertThickness(float elevKm, float ageMyr, in TectonicParams P)
        {
            float lo = P.oceanThick, hi = 120f;
            if (TMath.ElevationKm(lo, ageMyr, P) >= elevKm) return lo;
            if (TMath.ElevationKm(hi, ageMyr, P) <= elevKm) return hi;
            for (int k = 0; k < 40; k++)
            {
                float mid = 0.5f * (lo + hi);
                if (TMath.ElevationKm(mid, ageMyr, P) < elevKm) lo = mid; else hi = mid;
            }
            return 0.5f * (lo + hi);
        }

        static float Cell(float[] g, int rows, int cols, float latDeg, float lonDeg, int plane)
        {
            int y = math.clamp((int)math.floor((90f - latDeg) / 180f * rows), 0, rows - 1);
            int x = ((int)math.floor((lonDeg + 180f) / 360f * cols) % cols + cols) % cols;
            return g[plane * rows * cols + y * cols + x];
        }

        static MeasuredRelief ReadRelief()
        {
            const int rows = 2160, cols = 4320;
            var bytes = File.ReadAllBytes(Need("earth_relief_5m.i16"));
            if (bytes.Length != rows * cols * 2) throw new InvalidDataException("earth_relief_5m.i16 has the wrong size; rerun prepare.py");
            var m = new short[rows * cols];
            Buffer.BlockCopy(bytes, 0, m, 0, bytes.Length);
            return new MeasuredRelief(rows, cols, m, "NOAA ETOPO 2022 60 arc-second surface elevation, 5 arc-minute block means (public domain)");
        }

        static (int, int, float[]) ReadGrid(string file, int rows, int cols, int planes)
        {
            var bytes = File.ReadAllBytes(Need(file));
            if (bytes.Length != rows * cols * planes * 4) throw new InvalidDataException($"{file} has the wrong size; rerun prepare.py");
            var g = new float[rows * cols * planes];
            Buffer.BlockCopy(bytes, 0, g, 0, bytes.Length);
            return (rows, cols, g);
        }

        static string Need(string file)
        {
            string p = Path.Combine(OutFolder, file);
            if (!File.Exists(p))
                throw new FileNotFoundException($"{p} is missing. Download the datasets and run Tools/EarthImport/prepare.py first (EARTH_BASELINE.md).", p);
            return p;
        }

        /// <summary>FNV-1a over the crust arrays: a stable identity for detail.bin's geology check.</summary>
        static ulong Hash(GeologicalSnapshot s)
        {
            ulong x = 14695981039346656037UL;
            void Add(float f) { uint b = (uint)BitConverter.SingleToInt32Bits(f); for (int k = 0; k < 4; k++) { x ^= (b >> (8 * k)) & 255u; x *= 1099511628211UL; } }
            for (int i = 0; i < s.VertexCount; i++) { Add(s.crustThicknessKm[i]); Add(s.crustAgeMyr[i]); Add(s.position[i].x); }
            return x;
        }
    }
}
