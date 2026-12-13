using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using PlanetGen.Tectonics;
using Unity.Mathematics;
using UnityEngine;

namespace PlanetGen.Surface.Detail
{
    /// <summary>
    /// Geological terrain style of a vertex (Docs/World/FINAL_DETAIL_PASS.md §4.2, Experimental). Independent of sea
    /// level: whether a place is submerged is decided at runtime from the elevation function and the sea level.
    /// Values are stored in detail.bin: append new ones, never renumber.
    /// </summary>
    public enum TerrainStyle : byte
    {
        AbyssalPlain = 0,        // old ocean floor, sediment-smoothed
        AbyssalHills = 1,        // young ocean floor, hills parallel to the ridge it formed at
        SpreadingRidge = 2,      // active divergent boundary in ocean crust
        FractureZone = 3,        // oceanic transform
        Trench = 4,              // oceanic subduction boundary
        IslandArc = 5,           // volcanic arc on ocean crust
        Seamounts = 6,           // hotspot volcanism on ocean crust
        Shield = 7,              // stable continent, exposed crystalline basement (eroded old belts)
        Platform = 8,            // stable continent under sedimentary cover
        YoungOrogen = 9,         // active or recent mountain belt
        Plateau = 10,            // young orogen on very thick crust (Tibet-like)
        OldOrogen = 11,          // eroded mountain belt (Appalachian-like)
        ContinentalArc = 12,     // volcanic arc on continental crust (Andean)
        Rift = 13,               // continental divergent boundary
        StrikeSlip = 14,         // continental transform
    }

    [Serializable]
    public class TerrainDescriptorHeader
    {
        public const string CurrentContractVersion = "0.7.0";   // 0.3.0: formation climate; 0.4.0: seasons, orbit, ice mass balance; 0.5.0: erosion and margins; 0.6.0: hydrology; 0.7.0: sea surface and sea ice   // Experimental until the detail pass is approved
        public string contractVersion = CurrentContractVersion;
        /// <summary>Older contract versions this build reads as they are: 0.5.0 only added optional sections
        /// (hasMargins is false in a 0.4.0 file); so did 0.6.0 (hasHydrology is false before it) and 0.7.0
        /// (hasSeaSurface is false before it).</summary>
        public static readonly string[] ReadableContractVersions = { "0.4.0", "0.5.0", "0.6.0", CurrentContractVersion };
        /// <summary>The geology this was computed from (vertex order is the geology's).</summary>
        public int vertexCount;
        public string geologyStateHash;   // GeologicalHeader.stateHash
        public float geologyTimeMyr;
        public int plateCount, featureCount;
        /// <summary>Formation climate (FINAL_DETAIL_PASS.md §5): whether it is present, the sea level it used (km), its
        /// global mean temperature (K), circulation cells per hemisphere, and whether an ice field exists.</summary>
        public bool hasClimate;
        public float climateSeaLevelKm, climateMeanTempK;
        public int climateCells;
        public bool hasIce;
        /// <summary>Contract 0.7.0: the formation climate's sea surface (climate.seaSurfaceK, climate.seaIceFraction).</summary>
        public bool hasSeaSurface;
        /// <summary>Erosion and margins (FINAL_DETAIL_PASS.md §4.3, elevation function version 4): whether present, the
        /// sea level they were solved at (km), and the volumes moved (km³; eroded is crust, the rest bulk sediment).</summary>
        public bool hasMargins;
        public float marginSeaLevelKm, erodedKm3, depositedKm3, subductedKm3, stretchedKm3;
        /// <summary>Hydrology (FINAL_DETAIL_PASS.md §6.3): whether present; the sea level the lakes were balanced at and
        /// the drainage base routes reach (km); the trunk threshold (km²); breaching depth (km) and size (vertices); and
        /// the runoff constants used (Budyko w, mm per °C-month, open-water factor), so derived discharge is
        /// reproducible.</summary>
        public bool hasHydrology;
        public float hydroSeaLevelKm, hydroDrainageBaseKm, hydroTrunkKm2, hydroBreachDepthKm;
        public int hydroBreachMinVertices;
        public float hydroBudykoW, hydroPetMmPerDegreeMonth, hydroOpenWaterPetFactor;
        public int depressionCount;
    }

