using PlanetGen.Tectonics;
using Unity.Mathematics;

namespace PlanetGen.Surface.Detail
{
    /// <summary>Orbit and spin of the planet (the environment's "Orbit &amp; spin" settings).</summary>
    public struct OrbitSpin
    {
        public float yearLengthDays, eccentricity, periapsisSolarLongitudeDeg;
        public SpinMode spinMode;
        public float dayLengthHours, axialTiltDeg;
        public bool retrograde;
        public float poleLatitudeDeg, poleLongitudeDeg, facingLongitudeDeg;

        /// <summary>Spin frame in the geology's (map's) frame, as columns: x (prime meridian on the equator), y (north
        /// pole), z. The map convention latitude = asin(y), longitude = atan2(z, x) holds in it.</summary>
        public float3x3 SpinFrame()
        {
            float la = math.radians(poleLatitudeDeg), lo = math.radians(poleLongitudeDeg);
            float3 n = new float3(math.cos(la) * math.cos(lo), math.sin(la), math.cos(la) * math.sin(lo));
            float3 r = new float3(1f, 0f, 0f) - n * n.x;                     // the map's +x, on the new equator
            if (math.lengthsq(r) < 1e-6f) r = new float3(0f, 0f, 1f) - n * n.z;
            r = math.normalize(r);
            float f = math.radians(facingLongitudeDeg);
            float3 x = math.normalize(r * math.cos(f) + math.cross(n, r) * math.sin(f));   // turned about the pole
            float3 z = math.cross(x, n);
            return new float3x3(x, n, z);
        }

        /// <summary>Sidereal rotation period, days.</summary>
        public float RotationDays => spinMode switch
        {
            SpinMode.TidallyLocked => yearLengthDays,
            SpinMode.Resonance3To2 => yearLengthDays * 2f / 3f,
            _ => dayLengthHours / 24f,
        };

        /// <summary>Years after which the pattern of sunlight repeats: 2 for the 3:2 resonance, else 1.</summary>
        public int CycleYears => spinMode == SpinMode.Resonance3To2 ? 2 : 1;
    }

    /// <summary>What the formation climate needs from the planet's environment at the chosen moment.</summary>
    public struct FormationClimateInputs
    {
        /// <summary>Global mean surface temperature at sea level, K (the Surface system's climate, basin temperature).</summary>
        public float meanTempK;
        /// <summary>Liquid (or frozen) surface water, km³: sets the sea level.</summary>
        public float liquidWaterKm3;
        /// <summary>Total surface pressure, bar: sets how well the atmosphere carries heat around the planet.</summary>
        public float pressureBar;
        /// <summary>Yearly mean stellar flux (Earth = 1) and the planet's Bond albedo.</summary>
        public float starFlux, albedo;
        public OrbitSpin orbit;
    }

    /// <summary>
    /// Formation climate (Docs/World/FINAL_DETAIL_PASS.md §5, Experimental): a coarse climate per vertex, computed once
    /// by Proceed to shape terrain and drainage. Not the gameplay climate. Twelve months over the year:
    ///
    /// 1. Sunlight per vertex and month from the orbit (Kepler, eccentricity, season of periapsis) and spin: for free
    ///    spin much faster than the year the analytic daily mean; otherwise (tidally locked, 3:2, slow spin) sampled
    ///    through the month, in the spin frame (pole and facing set by the user), over the whole cycle.
    /// 2. Temperature: an energy balance per vertex: heat capacity (ocean mixed layer, or land and sea ice), absorbed
    ///    sunlight, linear outgoing radiation, and diffusion to the neighbours, stronger in a thicker atmosphere;
    ///    stepped month by month to a repeating year, with the outgoing radiation's offset set so the global mean is
    ///    the Surface climate's. The ocean has a deep layer (winter overturning, summer stratification) whose heat
    ///    spreads over the ocean (eddies), and, once the winds are known, wind-driven gyres carry both layers' heat
    ///    (OceanGyres). Heat and storm-moisture transport scale with the spin (TransportScale).
    ///    Then − 6.5 K per km above sea level, and over land + the dry-ground excess once the precipitation is known
    ///    (land that can't evaporate runs a warmer surface; DryWarmKPerW).
    /// 3. Circulation per season (4): rotating planets get bands of cells (count from the rotation period) centred on
    ///    the season's warmest latitude (the rainy band follows the sun; on a steeply tilted planet it reaches far
    ///    toward the poles); a tidally locked planet gets one cell from the point under the star.
    /// 4. Moisture per season: carried downwind (semi-Lagrangian) and mixed by storms (eddy diffusion, strongest in the
    ///    mid-latitude storm belts), taken up over open water, rained out where air rises or climbs; land gives water
    ///    back by evaporation from its soil (a bucket filled by rain), so wet regions pass moisture inland and dry ones
    ///    don't; scaled to a global mean (Clausius–Clapeyron in the mean temperature, reduced where less than 30% of
    ///    the planet is open, unfrozen sea by season).
    /// 5. Ice sheets from the mass balance of snow against melt and sublimation: snow = precipitation in months cold
    ///    enough; melt from positive degree-days (monthly temperature with day-to-day spread); sublimation in months below
    ///    freezing, falling with the vapour pressure; all with the elevation-lowered temperature. Ice where snow outlasts
    ///    both; no ice field where no land month is cold enough to snow.
    /// Ice-albedo feedback (step 2): switched on only after a warm start, and on land scaled by the snowfall (computed
    /// once from a first temperature pass and the moisture, then the temperature is solved again with it).
    ///
    /// Deterministic (parallel loops write only their own vertex). Constants are first guesses (§9 question 7).
    /// </summary>
    public static class FormationClimate
    {
        public const int Months = 12, Seasons = 4, SpinUpYears = 2;
        public const float SolarConstant = 1361f, LapseKPerKm = 6.5f;
        // energy balance
        public const float OlrB = 2.0f;                                 // W/m²/K
        public const float MixedLayerM = 60f;
        public const float OceanHeatCapacity = 4.0e6f * MixedLayerM;    // J/m²/K
        public const float LandHeatCapacity = 1.5e7f;                   // J/m²/K: land, sea ice
        public const float FreezeK = 271.35f;
        public const float IceAlbedoBoost = 0.3f;                       // planetary albedo increase over snow and ice
        /// <summary>Heat diffusion at 1 bar, W/m²/K per unit-sphere Laplacian (Earth energy-balance models ≈ 0.6),
        /// scaled linearly with surface pressure (at least <see cref="MinDiffusion"/>).</summary>
        public const float Diffusion1Bar = 0.33f, MinDiffusion = 0.03f;
        // ocean heat memory (§5.1.2): a deep layer under the mixed layer, mixed in deeply when the surface is colder
        // (winter overturning), little when it is warmer (summer stratification); under sea ice a small flux
        public const float DeepLayerM = 500f;
        public const float DeepMixWinter = 15f, DeepMixSummer = 1f;   // W/m²/K
        public const float DeepMixUnderIce = 2f;   // W/m²/K: ~2–4 W/m² of ocean heat under ice for a 1–2 K deep-surface difference, as measured under Arctic ice
        // sea surface (§5.1.3): over the ocean the energy balance's temperature is the air (and ice surface), with an air
        // column's heat capacity; under it the mixed layer, the sea surface, coupled to the air tightly over open water
        // (turbulent and latent exchange) and weakly through sea ice (conduction through ~2 m of ice and snow). Cooling
        // below FreezeK grows ice (stored as latent heat, J/m²); warming melts it before the sea warms.
        public const float AirHeatCapacity = 1.0e7f;                    // J/m²/K
        public const float OpenWaterCoupling = 100f, IceConductance = 2f;   // W/m²/K
        public const float IceLatentJm3 = 3.0e8f, InitialIceM = 1f;      // latent heat of fusion per m³ of ice; start
        /// <summary>Heat carried by ocean eddies and the overturning in the deep layer, as a lateral diffusivity over ocean neighbours
        /// (m²/s). A first guess: on the Earth-like showcase 3e5 gives an equator of ~26 °C and annual-mean ice edges
        /// near 64–69°N and 52–60°S, varying with the basins (§5.1.2).</summary>
        public const float OceanDiffusivity = 3.0e5f;

