using System.Collections.Generic;
using System.IO;
using System.Text;
using PlanetGen.Surface;
using PlanetGen.Surface.Detail;
using PlanetGen.Tectonics;
using PlanetGen.Tectonics.MeshSim;
using Unity.Mathematics;
using UnityEngine;

namespace PlanetGen.World.EditorTools
{
    /// <summary>
    /// Terrain comparison (FINAL_DETAIL_PASS.md §4.4): hillshaded patches of Earth's measured relief (named ranges)
    /// beside patches of a generated planet's elevation function (centred on its terrain styles), with roughness
    /// statistics: height spread, the mean height difference at 8 / 32 / 128 km and the Hurst exponent between them,
    /// the mean slope at the pixel scale. From scripts: <see cref="Run"/>. Loads worlds (blocks the editor).
    /// </summary>
    public static class TerrainCompare
    {
        public const int Px = 200;              // pixels per patch side
        public const float KmPerPx = 8f;        // ~ the measured relief's own resolution (~9 km)
        public const float ShadeExaggeration = 8f;

        public static readonly (string name, float lat, float lon)[] EarthPatches =
        {
            ("Himalaya", 29.5f, 84f), ("Tibet", 33f, 88f), ("Andes", -20f, -68f), ("Rockies", 42f, -110f),
            ("Appalachians", 37.5f, -80f), ("Canadian Shield", 52f, -80f), ("Basin and Range", 39.5f, -116.5f),
            ("East African Rift", 0f, 36.5f), ("Norway coast", 63f, 9f), ("Sahara platform", 22f, 10f),
        };

        public static readonly TerrainStyle[] Styles =
        {
            TerrainStyle.YoungOrogen, TerrainStyle.Plateau, TerrainStyle.ContinentalArc, TerrainStyle.OldOrogen,
            TerrainStyle.Shield, TerrainStyle.Platform, TerrainStyle.Rift, TerrainStyle.StrikeSlip,
        };

        /// <summary>Renders the Earth patches and the generated world's style patches into folder (PNG per patch, a
        /// contact sheet per world and stats.csv). Returns the stats table.</summary>
        public static string Run(string generatedWorld, string folder, int octaves = 12, int versionOverride = 0)
        {
            Directory.CreateDirectory(folder);
            var planet = Object.FindAnyObjectByType<PlanetTectonicsMesh>();
            var sb = new StringBuilder("source,patch,lat,lon,heightSdKm,d8Km,d32Km,d128Km,hurst,meanSlopeDeg,landShare\n");

            // Earth: the measured relief
            PlanetFinalizer.Load(planet, Path.Combine(WorldStore.Root, "Earth (measured baseline)"));
            var relief = MeasuredRelief.For(planet.FinalSnapshot);
            double rE = planet.FinalSnapshot.header.physicalRadiusKm;
            var earthTiles = new List<Color32[]>();
            foreach (var p in EarthPatches)
            {
                var c = Dir(p.lat, p.lon);
                var h = Patch(c, rE, d => (float)relief.SampleKm(d));
                earthTiles.Add(Shade(h, 0f));
                sb.AppendLine(Stats("Earth", p.name, p.lat, p.lon, h, 0f));
            }
            Sheet(earthTiles, Path.Combine(folder, "earth.png"));

            // the generated world, at its terrain styles
            PlanetFinalizer.Load(planet, Path.Combine(WorldStore.Root, generatedWorld));
            var env = planet.GetComponent<PlanetEnvironment>();
            var s = planet.FinalSnapshot; var fd = env.FinalDetail;
            var terrain = env.Terrain;
            if (versionOverride > 0) { terrain.version = versionOverride; env.LockTerrain(terrain); }
            var fn = new ElevationFunction(new GeologySampler(s), terrain, env.ElevationInputs);
            float sea = env.SeaLevelKm;
            var genTiles = new List<Color32[]>();
            foreach (var st in Styles)
            {
                // a typical patch: the land vertex of this style at the 75th percentile of its relief amplitude
                var cand = new List<int>();
                for (int i = 0; i < s.VertexCount; i++)
                    if (fd.terrainStyle[i] == (byte)st && env.ElevationInputs.baseKm[i] > sea) cand.Add(i);
                cand.Sort((a, b) => fd.reliefAmplitudeKm[a].CompareTo(fd.reliefAmplitudeKm[b]));
                int best = cand.Count > 0 ? cand[(int)(0.75f * (cand.Count - 1))] : -1;
                if (best < 0) { sb.AppendLine($"generated,{st},,,,,,,,,"); continue; }
                var c = math.normalize((double3)s.position[best]);
                var h = Patch(c, fn.RadiusKm, d => (float)fn.ElevationKm(d, octaves));
                genTiles.Add(Shade(h, sea));
                float la = math.degrees((float)math.asin(c.y)), lo = math.degrees((float)math.atan2(c.z, c.x));
                sb.AppendLine(Stats("generated", st.ToString(), la, lo, h, sea));
            }
            Sheet(genTiles, Path.Combine(folder, "generated.png"));
            File.WriteAllText(Path.Combine(folder, "stats.csv"), sb.ToString());
            return sb.ToString();
        }

