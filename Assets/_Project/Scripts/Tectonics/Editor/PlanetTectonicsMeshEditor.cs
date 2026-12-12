using UnityEditor;
using UnityEngine;

namespace PlanetGen.Tectonics.MeshSim.EditorTools
{
    [CustomEditor(typeof(PlanetTectonicsMesh))]
    public class PlanetTectonicsMeshEditor : UnityEditor.Editor
    {
        /// <summary>
        /// Lets systems that build on the planet (e.g. the World system's Proceed and Load) draw their actions in the
        /// planet's control box, without the tectonics assembly depending on them. Called in the Simulation box under
        /// the progress bar, and in the Final planet box (the planet is then <see cref="PlanetTectonicsMesh.IsFinalized"/>).
        /// </summary>
        public static event System.Action<PlanetTectonicsMesh> DrawPlanetActions;

        /// <summary>
        /// Lets view systems (e.g. the Surface atmosphere) add a compact toggle to the View row, after the planet spin.
        /// Draw one small control (e.g. a ToggleLeft with a fixed width): the row is a single horizontal line.
        /// </summary>
        public static event System.Action<PlanetTectonicsMesh> DrawViewToggles;

        public override bool RequiresConstantRepaint()
        {
            var t = (PlanetTectonicsMesh)target;
            return t.IsAnimating || t.IsReplayPlaying || t.IsRewinding;
        }

