using System;
using System.IO;
using System.Linq;
using PlanetGen.Surface;
using PlanetGen.Surface.Detail;
using PlanetGen.Tectonics;
using PlanetGen.Tectonics.MeshSim;
using UnityEngine;

namespace PlanetGen.World
{
    /// <summary>world.json: the readable manifest of a saved world (GEOLOGICAL_OUTPUT.md §5.3, approved 2026-12-11).</summary>
    [Serializable]
    public class WorldManifest
    {
        public const int CurrentVersion = 1;
        public int worldFormatVersion = CurrentVersion;
        public string name;
        public string createdUtc;                 // ISO 8601
        public int geologyFormatVersion = GeologyFile.FormatVersion;
        public string contractVersion = GeologicalContract.ContractVersion;
        public int generationVersion = GeologicalContract.GenerationVersion;
        public int seed;
        public float timeMyr;                     // the moment the planet was finalised
        public string[] files;
    }

    /// <summary>The contents of a saved world. A file a save predates is null.</summary>
    public sealed class WorldData
    {
        public GeologicalSnapshot geology;
        public string environmentJson, terrainJson;
        public TerrainDescriptors detail;
    }

    /// <summary>
    /// Saved worlds on disk: one folder per finalised planet under <see cref="Root"/>, holding world.json (manifest),
    /// geology.bin (the geological snapshot, written once and never changed), environment.json (the Surface system's
    /// physical settings), terrain.json (the Surface system's terrain settings, which fix the elevation function;
    /// FINAL_DETAIL_PASS.md §3) and detail.bin (the detailing pass's terrain descriptors, §4.2). Later systems add their
    /// own files to the folder.
    /// </summary>
    public static class WorldStore
    {
        public const string ManifestFile = "world.json", GeologyFileName = "geology.bin", EnvironmentFile = "environment.json",
                            TerrainFile = "terrain.json", DetailFileName = "detail.bin";

        public static string Root => Path.Combine(Application.persistentDataPath, "Worlds");

        /// <summary>Writes a new world folder and returns its path. The manifest is written last, so a folder without
        /// one is an incomplete save. Never overwrites: an existing name gets a numbered suffix.</summary>
        public static string Create(string name, WorldData world)
        {
            var geology = world.geology;
            string folder = UniqueFolder(SafeName(name));
            Directory.CreateDirectory(folder);
            GeologyFile.Write(Path.Combine(folder, GeologyFileName), geology);
            File.WriteAllText(Path.Combine(folder, EnvironmentFile), world.environmentJson ?? "{}");
            File.WriteAllText(Path.Combine(folder, TerrainFile), world.terrainJson ?? "{}");
            if (world.detail != null) DetailFile.Write(Path.Combine(folder, DetailFileName), world.detail);
            var files = new System.Collections.Generic.List<string> { GeologyFileName, EnvironmentFile, TerrainFile };
            if (world.detail != null) files.Add(DetailFileName);
            // a measured planet's relief (EARTH_BASELINE.md, provisional fine height layer) travels beside its geology
            var relief = MeasuredRelief.For(geology);
            if (relief != null) { relief.Write(Path.Combine(folder, MeasuredRelief.FileName)); files.Add(MeasuredRelief.FileName); }
            var m = new WorldManifest
            {
                name = name, createdUtc = DateTime.UtcNow.ToString("o"),
                seed = geology.header.seed, timeMyr = geology.header.timeMyr,
                files = files.ToArray()
            };
            File.WriteAllText(Path.Combine(folder, ManifestFile), JsonUtility.ToJson(m, true));
            return folder;
        }

        /// <summary>Reads a world folder written by <see cref="Create"/>. A file a save predates comes back null.</summary>
        public static WorldData Load(string folder, out WorldManifest manifest)
        {
            string mp = Path.Combine(folder, ManifestFile);
            if (!File.Exists(mp)) throw new FileNotFoundException("Not a saved world (no world.json), or the save is incomplete.", mp);
            manifest = JsonUtility.FromJson<WorldManifest>(File.ReadAllText(mp));
            if (manifest.worldFormatVersion > WorldManifest.CurrentVersion)
                throw new InvalidDataException($"World format {manifest.worldFormatVersion} is newer than this build.");
            var w = new WorldData { geology = GeologyFile.Read(Path.Combine(folder, GeologyFileName)) };
            string rp = Path.Combine(folder, MeasuredRelief.FileName);
            if (File.Exists(rp)) MeasuredRelief.Register(w.geology, MeasuredRelief.Read(rp));   // a measured planet
            string ep = Path.Combine(folder, EnvironmentFile);
            w.environmentJson = File.Exists(ep) ? File.ReadAllText(ep) : null;
            string tp = Path.Combine(folder, TerrainFile);
            w.terrainJson = File.Exists(tp) ? File.ReadAllText(tp) : null;
            string dp = Path.Combine(folder, DetailFileName);
            if (File.Exists(dp))
            {
                w.detail = DetailFile.Read(dp);
                if (w.detail == null)
                    Debug.Log($"[World] {folder}: {DetailFileName} predates terrain descriptor contract " +
                              $"{TerrainDescriptorHeader.CurrentContractVersion}; it is recomputed from the geology.");
                else if (w.detail.header.vertexCount != w.geology.VertexCount || w.detail.header.geologyStateHash != w.geology.header.stateHash)
                    throw new InvalidDataException($"{DetailFileName} was computed from a different geology than {GeologyFileName}.");
            }
            return w;
        }

