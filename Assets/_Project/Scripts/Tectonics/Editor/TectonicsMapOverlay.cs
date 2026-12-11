using System;
using System.Collections.Generic;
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
    ///
    /// Other systems can add map views (<see cref="RegisterView"/>), listed after the debug views while they have a
    /// map to show, e.g. the Surface system's geography maps of a final planet. The debug views need a simulation.
    /// </summary>
    [Overlay(typeof(SceneView), "discount-eden-tectonics-map", "Tectonics Map", true,
        defaultDockZone = DockZone.RightColumn, defaultDockPosition = DockPosition.Top)]
    public class TectonicsMapOverlay : IMGUIOverlay
    {
        static readonly int[] Widths = { 256, 512, 896 };
        static readonly string[] SizeLabels = { "S", "M", "L" };
        const string SizePref = "DiscountEden.TectonicsMap.Size", ExtraPref = "DiscountEden.TectonicsMap.Extra";

        /// <summary>An extra map view: a name for the dropdown and an equirectangular texture (2:1, longitude −180°
        /// on the left, north up), or null while it has nothing to show for this planet.</summary>
        public sealed class MapView
        {
            public string name;
            public Func<PlanetTectonicsMesh, Texture> texture;
        }

        static readonly List<MapView> _extra = new List<MapView>();

        /// <summary>Adds (or replaces, by name) an extra map view.</summary>
        public static void RegisterView(string name, Func<PlanetTectonicsMesh, Texture> texture)
        {
            _extra.RemoveAll(v => v.name == name);
            _extra.Add(new MapView { name = name, texture = texture });
        }

        public override void OnGUI()
        {
            var planet = FindPlanet();
            if (planet == null) { GUILayout.Label("No PlanetTectonicsMesh in the scene", EditorStyles.miniLabel); return; }

            int size = Mathf.Clamp(EditorPrefs.GetInt(SizePref, 1), 0, Widths.Length - 1);
            int w = Widths[size], h = w / 2;
            // Fixed widths throughout: the header must never resize with the time text (4-digit times made the
            // overlay jitter), and must fit inside the map width at the smallest size.
            const float timeW = 58f, sizeW = 66f, minW = 20f, gaps = 16f;
            // the views on offer: the debug views with a simulation, then the extra views that have a map now
            var debugNames = planet.HasSimulation ? Enum.GetNames(typeof(MeshDebugView)) : Array.Empty<string>();
            var extra = new List<(MapView view, Texture tex)>();
            foreach (var v in _extra) { var tx = v.texture(planet); if (tx != null) extra.Add((v, tx)); }
            string extraSel = EditorPrefs.GetString(ExtraPref, "");
            int cur = extra.FindIndex(e => e.view.name == extraSel);
            if (cur < 0 && debugNames.Length == 0 && extra.Count > 0) cur = 0;   // a final planet has only extra views
            int selected = cur >= 0 ? debugNames.Length + cur : (int)planet.debugView;

            using (new GUILayout.HorizontalScope(GUILayout.Width(w)))
            {
                var names = new string[debugNames.Length + extra.Count];
                debugNames.CopyTo(names, 0);
                for (int k = 0; k < extra.Count; k++) names[debugNames.Length + k] = extra[k].view.name;
                using (new EditorGUI.DisabledScope(names.Length == 0))
                {
                    EditorGUI.BeginChangeCheck();
                    int pick = EditorGUILayout.Popup(names.Length == 0 ? 0 : Mathf.Clamp(selected, 0, names.Length - 1),
                        names.Length == 0 ? new[] { "(no map)" } : names, GUILayout.Width(Mathf.Min(110f, w - timeW - sizeW - minW - gaps)));
                    if (EditorGUI.EndChangeCheck() && names.Length > 0)
                    {
                        if (pick >= debugNames.Length) { EditorPrefs.SetString(ExtraPref, extra[pick - debugNames.Length].view.name); cur = pick - debugNames.Length; }
                        else
                        {
                            EditorPrefs.SetString(ExtraPref, ""); cur = -1;
                            Undo.RecordObject(planet, "Tectonics debug view");
                            planet.debugView = (MeshDebugView)pick;
                            planet.MarkPreviewDirty();
                            EditorUtility.SetDirty(planet);
                        }
                    }
                }
                string time = planet.IsFinalized ? $"{planet.CurrentTimeMyr:F0} Myr ■" : planet.HasSimulation ? $"{planet.CurrentTimeMyr:F0} Myr" : "no sim";
                GUILayout.Label(new GUIContent(time, planet.IsFinalized ? "Final planet" : null), EditorStyles.miniLabel, GUILayout.Width(timeW));
                GUILayout.FlexibleSpace();
                int newSize = GUILayout.Toolbar(size, SizeLabels, EditorStyles.miniButton, GUILayout.Width(sizeW));
                if (newSize != size) { EditorPrefs.SetInt(SizePref, size = newSize); w = Widths[size]; h = w / 2; }
                if (GUILayout.Button(new GUIContent("–", "Minimise"), EditorStyles.miniButton, GUILayout.Width(minW))) collapsed = true;
            }

            Rect r = GUILayoutUtility.GetRect(w, h, GUILayout.Width(w), GUILayout.Height(h));
            if (cur >= 0)
            {
                GUI.DrawTexture(r, extra[cur].tex, ScaleMode.StretchToFill, false);
                DrawGridAndReadout(r);
                return;
            }
            if (!planet.HasSimulation)
            {
                EditorGUI.DrawRect(r, new Color(0.1f, 0.1f, 0.12f));
                if (planet.IsFinalized) GUI.Label(r, "No map for the final planet yet (needs the Natural view)", EditorStyles.centeredGreyMiniLabel);
                return;
            }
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

            DrawGridAndReadout(r);
        }

        void DrawGridAndReadout(Rect r)
        {
            // equator and the 0 / +-90 degree meridians, faint
            var grid = new Color(1f, 1f, 1f, 0.12f);
            EditorGUI.DrawRect(new Rect(r.x, r.y + r.height * 0.5f, r.width, 1f), grid);
            for (int k = 1; k < 4; k++) EditorGUI.DrawRect(new Rect(r.x + r.width * k * 0.25f, r.y, 1f, r.height), grid);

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
            return UnityEngine.Object.FindAnyObjectByType<PlanetTectonicsMesh>();
        }
    }
}