    /// <summary>
    /// Per-vertex terrain descriptors from the final detailing pass (FINAL_DETAIL_PASS.md §4.2, step 2a): what the
    /// elevation function and finer LODs read instead of the raw geological indices. Vertex order and mesh are the
    /// geology's. Saved as detail.bin.
    /// </summary>
    public sealed class TerrainDescriptors
    {
        public TerrainDescriptorHeader header = new TerrainDescriptorHeader();
        /// <summary>Envelope of local relief (peak to valley over a few tens of km), km.</summary>
        public float[] reliefAmplitudeKm;
        /// <summary>Unit tangent: the grain of the terrain (ridges and valleys run along it). Sign arbitrary.</summary>
        public float3[] fabricDirection;
        /// <summary>0 = no grain (isotropic), 1 = strongly linear.</summary>
        public float[] fabricStrength;
        public byte[] terrainStyle;
        /// <summary>Current full spreading rate at divergent boundaries, mm/yr (= km/Myr); 0 elsewhere.</summary>
        public float[] spreadingRateMmYr;
        /// <summary>Rigid plate of each vertex, fitted to the final velocities (index into <see cref="plateEuler"/>).</summary>
        public int[] plate;
        /// <summary>Per plate: Euler (angular velocity) vector, rad/Myr; surface velocity at unit position p = cross(ω, p).</summary>
        public float3[] plateEuler;
        /// <summary>Feature polylines on the unit sphere (ridges, transforms, fracture zones, trenches, arcs, ...).</summary>
        public List<TerrainFeature> features = new List<TerrainFeature>();

        // ---- formation climate (§5): coarse annual means that shaped the terrain and drainage; not the gameplay climate
        /// <summary>Mean annual temperature, K; and the warmest and coldest month's means, K.</summary>
        public float[] climateTemperatureK, climateWarmestMonthK, climateColdestMonthK;
        /// <summary>Mean annual precipitation, mm/yr; and the rate in each season (from the northern spring equinox:
        /// northern spring, summer, autumn, winter), mm/yr.</summary>
        public float[] climatePrecipitationMmYr;
        public float4[] climatePrecipitationSeasonMmYr;
        /// <summary>Prevailing surface wind, tangent vector, m/s.</summary>
        public float3[] climateWindMs;
        /// <summary>Land fraction under ice sheets (0 … 1); null when no ice is possible on the planet.</summary>
        public float[] climateIceFraction;
        /// <summary>Contract 0.7.0 (header.hasSeaSurface): ocean vertices (below climateSeaLevelKm) only, 0 elsewhere:
        /// yearly-mean sea-surface temperature, K, and the share of the year under sea ice (0 … 1). Over the ocean the
        /// climate temperatures above are the air's.</summary>
        public float[] climateSeaSurfaceK, climateSeaIceFraction;

        // ---- erosion and margins (§4.3; version 4): the geology's crust thickness stays as tectonics left it; consumers
        // that need the eroded surface add these
        /// <summary>Change of crust thickness from margin stretching and erosion, km (negative = removed).</summary>
        public float[] crustChangeKm;
        /// <summary>Sediment deposited on top of the crust, km (bulk).</summary>
        public float[] sedimentKm;
        /// <summary><see cref="MarginType"/> of vertices near a continent's edge.</summary>
        public byte[] marginType;