        /// <summary>How strongly weather moves heat and moisture for the planet's spin, relative to Earth's day: faster
        /// spin, narrower cells and weaker poleward transport (idealised circulation models). √(rotation days),
        /// clamped to 0.5…2; 1 for a tidally locked planet. A first guess (§5.1.2).</summary>
        public static float TransportScale(OrbitSpin o)
            => o.spinMode == SpinMode.TidallyLocked ? 1f : math.clamp(math.sqrt(math.max(o.RotationDays, 1e-3f)), 0.5f, 2f);
        // circulation and moisture
        public const float BaseWindMs = 7f;
        public const int FirstSeasonSteps = 240, SeasonSteps = 100, AverageSteps = 50;
        public const float OceanUptake = 0.08f, BaseRain = 0.03f, ExcessRain = 0.5f;
        /// <summary>Share of the passing moisture rained out per km of climb into a cell (capped at 0.6). 0.1: a 1 km
        /// coastal range takes ~10% of the moisture flux (Western Ghats ~5–10%); 0.5 (to 2026-12-12) gave coastal
        /// cells 15–23 m/yr and made land wetter than the ocean.</summary>
        public const float ClimbRainPerKm = 0.1f;
        /// <summary>Easterly wind at the rainy band (m/s, fading over a third of the tropical cell either side, ~10° on Earth; §5.1.10): the equatorial trades
        /// that drive the equatorial upwelling. Tunable while open.</summary>
        public static float EquatorTradeMs = 6f;
        /// <summary>Rain from air climbing a slope needs humid air (§5.1.9): none below ClimbRh0 relative humidity
        /// (q / q_sat), rising to the full rate at saturation. Gentle desert plateaus (Arabia, central Australia,
        /// Namibia) otherwise wring rain out of dry air.</summary>
        public const float ClimbRh0 = 0.7f;
        static float ClimbHumidity(float rh) => math.saturate((rh - ClimbRh0) / (1f - ClimbRh0));

        /// <summary>Diagnostics (debug; set non-null before a run to fill): per season and vertex, rain from the
        /// background rate, from climbing and from supersaturation (raw units, before calibration) and the mean uplift;
        /// DiagRh the mean relative humidity.</summary>
        public static float4[][] DiagRain; public static float[][] DiagRh;
        /// <summary>Dry ground is warmer (§5.1.7): land that can't evaporate gives its surface's net radiation to the air
        /// as sensible heat, which needs a warmer surface: ΔT = Rn·(1 − EF)·r_a/(ρ·c_p), with Rn the surface's net
        /// radiation (a share of the sunlight minus the net longwave loss), EF the evaporative fraction (precipitation
        /// over potential evaporation, at most 1) and r_a/(ρ·c_p) ≈ 50 s/m / 1200 J/m³/K. A diagnostic of the surface,
        /// like the lapse rate: the column's energy balance is unchanged. Tunable while open.</summary>
        public static float DryWarmKPerW = 0.04f, SurfaceSunShare = 0.5f, SurfaceNetLongwaveW = 100f;
        // land evaporation from soil water (a bucket per vertex, model moisture units; ~1 unit ≈ 30 mm at Earth calibration)
        public const float SoilCapacity = 4f, LandEvapFactor = 0.6f, SoilDrainPerStep = 0.002f, FrozenSoilEvap = 0.1f;
        // storm (eddy) mixing of moisture: diffusivity at 1 bar, m²/s, peaking in the mid-latitude storm belts
        public const float EddyDiffusivity1Bar = 1.0e6f, EddyTropicsShare = 0.35f;
        public const int DiffuseEverySteps = 16;
        public const float EarthPrecipMmYr = 1000f, PrecipPerK = 0.02f;
        // ice mass balance
        public const float SnowAllK = 271.15f, RainAllK = 275.15f;     // all snow below −2 °C, all rain above +2 °C
        public const float DegreeDaySigmaK = 4.5f, DegreeDayFactor = 4f;   // mm water per positive degree-day
        public const float IceFullBalanceMmYr = 30f;                    // a lasting surplus this size builds a full ice sheet over the formation timescale
        /// <summary>Sublimation of snow and ice in a month below freezing, mm water per year at 0 °C, falling with the
        /// saturation vapour pressure (×e^(0.07·T)): ~75 mm/yr at −10 °C, ~5 mm/yr at −50 °C. Keeps dry, moderately
        /// cold land ice-free (Dry Valleys, Ice Age Siberia) while very cold interiors still keep their ice.</summary>
        public const float SublimationMmYr0 = 150f;
        /// <summary>Yearly snowfall (mm water) at which the ground is fully snow-covered for the ice-albedo feedback:
        /// dry cold land gets proportionally less of the reflective cover.</summary>
        public const float SnowCoverRefMm = 200f;
        /// <summary>Steady-state rounds solved before the ice-albedo feedback is switched on (warm start: places start
        /// from their sunlight-driven temperature, so tropical highlands do not start below freezing and stay frozen).</summary>
        public const int WarmStartRounds = 2;

        public static int CellsPerHemisphere(float rotationDays)
            => math.clamp((int)math.round(3f * math.sqrt(1f / math.max(rotationDays, 0.02f))), 1, 8);

        /// <summary>Prograde east at unit p for spin axis n: the display turns the planet counter-clockwise seen from the
        /// north pole in Unity's left-handed frame, carrying the surface toward increasing longitude, which is
        /// cross(p, n) (Unity.Mathematics' cross is the right-handed formula).</summary>
        public static float3 GeographicEast(float3 p, float3 n)
            => math.normalizesafe(math.cross(p, n), math.normalizesafe(math.cross(new float3(1f, 0f, 0f), n)));

        public static float3 GeographicEast(float3 p) => GeographicEast(p, new float3(0f, 1f, 0f));

        public sealed class Result
        {
            public float[] temperatureK, warmestMonthK, coldestMonthK, precipitationMmYr, iceFraction;   // ice null: none possible
            /// <summary>Ocean vertices (below the climate's sea level): yearly-mean sea-surface temperature, K, and the
            /// share of the year under sea ice (0 … 1); 0 elsewhere.</summary>
            public float[] seaSurfaceK, seaIceFraction;
            public float4[] precipitationSeasonMmYr;
            public float3[] windMs;
            /// <summary>Wind-driven ocean current (m/s, tangent, map frame; zero on land) and its transport streamfunction
            /// (m³/s) (§5.1.4). Not saved: derived from the geography and the winds.</summary>
            public float3[] oceanCurrentMs; public float[] gyreStreamM3s;
            public long gyreMs; public float gyreCourant;
            /// <summary>Thermohaline overturning and the upper ocean's salinity (§5.1.6); evaporation from the sea,
            /// mm/yr. Not saved.</summary>
            public Overturning.Result overturning; public float[] evaporationMmYr;
            public float[] ekmanUpwellingMs;   // wind-driven vertical velocity, m/s, + up (§5.1.10); null without currents
            public float seaLevelKm;
            public int cells;
            /// <summary>Diagnostics: the moisture model's global mean rain (model units per step) and the factor that
            /// turned it into mm/yr.</summary>
            public float rawMeanRain, rainScale;
            public long insolationMs, temperatureMs, moistureMs;
        }

