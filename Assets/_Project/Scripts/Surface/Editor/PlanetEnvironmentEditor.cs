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
                if (env.showAtmosphere)
                {
                    var look = env.AtmosphereLook;
                    EditorGUILayout.LabelField("Atmosphere optical depth",
                        $"molecules R {look.rayleighTau.x:G2} / G {look.rayleighTau.y:G2} / B {look.rayleighTau.z:G2}, haze {look.hazeTau:G2}   (Earth 0.05 / 0.1 / 0.22, ~0.1)");
                    EditorGUILayout.LabelField("Ocean mist", $"{env.MistAmount * 100f:F0}%");
                    EditorGUILayout.LabelField("Steam over basins", $"{env.SteamSeaAmount * 100f:F0}%");
                }

                var a = env.BulkAchieved; var u = env.BulkUnscaled;
                if (a.Sum > 0f)
                {
                    EditorGUILayout.LabelField("Bulk crust (achieved)", Format(a));
                    EditorGUILayout.LabelField("Bulk from tectonics alone", Format(u));
                    EditorGUILayout.LabelField("Surface view update", $"{env.LastUpdateMs:F1} ms");
                }
            }
            DrawGeography(env);
        }

        // ---------------------------------------------------------------- geography map, built on demand (GeographyMap.cs)
        static bool s_geoFold;
        static int s_geoMode;   // 0 relief, 1 temperature
        Texture2D _geoTex;
        Unity.Mathematics.half4[] _geoMapCache; float _geoTime = float.NaN; int _geoRedraw = -1, _geoTexMode = -1;

        void DrawGeography(PlanetEnvironment env)
        {
            s_geoFold = EditorGUILayout.Foldout(s_geoFold, "Geography map", true);
            if (!s_geoFold) return;
            s_geoMode = GUILayout.Toolbar(s_geoMode, new[] { "Relief", "Temperature" });
            // rebuilt only after a redraw of the Natural view (~1.5 ms), and only while this foldout is open
            if (env.RedrawCount != _geoRedraw && env.TryBuildGeography(out var map, out float t))
            {
                _geoMapCache = map; _geoTime = t; _geoRedraw = env.RedrawCount; _geoTexMode = -1;
            }
            if (_geoMapCache == null)
            {
                EditorGUILayout.HelpBox("Needs the Natural view of the current simulation state.", MessageType.None);
                return;
            }
            if (_geoTex == null)
                _geoTex = new Texture2D(GeographyMap.Width, GeographyMap.Height, TextureFormat.RGBA32, false)
                { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.HideAndDontSave };
            if (s_geoMode != _geoTexMode)
            {
                var px = new Color32[GeographyMap.Texels];
                for (int i = 0; i < px.Length; i++)
                {
                    Unity.Mathematics.float4 s = (Unity.Mathematics.float4)_geoMapCache[i];
                    px[i] = s_geoMode == 0 ? Relief(s) : Temperature(s.z);
                }
                _geoTex.SetPixels32(px); _geoTex.Apply(false);
                _geoTexMode = s_geoMode;
            }
            EditorGUILayout.LabelField($"Simulation state at {_geoTime:F0} Myr ({GeographyMap.Bytes / 1024} KB)", EditorStyles.miniLabel);
            var r = GUILayoutUtility.GetAspectRect(2f);
            EditorGUI.DrawPreviewTexture(r, _geoTex);
        }

        static Color32 Relief(Unity.Mathematics.float4 s)
        {
            if (s.y > 0.001f) return Color.Lerp(new Color(0.35f, 0.55f, 0.85f), new Color(0.03f, 0.08f, 0.3f), Mathf.Clamp01(s.y / 6f));
            float h = Mathf.Clamp01(s.x / 5f);
            return h < 0.4f ? Color.Lerp(new Color(0.25f, 0.5f, 0.2f), new Color(0.6f, 0.5f, 0.3f), h / 0.4f)
                            : Color.Lerp(new Color(0.6f, 0.5f, 0.3f), Color.white, (h - 0.4f) / 0.6f);
        }

        static Color32 Temperature(float k)
        {
            float c = k - 273.15f;   // −40 °C blue … 0 white … 40 °C red; above 100 °C toward yellow
            if (c > 40f) return Color.Lerp(Color.red, Color.yellow, Mathf.Clamp01((c - 40f) / 500f));
            return c < 0f ? Color.Lerp(Color.white, Color.blue, Mathf.Clamp01(-c / 40f))
                          : Color.Lerp(Color.white, Color.red, c / 40f);
        }

        void OnDisable() { if (_geoTex != null) DestroyImmediate(_geoTex); }

        // the "now" and diagnostics rows change while the simulation plays
        public override bool RequiresConstantRepaint() => true;

        /// <summary>Draws the atmosphere toggle next to the planet's playback controls (user request 2026-12-10).</summary>
        [InitializeOnLoad]
        static class TopControls
        {
            static TopControls()
            {
                PlanetGen.Tectonics.MeshSim.EditorTools.PlanetTectonicsMeshEditor.DrawViewControls -= Draw;
                PlanetGen.Tectonics.MeshSim.EditorTools.PlanetTectonicsMeshEditor.DrawViewControls += Draw;
            }

            static void Draw(PlanetGen.Tectonics.MeshSim.PlanetTectonicsMesh planet)
            {
                var env = planet.GetComponent<PlanetEnvironment>();
                if (env == null) return;
                EditorGUI.BeginChangeCheck();
                bool on = EditorGUILayout.Toggle(new GUIContent("Atmosphere (visual)",
                    "Show the atmosphere tint and the steam mist over the ocean basins. Visual only: it never affects the " +
                    "simulation. Settings on Planet Environment (Natural view: atmosphere)."), env.showAtmosphere);
                if (EditorGUI.EndChangeCheck())
                {
                    Undo.RecordObject(env, "Toggle atmosphere");
                    env.showAtmosphere = on;
                    EditorUtility.SetDirty(env);
                    planet.MarkPreviewDirty();
                }
            }
        }

        static string Format(Mix8 m)
            => $"{m.a.x * 100:F0}/{m.a.y * 100:F0}/{m.a.z * 100:F0}/{m.a.w * 100:F0}/{m.b.x * 100:F0}/{m.b.y * 100:F0}/{m.b.z * 100:F1}/{m.b.w * 100:F1} %";
    }
}
