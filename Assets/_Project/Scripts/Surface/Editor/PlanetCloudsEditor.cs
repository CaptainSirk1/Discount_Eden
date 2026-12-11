using UnityEditor;
using UnityEngine;

namespace PlanetGen.Surface
{
    /// <summary>Cloud overlay inspector: settings, circulation readouts and the field debug view (CLOUDS.md step 4).</summary>
    [CustomEditor(typeof(PlanetClouds))]
    public class PlanetCloudsEditor : Editor
    {
        static CloudFieldView s_view = CloudFieldView.Wind;

        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            var c = (PlanetClouds)target;
            if (c.fieldsShader == null)
            {
                EditorGUILayout.HelpBox("Assign Shaders/Surface/CloudFields.compute.", MessageType.Warning);
                return;
            }
            if (!c.showClouds) return;

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Circulation", EditorStyles.boldLabel);
            var tex = c.RenderDebug(s_view);
            using (new EditorGUI.DisabledScope(true))
            {
                EditorGUILayout.LabelField("Hadley cell edge", c.HasFields ? $"{c.HadleyDeg:F0}°   (Earth ≈ 30)" : "–");
                EditorGUILayout.LabelField("Cells per hemisphere", c.HasFields ? $"{c.CellsPerHemisphere}   (Earth 3)" : "–");
                EditorGUILayout.LabelField("Solves", $"{c.SolveCount}, last issued in {c.LastSolveIssueMs:F2} ms (CPU)");
            }

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Fields (debug view)", EditorStyles.boldLabel);
            s_view = (CloudFieldView)GUILayout.Toolbar((int)s_view, new[] { "Wind", "Ascent", "Humid.", "Rain", "Clouds", "Temp." });
            if (tex == null)
            {
                EditorGUILayout.HelpBox("No geography yet: it is recorded while the Natural view (Planet Environment) is " +
                                        "shown and the run plays.", MessageType.Info);
                return;
            }
            var r = GUILayoutUtility.GetAspectRect(2f);
            EditorGUI.DrawPreviewTexture(r, tex);
            EditorGUILayout.LabelField(Legend(s_view), EditorStyles.wordWrappedMiniLabel);
        }

        static string Legend(CloudFieldView v) => v switch
        {
            CloudFieldView.Wind => "Surface wind: arrows show direction, colour speed (blue calm → yellow 10 m/s).",
            CloudFieldView.Ascent => "Rising air (blue: convergence, windward slopes) and sinking air (red), to ±3 cm/s.",
            CloudFieldView.Humidity => "Relative humidity: brown dry → blue saturated.",
            CloudFieldView.Precipitation => "Precipitation: fades in to 1.5 mm/day, green → blue at 10 mm/day.",
            CloudFieldView.Clouds => "Cloud occurrence (white).",
            _ => "Air temperature: blue −40 °C, white 0 °C, red 40 °C, yellow 540 °C.",
        };

        public override bool RequiresConstantRepaint() => ((PlanetClouds)target).showClouds;
    }
}