        /// <summary>Computes the formation climate on the geology's mesh. elevKm = the final elevation at the vertices
        /// (ElevationInputs.baseKm + vertexProfileKm).</summary>
        /// <param name="oceanCirculation">Wind-driven gyres and the thermohaline overturning (§5.1.4, §5.1.6); off for a
        /// quick estimate (Proceed's climate before erosion, which needs only runoff).</param>
        public static Result Run(GeologicalSnapshot s, float[] elevKm, FormationClimateInputs inp, bool oceanCirculation = true)
        {
            var sw = System.Diagnostics.Stopwatch.StartNew();
            int n = s.VertexCount;
            var pos = s.position; var tri = s.triangles;
            float R = s.header.physicalRadiusKm;
            var adj = new MeshAdjacency(pos, tri);
            var geo = new GeologySampler(s);
            var o = inp.orbit;

            var area = new float[n];
            for (int t = 0; t < tri.Length / 3; t++)
            {
                int a = tri[t * 3], b = tri[t * 3 + 1], c = tri[t * 3 + 2];
                float A = 0.5f * math.length(math.cross(pos[b] - pos[a], pos[c] - pos[a])) * R * R / 3f;
                area[a] += A; area[b] += A; area[c] += A;
            }
            double totalArea = 0; foreach (float a in area) totalArea += a;
            float sea = SeaLevel(elevKm, area, inp.liquidWaterKm3);
            var ocean = new bool[n]; double oceanArea = 0;
            for (int i = 0; i < n; i++) { ocean[i] = elevKm[i] < sea; if (ocean[i]) oceanArea += area[i]; }

            // spin frame coordinates
            float3x3 F = o.SpinFrame();
            float3 ax = F.c0, ay = F.c1, az = F.c2;
            var sp = new float3[n];
            for (int i = 0; i < n; i++) sp[i] = new float3(math.dot(pos[i], ax), math.dot(pos[i], ay), math.dot(pos[i], az));

            // 1. sunlight per month
            var Q = Insolation(sp, o, inp.starFlux);   // [month][vertex], W/m²
            long tIns = sw.ElapsedMilliseconds;

            // 2. temperature (sea level), then elevation
            var lapse = new float[n];
            for (int i = 0; i < n; i++) lapse[i] = LapseKPerKm * math.max(elevKm[i] - sea, 0f);
            // first pass: snow cover from temperature alone (refined below once the snowfall is known)
            // the atmosphere's heat transport: mostly between latitude bands (the eddies' pole-ward transport), a
            // small part between neighbours (§5.1.8)
            var T0 = EnergyBalance(Q, ocean, lapse, adj, inp, o, R, null, out var sst, out var seaIce);
            var Tm = new float[Months][];
            var Tann = new float[n]; var Twarm = new float[n]; var Tcold = new float[n];
            for (int m = 0; m < Months; m++) Tm[m] = new float[n];
            float[][] dryK = null;   // per month: dry ground's surface excess, K (set once the precipitation is known)
            void SurfaceTemperatures()
            {
                for (int m = 0; m < Months; m++)
                    for (int i = 0; i < n; i++) Tm[m][i] = T0[m][i] - lapse[i] + (dryK != null ? dryK[m][i] : 0f);
                for (int i = 0; i < n; i++)
                {
                    float sum = 0f, hi = float.MinValue, lo = float.MaxValue;
                    for (int m = 0; m < Months; m++) { float v = Tm[m][i]; sum += v; hi = math.max(hi, v); lo = math.min(lo, v); }
                    Tann[i] = sum / Months; Twarm[i] = hi; Tcold[i] = lo;
                }
            }
            SurfaceTemperatures();
            long tTemp = sw.ElapsedMilliseconds;

            // 3–4. circulation and moisture per season (two passes through the year; the second is kept)
            int cells = o.spinMode == SpinMode.TidallyLocked ? 1 : CellsPerHemisphere(o.RotationDays);
            float spinSign = o.retrograde ? -1f : 1f;
            float spacing = (float)math.sqrt(totalArea / n);
            var seasonRain = new double[Seasons][]; var seasonEvap = new double[Seasons][];
            var windSum = new float3[n];
            var qv = new float[n]; var qn = new float[n];
            var Ts = new float[n]; var wind = new float3[n]; var uplift = new float[n];
            var upTri = new int[n]; var upW = new float3[n]; var climb = new float[n];
            var soil = new float[n]; for (int i = 0; i < n; i++) soil[i] = 0.5f * SoilCapacity;
            // storm mixing: per-vertex diffusivity (spin-frame latitude shape; uniform on a locked planet), applied
            // implicitly every DiffuseEverySteps steps; a step is the time to cross one mesh spacing at BaseWindMs
            var eddyK = new float[n];
            float kScale = EddyDiffusivity1Bar * math.clamp(inp.pressureBar, 0.1f, 3f) * TransportScale(o);
            for (int i = 0; i < n; i++)
            {
                float sl = math.clamp(sp[i].y, -1f, 1f);
                float storm = o.spinMode == SpinMode.TidallyLocked ? 1f : 4f * sl * sl * (1f - sl * sl);   // sin²(2·lat)
                eddyK[i] = kScale * (EddyTropicsShare + (1f - EddyTropicsShare) * storm);
            }
            float stepSeconds = spacing * 1000f / BaseWindMs;
            float diffW = DiffuseEverySteps * stepSeconds / (R * 1000f * R * 1000f) / math.sqrt(3f);   // × (k_i + k_j)/2 per edge
            var cgq = new CgWork(n); var qrhs = new float[n];
            var thermal = new ThermalWork(n);
            for (int cycle = 0; cycle < 2; cycle++)
                for (int se = 0; se < Seasons; se++)
                {
                    for (int i = 0; i < n; i++) Ts[i] = (Tm[3 * se][i] + Tm[3 * se + 1][i] + Tm[3 * se + 2][i]) / 3f;
                    Circulation(sp, ax, ay, az, Ts, area, o, cells, spinSign, wind, uplift);
                    if (o.spinMode != SpinMode.TidallyLocked && ThermalWindGain > 0f)
                        ThermalCirculation(sp, ax, ay, az, Ts, lapse, area, adj, R, spinSign, wind, uplift, thermal);
                    if (cycle == 1) for (int i = 0; i < n; i++) windSum[i] += wind[i];
                    System.Threading.Tasks.Parallel.For(0, n, i =>
                    {
                        float3 p = pos[i];
                        float speed = math.length(wind[i]);
                        float3 dir = speed > 1e-4f ? wind[i] / speed : float3.zero;
                        float step = spacing * math.max(speed / BaseWindMs, 0.2f) / R;
                        float3 q = math.normalize(p - dir * step);
                        if (!geo.Locate(q, out upTri[i], out upW[i])) { upTri[i] = -1; return; }
                        int a = tri[upTri[i] * 3], b = tri[upTri[i] * 3 + 1], c = tri[upTri[i] * 3 + 2];
                        float hUp = upW[i].x * math.max(elevKm[a], sea) + upW[i].y * math.max(elevKm[b], sea) + upW[i].z * math.max(elevKm[c], sea);
                        climb[i] = math.max(math.max(elevKm[i], sea) - hUp, 0f);
                    });
                    int steps = cycle == 0 && se == 0 ? FirstSeasonSteps : SeasonSteps;
                    if (cycle == 1 && DiagRain != null) { DiagRain[se] = new float4[n]; if (DiagRh != null) DiagRh[se] = new float[n]; }
                    var rain = cycle == 1 ? (seasonRain[se] = new double[n]) : null;
                    var evap = cycle == 1 ? (seasonEvap[se] = new double[n]) : null;
                    for (int it = 0; it < steps; it++)
                    {
                        bool acc = rain != null && it >= steps - AverageSteps;
                        var src = qv; var dst = qn;
                        System.Threading.Tasks.Parallel.For(0, n, i =>
                        {
                            float q = 0f;
                            if (upTri[i] >= 0)
                            {
                                int t = upTri[i]; float3 w = upW[i];
                                q = w.x * src[tri[t * 3]] + w.y * src[tri[t * 3 + 1]] + w.z * src[tri[t * 3 + 2]];
                            }
                            float T = Ts[i];
                            float qs = math.exp(0.07f * (T - 288f));
                            if (ocean[i])
                            {
                                float e = (T > FreezeK ? OceanUptake : 0.1f * OceanUptake) * math.max(qs - q, 0f);
                                q += e;
                                if (acc) evap[i] += e;
                            }
                            float U = uplift[i];
                            float rate = BaseRain * (1f + 1.5f * math.max(U, 0f)) * (1f - 0.7f * math.max(-U, 0f))
                                         + math.min(ClimbRainPerKm * climb[i], 0.6f) * ClimbHumidity(q / qs);
                            float r = math.min(q * math.saturate(rate) + ExcessRain * math.max(q - qs, 0f), q);
                            if (acc && DiagRain != null)
                            {
                                float rb = q * math.saturate(BaseRain * (1f + 1.5f * math.max(U, 0f)) * (1f - 0.7f * math.max(-U, 0f)));
                                float rc = q * math.saturate(rate) - rb;
                                DiagRain[se][i] += new float4(rb, rc, r - rb - rc, U / AverageSteps);
                                if (DiagRh != null) DiagRh[se][i] += q / qs / AverageSteps;
                            }
                            q -= r;
                            if (!ocean[i])
                            {
                                // soil bucket: rain in, evaporation out (by wetness and how far the air is from
                                // saturation), overflow runs off, slow drainage
                                float W = soil[i] + r;
                                float beta = math.saturate(W / SoilCapacity);
                                float et = math.min(LandEvapFactor * OceanUptake * (T > 273.15f ? 1f : FrozenSoilEvap)
                                                    * beta * math.max(qs - q, 0f), W);
                                q += et;
                                soil[i] = math.min(W - et, SoilCapacity) * (1f - SoilDrainPerStep);
                            }
                            dst[i] = q;
                            if (acc) rain[i] += r;
                        });
                        qv = dst; qn = src;
                        if ((it + 1) % DiffuseEverySteps == 0) DiffuseMoisture(adj, eddyK, diffW, qv, qrhs, cgq);
                    }
                }
            // calibration to a global yearly mean
            double sumRain = 0;
            for (int se = 0; se < Seasons; se++) for (int i = 0; i < n; i++) sumRain += seasonRain[se][i] * area[i];
            double meanRain = sumRain / Seasons / math.max(totalArea, 1e-9);
            // the sea that evaporates: ocean by season, frozen sea at the moisture step's reduced uptake (0.1), so a
            // planet whose seas are mostly frozen gets less rain in total instead of all of it on its open water
            double openArea = 0;
            for (int se = 0; se < Seasons; se++)
                for (int i = 0; i < n; i++)
                {
                    if (!ocean[i]) continue;
                    float Tse = (Tm[3 * se][i] + Tm[3 * se + 1][i] + Tm[3 * se + 2][i]) / 3f;
                    openArea += area[i] * (Tse > FreezeK ? 1.0 : 0.1);
                }
            float openFrac = (float)(openArea / Seasons / math.max(totalArea, 1e-9));
            float target = inp.liquidWaterKm3 > 0f
                ? EarthPrecipMmYr * math.exp(PrecipPerK * (inp.meanTempK - 288f)) * math.min(1f, openFrac / 0.3f) : 0f;
            float scale = meanRain > 0 ? (float)(target / meanRain) : 0f;
            var precip = new float[n]; var precipS = new float4[n]; var windMean = new float3[n];
            for (int i = 0; i < n; i++)
            {
                var v = new float4((float)seasonRain[0][i], (float)seasonRain[1][i], (float)seasonRain[2][i], (float)seasonRain[3][i]) * scale;
                precipS[i] = v; precip[i] = math.csum(v) / Seasons; windMean[i] = windSum[i] / Seasons;
            }
            // evaporation from the sea, mm/yr, on the precipitation's scale (the freshwater forcing of salinity)
            var evapMm = new float[n];
            for (int i = 0; i < n; i++)
                if (ocean[i]) evapMm[i] = (float)((seasonEvap[0][i] + seasonEvap[1][i] + seasonEvap[2][i] + seasonEvap[3][i]) * scale / Seasons);
            long tMoist = sw.ElapsedMilliseconds;

            float3[] current = null; float[] gyrePsi = null; float[] ekman = null; long gyreMs = 0; float gyreCourant = 0f;
            Overturning.Result overturning = null;
            // dry ground's surface excess, from the first pass's temperatures and this precipitation
            dryK = new float[Months][];
            for (int m = 0; m < Months; m++) dryK[m] = new float[n];
            for (int i = 0; i < n; i++)
            {
                if (ocean[i]) continue;
                float pet = Hydrology.PetMm(Tann[i] - 273.15f, Twarm[i] - 273.15f, Tcold[i] - 273.15f, Hydrology.PetMmPerDegreeMonth);
                float ef = pet > 1f ? math.saturate(precip[i] / pet) : 1f;
                for (int m = 0; m < Months; m++)
                {
                    float rn = math.max(SurfaceSunShare * Q[m][i] - SurfaceNetLongwaveW, 0f);
                    dryK[m][i] = DryWarmKPerW * rn * (1f - ef);
                }
            }

            // second temperature pass: the reflective snow cover on land needs snowfall (dry cold land stays dark); sea
            // ice needs none. Precipitation and winds keep the first pass's temperatures.
            {
                float yearsA = math.max(o.yearLengthDays, 1f) / 365.25f;
                var cover = new float[n];
                for (int i = 0; i < n; i++)
                {
                    if (ocean[i]) { cover[i] = 1f; continue; }
                    double snowfall = 0;
                    for (int m = 0; m < Months; m++)
                        snowfall += precipS[i][m / 3] / Months * math.saturate((RainAllK - Tm[m][i]) / (RainAllK - SnowAllK));
                    cover[i] = math.saturate((float)(snowfall / SnowCoverRefMm));
                }
                if (oceanCirculation) {
                var swG = System.Diagnostics.Stopwatch.StartNew();
                current = OceanGyres.Solve(pos, adj, ocean, windMean, spinSign * ay, o.RotationDays, R * 1000f,
                                           MixedLayerM + DeepLayerM, out gyrePsi);
                gyreMs = swG.ElapsedMilliseconds;
                var fresh = new float[n];
                for (int i = 0; i < n; i++) if (ocean[i]) fresh[i] = precip[i] - evapMm[i];
                overturning = Overturning.Solve(pos, adj, ocean, sst, fresh, current, o.RotationDays, R * 1000f,
                                                MixedLayerM + DeepLayerM);
                var flow = new float3[n];
                for (int i = 0; i < n; i++) flow[i] = current[i] + overturning.velocityMs[i];
                ekman = OceanGyres.EkmanUpwelling(pos, adj, ocean, windMean, spinSign * ay, o.RotationDays, R * 1000f);
                T0 = EnergyBalance(Q, ocean, lapse, adj, inp, o, R, cover, out sst, out seaIce, pos, flow,
                                   overturning.upwellingMs, overturning.abyssK, ekman, out gyreCourant);
                } else T0 = EnergyBalance(Q, ocean, lapse, adj, inp, o, R, cover, out sst, out seaIce);
                SurfaceTemperatures();
            }
            long tTemp2 = sw.ElapsedMilliseconds;

            // 5. ice sheets: snow against melt, only if some land month is cold enough to snow
            float coldestLand = float.MaxValue;
            for (int i = 0; i < n; i++) if (!ocean[i]) coldestLand = math.min(coldestLand, Tcold[i]);
            float[] ice = null;
            if (coldestLand < RainAllK)
            {
                ice = new float[n];
                float years = math.max(o.yearLengthDays, 1f) / 365.25f;       // the planet's year in Earth years
                float daysPerMonth = math.max(o.yearLengthDays, 1f) / Months;
                for (int i = 0; i < n; i++)
                {
                    if (ocean[i]) continue;
                    double snow = 0, melt = 0;                                  // mm water over one planet year
                    for (int m = 0; m < Months; m++)
                    {
                        float T = Tm[m][i];
                        float pMonth = precipS[i][m / 3] * years / Months;
                        snow += pMonth * math.saturate((RainAllK - T) / (RainAllK - SnowAllK));
                        melt += DegreeDayFactor * PositiveDegreeDays(T - 273.15f, DegreeDaySigmaK, daysPerMonth);
                        if (T < 273.15f) melt += SublimationMmYr0 * math.exp(0.07f * (T - 273.15f)) * years / Months;
                    }
                    ice[i] = math.saturate((float)((snow - melt) / years / IceFullBalanceMmYr));
                }
            }
            return new Result
            {
                temperatureK = Tann, warmestMonthK = Twarm, coldestMonthK = Tcold, precipitationMmYr = precip,
                precipitationSeasonMmYr = precipS, windMs = windMean, iceFraction = ice, seaLevelKm = sea, cells = cells,
                seaSurfaceK = sst, seaIceFraction = seaIce, oceanCurrentMs = current, gyreStreamM3s = gyrePsi,
                gyreMs = gyreMs, gyreCourant = gyreCourant, overturning = overturning, evaporationMmYr = evapMm, ekmanUpwellingMs = ekman,
                rawMeanRain = (float)meanRain, rainScale = scale,
                insolationMs = tIns, temperatureMs = tTemp - tIns + (tTemp2 - tMoist), moistureMs = tMoist - tTemp
            };
        }

