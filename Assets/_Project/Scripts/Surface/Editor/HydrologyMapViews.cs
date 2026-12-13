using PlanetGen.Surface.Detail;
using PlanetGen.Tectonics;
using PlanetGen.Tectonics.MeshSim;
using PlanetGen.Tectonics.MeshSim.EditorTools;
using Unity.Mathematics;
using UnityEditor;
using UnityEngine;

namespace PlanetGen.Surface
{
    /// <summary>
    /// The final planet's hydrology (detail.bin, FINAL_DETAIL_PASS.md §6.3) as flat map views, for inspection only
    /// (rivers are not drawn on the planet: they are barely visible from orbit):
    /// - "Drainage basins": each land vertex coloured by where its water ends (an ocean mouth, or a closed basin);
    ///   closed basins are hatched; lakes in blue (terminal light, open dark), dry basins in white;
    /// - "Rivers & lakes": formation discharge along the drainage graph, line width and brightness by log discharge
    ///   (trunks only, catchment ≥ the stored threshold); trunks with no water (below a terminal lake) dashed grey;
    /// - "Runoff": formation runoff, logarithmic, 10 mm/yr (brown) … 300 (green) … 3000 (blue).
    /// The coastline at the formation sea level is drawn in black.
    /// </summary>
    [InitializeOnLoad]
    public static class HydrologyMapViews
    {
        const int W = 1024, H = 512;
        static Texture2D _basins, _rivers, _runoff;
        static PlanetEnvironment _env; static int _version = -1;

        static HydrologyMapViews()
        {
            TectonicsMapOverlay.RegisterView("Drainage basins", p => Get(p) ? _basins : null);
            TectonicsMapOverlay.RegisterView("Rivers & lakes", p => Get(p) ? _rivers : null);
            TectonicsMapOverlay.RegisterView("Runoff", p => Get(p) ? _runoff : null);
        }

        static bool Get(PlanetTectonicsMesh planet)
        {
            if (planet == null || !planet.IsFinalized) return false;
            var env = planet.GetComponent<PlanetEnvironment>();
            var d = env != null ? env.FinalDetail : null;
            if (d == null || !d.header.hasHydrology || !d.header.hasClimate) return false;
            if (env == _env && env.FinalDetailChanged == _version && _basins != null) return true;
            _env = env; _version = env.FinalDetailChanged;
            Build(planet.FinalSnapshot, d, env.ElevationInputs, env.Terrain);
            return true;
        }

        /// <summary>Builds the three views; public so scripts can render them without the overlay.</summary>
        public static Texture2D[] Build(GeologicalSnapshot snap, TerrainDescriptors d, ElevationInputs ei, TerrainSettings terrain)
        {
            var f = Hydrology.Derive(snap, d, ei, terrain, d.header.hydroSeaLevelKm);
            var sampler = new GeologySampler(snap);
            var tri = snap.triangles; var pos = snap.position;
            int n = snap.VertexCount;
            var pb = new Color32[W * H]; var pr = new Color32[W * H]; var pq = new Color32[W * H];
            var land = new bool[W * H];
            Color sea = new Color(0.1f, 0.16f, 0.3f), lakeT = new Color(0.45f, 0.75f, 0.95f), lakeO = new Color(0.15f, 0.4f, 0.85f);
            for (int y = 0; y < H; y++)
            {
                float lat = ((y + 0.5f) / H - 0.5f) * math.PI;
                for (int x = 0; x < W; x++)
                {
                    float lon = ((x + 0.5f) / W) * 2f * math.PI - math.PI;
                    float3 p = new float3(math.cos(lat) * math.cos(lon), math.sin(lat), math.cos(lat) * math.sin(lon));
                    int k = y * W + x;
                    if (!sampler.Locate(p, out int t, out float3 w)) { pb[k] = pr[k] = pq[k] = new Color32(255, 0, 255, 255); continue; }
                    int a = tri[t * 3], b = tri[t * 3 + 1], c = tri[t * 3 + 2];
                    int v = w.x >= w.y && w.x >= w.z ? a : w.y >= w.z ? b : c;   // nearest vertex: basins follow the dual cells
                    float h = w.x * f.elevKm[a] + w.y * f.elevKm[b] + w.z * f.elevKm[c];
                    land[k] = !f.ocean[v];
                    if (f.ocean[v]) { pb[k] = pr[k] = pq[k] = sea; continue; }
                    int dep = d.hydroDepression[v];
                    bool lake = f.lake[v];
                    Color lakeC = dep >= 0 && (DepressionKind)f.kind[dep] == DepressionKind.Terminal ? lakeT : lakeO;
                    // basins
                    Color bc = Hash(f.basin[v]);
                    if (f.basin[v] >= n && ((x + y) & 6) == 0) bc = Color.Lerp(bc, Color.black, 0.5f);   // closed: hatched
                    if (dep >= 0 && (DepressionKind)f.kind[dep] == DepressionKind.Dry) bc = new Color(0.92f, 0.9f, 0.85f);
                    pb[k] = lake ? lakeC : bc;
                    // rivers backdrop: relief in grey
                    float g = math.saturate(0.25f + 0.25f * (h - d.header.hydroSeaLevelKm));
                    pr[k] = lake ? lakeC : new Color(g, g, g * 0.95f);
                    pq[k] = lake ? lakeC : RunoffColor(f.runoffMmYr[v]);
                }
            }
            // rivers: segment vertex → receiver for trunks
            float logMax = math.log10(math.max(MaxFlow(f), 1e-6f) * Hydrology.M3sPerKm3Yr);
            for (int v = 0; v < n; v++)
            {
                int r = d.hydroReceiver[v];
                if (r < 0 || !f.trunk[v] || f.ocean[v] || f.lake[v]) continue;
                float q = f.flowKm3Yr[v] * Hydrology.M3sPerKm3Yr;   // m³/s
                bool dry = q < 1f;
                float s = dry ? 0f : math.saturate((math.log10(q) - (logMax - 3f)) / 3f);
                Color col = dry ? new Color(0.55f, 0.55f, 0.55f) : Color.Lerp(new Color(0.4f, 0.7f, 1f), new Color(0.05f, 0.25f, 1f), s);
                int width = dry ? 0 : s > 0.75f ? 2 : s > 0.4f ? 1 : 0;
                Line(pr, pos[v], pos[r], col, width, dry);
            }
            // coastline
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    int k = y * W + x, r = y * W + (x + 1) % W, u = math.min(H - 1, y + 1) * W + x;
                    if (land[k] != land[r] || land[k] != land[u]) pb[k] = pr[k] = pq[k] = new Color32(0, 0, 0, 255);
                }
            Fill(ref _basins, pb); Fill(ref _rivers, pr); Fill(ref _runoff, pq);
            return new[] { _basins, _rivers, _runoff };
        }