        public override void OnInspectorGUI()
        {
            var t = (PlanetTectonicsMesh)target;

            EditorGUILayout.Space(2);
            if (t.IsFinalized) { FinalPlanetBox(t); SettingsSection(); return; }

            using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
            {
                EditorGUILayout.LabelField("Simulation", EditorStyles.boldLabel);

                using (new EditorGUILayout.HorizontalScope())
                {
                    if (GUILayout.Button(t.HasSimulation ? "Restart" : "Animate", GUILayout.Height(24))) t.StartAnimation();
                    using (new EditorGUI.DisabledScope(!t.HasSimulation || t.IsFinished))
                    {
                        if (t.IsAnimating) { if (GUILayout.Button("Pause", GUILayout.Height(24))) t.Pause(); }
                        else if (GUILayout.Button("Resume", GUILayout.Height(24))) t.Resume();
                        if (GUILayout.Button("Step", GUILayout.Height(24), GUILayout.Width(50))) t.StepOnce();
                        if (GUILayout.Button("Finish", GUILayout.Height(24), GUILayout.Width(56))) t.FinishNow();
                    }
                }
                using (new EditorGUILayout.HorizontalScope())
                {
                    if (GUILayout.Button("Generate (instant)")) t.Generate();
                    using (new EditorGUI.DisabledScope(!t.HasSimulation))
                        if (GUILayout.Button("Validate", GUILayout.Width(70))) t.ValidateMesh();
                    if (GUILayout.Button("Clear", GUILayout.Width(60))) t.Clear();
                }

                Rect r = GUILayoutUtility.GetRect(18, 18, GUILayout.ExpandWidth(true));
                string label = t.HasSimulation
                    ? $"{t.CurrentTimeMyr:F0} / {t.totalTimeMyr:F0} Myr   ·   step {t.StepIndex}/{t.TotalSteps}"
                    : "No simulation";
                EditorGUI.ProgressBar(r, t.Progress, label);

                if (t.IsAnimating)
                {
                    bool behind = t.EffectiveMyrPerSecond < t.animMyrPerSecond * 0.9f;
                    EditorGUILayout.LabelField($"Running at {t.EffectiveMyrPerSecond:F0} Myr/s" + (behind ? "  (sim-limited)" : ""), EditorStyles.miniLabel);
                }
                if (!string.IsNullOrEmpty(t.LastValidation))
                    EditorGUILayout.HelpBox(t.LastValidation, t.LastValidation.StartsWith("OK") ? MessageType.Info : MessageType.Error);

                DrawPlanetActions?.Invoke(t);
                ViewRow(t);

                if (t.HasSimulation && t.recordTimeline && FoldoutInspector.Section("Planet.Timeline", "Timeline")) Timeline(t);

                if (t.HasSimulation)
                {
                    var mini = EditorStyles.miniLabel;
                    var old = GUI.color;
                    var dg = t.Diagnostics;
                    if (FoldoutInspector.Section("Planet.MeshStats", "Mesh and planet statistics"))
                    {
                        EditorGUILayout.LabelField(
                            $"{t.VertexCount} verts / {t.TriangleCount} tris   ·   capacity {t.VertexCapacity}   ·   dt {t.LastStepMyr:F2} Myr", mini);
                        EditorGUILayout.LabelField(
                            $"+{t.TotalSplits} splits ({t.TotalRifts} rift)   -{t.TotalCollapses} collapses ({t.TotalSubducted} subducted)   ·   {t.TotalFlips} flips", mini);
                        EditorGUILayout.LabelField(
                            $"per Myr: {t.SplitsPerMyr:F1} split  {t.CollapsesPerMyr:F1} collapse  {t.FlipsPerMyr:F1} flip", mini);

                        bool capOk = t.MaxEdgeRatio <= t.maxEdgeLength + 1e-3f;
                        if (!capOk || t.InvertedTriangles > 0 || t.CapacityHits > 0) GUI.color = new Color(1f, 0.75f, 0.4f);
                        EditorGUILayout.LabelField(
                            $"edges {t.MinEdgeRatio:F2} – {t.MaxEdgeRatio:F2} x target (cap {t.maxEdgeLength:F2})   ·   " +
                            $"{t.InvertedTriangles} inverted   ·   {t.CapacityHits} capacity hits", mini);
                        GUI.color = old;

                        EditorGUILayout.LabelField(
                            $"global thermal age {dg.globalThermalAge:F0} Myr   ·   continents {dg.continentalAreaFrac * 100f:F1}% of surface, " +
                            $"buoyant {dg.buoyantAreaFrac * 100f:F1}%   ·   mean continental thickness {dg.meanContinentalThickness:F1} km", mini);
                    }

                    if (FoldoutInspector.Section("Planet.Ledger", "Material ledger (10⁹ km³, cumulative)"))
                    {
                        float rel = dg.crustVolume > 0f ? dg.residual / dg.crustVolume : 0f;
                        GUI.color = Mathf.Abs(rel) > 1e-4f ? new Color(1f, 0.6f, 0.4f) : old;
                        EditorGUILayout.LabelField($"crust {dg.crustVolume / 1e9f:F3}   expected {dg.expectedVolume / 1e9f:F3}   " +
                                                   $"numerical residual {rel * 100f:F5}%", mini);
                        GUI.color = old;
                        EditorGUILayout.LabelField($"+ rift {dg.riftCrust / 1e9f:F2}   + floor {dg.floorFill / 1e9f:F2}   + magmatic {dg.magmatic / 1e9f:F2}   " +
                                                   $"(reservoir {dg.reservoir / 1e9f:F2})", mini);
                        EditorGUILayout.LabelField($"- subducted {dg.subducted / 1e9f:F2}   - delaminated {dg.delaminated / 1e9f:F2}   " +
                                                   $"- erosion recycled {dg.erosionRecycled / 1e9f:F2}   (eroded & moved {dg.erosionMoved / 1e9f:F2})", mini);
                        EditorGUILayout.LabelField($"continental volume {dg.continentalVolume / 1e9f:F3}   buoyant {dg.buoyantVolume / 1e9f:F3}", mini);
                        EditorGUILayout.LabelField($"felsic {dg.felsicVolume / 1e9f:F3} (+{dg.felsicMagmatic / 1e9f:F2} arcs, -{dg.felsicSubducted / 1e9f:F2} recycled, " +
                                                   $"relaminated {dg.relaminated / 1e9f:F2})   felsic crust {dg.felsicAreaFrac * 100f:F1}% at {dg.felsicMeanThickness:F1} km", mini);
                    }

                    if (FoldoutInspector.Section("Planet.Mechanics", "Mechanics"))
                    {
                        EditorGUILayout.LabelField(
                            $"damage mean {dg.meanDamage:F3} max {dg.maxDamage:F2}   ·   continents: mean {dg.continentalMeanDamage:F3}, " +
                            $"{dg.continentalFracturedFrac * 100f:F1}% fractured", mini);
                        EditorGUILayout.LabelField(
                            $"stress mean {dg.meanStress:F3}, continental {dg.continentalStress:F3}   ·   continental achieved opening {dg.continentalAchieved:F2}", mini);
                        EditorGUILayout.LabelField(
                            $"speed mean {dg.meanSpeed / t.velocityReference:F2}, continental {dg.continentalSpeed / t.velocityReference:F2} x velocityReference   ·   " +
                            $"cells {dg.liveConvCells} live, {dg.convBirths} born, T {dg.minConvTemp:F2} .. {dg.maxConvTemp:F2} (mean |T| {dg.meanAbsConvTemp:F2})   ·   continental vertices subducted {t.ContinentalSubducted}", mini);
                    }

                    if (FoldoutInspector.Section("Planet.Trends", "Trends over geological time") && t.History.Count > 1)
                    {
                        Graph("continental volume (white) · felsic (sand) · crust (grey), 10⁹ km³", t,
                            d => d.continentalVolume / 1e9f, Color.white, d => d.felsicVolume / 1e9f, new Color(0.9f, 0.75f, 0.45f),
                            d => d.crustVolume / 1e9f, new Color(0.6f, 0.6f, 0.6f));
                        Graph("continental area (white) · buoyant area (blue), fraction", t,
                            d => d.continentalAreaFrac, Color.white, d => d.buoyantAreaFrac, new Color(0.4f, 0.7f, 1f), null, Color.clear);
                        Graph("mean speed (green) · continental damage (red), relative", t,
                            d => d.meanSpeed / Mathf.Max(t.velocityReference, 1e-6f), new Color(0.4f, 1f, 0.5f),
                            d => d.continentalMeanDamage, new Color(1f, 0.4f, 0.3f), null, Color.clear);
                    }
                }
            }

            SettingsSection();
        }