        // ------------------------------------------------------------------ sunlight
        /// <summary>Mean sunlight per month (12 bins of the year from the northern spring equinox) at each vertex, W/m²
        /// on a horizontal surface. sp = vertex positions in the spin frame.</summary>
        public static float[][] Insolation(float3[] sp, OrbitSpin o, float starFlux)
        {
            int n = sp.Length;
            var Q = new float[Months][];
            float e = math.clamp(o.eccentricity, 0f, 0.95f);
            float eps = math.radians(math.clamp(o.axialTiltDeg, 0f, 90f));
            float lp = math.radians(o.periapsisSolarLongitudeDeg);
            float year = math.max(o.yearLengthDays, 1f);
            float S = SolarConstant * starFlux * math.sqrt(1f - e * e);    // so the yearly mean is SolarConstant × starFlux
            // time (days from periapsis) of the northern spring equinox: solar longitude 0 ⇒ true anomaly −lp
            float t0 = MeanAnomalyOfTrue(-lp, e) / (2f * math.PI) * year;
            bool fast = o.spinMode == SpinMode.Free && o.RotationDays < year / 20f;
            int sub = fast ? 6 : 48, cyc = fast ? 1 : o.CycleYears;
            float rotRate = 2f * math.PI / math.max(o.RotationDays, 1e-3f) * (o.retrograde ? -1f : 1f);   // rad/day
            float ra0 = RightAscension(TrueAnomaly(0f, e, year) + lp, eps);
            for (int m = 0; m < Months; m++)
            {
                var q = Q[m] = new float[n];
                for (int k = 0; k < cyc; k++)
                    for (int j = 0; j < sub; j++)
                    {
                        float t = t0 + (m + (j + 0.5f) / sub) * year / Months + k * year;
                        float nu = TrueAnomaly(t, e, year);
                        float rf = (1f + e * math.cos(nu)) / (1f - e * e);
                        float flux = S * rf * rf;
                        float ls = nu + lp;
                        float dec = math.asin(math.sin(eps) * math.sin(ls));
                        float w = 1f / (sub * cyc);
                        if (fast)
                        {
                            float sd = math.sin(dec), cd = math.cos(dec);
                            System.Threading.Tasks.Parallel.For(0, n, i =>
                            {
                                float sl = math.clamp(sp[i].y, -1f, 1f), cl = math.sqrt(math.max(1f - sl * sl, 0f));
                                float x = -sl * sd / math.max(cl * cd, 1e-6f);
                                float h0 = x <= -1f ? math.PI : x >= 1f ? 0f : math.acos(x);
                                q[i] += w * flux / math.PI * (h0 * sl * sd + cl * cd * math.sin(h0));
                            });
                        }
                        else
                        {
                            // longitude under the star: its right ascension minus the planet's turn; 0 at periapsis
                            float alpha = RightAscension(ls, eps) - ra0 - rotRate * (t - 0f);
                            float3 sdir = new float3(math.cos(dec) * math.cos(alpha), math.sin(dec), math.cos(dec) * math.sin(alpha));
                            System.Threading.Tasks.Parallel.For(0, n, i => q[i] += w * flux * math.max(math.dot(sp[i], sdir), 0f));
                        }
                    }
            }
            return Q;
        }