        // ---- hydrology (§6.3): the fixed drainage graph; catchment, discharge and trunks are derived (Hydrology.Derive)
        /// <summary>Downstream neighbour of each vertex; −1 for sinks (ocean below the drainage base).</summary>
        public int[] hydroReceiver;
        /// <summary>Closed depression each vertex lies in (below its spill level), −1 = none.</summary>
        public int[] hydroDepression;
        /// <summary>Per depression: the rim vertex it spills to, its spill level (km), the formation lake level (km;
        /// NaN = no lake) and its <see cref="DepressionKind"/>.</summary>
        public int[] depressionOutlet;
        public float[] depressionSpillKm, depressionLakeKm;
        public byte[] depressionKind;

        public int VertexCount => reliefAmplitudeKm?.Length ?? 0;

        public string Validate(int vertexCount)
        {
            string Check(Array a, string name) => a == null ? name + " missing" : a.Length != vertexCount ? $"{name} has {a.Length} entries, not {vertexCount}" : null;
            return Check(reliefAmplitudeKm, nameof(reliefAmplitudeKm)) ?? Check(fabricDirection, nameof(fabricDirection))
                ?? Check(fabricStrength, nameof(fabricStrength)) ?? Check(terrainStyle, nameof(terrainStyle))
                ?? Check(spreadingRateMmYr, nameof(spreadingRateMmYr)) ?? Check(plate, nameof(plate))
                ?? (plateEuler == null || plateEuler.Length != header.plateCount ? "plateEuler does not match plateCount" : null)
                ?? (features == null || features.Count != header.featureCount ? "features do not match featureCount" : null)
                ?? (header.hasClimate ? Check(climateTemperatureK, nameof(climateTemperatureK))
                    ?? Check(climateWarmestMonthK, nameof(climateWarmestMonthK)) ?? Check(climateColdestMonthK, nameof(climateColdestMonthK))
                    ?? Check(climatePrecipitationSeasonMmYr, nameof(climatePrecipitationSeasonMmYr))
                    ?? Check(climatePrecipitationMmYr, nameof(climatePrecipitationMmYr)) ?? Check(climateWindMs, nameof(climateWindMs)) : null)
                ?? (header.hasIce ? Check(climateIceFraction, nameof(climateIceFraction)) : null)
                ?? (header.hasSeaSurface ? Check(climateSeaSurfaceK, nameof(climateSeaSurfaceK))
                    ?? Check(climateSeaIceFraction, nameof(climateSeaIceFraction)) : null)
                ?? (header.hasMargins ? Check(crustChangeKm, nameof(crustChangeKm)) ?? Check(sedimentKm, nameof(sedimentKm))
                    ?? Check(marginType, nameof(marginType)) : null)
                ?? (header.hasHydrology ? Check(hydroReceiver, nameof(hydroReceiver)) ?? Check(hydroDepression, nameof(hydroDepression))
                    ?? (depressionOutlet == null || depressionSpillKm == null || depressionLakeKm == null || depressionKind == null
                        || depressionOutlet.Length != header.depressionCount || depressionSpillKm.Length != header.depressionCount
                        || depressionLakeKm.Length != header.depressionCount || depressionKind.Length != header.depressionCount
                        ? "depression table does not match depressionCount" : null) : null);
        }
    }

    /// <summary>detail.bin: <see cref="TerrainDescriptors"/> in the shared section container (magic "DEDETAIL").</summary>
    public static class DetailFile
    {
        public const int FormatVersion = 1;
        static readonly byte[] Magic = Encoding.ASCII.GetBytes("DEDETAIL");

