using System.IO;
using PlanetGen.Tectonics.MeshSim;
using PlanetGen.Tectonics.MeshSim.EditorTools;
using UnityEditor;
using UnityEngine;

namespace PlanetGen.World.EditorTools
{
    /// <summary>
    /// The "Proceed with this Planet" button and the saved-world controls, in the planet inspector's control box
    /// (through <see cref="PlanetTectonicsMeshEditor.DrawPlanetActions"/>).
    /// </summary>
    [InitializeOnLoad]
    static class WorldEditorControls
    {
        static WorldEditorControls()
        {
            PlanetTectonicsMeshEditor.DrawPlanetActions -= Draw;
            PlanetTectonicsMeshEditor.DrawPlanetActions += Draw;
        }

        static void Draw(PlanetTectonicsMesh planet)
        {
            EditorGUILayout.Space(2);
            if (planet.IsFinalized)
            {
                var h = planet.FinalSnapshot.header;
                string name = string.IsNullOrEmpty(planet.finalSource) ? "unsaved" : Path.GetFileName(planet.finalSource);
                EditorGUILayout.LabelField($"\"{name}\": seed {h.seed} at {h.timeMyr:0} Myr, {h.vertexCount} vertices",
                    EditorStyles.wordWrappedMiniLabel);
                EditorGUILayout.LabelField("Tectonics has ended. Start a new planet or Clear to leave it; it stays saved.",
                    EditorStyles.wordWrappedMiniLabel);
                using (new EditorGUILayout.HorizontalScope())
                {
                    if (!string.IsNullOrEmpty(planet.finalSource) && GUILayout.Button("Show saved files"))
                        EditorUtility.RevealInFinder(Path.Combine(planet.finalSource, WorldStore.ManifestFile));
                    if (GUILayout.Button("Load saved planet…")) LoadDialog(planet);
                }
                return;
            }

            if (planet.HasSimulation)
            {
                var old = GUI.backgroundColor;
                GUI.backgroundColor = new Color(0.55f, 0.9f, 0.6f);
                bool go, young = planet.CurrentTimeMyr < PlanetFinalizer.MinimumAgeMyr;
                using (new EditorGUI.DisabledScope(planet.IsRewinding || young))
                    go = GUILayout.Button(new GUIContent("Proceed with this Planet",
                        young ? $"Available from {PlanetFinalizer.MinimumAgeMyr:0} Myr: a younger planet is still too primordial to finalise."
                              : "Ends tectonics and saves the planet as it is now (the live state, not a replay frame). " +
                                "One-way: the simulation and timeline are freed and can't be resumed."), GUILayout.Height(32));
                GUI.backgroundColor = old;
                if (young)
                    EditorGUILayout.LabelField($"Proceed is available from {PlanetFinalizer.MinimumAgeMyr:0} Myr " +
                                               $"(now {planet.CurrentTimeMyr:0} Myr).", EditorStyles.wordWrappedMiniLabel);
                if (go) Proceed(planet);
            }
            if (GUILayout.Button("Load saved planet…")) LoadDialog(planet);
        }

        static void Proceed(PlanetTectonicsMesh planet)
        {
            if (planet.IsReplaying)
            {
                EditorUtility.DisplayDialog("Proceed with this Planet",
                    "A replay frame is shown. Rewind to it first (Rewind to shown frame) to choose that moment, or return " +
                    "to the live view.", "OK");
                return;
            }
            string name = PlanetFinalizer.DefaultName(planet);
            if (!EditorUtility.DisplayDialog("Proceed with this Planet?",
                    $"Tectonics will end at {planet.CurrentTimeMyr:0} Myr and can't be resumed. The simulation and its " +
                    $"timeline are freed, and the planet is saved as \"{name}\" in:\n{WorldStore.Root}",
                    "Proceed", "Cancel"))
                return;
            if (!PlanetFinalizer.Proceed(planet, name, out _, out string error))
                EditorUtility.DisplayDialog("Proceed with this Planet", error, "OK");
        }

        static void LoadDialog(PlanetTectonicsMesh planet)
        {
            Directory.CreateDirectory(WorldStore.Root);
            string folder = EditorUtility.OpenFolderPanel("Load saved planet", WorldStore.Root, "");
            if (string.IsNullOrEmpty(folder)) return;
            if (planet.HasSimulation && !EditorUtility.DisplayDialog("Load saved planet?",
                    "The current simulation and its timeline will be discarded.", "Load", "Cancel"))
                return;
            try { PlanetFinalizer.Load(planet, folder); }
            catch (System.Exception e) { EditorUtility.DisplayDialog("Load saved planet", e.Message, "OK"); }
        }
    }
}