        static float RightAscension(float ls, float eps) => math.atan2(math.cos(eps) * math.sin(ls), math.cos(ls));

        /// <summary>True anomaly at time t (days from periapsis): Kepler's equation by Newton's method.</summary>
        public static float TrueAnomaly(float t, float e, float year)
        {
            double M = 2.0 * math.PI_DBL * (t / year - math.floor(t / year)), E = e < 0.8 ? M : math.PI_DBL;
            for (int k = 0; k < 30; k++) E -= (E - e * math.sin(E) - M) / (1.0 - e * math.cos(E));
            return (float)(2.0 * math.atan2(math.sqrt(1.0 + e) * math.sin(E / 2.0), math.sqrt(1.0 - e) * math.cos(E / 2.0)));
        }

        static float MeanAnomalyOfTrue(float nu, float e)
        {
            float E = 2f * math.atan2(math.sqrt(1f - e) * math.sin(nu / 2f), math.sqrt(1f + e) * math.cos(nu / 2f));
            float M = E - e * math.sin(E);
            return M < 0f ? M + 2f * math.PI : M;
        }

        // ------------------------------------------------------------------ temperature
        /// <summary>Ocean heat transport for one month: implicit lateral diffusion of the deep layer over ocean
        /// neighbours (cotangent weight 1/√3 per ocean–ocean edge), (a_i + c·Σ_j)·Td_i − c·Σ_j Td_j = a_i·Td_i(old), by
        /// preconditioned conjugate gradients. Conserves the deep layer's heat; land vertices are untouched.</summary>
        static void DiffuseOcean(MeshAdjacency adj, float[] a, bool[] ocean, float[] Td, float coef, CgWork g)
        {
            int n = Td.Length; float c = coef / math.sqrt(3f);
            var r = g.r; var z = g.z; var p = g.p; var Ap = g.q; var diag = g.diag; var rhs = g.rhs;
            void Apply(float[] x, float[] y) => System.Threading.Tasks.Parallel.For(0, n, i =>
            {
                float xi = x[i], sum = a[i] * xi;
                if (ocean[i])
                    for (int e = adj.start[i]; e < adj.start[i + 1]; e++) { int j = adj.nb[e]; if (ocean[j]) sum += c * (xi - x[j]); }
                y[i] = sum;
            });
            for (int i = 0; i < n; i++)
            {
                float d = a[i];
                if (ocean[i]) for (int e = adj.start[i]; e < adj.start[i + 1]; e++) if (ocean[adj.nb[e]]) d += c;
                diag[i] = d; rhs[i] = a[i] * Td[i];
            }
            Apply(Td, Ap);
            double rz = 0, bb = 0;
            for (int i = 0; i < n; i++) { r[i] = rhs[i] - Ap[i]; z[i] = r[i] / diag[i]; p[i] = z[i]; rz += (double)r[i] * z[i]; bb += (double)rhs[i] * rhs[i]; }
            double tol = 1e-10 * bb;
            for (int it = 0; it < 200; it++)
            {
                double rr = 0; for (int i = 0; i < n; i++) rr += (double)r[i] * r[i];
                if (rr <= tol) break;
                Apply(p, Ap);
                double pq = 0; for (int i = 0; i < n; i++) pq += (double)p[i] * Ap[i];
                if (pq <= 0) break;
                float alpha = (float)(rz / pq); double rzNew = 0;
                for (int i = 0; i < n; i++) { Td[i] += alpha * p[i]; r[i] -= alpha * Ap[i]; z[i] = r[i] / diag[i]; rzNew += (double)r[i] * z[i]; }
                float beta = (float)(rzNew / rz); rz = rzNew;
                for (int i = 0; i < n; i++) p[i] = z[i] + beta * p[i];
            }
        }

        /// <summary>Monthly sea-level temperature per vertex (over the ocean, the air), K: a repeating year of the energy
        /// balance, the outgoing radiation's offset adjusted so the area-weighted yearly mean is inp.meanTempK.</summary>
        /// <param name="snowCover">Per vertex, how much of the ice-albedo feedback applies (0 … 1; null = all).</param>
        /// <param name="sstK">Ocean vertices: yearly-mean sea-surface temperature (K); 0 elsewhere.</param>
        /// <param name="seaIce">Ocean vertices: share of the year's months that start with sea ice; 0 elsewhere.</param>
        static float[][] EnergyBalance(float[][] Q, bool[] ocean, float[] lapseK, MeshAdjacency adj, FormationClimateInputs inp, OrbitSpin o, float R,
                                       float[] snowCover, out float[] sstK, out float[] seaIce)
            => EnergyBalance(Q, ocean, lapseK, adj, inp, o, R, snowCover, out sstK, out seaIce, null, null, null, 0f, null, out _);