        static float MaxFlow(Hydrology.Field f)
        {
            float m = 0f;
            for (int i = 0; i < f.flowKm3Yr.Length; i++) if (!f.ocean[i]) m = math.max(m, f.flowKm3Yr[i]);
            return m;
        }

        static float2 ToMap(float3 p)
        {
            float lat = math.asin(math.clamp(p.y, -1f, 1f)), lon = math.atan2(p.z, p.x);
            return new float2((lon + math.PI) / (2f * math.PI) * W - 0.5f, (lat / math.PI + 0.5f) * H - 0.5f);
        }

        static void Line(Color32[] px, float3 a, float3 b, Color c, int width, bool dashed)
        {
            const int Steps = 24;
            for (int i = 0; i <= Steps; i++)
            {
                if (dashed && (i / 3) % 2 == 1) continue;
                float2 m = ToMap(math.normalize(math.lerp(a, b, i / (float)Steps)));
                for (int dy = -width; dy <= width; dy++)
                    for (int dx = -width; dx <= width; dx++)
                    {
                        if (dx * dx + dy * dy > width * width) continue;
                        int x = ((int)math.round(m.x) + dx + W) % W, y = (int)math.round(m.y) + dy;
                        if (y < 0 || y >= H) continue;
                        px[y * W + x] = c;
                    }
            }
        }

        static Color Hash(int id)
        {
            uint h = (uint)id * 2654435761u; h ^= h >> 15; h *= 2246822519u; h ^= h >> 13;
            return Color.HSVToRGB((h & 1023) / 1023f, 0.35f + 0.3f * ((h >> 10) & 255) / 255f, 0.6f + 0.3f * ((h >> 18) & 255) / 255f);
        }

        static Color32 RunoffColor(float mm)
        {
            float t = math.saturate(math.log10(math.max(mm, 1f) / 10f) / math.log10(3000f / 10f));   // 10 … 3000 mm/yr
            return t < 0.5f ? Color.Lerp(new Color(0.55f, 0.4f, 0.2f), new Color(0.3f, 0.65f, 0.25f), t * 2f)
                            : Color.Lerp(new Color(0.3f, 0.65f, 0.25f), new Color(0.15f, 0.3f, 0.8f), t * 2f - 1f);
        }

        static void Fill(ref Texture2D tex, Color32[] px)
        {
            if (tex == null)
                tex = new Texture2D(W, H, TextureFormat.RGBA32, false)
                    { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.HideAndDontSave };
            tex.SetPixels32(px); tex.Apply(false);
        }
    }
}
