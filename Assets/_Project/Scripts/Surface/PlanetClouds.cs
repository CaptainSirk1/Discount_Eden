using PlanetGen.Tectonics.MeshSim;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Experimental.Rendering;

namespace PlanetGen.Surface
{
    /// <summary>What the cloud fields' debug view shows.</summary>
    public enum CloudFieldView { Wind, Ascent, Humidity, Precipitation, Clouds, AirTemperature }

    /// <summary>
    /// Cloud overlay (Docs/Surface/CLOUDS.md; Experimental). Step 4: the circulation and moisture fields on the GPU.
    ///
    /// The fields are a pure function of what is shown: the geography map of the displayed timeline frame
    /// (<see cref="PlanetEnvironment.Geography"/>), the season from the playback clock, and the settings. They are
    /// solved again only when one of those changes. The season is solved at 24 points of the year, and the two around
    /// the current time are blended, so the same frame always gives the same fields.
    ///
    /// Fields, 256 × 128, the geography map's grid (longitude atan2(z, x), latitude asin y, planet frame):
    ///   wind     (u east m/s, v north m/s, ascent m/s, air temperature K)
    ///   fields   (cloud cover 0..1, precipitation mm/day, relative humidity, humidity q; q = 1 ≈ 25 kg/m² of column water)
    /// Visual only: nothing here feeds back into the tectonics or the surface state.
    /// </summary>
    [ExecuteAlways]
    [RequireComponent(typeof(PlanetEnvironment))]
    public class PlanetClouds : MonoBehaviour
    {
        [Tooltip("Show the cloud overlay (also on the planet inspector, next to the playback controls). Visual only. Off: " +
                 "nothing is computed.")]
        public bool showClouds = true;

        [Header("Circulation (CLOUDS.md §3.2)")]
        [Tooltip("Equator-to-pole contrast of the air temperature, K (Earth ≈ 45). Stand-in until a climate system exists.")]
        [Range(0f, 120f)] public float equatorPoleContrastK = 45f;
        [Tooltip("Hadley cell edge for Earth's rotation, radius, gravity and scale height, degrees (Earth ≈ 30). Other " +
                 "planets scale from it (Held–Hou).")]
        [Range(10f, 60f)] public float earthHadleyDeg = 30f;

        [Header("Moisture (CLOUDS.md §3.3)")]
        [Tooltip("Relaxation iterations of the moisture transport. More reach further inland; ~3 h of weather each at Earth size.")]
        [Range(20, 1000)] public int moistureIterations = 300;
        [Tooltip("Evaporation from land relative to open water.")]
        [Range(0f, 1f)] public float landEvaporation = 0.15f;

        [Header("Shell (CLOUDS.md §4.3)")]
        [Tooltip("Cloud height above the surface, in atmospheric scale heights (Earth: ~1.2 × 8.5 km ≈ 10 km).")]
        [Range(0.2f, 4f)] public float altitudeScaleHeights = 1.2f;
        [Tooltip("View only: vertical exaggeration of the cloud height. At true scale (1) clouds sit ~0.2% above an " +
                 "Earth-sized surface and do not visibly separate from it.")]
        [Range(1f, 50f)] public float altitudeExaggeration = 10f;
        [Tooltip("View only: opacity of the thickest clouds.")]
        [Range(0f, 1f)] public float opacity = 0.95f;
        [Tooltip("Size of the largest cloud features, km. Each finer octave halves it.")]
        [Range(300f, 8000f)] public float featureSizeKm = 2500f;
        [Tooltip("Weather time over which the cloud pattern is carried along the wind before it is renewed, hours. " +
                 "Longer: more coherent motion but more stretching where the wind shears.")]
        [Range(2f, 96f)] public float flowCycleHours = 24f;
        [Tooltip("Life of a storm in weather time, days (it fades in and out over it).")]
        [Range(1f, 20f)] public float stormLifeDays = 5f;
        [Tooltip("How far storms twist the clouds around their centre, radians at the centre. 0 = no storms.")]
        [Range(0f, 6f)] public float stormStrength = 2.5f;
        [Tooltip("Optional material for the shell. Empty: an automatic one using PlanetGen/CloudShell.")]
        public Material cloudMaterial;