        static string SafeName(string name)
        {
            var bad = Path.GetInvalidFileNameChars();
            string s = new string((name ?? "").Trim().Select(c => bad.Contains(c) ? '_' : c).ToArray());
            return string.IsNullOrEmpty(s) ? "Planet" : s;
        }

        static string UniqueFolder(string safe)
        {
            string f = Path.Combine(Root, safe);
            for (int k = 2; Directory.Exists(f); k++) f = Path.Combine(Root, $"{safe} ({k})");
            return f;
        }
    }

    /// <summary>
    /// "Proceed with this Planet" (TECTONICS.md step 4): ends tectonics and saves the final planet. The caller asks the
    /// user to confirm first; this is one-way.
    /// </summary>
    public static class PlanetFinalizer
    {
        /// <summary>Default world name: seed and time.</summary>
        public static string DefaultName(PlanetTectonicsMesh planet)
            => $"Planet {planet.seed} at {planet.CurrentTimeMyr:0} Myr";

        /// <summary>
        /// Builds the geological snapshot of the live state, runs the final detailing pass, saves the world, then frees
        /// the simulation and shows the planet as read back from disk (which checks that the save loads).
        /// </summary>
        /// <summary>The youngest planet that can be finalised, Myr. Earlier the surface is still primordial (magma ocean,
        /// first crust, steam), which the detail pass and the planned LOD system are not designed for (initial release).</summary>
        public const float MinimumAgeMyr = 500f;

        public static bool Proceed(PlanetTectonicsMesh planet, string name, out string folder, out string error)
        {
            folder = null; error = null;
            if (planet.CurrentTimeMyr < MinimumAgeMyr)
            {
                error = $"The planet is {planet.CurrentTimeMyr:0} Myr old; it can be finalised from {MinimumAgeMyr:0} Myr.";
                return false;
            }
            if (!planet.TryBuildGeologicalSnapshot(out var snap, out error)) return false;
            var env = planet.GetComponent<PlanetEnvironment>();
            try
            {
                var world = new WorldData
                {
                    geology = snap,
                    environmentJson = env != null ? env.ExportSettingsJson() : null,
                    terrainJson = env != null ? env.ExportTerrainJson() : null,
                };
                FinalDetailPass.Run(world, env);
                folder = WorldStore.Create(name, world);
                var readBack = WorldStore.Load(folder, out _);
                planet.ShowFinalized(readBack.geology, folder);
                ApplyWorld(env, readBack, folder);
            }
            catch (Exception e)
            {
                error = $"Saving the planet failed: {e.Message}";
                Debug.LogException(e);
                return false;
            }
            Debug.Log($"[World] Final planet saved: {folder} ({snap.VertexCount} vertices, {snap.header.timeMyr:0} Myr)", planet);
            return true;
        }

        /// <summary>Shows a saved world on the planet (ending any simulation) and applies its environment settings.</summary>
        public static void Load(PlanetTectonicsMesh planet, string folder)
        {
            var world = WorldStore.Load(folder, out _);
            var env = planet.GetComponent<PlanetEnvironment>();
            if (env != null && !string.IsNullOrEmpty(world.environmentJson)) env.ImportSettingsJson(world.environmentJson);
            planet.physicalRadiusKm = world.geology.header.physicalRadiusKm;
            planet.ShowFinalized(world.geology, folder);
            ApplyWorld(env, world, folder);
        }

        /// <summary>Hands the shown final planet's terrain settings and descriptors to the Surface system. A save from
        /// before detail.bin gets its descriptors computed now (deterministic from the geology), with a note.</summary>
        static void ApplyWorld(PlanetEnvironment env, WorldData world, string folder)
        {
            ApplyTerrain(env, world.terrainJson, folder);
            if (env == null) return;
            var detail = world.detail;
            if (detail == null)
            {
                detail = FinalDetailPass.Compute(world.geology, env);
                Debug.Log($"[World] {folder} has no current {WorldStore.DetailFileName} (saved before it existed, or " +
                          "with an older contract); detail results computed from its geology and environment. They are not written back.");
            }
            env.SetFinalDetail(detail);
        }