        /// <param name="currentMs">Ocean current (m/s) carrying the mixed and deep layers' heat each month; null: none.</param>
        static float[][] EnergyBalance(float[][] Q, bool[] ocean, float[] lapseK, MeshAdjacency adj, FormationClimateInputs inp, OrbitSpin o, float R,
                                       float[] snowCover, out float[] sstK, out float[] seaIce,
                                       float3[] pos, float3[] currentMs, float[] upwellingMs, float abyssK, float[] ekmanMs,
                                       out float courant)
        {
            // Per vertex (unit-sphere area a): a·C·dT/dt = a·(absorbed − OLR) + w·Σ(T_j − T_i). On an equilateral mesh the
            // cotangent Laplacian weight is 1/√3 per edge, so w = D/√3 whatever the resolution (D in W/m²/K, the
            // energy-balance-model diffusion on the unit sphere). Each month is one implicit step, solved by
            // preconditioned conjugate gradients (the matrix is symmetric positive definite). Diffusion conserves the
            // area-weighted sum, so the outgoing-radiation offset calibrates the global mean exactly.
            // Ice-albedo feedback: snow and ice (surface temperature, after the lapse rate, below freezing) reflect more
            // sunlight, which is what makes the poles of an Earth-like planet as cold as they are.
            int n = ocean.Length;
            var a = adj.vertexArea;
            double totalA = 0; for (int i = 0; i < n; i++) totalA += a[i];
            float dt = math.max(o.yearLengthDays, 1f) * 86400f / Months;
            float w = math.max(Diffusion1Bar * inp.pressureBar, MinDiffusion) * TransportScale(o) / math.sqrt(3f);
            float absorb = 1f - inp.albedo;
            var Qmean = new float[n];
            for (int m = 0; m < Months; m++) for (int i = 0; i < n; i++) Qmean[i] += Q[m][i] / Months;
            double meanQ = 0; for (int i = 0; i < n; i++) meanQ += Qmean[i] * a[i]; meanQ /= totalA;
            float A = (float)(absorb * meanQ) - OlrB * (inp.meanTempK - 273.15f);   // OLR = A + B·(T − 273.15)

            var cdt = new float[n]; var rhs = new float[n];
            var T = new float[n]; for (int i = 0; i < n; i++) T[i] = inp.meanTempK;
            var cg = new CgWork(n);

            // 1. the yearly-mean steady state (no storage term) as the starting point, the offset recalibrated as the
            // ice cover settles
            // warm start: the first rounds without the feedback, so each place starts from its sunlight-driven temperature
            for (int round = 0; round < WarmStartRounds + 6; round++)
            {
                float fb = round < WarmStartRounds ? 0f : 1f;
                for (int i = 0; i < n; i++)
                {
                    cdt[i] = 0f;
                    float cov = snowCover != null ? snowCover[i] : 1f;
                    rhs[i] = a[i] * ((absorb - fb * cov * IceAlbedo(T[i] - lapseK[i])) * Qmean[i] - A + OlrB * 273.15f);
                }
                SolveImplicit(adj, a, cdt, w, rhs, T, cg, 400);
                double m0 = 0; for (int i = 0; i < n; i++) m0 += T[i] * a[i];
                A -= OlrB * (inp.meanTempK - (float)(m0 / totalA));
            }

            // 2. two years of monthly implicit steps from the steady state; the second is kept. Over the ocean the
            // air (implicit, with the diffusion) and then the sea surface (implicit per vertex, with the new air) are
            // stepped in turn; the deep layer explicitly; currents spread the deep layer over the ocean
            var outT = new float[Months][]; for (int m = 0; m < Months; m++) outT[m] = new float[n];
            // seasonal split (§5.1.8): the departures from the yearly-mean steady state are spread by
            // SeasonalTransportShare of the transport, the steady state itself by all of it. The matrix carries the weak
            // part; the rest acts on the steady state as a fixed source. (Updating that source from each year's mean
            // instead overshoots year on year once the share is below about a half.)
            float wS = SeasonalSplit ? w * SeasonalTransportShare : w;
            var lapMean = SeasonalSplit ? new float[n] : null;
            if (SeasonalSplit) Laplacian(adj, T, lapMean);
            var To = new float[n]; var Eice = new float[n]; var Td = new float[n];
            for (int i = 0; i < n; i++)
            {
                if (!ocean[i]) continue;
                To[i] = math.max(T[i], FreezeK); Td[i] = To[i];
                Eice[i] = T[i] < FreezeK - 2f ? IceLatentJm3 * InitialIceM : 0f;
            }
            var cgO = new CgWork(n);
            var adv = currentMs != null ? new OceanGyres.Advection(pos, adj, ocean, currentMs, dt, R * 1000f) : null;
            courant = adv != null ? adv.MaxCourant : 0f;
            float Cd = OceanHeatCapacity / 60f * DeepLayerM;
            sstK = new float[n]; seaIce = new float[n];
            int years = SpinUpYears;
            for (int year = 0; year < years; year++)
                for (int m = 0; m < Months; m++)
                {
                    var Qm = Q[m];
                    bool last = year == years - 1;
                    for (int i = 0; i < n; i++)
                    {
                        float cov = snowCover != null ? snowCover[i] : 1f;
                        if (!ocean[i])
                        {
                            cdt[i] = LandHeatCapacity / dt;
                            rhs[i] = a[i] * (cdt[i] * T[i] + (absorb - cov * IceAlbedo(T[i] - lapseK[i])) * Qm[i] - A + OlrB * 273.15f);
                            continue;
                        }
                        bool ice = Eice[i] > 0f;
                        float h = ice ? IceConductance : OpenWaterCoupling;
                        cdt[i] = AirHeatCapacity / dt + h;
                        rhs[i] = a[i] * (AirHeatCapacity / dt * T[i] + h * To[i]
                                         + (absorb - (ice ? IceAlbedoBoost : 0f)) * Qm[i] - A + OlrB * 273.15f);
                        if (last) { if (ice) seaIce[i] += 1f / Months; }
                    }
                    if (SeasonalSplit) for (int i = 0; i < n; i++) rhs[i] -= (w - wS) * lapMean[i];
                    SolveImplicit(adj, a, cdt, wS, rhs, T, cg, 200);
                    for (int i = 0; i < n; i++)
                    {
                        if (!ocean[i]) continue;
                        bool ice = Eice[i] > 0f;
                        if (ice && T[i] > 273.15f)
                        {
                            // surface melt: an ice surface above 0 °C spends the excess on melting (summer sunlight melts
                            // sea ice from the top, which conduction alone would not)
                            float ks = AirHeatCapacity + (IceConductance + OlrB) * dt;
                            float melt = math.min(Eice[i], ks * (T[i] - 273.15f));
                            Eice[i] -= melt; T[i] -= melt / ks;
                            ice = Eice[i] > 0f;
                        }
                        float h = ice ? IceConductance : OpenWaterCoupling;
                        float g = ice ? DeepMixUnderIce : To[i] < Td[i] ? DeepMixWinter : DeepMixSummer;
                        float k = OceanHeatCapacity + (h + g) * dt;   // J/m²/K over the month
                        float tNew = (OceanHeatCapacity * To[i] + dt * (h * T[i] + g * Td[i])) / k;
                        if (tNew < FreezeK) { Eice[i] += k * (FreezeK - tNew); tNew = FreezeK; }
                        else if (Eice[i] > 0f)
                        {
                            float avail = k * (tNew - FreezeK), melt = math.min(Eice[i], avail);
                            Eice[i] -= melt; tNew = FreezeK + (avail - melt) / k;
                        }
                        To[i] = tNew;
                        Td[i] += dt * g * (To[i] - Td[i]) / Cd;
                        if (last) sstK[i] += To[i] / Months;
                    }
                    // wind-driven gyres carry the upper ocean's heat (both layers move together)
                    if (adv != null)
                    {
                        adv.Apply(Td);
                        adv.Apply(To);
                        // abyssal water rising into the upper ocean (the overturning's return), both layers
                        if (upwellingMs != null)
                            for (int i = 0; i < n; i++)
                            {
                                if (!ocean[i] || upwellingMs[i] <= 0f) continue;
                                float f = 1f - math.exp(-upwellingMs[i] * dt / (MixedLayerM + DeepLayerM));
                                Td[i] += f * (abyssK - Td[i]); To[i] = math.max(To[i] + f * (abyssK - To[i]), FreezeK);
                            }
                        // wind-driven (Ekman) vertical motion (§5.1.10): rising water replaces the mixed layer with the
                        // layer below and that layer with water from beneath it (the overturning's abyssal water);
                        // sinking water carries the mixed layer down into the layer below
                        if (ekmanMs != null)
                            for (int i = 0; i < n; i++)
                            {
                                if (!ocean[i] || ekmanMs[i] == 0f) continue;
                                float wv = ekmanMs[i];
                                float fm = 1f - math.exp(-math.abs(wv) * dt / MixedLayerM);
                                float fd = 1f - math.exp(-math.abs(wv) * dt / DeepLayerM);
                                if (wv > 0f)
                                {
                                    To[i] = math.max(To[i] + fm * (Td[i] - To[i]), FreezeK);
                                    Td[i] += fd * (abyssK - Td[i]);
                                }
                                else Td[i] += fd * (To[i] - Td[i]);
                            }
                        // the mixed layer at its freezing point under ice stays there; warm water arriving melts ice
                        for (int i = 0; i < n; i++)
                        {
                            if (!ocean[i] || Eice[i] <= 0f) continue;
                            if (To[i] > FreezeK)
                            {
                                float melt = math.min(Eice[i], OceanHeatCapacity * (To[i] - FreezeK));
                                Eice[i] -= melt; To[i] -= melt / OceanHeatCapacity;
                            }
                            else To[i] = FreezeK;
                        }
                    }
                    // eddies: the deep layer spreads over the ocean (unit-sphere Laplacian; κ·dt/R²)
                    DiffuseOcean(adj, a, ocean, Td, OceanDiffusivity * dt / (R * 1000f * R * 1000f), cgO);
                    if (last) System.Array.Copy(T, outT[m], n);
                }
            // the remaining offset (from the seasonal ice cover and sea ice heat capacity) as a uniform shift
            double mean = 0;
            for (int m = 0; m < Months; m++) for (int i = 0; i < n; i++) mean += outT[m][i] * a[i];
            float shift = inp.meanTempK - (float)(mean / (Months * totalA));
            for (int m = 0; m < Months; m++) for (int i = 0; i < n; i++) outT[m][i] += shift;
            return outT;
        }