        [Tooltip("Compute shader of the fields (Shaders/Surface/CloudFields.compute).")]
        public ComputeShader fieldsShader;

        public const int Width = 256, Height = 128, SeasonPoints = 24;
        const float EarthDayHours = 23.934f, EarthRadiusKm = 6371f, EarthScaleHeightKm = 8.5f;

        // ---------------------------------------------------------------- readouts
        /// <summary>Hadley cell edge now, degrees (≥ 90: one cell from equator to pole).</summary>
        public float HadleyDeg { get; private set; }
        /// <summary>Circulation cells per hemisphere now.</summary>
        public int CellsPerHemisphere { get; private set; }
        /// <summary>Number of field solves so far (each is one season point).</summary>
        public int SolveCount { get; private set; }
        /// <summary>CPU time to issue the last solve (the GPU work runs after it), ms.</summary>
        public float LastSolveIssueMs { get; private set; }
        /// <summary>True when fields exist for what is shown.</summary>
        public bool HasFields => _slotKey[0] >= 0 && _slotKey[1] >= 0 && _geoReady;
        /// <summary>Blend weight of the second season slot.</summary>
        public float SeasonBlend { get; private set; }
        /// <summary>Wind and fields of the two season points around now (blend with <see cref="SeasonBlend"/>).</summary>
        public RenderTexture WindTexture(int i) => _wind[_order[i]];
        public RenderTexture FieldsTexture(int i) => _fields[_order[i]];

        // ---------------------------------------------------------------- state
        PlanetEnvironment _env; PlanetTectonicsMesh _planet;
        Texture2D _geoA, _geoB;
        RenderTexture _geo, _windRaw, _moistA, _moistB, _vis;
        readonly RenderTexture[] _wind = new RenderTexture[2], _fields = new RenderTexture[2];
        readonly int[] _slotKey = { -1, -1 };    // season point solved into each slot
        readonly int[] _order = { 0, 1 };        // slot of the earlier / later season point
        bool _geoReady;
        // inputs of the current solves: geography and settings
        double _geoKeyW = double.NaN; int _geoKeyVersion = -1; object _geoKeyA, _geoKeyB;
        int _settingsHash;

        int _kGeo, _kWind, _kLift, _kInit, _kStep, _kFinal, _kVis;

        void OnEnable()
        {
            _env = GetComponent<PlanetEnvironment>();
            _planet = GetComponent<PlanetTectonicsMesh>();
            _planet.DisplayClockChanged -= OnPlanetChanged; _planet.DisplayClockChanged += OnPlanetChanged;
            _planet.PreviewUploaded -= OnPlanetChanged; _planet.PreviewUploaded += OnPlanetChanged;
#if UNITY_EDITOR
            if (fieldsShader == null)
                fieldsShader = UnityEditor.AssetDatabase.LoadAssetAtPath<ComputeShader>("Assets/_Project/Shaders/Surface/CloudFields.compute");
#endif
        }

        void OnDisable()
        {
            if (_planet != null) { _planet.DisplayClockChanged -= OnPlanetChanged; _planet.PreviewUploaded -= OnPlanetChanged; }
            DestroyShell();
            Release();
        }

        void OnValidate() { _settingsHash = 0; }   // forces a new solve

        void Update() { Refresh(); UpdateShell(); }

        void OnPlanetChanged(PlanetTectonicsMesh p) { Refresh(); UpdateShell(); }

        // ---------------------------------------------------------------- shell (step 5)
        GameObject _shell; Material _autoMaterial; Mesh _sphere;
        /// <summary>Steam deck now (0 = none, 1 = full overcast), from the climate at the displayed time.</summary>
        public float SteamDeck { get; private set; }

        bool WantShell() => showClouds && isActiveAndEnabled && _planet != null && _planet.HasSimulation
                            && _planet.showPreviewMesh && HasFields;

