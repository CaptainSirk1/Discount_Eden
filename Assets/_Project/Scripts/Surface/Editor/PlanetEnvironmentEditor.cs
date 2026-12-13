using PlanetGen.Tectonics.MeshSim;
using PlanetGen.Tectonics.MeshSim.EditorTools;
using UnityEditor;
using UnityEngine;

namespace PlanetGen.Surface
{
    /// <summary>Settings in collapsible groups, plus read-only derived values: planet properties, the climate stand-in
    /// and composition diagnostics.</summary>
    [CustomEditor(typeof(PlanetEnvironment))]
    public class PlanetEnvironmentEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            var env = (PlanetEnvironment)target;
            if (env.TerrainLocked)
            {
                var t = env.Terrain;
                EditorGUILayout.HelpBox($"Terrain detail is fixed by the saved planet: relief {t.detailReliefKm:0.##} km, " +
                                        $"wavelength {t.detailWavelengthKm:0} km (elevation function v{t.version}). Edits to " +
                                        "Terrain detail apply to the next planet.", MessageType.Info);
            }
            EditorGUILayout.LabelField("Settings", EditorStyles.boldLabel);
            FoldoutInspector.DrawGroupedProperties(serializedObject, "Environment");
            if (env.eccentricity > 0f)
                EditorGUILayout.HelpBox($"Oval orbit (eccentricity {env.eccentricity:0.###}): the star's warmth swings over the " +
                                        "year, adding to the tilt's seasons. This makes the game harder, since life must survive " +
                                        "the whole year. Set it to 0 for a circular orbit.", MessageType.Warning);

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Derived (read-only)", EditorStyles.boldLabel);
            var bulk = env.Bulk;
            if (!bulk.waterFits)
                EditorGUILayout.HelpBox("The water inventory alone is larger than a planet of this radius. Reduce the water " +
                                        "or enlarge the planet.", MessageType.Warning);
            else if (bulk.clamped)
                EditorGUILayout.HelpBox($"Gravity {env.surfaceGravity:F2} m/s² is not plausible for this radius and water " +
                                        $"inventory; using {bulk.gravity:F2} m/s².", MessageType.Info);
            // read-only values (labels)
            {
                if (FoldoutInspector.Section("Environment.DerivedPlanet", "Planet properties"))
                {
                    EditorGUILayout.LabelField("Plausible gravity",
                        $"{bulk.gravityMin:F2} – {bulk.gravityMax:F2} m/s²   (no core – Mercury-like core)");
                    EditorGUILayout.LabelField("Mass, bulk density",
                        $"{bulk.massEarth:G3} Earth masses, {bulk.densityKgM3 / 1000f:F2} g/cm³   (Earth 5.51)");
                    EditorGUILayout.LabelField("Core / water mass",
                        $"core {bulk.coreMassFraction * 100f:F0}% of rock + iron (Earth 32%), water {bulk.waterMassFraction * 100f:G2}%");
                    EditorGUILayout.LabelField("Escape velocity", $"{bulk.escapeVelocityKms:F1} km/s   (Earth 11.2)");
                    EditorGUILayout.LabelField("Scale height now", $"{env.ScaleHeightKm:F1} km   (Earth ≈ 8.5)");
                    EditorGUILayout.LabelField("Magnetic field", "not modelled yet (will follow from the atmosphere loss rate)");
                }

                if (FoldoutInspector.Section("Environment.Climate", "Climate and atmosphere now"))
                {
                    double days = env.WeatherHours / 24.0;
                    EditorGUILayout.LabelField("Playback clock",
                        $"{env.PlaybackSeconds:F1} s at 1x → {days:F1} days of weather, year {env.YearPhase:F2}");
                    EditorGUILayout.LabelField("Season", $"sun overhead at {env.SubsolarLatitudeDeg:F1}° latitude");

                    EditorGUILayout.LabelField("Greenhouse optical depth", $"{env.GreenhouseDepth:F2}   (Earth ≈ 0.82)");
                    EditorGUILayout.LabelField("Effective temperature", $"{env.EffectiveTemperatureC:F0} °C   (no greenhouse)");
                    EditorGUILayout.LabelField("Equilibrium surface temp.",
                        $"{env.EquilibriumTemperatureC:F0} °C now, {env.InitialEquilibriumTemperatureC:F0} °C initially" +
                        (env.overrideEquilibrium ? "   (override)" : ""));
                    EditorGUILayout.LabelField("CO₂ now", $"{env.CurrentCO2Bar:G3} bar   (buried as carbonate: {env.BuriedCarbonateBar:G3} bar)");
                    EditorGUILayout.LabelField("Cooling timescale", $"{env.CoolingTimescaleMyr:F0} Myr");
                    var c = env.CurrentClimate;
                    EditorGUILayout.LabelField("Surface temperature now",
                        $"continents {env.CurrentSurfaceTemperatureC:F0} °C, basins {c.tempK - SurfaceParams.CelsiusToKelvin:F0} °C" +
                        (c.runaway ? "   (runaway greenhouse)" : ""));
                    EditorGUILayout.LabelField("Pressure now", $"{c.pressureBar:G3} bar   (water vapour {c.vapourBar:G3} bar)");
                    EditorGUILayout.LabelField("Water at the surface", c.liquidFrac <= 0f ? "none (all steam)"
                        : $"{c.liquidFrac * 100f:F0}%" + (c.frozen ? " (ice)" : " (liquid)"));
                    if (!float.IsNaN(env.SeaLevelKm) && env.OceanAreaFraction > 0f)
                        EditorGUILayout.LabelField("Oceans", $"{env.OceanAreaFraction * 100f:F0}% of the surface, sea level {env.SeaLevelKm:F2} km");
                    if (env.showAtmosphere)
                    {
                        var look = env.AtmosphereLook;
                        EditorGUILayout.LabelField("Atmosphere optical depth",
                            $"molecules R {look.rayleighTau.x:G2} / G {look.rayleighTau.y:G2} / B {look.rayleighTau.z:G2}, haze {look.hazeTau:G2}   (Earth 0.05 / 0.1 / 0.22, ~0.1)");
                        EditorGUILayout.LabelField("Ocean mist", $"{env.MistAmount * 100f:F0}%");
                        EditorGUILayout.LabelField("Steam over basins", $"{env.SteamSeaAmount * 100f:F0}%");
                    }
                }

                var a = env.BulkAchieved; var u = env.BulkUnscaled;
                if (a.Sum > 0f && FoldoutInspector.Section("Environment.Composition", "Composition diagnostics"))
                {
                    EditorGUILayout.LabelField("Bulk crust (achieved)", Format(a));
                    EditorGUILayout.LabelField("Bulk from tectonics alone", Format(u));
                    EditorGUILayout.LabelField("Surface view update", $"{env.LastUpdateMs:F1} ms");
                }
            }
        }

        // the "now" and diagnostics rows change while the simulation plays
        public override bool RequiresConstantRepaint() => true;

        /// <summary>Draws the atmosphere toggle in the planet inspector's View row (user request 2026-12-10).</summary>
        [InitializeOnLoad]
        static class TopControls
        {
            static TopControls()
            {
                PlanetGen.Tectonics.MeshSim.EditorTools.PlanetTectonicsMeshEditor.DrawViewToggles -= Draw;
                PlanetGen.Tectonics.MeshSim.EditorTools.PlanetTectonicsMeshEditor.DrawViewToggles += Draw;
            }

            static void Draw(PlanetGen.Tectonics.MeshSim.PlanetTectonicsMesh planet)
            {
                var env = planet.GetComponent<PlanetEnvironment>();
                if (env == null) return;
                EditorGUI.BeginChangeCheck();
                bool on = EditorGUILayout.ToggleLeft(new GUIContent("Atmosphere",
                    "Show the atmosphere tint and the steam mist over the ocean basins. Visual only: it never affects the " +
                    "simulation. Settings on Planet Environment (Display → Atmosphere look)."), env.showAtmosphere,
                    GUILayout.Width(88));
                if (EditorGUI.EndChangeCheck())
                {
                    Undo.RecordObject(env, "Toggle atmosphere");
                    env.showAtmosphere = on;
                    EditorUtility.SetDirty(env);
                    planet.MarkPreviewDirty();
                }

                EditorGUI.BeginChangeCheck();
                float lw = EditorGUIUtility.labelWidth;
                EditorGUIUtility.labelWidth = 40;
                float op = EditorGUILayout.Slider(new GUIContent("Ocean",
                    "Opacity of oceans and sea ice, to see the sea floor beneath. Visual only. Also on Planet Environment " +
                    "(Display → Natural view)."), env.waterOpacity, 0f, 1f, GUILayout.MinWidth(120));
                EditorGUIUtility.labelWidth = lw;
                if (EditorGUI.EndChangeCheck())
                {
                    Undo.RecordObject(env, "Ocean opacity");
                    env.waterOpacity = op;
                    EditorUtility.SetDirty(env);
                    planet.MarkPreviewDirty();
                }

                EditorGUI.BeginChangeCheck();
                bool ice = EditorGUILayout.ToggleLeft(new GUIContent("Ice",
                    "Show snow, glaciers, ice sheets and sea ice. Visual only. Also on Planet Environment (Display → " +
                    "Natural view)."), env.showIce, GUILayout.Width(40));
                if (EditorGUI.EndChangeCheck())
                {
                    Undo.RecordObject(env, "Toggle ice");
                    env.showIce = ice;
                    EditorUtility.SetDirty(env);
                    planet.MarkPreviewDirty();
                }
            }
        }

        static string Format(Mix8 m)
            => $"{m.a.x * 100:F0}/{m.a.y * 100:F0}/{m.a.z * 100:F0}/{m.a.w * 100:F0}/{m.b.x * 100:F0}/{m.b.y * 100:F0}/{m.b.z * 100:F1}/{m.b.w * 100:F1} %";
    }
}