        /// <summary>Renders regions of the planet shown (centres in degrees), each as two hillshaded panels: the version 6
        /// base with its valleys, and the whole elevation function at <paramref name="octaves"/>. One row per centre.</summary>
        public static void RenderRegions(string file, (float lat, float lon)[] centres, int px = 450, float kmPerPx = 6f, int octaves = 12)
        {
            var planet = Object.FindAnyObjectByType<PlanetTectonicsMesh>();
            var env = planet.GetComponent<PlanetEnvironment>();
            var I = env.ElevationInputs;
            var fn = new ElevationFunction(new GeologySampler(planet.FinalSnapshot), env.Terrain, I);
            float R = (float)fn.RadiusKm, sea = env.SeaLevelKm;
            System.Func<double3, float>[] modes =
            {
                d =>
                {
                    fn.Locate(d, out int t, out double3 _);
                    float b = ElevationV6.BaseKm((float3)d, t, I, R, out int tw, out _, out _, out float3 q);
                    return b - ElevationV6.ValleyKm(q, tw, I, R, out _);
                },
                d => (float)fn.ElevationKm(d, octaves),
            };
            RenderPanels(file, centres, modes, R, sea, px, kmPerPx);
        }

        /// <summary>Hillshaded panels: one row per centre (degrees), one column per height function (km of a unit
        /// direction). Used by RenderRegions and the erosion prototype.</summary>
        public static void RenderPanels(string file, (float lat, float lon)[] centres, System.Func<double3, float>[] modes,
                                        float R, float sea, int px = 450, float kmPerPx = 6f)
        {
            int W = px * modes.Length + 4 * (modes.Length - 1), H = px * centres.Length + 4 * (centres.Length - 1);
            var tex = new Texture2D(W, H, TextureFormat.RGBA32, false);
            var pix = new Color32[W * H];
            for (int ci = 0; ci < centres.Length; ci++)
            {
                double3 c = Dir(centres[ci].lat, centres[ci].lon);
                double3 east = math.normalize(math.cross(c, new double3(0, 1, 0))), north = math.cross(east, c);
                for (int mi = 0; mi < modes.Length; mi++)
                {
                    var h = new float[px * px]; var f = modes[mi];
                    System.Threading.Tasks.Parallel.For(0, px, y =>
                    {
                        for (int x = 0; x < px; x++)
                        {
                            double u = (x - px / 2 + 0.5) * kmPerPx / R, v = (y - px / 2 + 0.5) * kmPerPx / R;
                            h[y * px + x] = f(math.normalize(c + u * east + v * north));
                        }
                    });
                    for (int y = 0; y < px; y++)
                        for (int x = 0; x < px; x++)
                        {
                            float gx = (h[y * px + math.min(x + 1, px - 1)] - h[y * px + math.max(x - 1, 0)]) / (2f * kmPerPx);
                            float gy = (h[math.min(y + 1, px - 1) * px + x] - h[math.max(y - 1, 0) * px + x]) / (2f * kmPerPx);
                            float3 nrm = math.normalize(new float3(-gx * 10f, -gy * 10f, 1f));
                            float lit = 0.3f + 0.7f * math.saturate(math.dot(nrm, math.normalize(new float3(-1f, 1f, 1.2f))));
                            float v2 = h[y * px + x] - sea;
                            float3 col = v2 < 0f ? math.lerp(new float3(0.55f, 0.7f, 0.85f), new float3(0.1f, 0.2f, 0.45f), math.saturate(-v2 / 4f))
                                : v2 < 1f ? math.lerp(new float3(0.35f, 0.55f, 0.3f), new float3(0.75f, 0.7f, 0.45f), v2)
                                : v2 < 3f ? math.lerp(new float3(0.75f, 0.7f, 0.45f), new float3(0.55f, 0.4f, 0.3f), (v2 - 1f) / 2f)
                                : math.lerp(new float3(0.55f, 0.4f, 0.3f), new float3(0.95f, 0.95f, 0.95f), math.saturate((v2 - 3f) / 2.5f));
                            if (v2 >= 0f) col *= lit;
                            int X = mi * (px + 4) + x, Y = (centres.Length - 1 - ci) * (px + 4) + y;
                            pix[Y * W + X] = new Color32((byte)(255 * col.x), (byte)(255 * col.y), (byte)(255 * col.z), 255);
                        }
                }
            }
            tex.SetPixels32(pix); tex.Apply();
            File.WriteAllBytes(file, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
        }

        /// <summary>A Px × Px patch of a height function at c: its roughness statistics (a CSV row as in stats.csv) and
        /// its hillshaded tile.</summary>
        public static string PatchStats(string src, string name, double3 c, double radiusKm, System.Func<double3, float> sample,
                                        float sea, out Color32[] tile)
        {
            var h = Patch(c, radiusKm, sample);
            tile = Shade(h, sea);
            float la = math.degrees((float)math.asin(c.y)), lo = math.degrees((float)math.atan2(c.z, c.x));
            return Stats(src, name, la, lo, h, sea);
        }

        /// <summary>Contact sheet of tiles (5 per row).</summary>
        public static void SaveSheet(List<Color32[]> tiles, string path) => Sheet(tiles, path);

        public static double3 Dir(float lat, float lon)
        {
            double la = math.radians(lat), lo = math.radians(lon);
            return new double3(math.cos(la) * math.cos(lo), math.sin(la), math.cos(la) * math.sin(lo));
        }

        /// <summary>Heights (km) on a gnomonic patch centred on c, x east and y north, Px × Px at KmPerPx.</summary>
        static float[] Patch(double3 c, double radiusKm, System.Func<double3, float> sample)
        {
            double3 east = math.normalize(math.cross(c, new double3(0, 1, 0)));
            if (!math.all(math.isfinite(east))) east = new double3(1, 0, 0);
            double3 north = math.cross(east, c);
            var h = new float[Px * Px];
            System.Threading.Tasks.Parallel.For(0, Px, y =>
            {
                for (int x = 0; x < Px; x++)
                {
                    double u = (x - Px / 2 + 0.5) * KmPerPx / radiusKm, v = (y - Px / 2 + 0.5) * KmPerPx / radiusKm;
                    h[y * Px + x] = sample(math.normalize(c + u * east + v * north));
                }
            });
            return h;
        }

        static string Stats(string src, string name, float lat, float lon, float[] h, float sea)
        {
            double sum = 0, sum2 = 0; int land = 0;
            foreach (float v in h) { sum += v; sum2 += v * v; if (v > sea) land++; }
            double mean = sum / h.Length, sd = math.sqrt(math.max(sum2 / h.Length - mean * mean, 0));
            double D(int lag)
            {
                double acc = 0; int k = 0;
                for (int y = 0; y < Px; y++)
                    for (int x = 0; x + lag < Px; x++) { acc += math.abs(h[y * Px + x + lag] - h[y * Px + x]); k++; }
                for (int y = 0; y + lag < Px; y++)
                    for (int x = 0; x < Px; x++) { acc += math.abs(h[(y + lag) * Px + x] - h[y * Px + x]); k++; }
                return acc / math.max(k, 1);
            }
            double d8 = D(1), d32 = D(4), d128 = D(16);
            double hurst = math.log(math.max(d128, 1e-6) / math.max(d8, 1e-6)) / math.log(16.0);
            double slope = 0; int ks = 0;
            for (int y = 1; y < Px - 1; y++)
                for (int x = 1; x < Px - 1; x++)
                {
                    float gx = (h[y * Px + x + 1] - h[y * Px + x - 1]) / (2f * KmPerPx);
                    float gy = (h[(y + 1) * Px + x] - h[(y - 1) * Px + x]) / (2f * KmPerPx);
                    slope += math.degrees(math.atan(math.sqrt(gx * gx + gy * gy))); ks++;
                }
            return $"{src},{name},{lat:0.0},{lon:0.0},{sd:0.000},{d8:0.000},{d32:0.000},{d128:0.000},{hurst:0.00},{slope / ks:0.00},{(double)land / h.Length:0.00}";
        }

        static Color32[] Shade(float[] h, float sea)
        {
            var px = new Color32[Px * Px];
            float3 light = math.normalize(new float3(-1f, 1f, 1.2f));
            for (int y = 0; y < Px; y++)
                for (int x = 0; x < Px; x++)
                {
                    float v = h[y * Px + x] - sea;
                    float gx = (h[y * Px + math.min(x + 1, Px - 1)] - h[y * Px + math.max(x - 1, 0)]) / (2f * KmPerPx);
                    float gy = (h[math.min(y + 1, Px - 1) * Px + x] - h[math.max(y - 1, 0) * Px + x]) / (2f * KmPerPx);
                    float3 nrm = math.normalize(new float3(-gx * ShadeExaggeration, -gy * ShadeExaggeration, 1f));
                    float lit = 0.35f + 0.65f * math.saturate(math.dot(nrm, light));
                    float3 col = v < 0f
                        ? math.lerp(new float3(0.55f, 0.7f, 0.85f), new float3(0.1f, 0.2f, 0.45f), math.saturate(-v / 4f))
                        : v < 1f ? math.lerp(new float3(0.35f, 0.55f, 0.3f), new float3(0.75f, 0.7f, 0.45f), v)
                        : v < 3f ? math.lerp(new float3(0.75f, 0.7f, 0.45f), new float3(0.55f, 0.4f, 0.3f), (v - 1f) / 2f)
                        : math.lerp(new float3(0.55f, 0.4f, 0.3f), new float3(0.95f, 0.95f, 0.95f), math.saturate((v - 3f) / 2.5f));
                    if (v >= 0f) col *= lit;
                    px[y * Px + x] = new Color32((byte)(255 * col.x), (byte)(255 * col.y), (byte)(255 * col.z), 255);
                }
            return px;
        }

        static void Sheet(List<Color32[]> tiles, string path)
        {
            if (tiles.Count == 0) return;
            const int cols = 5, gap = 4;
            int rows = (tiles.Count + cols - 1) / cols;
            int W = cols * Px + (cols - 1) * gap, H = rows * Px + (rows - 1) * gap;
            var tex = new Texture2D(W, H, TextureFormat.RGBA32, false);
            var bg = new Color32[W * H];
            for (int i = 0; i < bg.Length; i++) bg[i] = new Color32(20, 20, 20, 255);
            tex.SetPixels32(bg);
            for (int t = 0; t < tiles.Count; t++)
            {
                int cx = (t % cols) * (Px + gap), cy = H - Px - (t / cols) * (Px + gap);
                tex.SetPixels32(cx, cy, Px, Px, tiles[t]);
            }
            tex.Apply();
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
        }
    }
}