        void SettingsSection()
        {
            EditorGUILayout.Space(4);
            EditorGUILayout.LabelField("Settings", EditorStyles.boldLabel);
            FoldoutInspector.DrawGroupedProperties(serializedObject, "Planet");
        }

        /// <summary>A final planet: no simulation controls (tectonics has ended), just the World actions, a way out,
        /// and the view row.</summary>
        void FinalPlanetBox(PlanetTectonicsMesh t)
        {
            using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
            {
                EditorGUILayout.LabelField("Final planet", EditorStyles.boldLabel);
                DrawPlanetActions?.Invoke(t);
                using (new EditorGUILayout.HorizontalScope())
                {
                    if (GUILayout.Button(new GUIContent("Start a new planet",
                            "Leave the final planet (it stays saved) and animate a new simulation from the settings below.")))
                        t.StartAnimation();
                    if (GUILayout.Button(new GUIContent("Clear", "Leave the final planet (it stays saved)."), GUILayout.Width(60)))
                        t.Clear();
                }
                ViewRow(t);
            }
        }

        /// <summary>Visual-only controls on one line: planet spin plus any registered view toggles.</summary>
        void ViewRow(PlanetTectonicsMesh t)
        {
            EditorGUILayout.Space(2);
            using (new EditorGUILayout.HorizontalScope())
            {
                serializedObject.Update();
                float lw = EditorGUIUtility.labelWidth;
                EditorGUIUtility.labelWidth = 72;
                EditorGUILayout.PropertyField(serializedObject.FindProperty(nameof(PlanetTectonicsMesh.displaySpinTurnsPerSecond)),
                    new GUIContent("View: spin",
                        "How fast the drawn planet turns, in turns per second of real time (also while paused, at any " +
                        "playback speed). About the tilted spin axis; purely visual. Changing the day length (Planet Environment) sets it to match at the weather clock; never read " +
                        "by the simulation. 0 = no spin."), GUILayout.MinWidth(160));
                EditorGUIUtility.labelWidth = lw;
                serializedObject.ApplyModifiedProperties();
                DrawViewToggles?.Invoke(t);
            }
        }

