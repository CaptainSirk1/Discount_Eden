using UnityEditor;
using UnityEngine;

namespace PlanetGen.Surface
{
    /// <summary>Default inspector plus read-only derived values: climate stand-in and composition diagnostics.</summary>
    [CustomEditor(typeof(PlanetEnvironment))]
    public class PlanetEnvironmentEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            var env = (PlanetEnvironment)target;

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Derived", EditorStyles.boldLabel);
            var bulk = env.Bulk;
            if (!bulk.waterFits)
                EditorGUILayout.HelpBox("The water inventory alone is larger than a planet of this radius. Reduce the water " +
                                        "or enlarge the planet.", MessageType.Warning);
            else if (bulk.clamped)
                EditorGUILayout.HelpBox($"Gravity {env.surfaceGravity:F2} m/s² is not plausible for this radius and water " +
                                        $"inventory; using {bulk.gravity:F2} m/s².", MessageType.Info);
            using (new EditorGUI.DisabledScope(true))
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

                var a = env.BulkAchieved; var u = env.BulkUnscaled;
                if (a.Sum > 0f)
                {
                    EditorGUILayout.LabelField("Bulk crust (achieved)", Format(a));
                    EditorGUILayout.LabelField("Bulk from tectonics alone", Format(u));
                    EditorGUILayout.LabelField("Surface view update", $"{env.LastUpdateMs:F1} ms");
                }
            }
        }

        // the "now" and diagnostics rows change while the simulation plays
        public override bool RequiresConstantRepaint() => true;

        static string Format(Mix8 m)
            => $"{m.a.x * 100:F0}/{m.a.y * 100:F0}/{m.a.z * 100:F0}/{m.a.w * 100:F0}/{m.b.x * 100:F0}/{m.b.y * 100:F0}/{m.b.z * 100:F1}/{m.b.w * 100:F1} %";
    }
}