        void UpdateShell()
        {
            if (!WantShell()) { DestroyShell(); return; }
            EnsureShell();
            float t = _planet.DisplayTimeMyr;
            float hs = math.max(_env.ScaleHeightKmAt(t), 0.1f), rKm = math.max(_env.PhysicalRadiusKm, 1f);
            float shell = _planet.previewRadius * (1f + altitudeScaleHeights * hs * altitudeExaggeration / rKm);
            _shell.transform.localScale = Vector3.one * shell;
            _shell.transform.localRotation = _planet.DisplayRotation;

            // steam deck (§3.5): overcast while the water is still mostly vapour
            var St = _env.ClimateAt(t, out var a, out _);
            var c = SimpleClimate.StateAt(St, a.y);
            float vapour = math.saturate(c.vapourBar / 0.05f);
            SteamDeck = (c.runaway ? 1f : Smooth(0f, 0.6f, 1f - c.liquidFrac)) * vapour;

            var m = _shell.GetComponent<MeshRenderer>().sharedMaterial;
            m.SetTexture(Wind0Id, WindTexture(0)); m.SetTexture(Wind1Id, WindTexture(1));
            m.SetTexture(Fields0Id, FieldsTexture(0)); m.SetTexture(Fields1Id, FieldsTexture(1));
            m.SetTexture(GeoId, _geo);
            m.SetFloat(SeasonWId, SeasonBlend);
            m.SetFloat(RadiusMId, rKm * 1000f);
            m.SetFloat(NoiseFreqId, rKm / math.max(featureSizeKm, 1f));
            m.SetFloat(DeckId, SteamDeck);
            m.SetFloat(OpacityId, opacity);
            m.SetFloat(AmbientId, _env.ambient);
            m.SetFloat(GlowId, _env.emissionExposure);
            m.SetVector(SunDirId, _env.SunDirection);

            // time inputs from the weather clock, in double precision: phases within the cycles and per-cycle seeds
            double hours = _env.WeatherHours;
            double s0 = hours / math.max(flowCycleHours, 0.1f), s1 = s0 + 0.5;
            long c0 = (long)System.Math.Floor(s0), c1 = (long)System.Math.Floor(s1);
            m.SetVector(FlowId, new Vector4((float)(s0 - c0), (float)(s1 - c1), flowCycleHours * 3600f, 0f));
            m.SetVector(FlowOff0Id, Offset(c0 * 2));
            m.SetVector(FlowOff1Id, Offset(c1 * 2 + 1));
            double life = math.max(stormLifeDays, 0.1f) * 24.0;
            double t0 = hours / life, t1 = t0 + 0.5;
            long k0 = (long)System.Math.Floor(t0), k1 = (long)System.Math.Floor(t1);
            m.SetVector(StormId, new Vector4((float)(t0 - k0), (float)(t1 - k1), (float)(life * 3600.0), stormStrength));
            m.SetVector(StormSeedId, new Vector4(Offset(k0 * 2 + 7).x, Offset(k1 * 2 + 8).x, 0f, 0f));
        }

        static float Smooth(float a, float b, float x) { float t = math.saturate((x - a) / (b - a)); return t * t * (3f - 2f * t); }

        /// <summary>Deterministic pseudo-random offset in [0, 64)³ for a cycle index (splitmix64).</summary>
        static Vector4 Offset(long cycle)
        {
            ulong z = (ulong)cycle + 0x9E3779B97F4A7C15UL;
            float Next()
            {
                z += 0x9E3779B97F4A7C15UL;
                ulong x = z; x = (x ^ (x >> 30)) * 0xBF58476D1CE4E5B9UL; x = (x ^ (x >> 27)) * 0x94D049BB133111EBUL; x ^= x >> 31;
                return (x >> 40) / (float)(1UL << 24) * 64f;
            }
            return new Vector4(Next(), Next(), Next(), 0f);
        }

        void EnsureShell()
        {
            if (_shell != null) return;
            _sphere = BuildSphere(128, 64);
            _shell = new GameObject("Cloud Shell") { hideFlags = HideFlags.HideAndDontSave, layer = gameObject.layer };
            _shell.transform.SetParent(transform, false);
            _shell.AddComponent<MeshFilter>().sharedMesh = _sphere;
            var r = _shell.AddComponent<MeshRenderer>();
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            r.receiveShadows = false;
            if (cloudMaterial != null) r.sharedMaterial = cloudMaterial;
            else
            {
                if (_autoMaterial == null)
                {
                    var sh = Shader.Find("PlanetGen/CloudShell");
                    if (sh != null) _autoMaterial = new Material(sh) { name = "Cloud Shell (auto)", hideFlags = HideFlags.HideAndDontSave };
                }
                r.sharedMaterial = _autoMaterial;
            }
        }

