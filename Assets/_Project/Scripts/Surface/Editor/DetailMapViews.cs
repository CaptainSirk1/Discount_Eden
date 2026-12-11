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
    /// The final planet's terrain descriptors (detail.bin, FINAL_DETAIL_PASS.md §4.2) as flat map views: "Terrain style",
    /// "Relief amplitude", "Grain". For inspection and tuning. Rasterised through the contract sampler once per final
    /// planet (style from the corner with the largest weight; relief interpolated; grain as an axial direction).
    ///
    /// Grain colours: hue = grain direction (axial, so a direction and its opposite share a hue): red = east–west,
    /// yellow-green = NE–SW, cyan = north–south, violet = NW–SE; brightness = strength.
    /// </summary>
    [InitializeOnLoad]
    static class DetailMapViews
    {
        const int W = 512, H = 256;
        static Texture2D _style, _relief, _grain, _plates;
        static PlanetEnvironment _env; static int _version = -1;

        static DetailMapViews()
        {
            TectonicsMapOverlay.RegisterView("Terrain style", p => Get(p) ? _style : null);
            TectonicsMapOverlay.RegisterView("Relief amplitude", p => Get(p) ? _relief : null);
            TectonicsMapOverlay.RegisterView("Grain", p => Get(p) ? _grain : null);
            TectonicsMapOverlay.RegisterView("Plates & features", p => Get(p) ? _plates : null);
        }

        static bool Get(PlanetTectonicsMesh planet)
        {
            if (planet == null || !planet.IsFinalized) return false;
            var env = planet.GetComponent<PlanetEnvironment>();
            var d = env != null ? env.FinalDetail : null;
            if (d == null) return false;
            if (env == _env && env.FinalDetailChanged == _version && _style != null) return true;
            _env = env; _version = env.FinalDetailChanged;
            Build(planet.FinalSnapshot, d);
            return true;
        }

        static void Build(GeologicalSnapshot snap, TerrainDescriptors d)
        {
            var sampler = new GeologySampler(snap);
            var tri = snap.triangles;
            var ps = new Color32[W * H]; var pr = new Color32[W * H]; var pg = new Color32[W * H]; var pp = new Color32[W * H];
            for (int y = 0; y < H; y++)
            {
                float lat = ((y + 0.5f) / H - 0.5f) * math.PI;
                for (int x = 0; x < W; x++)
                {
                    float lon = ((x + 0.5f) / W) * 2f * math.PI - math.PI;
                    float3 p = new float3(math.cos(lat) * math.cos(lon), math.sin(lat), math.cos(lat) * math.sin(lon));
                    int k = y * W + x;
                    if (!sampler.Locate(p, out int t, out float3 w)) { ps[k] = pr[k] = pg[k] = pp[k] = new Color32(255, 0, 255, 255); continue; }
                    int a = tri[t * 3], b = tri[t * 3 + 1], c = tri[t * 3 + 2];
                    int top = w.x >= w.y && w.x >= w.z ? a : w.y >= w.z ? b : c;
                    ps[k] = StyleColor((TerrainStyle)d.terrainStyle[top]);
                    float rel = w.x * d.reliefAmplitudeKm[a] + w.y * d.reliefAmplitudeKm[b] + w.z * d.reliefAmplitudeKm[c];
                    pr[k] = ReliefColor(rel);
                    pg[k] = GrainColor(p, d.fabricDirection[top], d.fabricStrength[top]);
                    pp[k] = PlateColor(d.plate[top], snap.crustThicknessKm[top] > 0.5f * (snap.header.oceanicThicknessKm + snap.header.continentalThicknessKm));
                }
            }
            foreach (var f in d.features)
            {
                var col = FeatureColor(f.type);
                for (int i = 0; i + 1 < f.points.Count; i++) Line(pp, (float3)f.points[i], (float3)f.points[i + 1], col);
            }
            Fill(ref _style, ps); Fill(ref _relief, pr); Fill(ref _grain, pg); Fill(ref _plates, pp);
        }

        static void Fill(ref Texture2D tex, Color32[] px)
        {
            if (tex == null)
                tex = new Texture2D(W, H, TextureFormat.RGBA32, false)
                { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.HideAndDontSave };
            tex.SetPixels32(px); tex.Apply(false);
        }

        /// <summary>Colours of the terrain styles (the legend in FINAL_DETAIL_PASS.md §4.2.1).</summary>
        public static Color32 StyleColor(TerrainStyle s) => s switch
        {
            TerrainStyle.AbyssalPlain => new Color32(20, 30, 80, 255),
            TerrainStyle.AbyssalHills => new Color32(40, 80, 160, 255),
            TerrainStyle.SpreadingRidge => new Color32(90, 220, 255, 255),
            TerrainStyle.FractureZone => new Color32(150, 120, 255, 255),
            TerrainStyle.Trench => new Color32(5, 5, 20, 255),
            TerrainStyle.IslandArc => new Color32(255, 90, 160, 255),
            TerrainStyle.Seamounts => new Color32(255, 230, 90, 255),
            TerrainStyle.Shield => new Color32(150, 120, 90, 255),
            TerrainStyle.Platform => new Color32(200, 190, 140, 255),
            TerrainStyle.YoungOrogen => new Color32(220, 40, 30, 255),
            TerrainStyle.Plateau => new Color32(255, 140, 30, 255),
            TerrainStyle.OldOrogen => new Color32(130, 60, 50, 255),
            TerrainStyle.ContinentalArc => new Color32(255, 60, 200, 255),
            TerrainStyle.Rift => new Color32(60, 200, 80, 255),
            TerrainStyle.StrikeSlip => new Color32(180, 255, 120, 255),
            _ => new Color32(255, 0, 255, 255),
        };

        static Color32 PlateColor(int plate, bool continental)
        {
            uint h = (uint)plate * 2654435761u;
            var c = Color.HSVToRGB((h >> 8) % 360 / 360f, 0.45f, continental ? 0.55f : 0.32f);
            return c;
        }

        /// <summary>Colours of the feature types (the legend in FINAL_DETAIL_PASS.md §4.1.1).</summary>
        public static Color32 FeatureColor(FeatureType t) => t switch
        {
            FeatureType.RidgeSegment => new Color32(80, 230, 255, 255),
            FeatureType.Transform => new Color32(255, 230, 40, 255),
            FeatureType.FractureZone => new Color32(150, 150, 60, 255),
            FeatureType.Trench => new Color32(0, 0, 0, 255),
            FeatureType.VolcanicArc => new Color32(255, 110, 190, 255),
            FeatureType.CollisionCrest => new Color32(255, 40, 30, 255),
            FeatureType.Rift => new Color32(40, 200, 70, 255),
            FeatureType.StrikeSlipFault => new Color32(170, 255, 140, 255),
            _ => new Color32(255, 255, 255, 255),
        };

        static float2 ToMap(float3 p)
        {
            p = math.normalize(p);
            float lon = math.atan2(p.z, p.x), lat = math.asin(math.clamp(p.y, -1f, 1f));
            return new float2((lon + math.PI) / (2f * math.PI) * W - 0.5f, (lat / math.PI + 0.5f) * H - 0.5f);
        }

        static void Line(Color32[] px, float3 a, float3 b, Color32 c)
        {
            float2 pa = ToMap(a), pb = ToMap(b);
            if (math.abs(pa.x - pb.x) > W * 0.5f) return;            // crosses the date line: skip the segment
            int steps = (int)math.ceil(math.max(math.abs(pb.x - pa.x), math.abs(pb.y - pa.y))) + 1;
            for (int s = 0; s <= steps; s++)
            {
                float2 q = math.lerp(pa, pb, s / (float)steps);
                int x = (int)math.round(q.x), y = (int)math.round(q.y);
                if (x >= 0 && x < W && y >= 0 && y < H) px[y * W + x] = c;
            }
        }

        static Color32 ReliefColor(float km)
        {
            float t = Mathf.Clamp01(Mathf.Log10(math.max(km, 0.01f) / 0.01f) / 2.6f);   // 10 m … ~4 km, logarithmic
            return t < 0.5f ? Color.Lerp(new Color(0.05f, 0.05f, 0.15f), new Color(0.2f, 0.6f, 0.3f), t * 2f)
                            : Color.Lerp(new Color(0.2f, 0.6f, 0.3f), new Color(1f, 0.95f, 0.8f), (t - 0.5f) * 2f);
        }

        static Color32 GrainColor(float3 p, float3 dir, float strength)
        {
            float3 n = math.normalize(p);
            float3 east = math.normalizesafe(math.cross(new float3(0, 1, 0), n), new float3(1, 0, 0));
            float3 north = math.cross(n, east);
            float ang = math.atan2(math.dot(dir, north), math.dot(dir, east));      // −π … π
            float hue = math.frac(ang / math.PI);                                     // axial: θ and θ+π share a hue
            var c = Color.HSVToRGB(hue, 0.85f, 0.15f + 0.85f * math.saturate(strength));
            return c;
        }
    }
}
