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
    /// The final planet's formation climate (detail.bin, FINAL_DETAIL_PASS.md §5) as flat map views, for inspection:
    /// - "Formation temperature": mean annual temperature, −40 °C (violet) … 0 °C (white) … +35 °C (red);
    /// - "Warmest month", "Coldest month": the seasonal extremes, on the same colour scale;
    /// - "Precipitation": mean annual precipitation, logarithmic, 50 mm/yr (brown) … 500 (green) … 4000 (blue);
    /// - "Wind & ice": prevailing wind as short strokes (pointing downwind, longer = faster) over the land–sea mask,
    ///   with ice sheets in white.
    /// The coastline (at the sea level the climate used) is drawn in black on all of them.
    /// </summary>
    [InitializeOnLoad]
    static class ClimateMapViews
    {
        const int W = 512, H = 256;
        static Texture2D _temp, _warm, _cold, _precip, _wind;
        static PlanetEnvironment _env; static int _version = -1;

        static ClimateMapViews()
        {
            TectonicsMapOverlay.RegisterView("Formation temperature", p => Get(p) ? _temp : null);
            TectonicsMapOverlay.RegisterView("Warmest month", p => Get(p) ? _warm : null);
            TectonicsMapOverlay.RegisterView("Coldest month", p => Get(p) ? _cold : null);
            TectonicsMapOverlay.RegisterView("Precipitation", p => Get(p) ? _precip : null);
            TectonicsMapOverlay.RegisterView("Wind & ice", p => Get(p) ? _wind : null);
        }

        static bool Get(PlanetTectonicsMesh planet)
        {
            if (planet == null || !planet.IsFinalized) return false;
            var env = planet.GetComponent<PlanetEnvironment>();
            var d = env != null ? env.FinalDetail : null;
            if (d == null || !d.header.hasClimate) return false;
            if (env == _env && env.FinalDetailChanged == _version && _temp != null) return true;
            _env = env; _version = env.FinalDetailChanged;
            Build(planet.FinalSnapshot, d, env.ElevationInputs);
            return true;
        }

        static void Build(GeologicalSnapshot snap, TerrainDescriptors d, ElevationInputs ei)
        {
            var sampler = new GeologySampler(snap);
            var tri = snap.triangles;
            float sea = d.header.climateSeaLevelKm;
            var land = new bool[W * H];
            var pt = new Color32[W * H]; var pp = new Color32[W * H]; var pw = new Color32[W * H];
            var ph = new Color32[W * H]; var pc = new Color32[W * H];
            bool seasons = d.climateWarmestMonthK != null && d.climateColdestMonthK != null;
            for (int y = 0; y < H; y++)
            {
                float lat = ((y + 0.5f) / H - 0.5f) * math.PI;
                for (int x = 0; x < W; x++)
                {
                    float lon = ((x + 0.5f) / W) * 2f * math.PI - math.PI;
                    float3 p = new float3(math.cos(lat) * math.cos(lon), math.sin(lat), math.cos(lat) * math.sin(lon));
                    int k = y * W + x;
                    if (!sampler.Locate(p, out int t, out float3 w)) { pt[k] = pp[k] = pw[k] = ph[k] = pc[k] = new Color32(255, 0, 255, 255); continue; }
                    int a = tri[t * 3], b = tri[t * 3 + 1], c = tri[t * 3 + 2];
                    float I(float[] f) => w.x * f[a] + w.y * f[b] + w.z * f[c];
                    float h = ei != null ? w.x * (ei.baseKm[a] + ei.vertexProfileKm[a]) + w.y * (ei.baseKm[b] + ei.vertexProfileKm[b])
                                         + w.z * (ei.baseKm[c] + ei.vertexProfileKm[c]) : 0f;
                    land[k] = ei == null || h >= sea;
                    pt[k] = TempColor(I(d.climateTemperatureK) - 273.15f);
                    ph[k] = seasons ? TempColor(I(d.climateWarmestMonthK) - 273.15f) : pt[k];
                    pc[k] = seasons ? TempColor(I(d.climateColdestMonthK) - 273.15f) : pt[k];
                    pp[k] = PrecipColor(I(d.climatePrecipitationMmYr));
                    float ice = d.climateIceFraction != null ? I(d.climateIceFraction) : 0f;
                    Color basec = land[k] ? new Color(0.45f, 0.42f, 0.35f) : new Color(0.12f, 0.2f, 0.35f);
                    pw[k] = Color.Lerp(basec, Color.white, ice);
                }
            }
            // wind strokes on a coarse grid
            for (int gy = 5; gy < H; gy += 11)
                for (int gx = 5; gx < W; gx += 11)
                {
                    float lat = ((gy + 0.5f) / H - 0.5f) * math.PI, lon = ((gx + 0.5f) / W) * 2f * math.PI - math.PI;
                    float3 p = new float3(math.cos(lat) * math.cos(lon), math.sin(lat), math.cos(lat) * math.sin(lon));
                    if (!sampler.Locate(p, out int t, out float3 w)) continue;
                    float3 v = w.x * d.climateWindMs[tri[t * 3]] + w.y * d.climateWindMs[tri[t * 3 + 1]] + w.z * d.climateWindMs[tri[t * 3 + 2]];
                    float3 east = FormationClimate.GeographicEast(p);   // map x grows with longitude, i.e. eastward
                    float3 north = math.cross(east, p);
                    float2 m = new float2(math.dot(v, east), math.dot(v, north)) / FormationClimate.BaseWindMs * 6f;   // px
                    for (int s = 0; s <= 8; s++)
                    {
                        float f = s / 8f;
                        int x = (int)math.round(gx + m.x * f), yy = (int)math.round(gy + m.y * f);
                        if (x < 0 || x >= W || yy < 0 || yy >= H) continue;
                        pw[yy * W + x] = s >= 6 ? new Color32(255, 220, 60, 255) : new Color32(230, 230, 230, 255);
                    }
                }
            // coastline
            if (ei != null)
                for (int y = 0; y < H; y++)
                    for (int x = 0; x < W; x++)
                    {
                        int k = y * W + x, r = y * W + (x + 1) % W, u = math.min(H - 1, y + 1) * W + x;
                        if (land[k] != land[r] || land[k] != land[u]) pt[k] = pp[k] = pw[k] = ph[k] = pc[k] = new Color32(0, 0, 0, 255);
                    }
            Fill(ref _temp, pt); Fill(ref _warm, ph); Fill(ref _cold, pc); Fill(ref _precip, pp); Fill(ref _wind, pw);
        }

        static void Fill(ref Texture2D tex, Color32[] px)
        {
            if (tex == null)
                tex = new Texture2D(W, H, TextureFormat.RGBA32, false)
                    { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.HideAndDontSave };
            tex.SetPixels32(px); tex.Apply(false);
        }

        static Color32 TempColor(float c)
        {
            if (c < 0f) return Color.Lerp(new Color(0.35f, 0.1f, 0.55f), Color.white, math.saturate(1f + c / 40f));
            return math.saturate(c / 35f) < 0.5f
                ? Color.Lerp(Color.white, new Color(1f, 0.85f, 0.3f), math.saturate(c / 35f) * 2f)
                : Color.Lerp(new Color(1f, 0.85f, 0.3f), new Color(0.75f, 0.1f, 0.1f), math.saturate(c / 35f) * 2f - 1f);
        }

        static Color32 PrecipColor(float mm)
        {
            float t = math.saturate(math.log10(math.max(mm, 1f) / 50f) / math.log10(4000f / 50f));   // 50 … 4000 mm/yr
            return t < 0.5f ? Color.Lerp(new Color(0.55f, 0.4f, 0.2f), new Color(0.3f, 0.65f, 0.25f), t * 2f)
                            : Color.Lerp(new Color(0.3f, 0.65f, 0.25f), new Color(0.15f, 0.3f, 0.8f), t * 2f - 1f);
        }
    }
}