        void DestroyShell()
        {
            if (_shell != null) SafeDestroy(_shell);
            if (_sphere != null) SafeDestroy(_sphere);
            if (_autoMaterial != null) SafeDestroy(_autoMaterial);
            _shell = null; _sphere = null; _autoMaterial = null;
        }

        static Mesh BuildSphere(int lonSegs, int latSegs)
        {
            var v = new Vector3[(lonSegs + 1) * (latSegs + 1)];
            for (int j = 0; j <= latSegs; j++)
            {
                float lat = -0.5f * Mathf.PI + Mathf.PI * j / latSegs;
                for (int i = 0; i <= lonSegs; i++)
                {
                    float lon = 2f * Mathf.PI * i / lonSegs;
                    v[j * (lonSegs + 1) + i] = new Vector3(Mathf.Cos(lat) * Mathf.Cos(lon), Mathf.Sin(lat), Mathf.Cos(lat) * Mathf.Sin(lon));
                }
            }
            var tris = new int[lonSegs * latSegs * 6];
            int n = 0;
            for (int j = 0; j < latSegs; j++)
                for (int i = 0; i < lonSegs; i++)
                {
                    int a = j * (lonSegs + 1) + i, b = a + 1, c = a + lonSegs + 1, d = c + 1;
                    // outward-facing (clockwise seen from outside, Unity's front face)
                    tris[n++] = a; tris[n++] = c; tris[n++] = b;
                    tris[n++] = b; tris[n++] = c; tris[n++] = d;
                }
            var m = new Mesh { name = "Cloud Shell", hideFlags = HideFlags.HideAndDontSave, vertices = v, triangles = tris };
            m.RecalculateNormals();
            m.bounds = new Bounds(Vector3.zero, Vector3.one * 2.2f);
            return m;
        }

        static readonly int Wind0Id = Shader.PropertyToID("_Wind0"), Wind1Id = Shader.PropertyToID("_Wind1"),
                            Fields0Id = Shader.PropertyToID("_Fields0"), Fields1Id = Shader.PropertyToID("_Fields1"),
                            GeoId = Shader.PropertyToID("_Geo"), SeasonWId = Shader.PropertyToID("_SeasonW"),
                            RadiusMId = Shader.PropertyToID("_RadiusM"), NoiseFreqId = Shader.PropertyToID("_NoiseFreq"),
                            DeckId = Shader.PropertyToID("_Deck"), OpacityId = Shader.PropertyToID("_Opacity"),
                            AmbientId = Shader.PropertyToID("_Ambient"), GlowId = Shader.PropertyToID("_GlowExposure"),
                            SunDirId = Shader.PropertyToID("_SunDir"), FlowId = Shader.PropertyToID("_Flow"),
                            FlowOff0Id = Shader.PropertyToID("_FlowOff0"), FlowOff1Id = Shader.PropertyToID("_FlowOff1"),
                            StormId = Shader.PropertyToID("_Storm"), StormSeedId = Shader.PropertyToID("_StormSeed");

        // ---------------------------------------------------------------- solve on demand
        /// <summary>Brings the fields up to date with what is shown. Cheap when nothing changed.</summary>
        public void Refresh()
        {
            if (!showClouds || fieldsShader == null || _env == null || !SystemInfo.supportsComputeShaders) return;
            if (!_env.TryGetGeographyNow(out var a, out var b, out float w, out float t)) { _geoReady = false; return; }
            Ensure();

            // geography: quantized blend (a pure function of the displayed time), re-uploaded when the maps change
            double wq = math.round(w * 8f) / 8.0;
            bool geoChanged = !ReferenceEquals(a, _geoKeyA) || !ReferenceEquals(b, _geoKeyB) || wq != _geoKeyW
                              || _env.GeographyVersion != _geoKeyVersion;
            int hash = SettingsHash(t);
            if (geoChanged || hash != _settingsHash || !_geoReady)
            {
                Upload(a, b, (float)wq);
                _geoKeyA = a; _geoKeyB = b; _geoKeyW = wq; _geoKeyVersion = _env.GeographyVersion; _settingsHash = hash;
                SolveGeography((float)wq);
                _slotKey[0] = _slotKey[1] = -1;   // both seasons again
                _geoReady = true;
            }

            // seasons: the two points around now
            double phase = _env.YearPhase * SeasonPoints;
            int k0 = (int)math.floor(phase), p0 = ((k0 % SeasonPoints) + SeasonPoints) % SeasonPoints, p1 = (p0 + 1) % SeasonPoints;
            SeasonBlend = (float)(phase - k0);
            int s0 = SlotOf(p0), s1 = SlotOf(p1);
            if (s0 < 0) { s0 = s1 >= 0 ? 1 - s1 : 0; SolveSeason(s0, p0, t); }
            if (s1 < 0) { s1 = 1 - s0; SolveSeason(s1, p1, t); }
            _order[0] = s0; _order[1] = s1;
        }

