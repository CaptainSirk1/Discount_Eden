using UnityEditor;
using UnityEditor.Overlays;
using UnityEngine;

namespace PlanetGen.Tectonics.MeshSim.EditorTools
{
    /// <summary>
    /// Flat (equirectangular) map of the planet in the Scene view, docked top right. Shows the planet's current
    /// debugView colours and the convection cells. Toggle it from the Scene view's Overlays menu (` key);
    /// collapse it with the "–" button and size it with S / M / L. Display only: it reads the preview, never the
    /// simulation's internals, and costs nothing while hidden (the map stops updating ~2 s after the last repaint).
    /// Uses the selected PlanetTectonicsMesh, or the first one in the scene.
    /// </summary>
    [Overlay(typeof(SceneView), "discount-eden-tectonics-map", "Tectonics Map", true,
        defaultDockZone = DockZone.RightColumn, defaultDockPosition = DockPosition.Top)]
    public class TectonicsMapOverlay : IMGUIOverlay
    {
        static readonly int[] Widths = { 256, 512, 896 };
        static readonly string[] SizeLabels = { "S", "M", "L" };
        const string SizePref = "DiscountEden.TectonicsMap.Size";

        public override void OnGUI()
        {
            var planet = FindPlanet();
            if (planet == null) { GUILayout.Label("No PlanetTectonicsMesh in the scene", EditorStyles.miniLabel); return; }

            int size = Mathf.Clamp(EditorPrefs.GetInt(SizePref, 1), 0, Widths.Length - 1);
            int w = Widths[size], h = w / 2;
            // Fixed widths throughout: the header must never resize with the time text (4-digit times made the
            // overlay jitter), and must fit inside the map width at the smallest size.
            const float timeW = 58f, sizeW = 66f, minW = 20f, gaps = 16f;
            using (new GUILayout.HorizontalScope(GUILayout.Width(w)))
            {
                EditorGUI.BeginChangeCheck();
                var view = (MeshDebugView)EditorGUILayout.EnumPopup(planet.debugView, GUILayout.Width(Mathf.Min(110f, w - timeW - sizeW - minW - gaps)));
                if (EditorGUI.EndChangeCheck())
                {
                    Undo.RecordObject(planet, "Tectonics debug view");
                    planet.debugView = view;
                    planet.MarkPreviewDirty();
                    EditorUtility.SetDirty(planet);
                }
                GUILayout.Label(planet.HasSimulation ? $"{planet.CurrentTimeMyr:F0} Myr" : "no sim", EditorStyles.miniLabel, GUILayout.Width(timeW));
                GUILayout.FlexibleSpace();
                int newSize = GUILayout.Toolbar(size, SizeLabels, EditorStyles.miniButton, GUILayout.Width(sizeW));
                if (newSize != size) { EditorPrefs.SetInt(SizePref, size = newSize); w = Widths[size]; h = w / 2; }
                if (GUILayout.Button(new GUIContent("–", "Minimise"), EditorStyles.miniButton, GUILayout.Width(minW))) collapsed = true;
            }

            Rect r = GUILayoutUtility.GetRect(w, h, GUILayout.Width(w), GUILayout.Height(h));
            if (!planet.HasSimulation) { EditorGUI.DrawRect(r, new Color(0.1f, 0.1f, 0.12f)); return; }
            if (!planet.showPreviewMesh)
            {
                EditorGUI.DrawRect(r, new Color(0.1f, 0.1f, 0.12f));
                GUI.Label(r, "Enable Show Preview Mesh for the map", EditorStyles.centeredGreyMiniLabel);
                return;
            }

            planet.RequestMap();
            var tex = planet.MapTexture;
            if (tex != null) GUI.DrawTexture(r, tex, ScaleMode.StretchToFill, false);
            else EditorGUI.DrawRect(r, new Color(0.1f, 0.1f, 0.12f));

            // equator and the 0 / +-90 degree meridians, faint
            var grid = new Color(1f, 1f, 1f, 0.12f);
            EditorGUI.DrawRect(new Rect(r.x, r.y + r.height * 0.5f, r.width, 1f), grid);
            for (int k = 1; k < 4; k++) EditorGUI.DrawRect(new Rect(r.x + r.width * k * 0.25f, r.y, 1f, r.height), grid);

            if (planet.drawConvection && planet.ConvectionPoints != null)
            {
                foreach (var c in planet.ConvectionPoints)
                {
                    Vector2 m = MeshMapJob.MapCoord(c.pos);
                    float px = r.x + (m.x * 0.5f + 0.5f) * r.width, py = r.y + (0.5f - m.y * 0.5f) * r.height;
                    float d = Mathf.Lerp(3f, 8f, Mathf.Clamp01(Mathf.Abs(c.temp)));
                    var col = c.temp > 0f ? new Color(1f, 0.2f, 0.15f) : new Color(0.25f, 0.45f, 1f);
                    // dormant slots grey; forming / declining cells fade with their amplitude
                    col = c.phase == ConvPhase.Dormant ? new Color(0.45f, 0.45f, 0.45f)
                        : Color.Lerp(new Color(0.45f, 0.45f, 0.45f), col, Mathf.Clamp01(c.amplitude));
                    EditorGUI.DrawRect(new Rect(px - d * 0.5f - 1f, py - d * 0.5f - 1f, d + 2f, d + 2f), Color.black);
                    EditorGUI.DrawRect(new Rect(px - d * 0.5f, py - d * 0.5f, d, d), col);
                }
            }

            // hover readout: longitude / latitude under the cursor
            var e = Event.current;
            if (r.Contains(e.mousePosition))
            {
                float lon = ((e.mousePosition.x - r.x) / r.width * 2f - 1f) * 180f;
                float lat = (0.5f - (e.mousePosition.y - r.y) / r.height) * 180f;
                GUI.Label(new Rect(r.x + 4f, r.yMax - 16f, 160f, 16f), $"lon {lon:F0}°  lat {lat:F0}°", EditorStyles.whiteMiniLabel);
                if (e.type == EventType.MouseMove) containerWindow?.Repaint();
            }
        }

        static PlanetTectonicsMesh FindPlanet()
        {
            var go = Selection.activeGameObject;
            if (go != null && go.TryGetComponent(out PlanetTectonicsMesh sel)) return sel;
            return Object.FindAnyObjectByType<PlanetTectonicsMesh>();
        }
    }
}