        /// <summary>Fixes the shown final planet's terrain settings. A save from before terrain.json (2026-12-11) takes
        /// the current Terrain detail fields, with a warning: its coastlines may differ from when it was saved.</summary>
        static void ApplyTerrain(PlanetEnvironment env, string terrainJson, string folder)
        {
            if (env == null) return;
            TerrainSettings t;
            if (string.IsNullOrEmpty(terrainJson))
            {
                t = new TerrainSettings
                {
                    version = 1, detailReliefKm = env.detailReliefKm, detailWavelengthKm = env.detailWavelengthKm
                };
                Debug.LogWarning($"[World] {folder} has no {WorldStore.TerrainFile} (saved before it existed); using the " +
                                 $"current terrain detail settings (relief {t.detailReliefKm} km, wavelength {t.detailWavelengthKm} km).");
            }
            else t = JsonUtility.FromJson<TerrainSettings>(terrainJson);
            env.LockTerrain(t);
        }
    }

    /// <summary>
    /// The final detailing pass (Docs/World/FINAL_DETAIL_PASS.md, Experimental). Runs once, on the snapshot, before it
    /// is saved: terrain descriptors, plates and features (step 2), then the formation climate (step 3), which reads
    /// the environment at the chosen moment.
    /// </summary>
    public static class FinalDetailPass
    {
        /// <summary>Fills the world's detail results from its geology and environment.</summary>
        public static void Run(WorldData world, PlanetEnvironment env)
        {
            world.detail = Compute(world.geology, env);
        }

        public static TerrainDescriptors Compute(GeologicalSnapshot geology, PlanetEnvironment env)
        {
            var d = TerrainDescriptorPass.Run(geology);   // step 2: terrain descriptors, plates, features
            if (env == null) return d;
            var inp = env.FormationClimateInputsAt(geology.header.timeMyr);
            int version = env.Terrain.version;
            bool measured = MeasuredRelief.For(geology) != null;   // a measured planet's terrain is already eroded
            if (version >= 4 && !measured) AddMargins(d, geology, inp, env.Terrain);   // erosion and margins, before the climate
            AddFormationClimate(d, geology, inp, version);
            if (version >= 4) AddHydrology(d, geology, env.Terrain);   // drainage and lakes, from the formation climate
            if (version >= 7 && !measured)
            {
                // version 7 (§4.6.2): erode the version 6 base on a fine grid, driven by that climate; the result becomes
                // the world's height raster, and the climate and hydrology are rerun on it (the measured-planet path)
                AddGridErosion(d, geology, env.Terrain);
                AddFormationClimate(d, geology, inp, version);
                AddHydrology(d, geology, env.Terrain);
            }
            return d;
        }

        /// <summary>Erosion and margins (FINAL_DETAIL_PASS.md §4.3, version 4): changes the base elevation the climate
        /// then sees.</summary>
        public static void AddMargins(TerrainDescriptors d, GeologicalSnapshot geology, FormationClimateInputs inp, TerrainSettings terrain)
        {
            int terrainVersion = terrain.version;
            var before = ElevationInputs.Build(geology, d, terrainVersion);   // no margins yet: the uneroded surface
            float[] runoff = null;
            if (terrainVersion >= 5)
            {
                // version 5: closed basins receive sediment in proportion to the water reaching them, so erosion needs a
                // climate first: the formation climate of the uneroded surface (the final one is rerun after erosion)
                var sw = System.Diagnostics.Stopwatch.StartNew();
                var e0 = new float[before.VertexCount];
                for (int i = 0; i < e0.Length; i++) e0[i] = before.baseKm[i] + before.vertexProfileKm[i];
                runoff = Hydrology.RunoffMm(FormationClimate.Run(geology, e0, inp, oceanCirculation: false), terrainVersion);
                Debug.Log($"[World] Climate of the uneroded surface (for sediment delivery): {sw.ElapsedMilliseconds} ms.");
            }
            var st = MarginErosion.Run(geology, d, before, inp.liquidWaterKm3, terrain, runoff);
            Debug.Log($"[World] Erosion and margins: sea level {st.initialSeaLevelKm:0.00} → {st.seaLevelKm:0.00} km; eroded " +
                      $"{st.erodedKm3:0.###e0} km³ of crust, deposited {st.depositedKm3:0.###e0}, subducted {st.subductedKm3:0.###e0}, " +
                      $"unplaced {st.lostKm3:0.###e0} km³ of sediment; in closed basins {st.basinKm3:0.###e0} km³ ({st.basinsFed} fed, {st.basinsFilled} filled), kept by aridity {st.retainedKm3:0.###e0} km³ of crust; stretched {st.stretchedKm3:0.###e0} km³; {st.mouths} river mouths; " +
                      $"{st.evaluations} evaluations, {st.ms} ms.");
        }