        int SlotOf(int point) => _slotKey[0] == point ? 0 : (_slotKey[1] == point ? 1 : -1);

        int SettingsHash(float t)
        {
            unchecked
            {
                int h = 17;
                h = h * 31 + Mathf.RoundToInt(_env.dayLengthHours * 100f);
                h = h * 31 + Mathf.RoundToInt(_env.axialTiltDeg * 100f);
                h = h * 31 + Mathf.RoundToInt(_env.Bulk.gravity * 100f);
                h = h * 31 + Mathf.RoundToInt(_env.PhysicalRadiusKm);
                h = h * 31 + Mathf.RoundToInt(_env.ScaleHeightKmAt(t) * 10f);
                h = h * 31 + Mathf.RoundToInt(equatorPoleContrastK * 10f);
                h = h * 31 + Mathf.RoundToInt(earthHadleyDeg * 10f);
                h = h * 31 + moistureIterations;
                h = h * 31 + Mathf.RoundToInt(landEvaporation * 1000f);
                return h == 0 ? 1 : h;
            }
        }

        void Upload(half4[] a, half4[] b, float w)
        {
            _geoA.SetPixelData(a, 0); _geoA.Apply(false);
            _geoB.SetPixelData(b, 0); _geoB.Apply(false);
            // area-weighted share of open water: land only evaporates water that rain brought, so none on a dry planet
            double wet = 0, area = 0;
            for (int y = 0; y < GeographyMap.Height; y++)
            {
                double c = math.cos((y + 0.5) / GeographyMap.Height * math.PI - 0.5 * math.PI);
                for (int x = 0; x < GeographyMap.Width; x++)
                {
                    int i = y * GeographyMap.Width + x;
                    float d = math.lerp((float)a[i].y, (float)b[i].y, w);
                    wet += c * math.saturate(d / 0.05f); area += c;
                }
            }
            OceanFraction = (float)(wet / math.max(area, 1e-9));
        }

        /// <summary>Share of the surface under open water in the displayed geography.</summary>
        public float OceanFraction { get; private set; }

        void SolveGeography(float w)
        {
            var cs = fieldsShader;
            SetSize(cs);
            cs.SetTexture(_kGeo, "_GeoA", _geoA);
            cs.SetTexture(_kGeo, "_GeoB", _geoB);
            cs.SetFloat("_GeoW", w);
            cs.SetTexture(_kGeo, "_Geo", _geo);
            Dispatch(_kGeo);
        }

