using PlanetGen.Tectonics;
using PlanetGen.Tectonics.MeshSim;
using PlanetGen.Tectonics.MeshSim.EditorTools;
using Unity.Mathematics;
using UnityEditor;
using UnityEngine;

namespace PlanetGen.Surface
{
    /// <summary>
    /// "Exaggerated relief": the final planet's shared elevation function (FINAL_DETAIL_PASS.md §3) as a flat map with
    /// the elevation differences exaggerated, for judging the terrain itself rather than where the coast falls.
    /// - Colour: below sea level a ramp from the deepest point (dark violet) to sea level (pale cyan); above, from sea
    ///   level (green) to the highest point (white); each ramp spans its own range, so both halves use the full ramp.
    /// - Contour lines every 500 m (every 2.5 km slightly stronger), so the colours can be read as heights.
    /// - Hillshade from the north-west with the slopes exaggerated 40×.
    /// Evaluated per pixel through <see cref="ElevationFunction"/> (the same function the Natural view and later LODs
    /// use) at the view's octave count, once per final planet, on all cores.
    /// </summary>
    [InitializeOnLoad]
    static class ReliefMapView
    {
        const int W = 512, H = 256;
        const float ContourKm = 0.5f, MajorContourKm = 2.5f, ShadeExaggeration = 40f;
        static Texture2D _tex;
        static PlanetEnvironment _env; static int _version = -1; static TerrainSettings _terrain;

        static ReliefMapView()
        {
            TectonicsMapOverlay.RegisterView("Exaggerated relief", p => Get(p) ? _tex : null);
        }

        static bool Get(PlanetTectonicsMesh planet)
        {
            if (planet == null || !planet.IsFinalized) return false;
            var env = planet.GetComponent<PlanetEnvironment>();
            if (env == null) return false;
            var terrain = env.Terrain;
            if (terrain.version >= 2 && env.ElevationInputs == null) return false;
            if (env == _env && env.FinalDetailChanged == _version && _tex != null && terrain.Equals(_terrain)) return true;
            _env = env; _version = env.FinalDetailChanged; _terrain = terrain;
            Build(planet, env, terrain);
            return true;
        }

        static void Build(PlanetTectonicsMesh planet, PlanetEnvironment env, TerrainSettings terrain)
        {
            var fn = new ElevationFunction(new GeologySampler(planet.FinalSnapshot), terrain,
                                           terrain.version >= 2 ? env.ElevationInputs : null);
            int octaves = env.detailOctaves;
            var e = new float[W * H];
            System.Threading.Tasks.Parallel.For(0, H, y =>
            {
                double lat = ((y + 0.5) / H - 0.5) * math.PI_DBL;
                for (int x = 0; x < W; x++)
                {
                    double lon = (x + 0.5) / W * 2.0 * math.PI_DBL - math.PI_DBL;
                    var d = new double3(math.cos(lat) * math.cos(lon), math.sin(lat), math.cos(lat) * math.sin(lon));
                    e[y * W + x] = (float)fn.ElevationKm(d, octaves);
                }
            });

            float sea = env.SeaLevelKm, lo = float.MaxValue, hi = float.MinValue;
            foreach (float v in e) { lo = math.min(lo, v); hi = math.max(hi, v); }
            double kmPerPxX = 2.0 * math.PI_DBL * fn.RadiusKm / W, kmPerPxY = math.PI_DBL * fn.RadiusKm / H;
            float3 light = math.normalize(new float3(-1f, 1f, 1.2f));
            var px = new Color32[W * H];
            for (int y = 0; y < H; y++)
            {
                double cosLat = math.max(math.cos(((y + 0.5) / H - 0.5) * math.PI_DBL), 0.05);
                for (int x = 0; x < W; x++)
                {
                    float h = e[y * W + x];
                    float dx = (e[y * W + (x + 1) % W] - e[y * W + (x + W - 1) % W]) / (float)(2.0 * kmPerPxX * cosLat);
                    float dy = (e[math.min(H - 1, y + 1) * W + x] - e[math.max(0, y - 1) * W + x]) / (float)(2.0 * kmPerPxY);
                    float3 n = math.normalize(new float3(-dx * ShadeExaggeration, -dy * ShadeExaggeration, 1f));
                    float shade = 0.35f + 0.85f * math.saturate(math.dot(n, light));

                    Color c = h < sea
                        ? Ramp(math.saturate((h - lo) / math.max(sea - lo, 1e-3f)),
                               new Color(0.16f, 0.05f, 0.30f), new Color(0.10f, 0.30f, 0.60f), new Color(0.65f, 0.90f, 0.95f))
                        : Ramp(math.saturate((h - sea) / math.max(hi - sea, 1e-3f)),
                               new Color(0.25f, 0.55f, 0.25f), new Color(0.70f, 0.55f, 0.30f), new Color(1f, 1f, 1f));
                    c *= shade;

                    // contour lines: where a contour level lies between this pixel and its right or upper neighbour
                    float hr = e[y * W + (x + 1) % W], hu = e[math.min(H - 1, y + 1) * W + x];
                    if (Crosses(h, hr, MajorContourKm, sea) || Crosses(h, hu, MajorContourKm, sea)) c *= 0.45f;
                    else if (Crosses(h, hr, ContourKm, sea) || Crosses(h, hu, ContourKm, sea)) c *= 0.75f;
                    if (Crosses(h, hr, 1e6f, sea) || Crosses(h, hu, 1e6f, sea)) c = Color.black;   // coastline
                    c.a = 1f;
                    px[y * W + x] = c;
                }
            }
            if (_tex == null)
                _tex = new Texture2D(W, H, TextureFormat.RGBA32, false)
                    { hideFlags = HideFlags.HideAndDontSave, wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            _tex.SetPixels32(px);
            _tex.Apply();
            Debug.Log($"[Surface] Exaggerated relief map: elevation {lo:0.00} to {hi:0.00} km, sea level {sea:0.00} km.");
        }

        /// <summary>Whether a contour (a multiple of step above or below the sea level) lies between heights a and b.
        /// A step of 1e6 tests the sea level itself.</summary>
        static bool Crosses(float a, float b, float step, float sea)
            => math.floor((a - sea) / step) != math.floor((b - sea) / step);

        static Color Ramp(float t, Color a, Color b, Color c)
            => t < 0.5f ? Color.Lerp(a, b, t * 2f) : Color.Lerp(b, c, t * 2f - 2f * 0.5f);
    }
}