        static void Timeline(PlanetTectonicsMesh t)
        {
            EditorGUILayout.Space(2);
            var mini = EditorStyles.miniLabel;
            if (t.IsRewinding)
            {
                Rect r = GUILayoutUtility.GetRect(18, 18, GUILayout.ExpandWidth(true));
                EditorGUI.ProgressBar(r, t.RewindProgress, $"Rewinding: re-simulating to {t.RewindTargetMyr:F0} Myr");
                return;
            }
            using (new EditorGUILayout.HorizontalScope())
            {
                float start = t.ReplayStartMyr, end = Mathf.Max(t.CompletedTimeMyr, start + 1e-3f);
                EditorGUI.BeginChangeCheck();
                float shown = EditorGUILayout.Slider(new GUIContent("Timeline", "Scrub the replay. The simulation keeps its own pace."),
                    t.DisplayTimeMyr, start, end);
                if (EditorGUI.EndChangeCheck()) t.SeekReplay(shown);
            }
            using (new EditorGUILayout.HorizontalScope())
            {
                using (new EditorGUI.DisabledScope(t.ReplayFrameCount == 0))
                {
                    if (GUILayout.Button(new GUIContent("|<", "First frame"), GUILayout.Width(30))) t.SeekReplay(t.ReplayStartMyr);
                    if (GUILayout.Button(new GUIContent("<", "Previous frame"), GUILayout.Width(26))) t.StepReplay(-1);
                    if (t.IsReplayPlaying) { if (GUILayout.Button(new GUIContent("Pause", "Stop the replay (the simulation keeps running)"))) t.PauseReplay(); }
                    else if (GUILayout.Button(new GUIContent("Play", "Play the replay at the chosen speed"))) t.PlayReplay();
                    if (GUILayout.Button(new GUIContent(">", "Next frame"), GUILayout.Width(26))) t.StepReplay(1);
                    if (GUILayout.Button(new GUIContent(">|", "Live: follow the simulation"), GUILayout.Width(30))) t.SeekReplay(t.CompletedTimeMyr);
                }
                EditorGUI.BeginChangeCheck();
                int sel = t.replaySpeed == ReplaySpeed.X4 ? 2 : t.replaySpeed == ReplaySpeed.X2 ? 1 : 0;
                sel = GUILayout.Toolbar(sel, new[] { "1x", "2x", "4x" }, GUILayout.Width(96));
                if (EditorGUI.EndChangeCheck())
                {
                    Undo.RecordObject(t, "Replay speed");
                    t.replaySpeed = sel == 2 ? ReplaySpeed.X4 : sel == 1 ? ReplaySpeed.X2 : ReplaySpeed.X1;
                }
            }
            using (new EditorGUI.DisabledScope(!t.IsReplaying))
                if (GUILayout.Button(new GUIContent("Rewind simulation to this frame",
                        "Restore the nearest earlier checkpoint and re-simulate to the frame shown. Everything recorded after it is discarded; Resume continues from there with the current settings.")))
                    t.RewindToShownFrame();
            string where = t.IsReplaying ? $"Replaying {t.DisplayTimeMyr:F0} Myr" : "Live";
            EditorGUILayout.LabelField($"{where}   ·   1x = {t.BaseReplayMyrPerSecond:F1} Myr/s", mini);
            EditorGUILayout.LabelField($"Replay: {t.ReplayFrameCount} frames, every {t.ReplayStride} step(s), " +
                                       $"{t.ReplayBytes / (1024f * 1024f):F0} / {t.replayBudgetMB} MB", mini);
            EditorGUILayout.LabelField($"Checkpoints: {t.CheckpointCount} every {t.CheckpointIntervalMyr:0.#} Myr, " +
                                       $"{t.CheckpointBytes / (1024f * 1024f):F0} / {t.checkpointBudgetMB} MB", mini);
        }

        /// <summary>Up to three series over the run's diagnostics history, each scaled to the shared max.</summary>
        static void Graph(string title, PlanetTectonicsMesh t,
            System.Func<MeshDiagnostics, float> a, Color ca, System.Func<MeshDiagnostics, float> b, Color cb,
            System.Func<MeshDiagnostics, float> c, Color cc)
        {
            EditorGUILayout.LabelField(title, EditorStyles.miniLabel);
            Rect r = GUILayoutUtility.GetRect(100, 54, GUILayout.ExpandWidth(true));
            EditorGUI.DrawRect(r, new Color(0.13f, 0.13f, 0.13f));
            var h = t.History;
            float max = 1e-6f, tMax = Mathf.Max(h[h.Count - 1].timeMyr, 1f);
            foreach (var d in h)
            {
                max = Mathf.Max(max, a(d));
                if (b != null) max = Mathf.Max(max, b(d));
                if (c != null) max = Mathf.Max(max, c(d));
            }
            Line(r, h, a, ca, max, tMax);
            if (b != null) Line(r, h, b, cb, max, tMax);
            if (c != null) Line(r, h, c, cc, max, tMax);
            GUI.Label(new Rect(r.x + 2, r.y, 80, 14), max.ToString("G3"), EditorStyles.miniLabel);
        }

        static void Line(Rect r, System.Collections.Generic.IReadOnlyList<MeshDiagnostics> h, System.Func<MeshDiagnostics, float> f, Color col, float max, float tMax)
        {
            var pts = new Vector3[h.Count];
            for (int i = 0; i < h.Count; i++)
                pts[i] = new Vector3(r.x + r.width * h[i].timeMyr / tMax, r.yMax - r.height * Mathf.Clamp01(f(h[i]) / max), 0f);
            Handles.color = col;
            Handles.DrawAAPolyLine(2f, pts);
        }
    }
}