        /// <summary>Wind, ascent and moisture for one season point into one slot.</summary>
        void SolveSeason(int slot, int point, float timeMyr)
        {
            long t0 = System.Diagnostics.Stopwatch.GetTimestamp();
            var cs = fieldsShader;
            SetSize(cs);
            float radiusKm = _env.PhysicalRadiusKm, g = _env.Bulk.gravity, hs = math.max(_env.ScaleHeightKmAt(timeMyr), 0.1f);
            float omega = 2f * math.PI / (math.max(_env.dayLengthHours, 0.01f) * 3600f);
            float omegaE = 2f * math.PI / (EarthDayHours * 3600f);
            // Held–Hou: φ_H ∝ √(g·H·Δθ) / (Ω·a), calibrated to Earth (Δθ taken as Earth's; Open)
            float hadley = earthHadleyDeg * math.sqrt(g * hs / (PlanetBulk.EarthGravity * EarthScaleHeightKm))
                           * (omegaE * EarthRadiusKm) / (omega * radiusKm);
            hadley = math.min(hadley, 90f);
            int extra = hadley >= 80f ? 0 : math.max(1, (int)math.round((90f - hadley) / hadley));
            HadleyDeg = hadley; CellsPerHemisphere = 1 + extra;
            float spin = _env.axialTiltDeg > 90f ? -1f : 1f;
            float subsolar = math.degrees(PlanetSun.DeclinationRad(_env.axialTiltDeg, (double)point / SeasonPoints));

            cs.SetFloat("_HadleyDeg", hadley);
            cs.SetFloat("_ExtraCells", extra);
            cs.SetFloat("_SubsolarDeg", subsolar);
            cs.SetFloat("_ZonalScale", spin * math.saturate(2f * omega / omegaE));
            cs.SetFloat("_EquatorPoleK", equatorPoleContrastK);
            cs.SetFloat("_LapseKPerKm", 6.5f);
            cs.SetTexture(_kWind, "_GeoIn", _geo);
            cs.SetTexture(_kWind, "_WindOut", _windRaw);
            Dispatch(_kWind);

            float radiusM = radiusKm * 1000f;
            cs.SetFloat("_RadiusM", radiusM);
            cs.SetFloat("_ConvDepthM", hs * 1000f);
            cs.SetTexture(_kLift, "_GeoIn", _geo);
            cs.SetTexture(_kLift, "_WindIn", _windRaw);
            cs.SetTexture(_kLift, "_LiftOut", _wind[slot]);
            Dispatch(_kLift);

            // moisture: ~0.8 texel per iteration at the fastest winds
            float dt = 0.8f * (2f * math.PI * radiusM / Width) / 12f;
            cs.SetFloat("_Dt", dt);
            cs.SetFloat("_TauEvap", 2f * 86400f);
            cs.SetFloat("_TauBackground", 10f * 86400f);
            cs.SetFloat("_TauCondense", 3f * 3600f);
            cs.SetFloat("_VapourScaleM", 2000f * hs / EarthScaleHeightKm);
            cs.SetFloat("_LandEvap", landEvaporation * math.saturate(OceanFraction / 0.1f));
            cs.SetTexture(_kInit, "_GeoIn", _geo);
            cs.SetTexture(_kInit, "_WindF", _wind[slot]);
            cs.SetTexture(_kInit, "_MoistOut", _moistA);
            Dispatch(_kInit);
            cs.SetTexture(_kStep, "_GeoIn", _geo);
            cs.SetTexture(_kStep, "_WindF", _wind[slot]);
            RenderTexture src = _moistA, dst = _moistB;
            for (int i = 0; i < moistureIterations; i++)
            {
                cs.SetTexture(_kStep, "_MoistIn", src);
                cs.SetTexture(_kStep, "_MoistOut", dst);
                Dispatch(_kStep);
                (src, dst) = (dst, src);
            }
            cs.SetTexture(_kFinal, "_WindF", _wind[slot]);
            cs.SetTexture(_kFinal, "_MoistIn", src);
            cs.SetTexture(_kFinal, "_FieldsOut", _fields[slot]);
            Dispatch(_kFinal);

            _slotKey[slot] = point;
            SolveCount++;
            LastSolveIssueMs = (System.Diagnostics.Stopwatch.GetTimestamp() - t0) * 1000f / System.Diagnostics.Stopwatch.Frequency;
        }

        /// <summary>Draws the debug view of a field into a texture (2:1, longitude across). Null when there are no fields.</summary>
        public RenderTexture RenderDebug(CloudFieldView view, int width = 512)
        {
            Refresh();
            if (!HasFields) return null;
            int h = width / 2;
            if (_vis == null || _vis.width != width)
            {
                if (_vis != null) DestroyRT(ref _vis);
                _vis = NewRT(width, h, GraphicsFormat.R8G8B8A8_UNorm, "Cloud fields debug");
            }
            var cs = fieldsShader;
            SetSize(cs);
            cs.SetTexture(_kVis, "_GeoIn", _geo);
            cs.SetTexture(_kVis, "_WindV0", WindTexture(0)); cs.SetTexture(_kVis, "_WindV1", WindTexture(1));
            cs.SetTexture(_kVis, "_FieldsV0", FieldsTexture(0)); cs.SetTexture(_kVis, "_FieldsV1", FieldsTexture(1));
            cs.SetFloat("_SeasonW", SeasonBlend);
            cs.SetInt("_Mode", (int)view);
            cs.SetVector("_VisSize", new Vector4(width, h, 0, 0));
            cs.SetTexture(_kVis, "_VisOut", _vis);
            cs.Dispatch(_kVis, (width + 7) / 8, (h + 7) / 8, 1);
            return _vis;
        }