        /// <summary>Grid erosion (FINAL_DETAIL_PASS.md §4.6.2, version 7): registers the eroded height raster with the
        /// geology, which saves it as relief.bin beside detail.bin.</summary>
        public static void AddGridErosion(TerrainDescriptors d, GeologicalSnapshot geology, TerrainSettings terrain)
        {
            var ei = ElevationInputs.Build(geology, d, terrain.version);
            var fn = new ElevationFunction(new GeologySampler(geology), terrain, ei);
            float sea = d.header.hasHydrology ? d.header.hydroSeaLevelKm : d.header.climateSeaLevelKm;
            var r = GridErosion.Run(fn, ei, d, sea, (uint)geology.header.seed);
            MeasuredRelief.Register(geology, r.relief);
            Debug.Log($"[World] Grid erosion: {r.N}² × 6 cells; build {r.buildSeconds:0.0} s, erosion {r.erodeSeconds:0.0} s, " +
                      $"raster {r.rasterSeconds:0.0} s.");
        }

        /// <summary>Hydrology (FINAL_DETAIL_PASS.md §6.3 phase A): drainage graph, depressions and formation lakes.</summary>
        public static void AddHydrology(TerrainDescriptors d, GeologicalSnapshot geology, TerrainSettings terrain)
        {
            var ei = ElevationInputs.Build(geology, d, terrain.version);
            var st = Hydrology.Run(geology, d, ei, terrain);
            Debug.Log($"[World] Hydrology: {st.sinks} sinks; {st.depressions} depressions ({st.terminal} terminal lakes, {st.open} open " +
                      $"lakes, {st.dry} dry, {st.breached} breached, {st.submerged} submerged; {st.nested} with several pits); " +
                      $"lakes {st.lakeAreaKm2:0.###e0} km²; closed basins {100f * st.closedLandKm2 / Mathf.Max(st.landAreaKm2, 1f):0.0}% of land; " +
                      $"largest basin {100f * st.largestBasinShare:0.0}% of land, five largest {100f * st.fiveLargestShare:0.0}%; " +
                      $"{st.trunkMouths} trunk mouths; max discharge {st.maxDischargeM3s:0} m³/s; runoff {st.runoffKm3Yr:0} km³/yr → ocean " +
                      $"{st.oceanInflowKm3Yr:0}, lakes {st.lakeLossKm3Yr:0}, residual {st.residualKm3Yr:0.###e0}; {st.ms} ms.");
        }

        /// <summary>Step 3: the formation climate on the final elevation (base + feature profiles at the vertices).</summary>
        public static void AddFormationClimate(TerrainDescriptors d, GeologicalSnapshot geology, FormationClimateInputs inp,
                                               int terrainVersion)
        {
            var sw = System.Diagnostics.Stopwatch.StartNew();
            var ei = ElevationInputs.Build(geology, d, terrainVersion);
            var elev = new float[ei.VertexCount];
            for (int i = 0; i < elev.Length; i++) elev[i] = ei.baseKm[i] + ei.vertexProfileKm[i];
            var c = FormationClimate.Run(geology, elev, inp);
            d.climateTemperatureK = c.temperatureK; d.climatePrecipitationMmYr = c.precipitationMmYr;
            d.climateWarmestMonthK = c.warmestMonthK; d.climateColdestMonthK = c.coldestMonthK;
            d.climatePrecipitationSeasonMmYr = c.precipitationSeasonMmYr;
            d.climateWindMs = c.windMs; d.climateIceFraction = c.iceFraction;
            d.header.hasClimate = true; d.header.hasIce = c.iceFraction != null;
            d.climateSeaSurfaceK = c.seaSurfaceK; d.climateSeaIceFraction = c.seaIceFraction;
            d.header.hasSeaSurface = c.seaSurfaceK != null && c.seaIceFraction != null;
            d.header.climateSeaLevelKm = c.seaLevelKm; d.header.climateMeanTempK = inp.meanTempK; d.header.climateCells = c.cells;
            Debug.Log($"[World] Formation climate: mean {inp.meanTempK - 273.15f:0.0} °C, sea level {c.seaLevelKm:0.00} km, " +
                      $"{c.cells} cells per hemisphere, ice {(c.iceFraction != null ? "possible" : "not possible")}, {sw.ElapsedMilliseconds} ms " +
                      $"(sunlight {c.insolationMs}, temperature {c.temperatureMs}, moisture {c.moistureMs}).");
        }
    }
}