        public static void Write(string path, TerrainDescriptors d)
        {
            string err = d.Validate(d.header.vertexCount);
            if (err != null) throw new InvalidDataException("terrain descriptors are inconsistent: " + err);
            var w = new SectionWriter();
            w.AddUtf8("header", JsonUtility.ToJson(d.header, true));
            w.Add(nameof(d.reliefAmplitudeKm), SectionType.Float, d.reliefAmplitudeKm);
            w.Add(nameof(d.fabricDirection), SectionType.Float3, d.fabricDirection);
            w.Add(nameof(d.fabricStrength), SectionType.Float, d.fabricStrength);
            w.Add(nameof(d.terrainStyle), SectionType.Byte, d.terrainStyle);
            w.Add(nameof(d.spreadingRateMmYr), SectionType.Float, d.spreadingRateMmYr);
            w.Add(nameof(d.plate), SectionType.Int, d.plate);
            w.Add("plates.euler", SectionType.Float3, d.plateEuler);
            int F = d.features.Count, total = 0;
            foreach (var f in d.features) total += f.points.Count;
            var type = new byte[F]; var pol = new byte[F]; var pl = new int[2 * F]; var start = new int[F + 1];
            var pts = new float3[total]; var rate = new float[total];
            for (int i = 0, k = 0; i < F; i++)
            {
                var f = d.features[i];
                type[i] = (byte)f.type; pol[i] = unchecked((byte)f.polarity); pl[2 * i] = f.plateA; pl[2 * i + 1] = f.plateB;
                start[i] = k;
                for (int j = 0; j < f.points.Count; j++, k++) { pts[k] = (float3)f.points[j]; rate[k] = f.rate[j]; }
                start[i + 1] = k;
            }
            w.Add("features.type", SectionType.Byte, type);
            w.Add("features.polarity", SectionType.Byte, pol);
            w.Add("features.plates", SectionType.Int, pl);
            w.Add("features.start", SectionType.Int, start);
            w.Add("features.points", SectionType.Float3, pts);
            w.Add("features.rate", SectionType.Float, rate);
            if (d.header.hasClimate)
            {
                w.Add("climate.temperatureK", SectionType.Float, d.climateTemperatureK);
                w.Add("climate.warmestMonthK", SectionType.Float, d.climateWarmestMonthK);
                w.Add("climate.coldestMonthK", SectionType.Float, d.climateColdestMonthK);
                w.Add("climate.precipitationSeasonMmYr", SectionType.Float4, d.climatePrecipitationSeasonMmYr);
                w.Add("climate.precipitationMmYr", SectionType.Float, d.climatePrecipitationMmYr);
                w.Add("climate.windMs", SectionType.Float3, d.climateWindMs);
                if (d.header.hasIce) w.Add("climate.iceFraction", SectionType.Float, d.climateIceFraction);
                if (d.header.hasSeaSurface)
                {
                    w.Add("climate.seaSurfaceK", SectionType.Float, d.climateSeaSurfaceK);
                    w.Add("climate.seaIceFraction", SectionType.Float, d.climateSeaIceFraction);
                }
            }
            if (d.header.hasMargins)
            {
                w.Add("margins.crustChangeKm", SectionType.Float, d.crustChangeKm);
                w.Add("margins.sedimentKm", SectionType.Float, d.sedimentKm);
                w.Add("margins.type", SectionType.Byte, d.marginType);
            }
            if (d.header.hasHydrology)
            {
                w.Add("hydrology.receiver", SectionType.Int, d.hydroReceiver);
                w.Add("hydrology.depression", SectionType.Int, d.hydroDepression);
                w.Add("hydrology.depressions.outlet", SectionType.Int, d.depressionOutlet);
                w.Add("hydrology.depressions.spillKm", SectionType.Float, d.depressionSpillKm);
                w.Add("hydrology.depressions.lakeKm", SectionType.Float, d.depressionLakeKm);
                w.Add("hydrology.depressions.kind", SectionType.Byte, d.depressionKind);
            }
            w.Write(path, Magic, FormatVersion);
        }