        /// <summary>Storm mixing over DiffuseEverySteps steps, implicit: (a_i + Σ_j w_ij)·q_i − Σ_j w_ij·q_j = a_i·q_i(old),
        /// w_ij = diffW·(k_i + k_j)/2 (cotangent weight on an equilateral mesh). Conserves the area-weighted total.</summary>
        static void DiffuseMoisture(MeshAdjacency adj, float[] k, float diffW, float[] q, float[] rhs, CgWork g)
        {
            int n = q.Length; var a = adj.vertexArea;
            var r = g.r; var z = g.z; var p = g.p; var Ap = g.q; var diag = g.diag;
            for (int i = 0; i < n; i++)
            {
                float d = a[i];
                for (int e = adj.start[i]; e < adj.start[i + 1]; e++) d += diffW * 0.5f * (k[i] + k[adj.nb[e]]);
                diag[i] = d; rhs[i] = a[i] * q[i];
            }
            void Apply(float[] x, float[] y) => System.Threading.Tasks.Parallel.For(0, n, i =>
            {
                float xi = x[i], s = a[i] * xi;
                for (int e = adj.start[i]; e < adj.start[i + 1]; e++) { int j = adj.nb[e]; s += diffW * 0.5f * (k[i] + k[j]) * (xi - x[j]); }
                y[i] = s;
            });
            Apply(q, Ap);
            double rz = 0, bb = 0;
            for (int i = 0; i < n; i++) { r[i] = rhs[i] - Ap[i]; z[i] = r[i] / diag[i]; p[i] = z[i]; rz += (double)r[i] * z[i]; bb += (double)rhs[i] * rhs[i]; }
            double tol = 1e-8 * bb;
            for (int it = 0; it < 60; it++)
            {
                double rr = 0; for (int i = 0; i < n; i++) rr += (double)r[i] * r[i];
                if (rr <= tol) break;
                Apply(p, Ap);
                double pq = 0; for (int i = 0; i < n; i++) pq += (double)p[i] * Ap[i];
                if (pq <= 0) break;
                float alpha = (float)(rz / pq); double rzNew = 0;
                for (int i = 0; i < n; i++) { q[i] += alpha * p[i]; r[i] -= alpha * Ap[i]; z[i] = r[i] / diag[i]; rzNew += (double)r[i] * z[i]; }
                float beta = (float)(rzNew / rz); rz = rzNew;
                for (int i = 0; i < n; i++) p[i] = z[i] + beta * p[i];
            }
            for (int i = 0; i < n; i++) q[i] = math.max(q[i], 0f);
        }

        /// <summary>Extra planetary albedo of snow and ice cover: none above freezing, full IceAlbedoBoost 10 K below.</summary>
        static float IceAlbedo(float surfaceK) => IceAlbedoBoost * math.smoothstep(273.15f, 263.15f, surfaceK);

        sealed class CgWork
        {
            public readonly float[] r, z, p, q, diag, rhs;
            public CgWork(int n) { r = new float[n]; z = new float[n]; p = new float[n]; q = new float[n]; diag = new float[n]; rhs = new float[n]; }
        }

        /// <summary>Solves (a·(cdt + B) + w·L)·T = rhs, L the graph Laplacian, by Jacobi-preconditioned conjugate
        /// gradients from the current T. Sums are sequential (deterministic).</summary>
        static void SolveImplicit(MeshAdjacency adj, float[] a, float[] cdt, float w, float[] rhs, float[] T, CgWork g, int maxIter)
        {
            int n = T.Length;
            var r = g.r; var z = g.z; var p = g.p; var q = g.q; var diag = g.diag;
            for (int i = 0; i < n; i++) diag[i] = a[i] * (cdt[i] + OlrB) + w * (adj.start[i + 1] - adj.start[i]);
            Apply(adj, a, cdt, w, T, q);
            double rz = 0, bb = 0;
            for (int i = 0; i < n; i++) { r[i] = rhs[i] - q[i]; z[i] = r[i] / diag[i]; p[i] = z[i]; rz += (double)r[i] * z[i]; bb += (double)rhs[i] * rhs[i]; }
            double tol = 1e-8 * bb;   // relative residual 1e-4
            for (int it = 0; it < maxIter; it++)
            {
                double rr = 0; for (int i = 0; i < n; i++) rr += (double)r[i] * r[i];
                if (rr <= tol) break;
                Apply(adj, a, cdt, w, p, q);
                double pq = 0; for (int i = 0; i < n; i++) pq += (double)p[i] * q[i];
                if (pq <= 0) break;
                float alpha = (float)(rz / pq);
                double rzNew = 0;
                for (int i = 0; i < n; i++) { T[i] += alpha * p[i]; r[i] -= alpha * q[i]; z[i] = r[i] / diag[i]; rzNew += (double)r[i] * z[i]; }
                float beta = (float)(rzNew / rz); rz = rzNew;
                for (int i = 0; i < n; i++) p[i] = z[i] + beta * p[i];
            }
        }

        /// <summary>y_i = Σ_j (x_i − x_j) over the neighbours (the unweighted mesh Laplacian Apply uses).</summary>
        static void Laplacian(MeshAdjacency adj, float[] x, float[] y)
        {
            System.Threading.Tasks.Parallel.For(0, x.Length, i =>
            {
                float xi = x[i], lap = 0f;
                for (int k = adj.start[i]; k < adj.start[i + 1]; k++) lap += xi - x[adj.nb[k]];
                y[i] = lap;
            });
        }

        /// <summary>Whether the seasonal departures get weaker transport than the yearly mean (§5.1.8): the mean is
        /// spread by the full diffusion, the departures by SeasonalTransportShare of it, so continents get their own
        /// seasons without leaving their yearly balance with the ocean. Tunable while open.</summary>
        public static bool SeasonalSplit = true;
        public static float SeasonalTransportShare = 0.5f;

        static void Apply(MeshAdjacency adj, float[] a, float[] cdt, float w, float[] x, float[] y)
        {
            System.Threading.Tasks.Parallel.For(0, x.Length, i =>
            {
                float xi = x[i], lap = 0f;
                for (int k = adj.start[i]; k < adj.start[i + 1]; k++) lap += xi - x[adj.nb[k]];
                y[i] = a[i] * (cdt[i] + OlrB) * xi + w * lap;
            });
        }

