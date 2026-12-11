using System;
using System.IO;
using System.Linq;
using PlanetGen.Surface;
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

    /// <summary>
    /// Saved worlds on disk: one folder per finalised planet under <see cref="Root"/>, holding world.json (manifest),
    /// geology.bin (the geological snapshot, written once and never changed), environment.json (the Surface system's
    /// physical settings) and terrain.json (the Surface system's terrain settings, which fix the elevation function;
    /// FINAL_DETAIL_PASS.md §3). Later systems add their own files to the folder.
    /// </summary>
    public static class WorldStore
    {
        public const string ManifestFile = "world.json", GeologyFileName = "geology.bin", EnvironmentFile = "environment.json",
                            TerrainFile = "terrain.json";

        public static string Root => Path.Combine(Application.persistentDataPath, "Worlds");

        /// <summary>Writes a new world folder and returns its path. The manifest is written last, so a folder without
        /// one is an incomplete save. Never overwrites: an existing name gets a numbered suffix.</summary>
        public static string Create(string name, GeologicalSnapshot geology, string environmentJson, string terrainJson)
        {
            string folder = UniqueFolder(SafeName(name));
            Directory.CreateDirectory(folder);
            GeologyFile.Write(Path.Combine(folder, GeologyFileName), geology);
            File.WriteAllText(Path.Combine(folder, EnvironmentFile), environmentJson ?? "{}");
            File.WriteAllText(Path.Combine(folder, TerrainFile), terrainJson ?? "{}");
            var m = new WorldManifest
            {
                name = name, createdUtc = DateTime.UtcNow.ToString("o"),
                seed = geology.header.seed, timeMyr = geology.header.timeMyr,
                files = new[] { GeologyFileName, EnvironmentFile, TerrainFile }
            };
            File.WriteAllText(Path.Combine(folder, ManifestFile), JsonUtility.ToJson(m, true));
            return folder;
        }

        /// <summary>Reads a world folder written by <see cref="Create"/>. A file a save predates comes back null.</summary>
        public static void Load(string folder, out WorldManifest manifest, out GeologicalSnapshot geology,
                                out string environmentJson, out string terrainJson)
        {
            string mp = Path.Combine(folder, ManifestFile);
            if (!File.Exists(mp)) throw new FileNotFoundException("Not a saved world (no world.json), or the save is incomplete.", mp);
            manifest = JsonUtility.FromJson<WorldManifest>(File.ReadAllText(mp));
            if (manifest.worldFormatVersion > WorldManifest.CurrentVersion)
                throw new InvalidDataException($"World format {manifest.worldFormatVersion} is newer than this build.");
            geology = GeologyFile.Read(Path.Combine(folder, GeologyFileName));
            string ep = Path.Combine(folder, EnvironmentFile);
            environmentJson = File.Exists(ep) ? File.ReadAllText(ep) : null;
            string tp = Path.Combine(folder, TerrainFile);
            terrainJson = File.Exists(tp) ? File.ReadAllText(tp) : null;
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
        public static bool Proceed(PlanetTectonicsMesh planet, string name, out string folder, out string error)
        {
            folder = null; error = null;
            if (!planet.TryBuildGeologicalSnapshot(out var snap, out error)) return false;
            FinalDetailPass.Run(snap);
            var env = planet.GetComponent<PlanetEnvironment>();
            try
            {
                folder = WorldStore.Create(name, snap, env != null ? env.ExportSettingsJson() : null,
                                           env != null ? env.ExportTerrainJson() : null);
                WorldStore.Load(folder, out _, out var readBack, out _, out string terrainJson);
                planet.ShowFinalized(readBack, folder);
                ApplyTerrain(env, terrainJson, folder);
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
            WorldStore.Load(folder, out _, out var geology, out var envJson, out var terrainJson);
            var env = planet.GetComponent<PlanetEnvironment>();
            if (env != null && !string.IsNullOrEmpty(envJson)) env.ImportSettingsJson(envJson);
            planet.physicalRadiusKm = geology.header.physicalRadiusKm;
            planet.ShowFinalized(geology, folder);
            ApplyTerrain(env, terrainJson, folder);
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
    /// The final detailing pass (Open: its contents are not decided). Runs once, on the snapshot, before it is saved;
    /// later steps (major ranges, drainage, climate) will add their own results here and their own files to the world.
    /// Empty for now.
    /// </summary>
    public static class FinalDetailPass
    {
        public static void Run(GeologicalSnapshot snapshot) { }
    }
}