        // ---------------------------------------------------------------- resources
        void SetSize(ComputeShader cs) => cs.SetVector("_Size", new Vector4(Width, Height, 1f / Width, 1f / Height));
        void Dispatch(int k) => fieldsShader.Dispatch(k, Width / 8, Height / 8, 1);

        void Ensure()
        {
            if (_geo != null && _geo.IsCreated()) return;
            Release();
            var cs = fieldsShader;
            _kGeo = cs.FindKernel("Geography"); _kWind = cs.FindKernel("Wind"); _kLift = cs.FindKernel("Lift");
            _kInit = cs.FindKernel("MoistInit"); _kStep = cs.FindKernel("MoistStep"); _kFinal = cs.FindKernel("Finalize");
            _kVis = cs.FindKernel("Visualize");
            _geoA = NewMap("Geography A"); _geoB = NewMap("Geography B");
            _geo = NewRT(Width, Height, GraphicsFormat.R32G32B32A32_SFloat, "Cloud geography");
            _windRaw = NewRT(Width, Height, GraphicsFormat.R32G32B32A32_SFloat, "Cloud wind (raw)");
            _moistA = NewRT(Width, Height, GraphicsFormat.R32G32_SFloat, "Cloud moisture A");
            _moistB = NewRT(Width, Height, GraphicsFormat.R32G32_SFloat, "Cloud moisture B");
            for (int i = 0; i < 2; i++)
            {
                _wind[i] = NewRT(Width, Height, GraphicsFormat.R32G32B32A32_SFloat, "Cloud wind " + i);
                _fields[i] = NewRT(Width, Height, GraphicsFormat.R16G16B16A16_SFloat, "Cloud fields " + i);
            }
            _slotKey[0] = _slotKey[1] = -1; _geoReady = false; _settingsHash = 0;
        }

        static Texture2D NewMap(string name)
            => new Texture2D(GeographyMap.Width, GeographyMap.Height, GraphicsFormat.R16G16B16A16_SFloat, TextureCreationFlags.None)
            {
                name = name, hideFlags = HideFlags.HideAndDontSave, filterMode = FilterMode.Bilinear,
                wrapModeU = TextureWrapMode.Repeat, wrapModeV = TextureWrapMode.Clamp
            };

        static RenderTexture NewRT(int w, int h, GraphicsFormat f, string name)
        {
            var rt = new RenderTexture(w, h, 0, f)
            {
                name = name, hideFlags = HideFlags.HideAndDontSave, enableRandomWrite = true, filterMode = FilterMode.Bilinear,
                wrapModeU = TextureWrapMode.Repeat, wrapModeV = TextureWrapMode.Clamp
            };
            rt.Create();
            return rt;
        }

        void Release()
        {
            DestroyRT(ref _geo); DestroyRT(ref _windRaw); DestroyRT(ref _moistA); DestroyRT(ref _moistB); DestroyRT(ref _vis);
            for (int i = 0; i < 2; i++) { DestroyRT(ref _wind[i]); DestroyRT(ref _fields[i]); }
            if (_geoA != null) SafeDestroy(_geoA); if (_geoB != null) SafeDestroy(_geoB);
            _geoA = _geoB = null;
            _slotKey[0] = _slotKey[1] = -1; _geoReady = false;
        }

        static void DestroyRT(ref RenderTexture rt)
        {
            if (rt == null) return;
            rt.Release(); SafeDestroy(rt); rt = null;
        }

        static void SafeDestroy(Object o)
        {
            if (o == null) return;
            if (Application.isPlaying) Destroy(o); else DestroyImmediate(o);
        }
    }
}
