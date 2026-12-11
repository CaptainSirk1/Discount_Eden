using PlanetGen.Tectonics.MeshSim;
using PlanetGen.Tectonics.MeshSim.EditorTools;
using Unity.Mathematics;
using UnityEditor;
using UnityEngine;

namespace PlanetGen.Surface
{
    /// <summary>
    /// The geography map (GeographyMap.cs) as views in the Scene view's flat map overlay ("Relief", "Temperature").
    /// Built for the final planet only (user request 2026-12-11): the map feeds later climate and weather systems and
    /// is not used during tectonics. Rebuilt after each redraw of the final planet's Natural view (~1.5 ms).
    /// </summary>
    [InitializeOnLoad]
    static class GeographyMapViews
    {
        static Texture2D _relief, _temperature;
        static PlanetEnvironment _env; static int _redraw = -1;

        static GeographyMapViews()
        {
            TectonicsMapOverlay.RegisterView("Relief", p => Get(p) ? _relief : null);
            TectonicsMapOverlay.RegisterView("Temperature", p => Get(p) ? _temperature : null);
        }

        /// <summary>Makes the textures current for this planet; false if there is no map for it.</summary>
        static bool Get(PlanetTectonicsMesh planet)
        {
            if (planet == null || !planet.IsFinalized) return false;
            var env = planet.GetComponent<PlanetEnvironment>();
            if (env == null) return false;
            if (env == _env && env.RedrawCount == _redraw && _relief != null) return true;
            if (!env.TryBuildGeography(out var map, out _)) return _relief != null && env == _env;
            _env = env; _redraw = env.RedrawCount;
            Fill(ref _relief, map, true);
            Fill(ref _temperature, map, false);
            return true;
        }

        static void Fill(ref Texture2D tex, half4[] map, bool relief)
        {
            if (tex == null)
                tex = new Texture2D(GeographyMap.Width, GeographyMap.Height, TextureFormat.RGBA32, false)
                { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.HideAndDontSave };
            var px = new Color32[GeographyMap.Texels];
            for (int i = 0; i < px.Length; i++)
            {
                float4 s = (float4)map[i];
                px[i] = relief ? Relief(s) : Temperature(s.z);
            }
            tex.SetPixels32(px); tex.Apply(false);
        }

        static Color32 Relief(float4 s)
        {
            if (s.y > 0.001f) return Color.Lerp(new Color(0.35f, 0.55f, 0.85f), new Color(0.03f, 0.08f, 0.3f), Mathf.Clamp01(s.y / 6f));
            float h = Mathf.Clamp01(s.x / 5f);
            return h < 0.4f ? Color.Lerp(new Color(0.25f, 0.5f, 0.2f), new Color(0.6f, 0.5f, 0.3f), h / 0.4f)
                            : Color.Lerp(new Color(0.6f, 0.5f, 0.3f), Color.white, (h - 0.4f) / 0.6f);
        }

        static Color32 Temperature(float k)
        {
            float c = k - 273.15f;   // −40 °C blue … 0 white … 40 °C red; above 40 °C toward yellow
            if (c > 40f) return Color.Lerp(Color.red, Color.yellow, Mathf.Clamp01((c - 40f) / 500f));
            return c < 0f ? Color.Lerp(Color.white, Color.blue, Mathf.Clamp01(-c / 40f))
                          : Color.Lerp(Color.white, Color.red, c / 40f);
        }
    }
}
