using System;
using System.Collections.Generic;
using System.IO;
using PlanetGen.Surface;
using PlanetGen.Surface.Detail;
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

        // ---- climate check against stations (EARTH_BASELINE.md §5)

        /// <summary>Reference stations: name, latitude, longitude, annual mean temperature °C, annual precipitation mm,
        /// station height m. Rounded climate normals (approximate, from standard references); good to ~1 °C and ~15%.</summary>
        public static readonly (string name, float lat, float lon, float tC, float pMm, float hM)[] Stations =
        {
            ("Manaus", -3.1f, -60.0f, 27.0f, 2300f, 90f), ("Kinshasa", -4.3f, 15.3f, 25.3f, 1400f, 300f),
            ("Singapore", 1.3f, 103.8f, 27.5f, 2400f, 15f), ("Lagos", 6.5f, 3.4f, 27.0f, 1500f, 40f),
            ("Nairobi", -1.3f, 36.8f, 18.0f, 900f, 1700f), ("Timbuktu", 16.8f, -3.0f, 29.0f, 200f, 260f),
            ("In Salah", 27.2f, 2.5f, 25.5f, 15f, 290f), ("Cairo", 30.0f, 31.2f, 22.0f, 25f, 70f),
            ("Riyadh", 24.7f, 46.7f, 26.5f, 100f, 610f), ("Karachi", 24.9f, 67.0f, 26.0f, 200f, 20f),
            ("Delhi", 28.6f, 77.2f, 25.0f, 800f, 220f), ("Kolkata", 22.6f, 88.4f, 26.8f, 1600f, 10f),
            ("Mumbai", 19.1f, 72.9f, 27.2f, 2200f, 15f), ("Beijing", 39.9f, 116.4f, 12.9f, 570f, 50f),
            ("Shanghai", 31.2f, 121.5f, 17.0f, 1200f, 5f), ("Tokyo", 35.7f, 139.7f, 16.0f, 1500f, 40f),
            ("Ulaanbaatar", 47.9f, 106.9f, -1.0f, 250f, 1350f), ("Yakutsk", 62.0f, 129.7f, -8.8f, 240f, 100f),
            ("Novosibirsk", 55.0f, 82.9f, 1.5f, 430f, 160f), ("Moscow", 55.8f, 37.6f, 5.8f, 700f, 150f),
            ("London", 51.5f, -0.1f, 11.3f, 640f, 20f), ("Madrid", 40.4f, -3.7f, 15.0f, 420f, 650f),
            ("Bergen", 60.4f, 5.3f, 8.0f, 2250f, 20f), ("Reykjavik", 64.1f, -21.9f, 4.5f, 850f, 50f),
            ("Nuuk", 64.2f, -51.7f, -1.4f, 750f, 50f), ("Churchill", 58.8f, -94.2f, -6.5f, 430f, 30f),
            ("New York", 40.7f, -74.0f, 12.9f, 1200f, 40f), ("Chicago", 41.9f, -87.6f, 10.0f, 950f, 180f),
            ("Denver", 39.7f, -105.0f, 10.4f, 400f, 1600f), ("Phoenix", 33.4f, -112.1f, 24.0f, 200f, 340f),
            ("Los Angeles", 34.1f, -118.2f, 18.6f, 380f, 90f), ("Seattle", 47.6f, -122.3f, 11.5f, 950f, 50f),
            ("Mexico City", 19.4f, -99.1f, 16.5f, 820f, 2240f), ("Lima", -12.0f, -77.0f, 19.5f, 10f, 100f),
            ("Antofagasta", -23.6f, -70.4f, 17.0f, 5f, 100f), ("Buenos Aires", -34.6f, -58.4f, 18.0f, 1200f, 25f),
            ("Cape Town", -33.9f, 18.4f, 17.0f, 520f, 40f), ("Windhoek", -22.6f, 17.1f, 20.0f, 360f, 1700f),
            ("Alice Springs", -23.7f, 133.9f, 21.0f, 280f, 550f), ("Perth", -31.9f, 115.9f, 18.5f, 730f, 20f),
            ("Sydney", -33.9f, 151.2f, 18.0f, 1200f, 40f), ("Greenland Summit", 72.6f, -38.5f, -29.0f, 250f, 3200f),
            ("Vostok", -78.5f, 106.8f, -55.0f, 20f, 3490f),
        };

        /// <summary>Reruns the formation climate of the Earth world in memory with the current code and compares it with
        /// <see cref="Stations"/>: the model's temperature is moved to the station's height (6.5 K/km). Returns a table
        /// and the scores: rms temperature error, rms log10 precipitation error (0.3 = a factor of 2).</summary>
        public static string ClimateCheck(string tablePath = null)
        {
            var planet = UnityEngine.Object.FindAnyObjectByType<PlanetTectonicsMesh>();
            var env = planet.GetComponent<PlanetEnvironment>();
            string folder = Path.Combine(WorldStore.Root, "Earth (measured baseline)");
            if (!planet.IsFinalized || planet.finalSource == null || Path.GetFullPath(planet.finalSource) != Path.GetFullPath(folder))
                PlanetFinalizer.Load(planet, folder);
            var s = planet.FinalSnapshot; var ei = env.ElevationInputs; var relief = MeasuredRelief.For(s);
            int n = s.VertexCount;
            var elev = new float[n];
            for (int i = 0; i < n; i++) elev[i] = ei.baseKm[i] + ei.vertexProfileKm[i];
            var sw = System.Diagnostics.Stopwatch.StartNew();
            var c = FormationClimate.Run(s, elev, env.FormationClimateInputsAt(s.header.timeMyr));
            long ms = sw.ElapsedMilliseconds;
            var sb = new System.Text.StringBuilder();
            sb.AppendLine("station | model T | Earth T | model P | Earth P | model warmest / coldest month");
            double se = 0, sp = 0; int k = 0;
            double seT = 0, spT = 0; int kT = 0;   // tropics and subtropics (|lat| < 35)
            foreach (var st in Stations)
            {
                float la = math.radians(st.lat), lo = math.radians(st.lon);
                var q = new float3(math.cos(la) * math.cos(lo), math.sin(la), math.cos(la) * math.sin(lo));
                int best = 0; float bd = -2f;
                for (int i = 0; i < n; i++) { float d = math.dot(s.position[i], q); if (d > bd) { bd = d; best = i; } }
                float hv = math.max(elev[best], c.seaLevelKm) - c.seaLevelKm;
                float tC = c.temperatureK[best] - 273.15f - FormationClimate.LapseKPerKm * (st.hM * 0.001f - hv);
                float pM = c.precipitationMmYr[best];
                double eT = tC - st.tC, eP = math.log10(math.max(pM, 1f)) - math.log10(math.max(st.pMm, 1f));
                se += eT * eT; sp += eP * eP; k++;
                if (math.abs(st.lat) < 35f) { seT += eP * eP; kT++; }
                float dz = tC - (c.temperatureK[best] - 273.15f);
                sb.AppendLine($"{st.name} | {tC:0.0} | {st.tC:0.0} | {pM:0} | {st.pMm:0} | " +
                              $"{c.warmestMonthK[best] - 273.15f + dz:0.0} / {c.coldestMonthK[best] - 273.15f + dz:0.0}");
            }
            string score = $"[Earth climate] rms T error {math.sqrt(se / k):0.00} K, rms log10 P error {math.sqrt(sp / k):0.000} " +
                           $"(|lat| < 35°: {math.sqrt(seT / math.max(kT, 1)):0.000}), {k} stations; climate {ms} ms";
            if (tablePath != null) File.WriteAllText(tablePath, score + "\n" + sb);
            Debug.Log(score);
            return score + "\n" + sb;
        }

        /// <summary>Earth's orbit, spin and water; the present climate's mean surface temperature.</summary>
        public static void ApplyEarthEnvironment(PlanetEnvironment e)
        {
            e.surfaceGravity = 1f; e.dayLengthHours = 23.934f; e.axialTiltDeg = 23.44f; e.retrogradeSpin = false;
            e.yearLengthDays = 365.25f; e.eccentricity = 0.0167f; e.periapsisSolarLongitudeDeg = 283f;
            e.poleLatitudeDeg = 90f; e.poleLongitudeDeg = 0f; e.facingLongitudeDeg = 0f;
            e.waterInventoryEarthOceans = 1f;
            e.starFlux = 1f; e.planetAlbedo = 0.3f;
            // the climate's target is the mean at sea level: Earth's 14 °C surface mean plus the lapse rate over its mean
            // surface height above the sea (~0.24 km including the ice sheets) ≈ 15.5 °C
            e.overrideEquilibrium = true; e.equilibriumSurfaceTemperatureC = 15.5f;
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