        // ------------------------------------------------------------------ circulation
        /// <summary>Surface wind (m/s, tangent, map frame) and uplift (−1 sinking … 1 rising) for a season with surface
        /// temperature Ts. Rotating planets: bands of cells about the season's warmest latitude (spin frame); tidally
        /// locked: one cell from the point under the star (the spin frame's +x).</summary>
        static void Circulation(float3[] sp, float3 ax, float3 ay, float3 az, float[] Ts, float[] area, OrbitSpin o, int cells,
                                float spinSign, float3[] wind, float[] uplift)
        {
            int n = sp.Length;
            if (o.spinMode == SpinMode.TidallyLocked)
            {
                for (int i = 0; i < n; i++)
                {
                    float3 p = sp[i];
                    float c = math.clamp(p.x, -1f, 1f);                       // cos(angle from the substellar point)
                    float3 toward = new float3(1f, 0f, 0f) - p * c;           // along the surface toward it
                    float len = math.length(toward);
                    float3 v = len > 1e-6f ? toward / len * BaseWindMs * math.sqrt(math.max(1f - c * c, 0f)) : float3.zero;
                    wind[i] = v.x * ax + v.y * ay + v.z * az;                 // back to the map frame
                    uplift[i] = c;
                }
                return;
            }
            const int B = 36;
            var sum = new double[B]; var wsum = new double[B];
            for (int i = 0; i < n; i++)
            {
                int b = math.clamp((int)((math.asin(math.clamp(sp[i].y, -1f, 1f)) / math.PI + 0.5f) * B), 0, B - 1);
                sum[b] += Ts[i] * area[i]; wsum[b] += area[i];
            }
            int best = B / 2; double bestT = double.MinValue;
            for (int b = 0; b < B; b++) if (wsum[b] > 0 && sum[b] / wsum[b] > bestT) { bestT = sum[b] / wsum[b]; best = b; }
            float itcz = math.clamp(((best + 0.5f) / B - 0.5f) * 180f, -80f, 80f);
            for (int i = 0; i < n; i++)
            {
                float3 p = sp[i];
                float lat = math.degrees(math.asin(math.clamp(p.y, -1f, 1f)));
                float psi = lat >= itcz ? (lat - itcz) / (90f - itcz) * 90f : (lat - itcz) / (90f + itcz) * 90f;   // 0 at the rainy band
                float band = math.min(math.abs(psi), 89.999f) / (90f / cells);
                int k = math.min((int)band, cells - 1);
                float shape = math.sin(math.PI * (band - k));
                bool towardBand = (k & 1) == 0;
                float sgn = psi >= 0f ? 1f : -1f;
                float v = (towardBand ? -sgn : sgn) * 0.5f * BaseWindMs * shape;          // north (+) or south
                float u = 2f * v * math.clamp(lat / 10f, -1f, 1f);                       // poleward → westerly, equatorward → easterly
                // the trades keep blowing from the east across the rainy band (§5.1.10), where the meridional flow
                // turned into zonal wind fades out
                if (k == 0) { float tw = 30f / cells; u -= EquatorTradeMs * math.exp(-(psi / tw) * (psi / tw)); }
                float3 eg = GeographicEast(p);
                float3 north = math.cross(eg, p);
                float3 ws = u * spinSign * eg + v * north;
                wind[i] = ws.x * ax + ws.y * ay + ws.z * az;
                uplift[i] = math.cos(math.PI * cells * math.abs(psi) / 90f);
            }
        }

        /// <summary>Land–sea circulation (§5.1.7): each season, a place warmer than its latitude's mean (at sea level)
        /// is low pressure, a colder one high pressure (smoothed over ~ThermalSmoothPasses mesh spacings). The wind
        /// circles the anomaly (cyclonic about warm lows, anticyclonic about cool highs, fading toward the equator)
        /// and drifts toward the lows; air rises over the lows and sinks over the highs. This gives summer monsoons
        /// (onshore flow into hot continents), the subtropical highs over cool summer oceans (dry west coasts,
        /// poleward moist flow up the east coasts) and dry winter highs over cold continents. Gain: wind, m/s per K of
        /// anomaly per 1000 km; ThermalConvShare: the drift toward low pressure relative to the circling;
        /// ThermalUpliftPerK: uplift per K of anomaly. Tunable while open.
        /// On with the seasonal split (§5.1.8), which gives continents enough seasonal contrast to drive it: Earth's
        /// station scores 5.13 K / 0.651 without it, 5.01 K / 0.623 at gain 2.</summary>
        public static float ThermalWindGain = 2f, ThermalConvShare = 0.5f, ThermalUpliftPerK = 0.05f;
        public static int ThermalSmoothPasses = 20;

        sealed class ThermalWork
        {
            public readonly float[] phi, tmp;
            public ThermalWork(int n) { phi = new float[n]; tmp = new float[n]; }
        }

        static void ThermalCirculation(float3[] sp, float3 ax, float3 ay, float3 az, float[] Ts, float[] lapse, float[] area,
                                       MeshAdjacency adj, float R, float spinSign, float3[] wind, float[] uplift, ThermalWork wk)
        {
            int n = sp.Length;
            const int B = 36;
            var sum = new double[B]; var wsum = new double[B]; var band = new int[n];
            for (int i = 0; i < n; i++)
            {
                int b = math.clamp((int)((math.asin(math.clamp(sp[i].y, -1f, 1f)) / math.PI + 0.5f) * B), 0, B - 1);
                band[i] = b; sum[b] += (Ts[i] + lapse[i]) * area[i]; wsum[b] += area[i];
            }
            var phi = wk.phi; var tmp = wk.tmp;
            for (int i = 0; i < n; i++) phi[i] = Ts[i] + lapse[i] - (float)(sum[band[i]] / math.max(wsum[band[i]], 1e-9));
            for (int pass = 0; pass < ThermalSmoothPasses; pass++)
            {
                for (int i = 0; i < n; i++)
                {
                    float s = phi[i]; int c = 1;
                    for (int k = adj.start[i]; k < adj.start[i + 1]; k++) { s += phi[adj.nb[k]]; c++; }
                    tmp[i] = s / c;
                }
                System.Array.Copy(tmp, phi, n);
            }
            float perKkm = 1000f / R;   // K per radian → K per 1000 km
            for (int i = 0; i < n; i++)
            {
                float3 p = sp[i];
                float3 e = GeographicEast(p);
                float3 nth = math.cross(e, p);
                double sxx = 0, sxy = 0, syy = 0, bx = 0, by = 0;
                for (int k = adj.start[i]; k < adj.start[i + 1]; k++)
                {
                    int j = adj.nb[k];
                    float3 d = sp[j] - p;
                    double x = math.dot(d, e), y = math.dot(d, nth), dh = phi[j] - phi[i];
                    double wgt = 1.0 / math.max(x * x + y * y, 1e-12);
                    sxx += wgt * x * x; sxy += wgt * x * y; syy += wgt * y * y; bx += wgt * x * dh; by += wgt * y * dh;
                }
                double det = sxx * syy - sxy * sxy;
                float gE = 0f, gN = 0f;
                if (det > 1e-20) { gE = (float)((syy * bx - sxy * by) / det) * perKkm; gN = (float)((sxx * by - sxy * bx) / det) * perKkm; }
                float lat = math.degrees(math.asin(math.clamp(p.y, -1f, 1f)));
                float ramp = math.clamp(lat / 15f, -1f, 1f) * spinSign;
                // circling: the gradient turned clockwise (north → east) in the north, about the warm low
                float vE = ThermalWindGain * (ramp * gN + ThermalConvShare * gE);
                float vN = ThermalWindGain * (-ramp * gE + ThermalConvShare * gN);
                float3 ws = vE * e + vN * nth;
                wind[i] += ws.x * ax + ws.y * ay + ws.z * az;
                uplift[i] = math.clamp(uplift[i] + ThermalUpliftPerK * phi[i], -1f, 1.5f);
            }
        }

        // ------------------------------------------------------------------ helpers
        /// <summary>Expected positive degree-days in a period of the given days for a mean temperature T (°C) with
        /// day-to-day standard deviation sigma (Calov &amp; Greve 2005).</summary>
        public static float PositiveDegreeDays(float T, float sigma, float days)
        {
            float x = T / (math.SQRT2 * sigma);
            return days * (sigma / math.sqrt(2f * math.PI) * math.exp(-x * x) + 0.5f * T * Erfc(-x));
        }

        static float Erfc(float x)
        {
            // Abramowitz & Stegun 7.1.26 (|error| < 1.5e-7)
            float z = math.abs(x), t = 1f / (1f + 0.3275911f * z);
            float y = t * (0.254829592f + t * (-0.284496736f + t * (1.421413741f + t * (-1.453152027f + t * 1.061405429f)))) * math.exp(-z * z);
            return x >= 0f ? y : 2f - y;
        }

        /// <summary>The level (km) that holds volumeKm3 of water over the vertex elevations, each vertex standing for its
        /// area (bisection; the same rule as the view's sea level on vertex elevations).</summary>
        public static float SeaLevel(float[] elevKm, float[] areaKm2, float volumeKm3)
        {
            float lo = float.MaxValue, hi = float.MinValue;
            foreach (float h in elevKm) { lo = math.min(lo, h); hi = math.max(hi, h); }
            if (volumeKm3 <= 0f) return lo - 1f;
            double Vol(double L) { double v = 0; for (int i = 0; i < elevKm.Length; i++) if (L > elevKm[i]) v += (L - elevKm[i]) * areaKm2[i]; return v; }
            double a = lo, b = hi + 10.0;
            while (Vol(b) < volumeKm3) b += 10.0;
            for (int k = 0; k < 60; k++) { double m = 0.5 * (a + b); if (Vol(m) < volumeKm3) a = m; else b = m; }
            return (float)(0.5 * (a + b));
        }
    }
}