        public static TerrainDescriptors Read(string path)
        {
            var r = new SectionReader(path, Magic, FormatVersion, "detail file");
            string json = r.Utf8("header");
            if (json == null) throw new InvalidDataException("detail file has no header");
            var d = new TerrainDescriptors { header = JsonUtility.FromJson<TerrainDescriptorHeader>(json) };
            // Experimental contract: an older detail.bin is not migrated; the caller recomputes it from the geology
            if (System.Array.IndexOf(TerrainDescriptorHeader.ReadableContractVersions, d.header.contractVersion) < 0) return null;
            d.reliefAmplitudeKm = r.Get<float>(nameof(d.reliefAmplitudeKm), SectionType.Float);
            d.fabricDirection = r.Get<float3>(nameof(d.fabricDirection), SectionType.Float3);
            d.fabricStrength = r.Get<float>(nameof(d.fabricStrength), SectionType.Float);
            d.terrainStyle = r.Get<byte>(nameof(d.terrainStyle), SectionType.Byte);
            d.spreadingRateMmYr = r.Get<float>(nameof(d.spreadingRateMmYr), SectionType.Float);
            d.plate = r.Get<int>(nameof(d.plate), SectionType.Int);
            d.plateEuler = r.Get<float3>("plates.euler", SectionType.Float3);
            var type = r.Get<byte>("features.type", SectionType.Byte);
            var pol = r.Get<byte>("features.polarity", SectionType.Byte);
            var pl = r.Get<int>("features.plates", SectionType.Int);
            var start = r.Get<int>("features.start", SectionType.Int);
            var pts = r.Get<float3>("features.points", SectionType.Float3);
            var rate = r.Get<float>("features.rate", SectionType.Float);
            if (type == null || pol == null || pl == null || start == null || pts == null || rate == null)
                throw new InvalidDataException("detail file has no features");
            for (int i = 0; i < type.Length; i++)
            {
                var f = new TerrainFeature { type = (FeatureType)type[i], polarity = unchecked((sbyte)pol[i]), plateA = pl[2 * i], plateB = pl[2 * i + 1] };
                for (int k = start[i]; k < start[i + 1]; k++) { f.points.Add(pts[k]); f.rate.Add(rate[k]); }
                d.features.Add(f);
            }
            if (d.header.hasClimate)
            {
                d.climateTemperatureK = r.Get<float>("climate.temperatureK", SectionType.Float);
                d.climateWarmestMonthK = r.Get<float>("climate.warmestMonthK", SectionType.Float);
                d.climateColdestMonthK = r.Get<float>("climate.coldestMonthK", SectionType.Float);
                d.climatePrecipitationSeasonMmYr = r.Get<float4>("climate.precipitationSeasonMmYr", SectionType.Float4);
                d.climatePrecipitationMmYr = r.Get<float>("climate.precipitationMmYr", SectionType.Float);
                d.climateWindMs = r.Get<float3>("climate.windMs", SectionType.Float3);
                if (d.header.hasIce) d.climateIceFraction = r.Get<float>("climate.iceFraction", SectionType.Float);
                if (d.header.hasSeaSurface)
                {
                    d.climateSeaSurfaceK = r.Get<float>("climate.seaSurfaceK", SectionType.Float);
                    d.climateSeaIceFraction = r.Get<float>("climate.seaIceFraction", SectionType.Float);
                }
            }
            if (d.header.hasMargins)
            {
                d.crustChangeKm = r.Get<float>("margins.crustChangeKm", SectionType.Float);
                d.sedimentKm = r.Get<float>("margins.sedimentKm", SectionType.Float);
                d.marginType = r.Get<byte>("margins.type", SectionType.Byte);
            }
            if (d.header.hasHydrology)
            {
                d.hydroReceiver = r.Get<int>("hydrology.receiver", SectionType.Int);
                d.hydroDepression = r.Get<int>("hydrology.depression", SectionType.Int);
                d.depressionOutlet = r.Get<int>("hydrology.depressions.outlet", SectionType.Int);
                d.depressionSpillKm = r.Get<float>("hydrology.depressions.spillKm", SectionType.Float);
                d.depressionLakeKm = r.Get<float>("hydrology.depressions.lakeKm", SectionType.Float);
                d.depressionKind = r.Get<byte>("hydrology.depressions.kind", SectionType.Byte);
            }
            string err = d.Validate(d.header.vertexCount);
            if (err != null) throw new InvalidDataException("detail file is inconsistent: " + err);
            return d;
        }
    }
}
