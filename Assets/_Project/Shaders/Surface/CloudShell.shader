// Cloud overlay shell (Docs/Surface/CLOUDS.md §3.1, §3.5, §4.3, step 5; Experimental).
// A transparent sphere drawn over the planet. Per pixel, from the planet-frame direction (object space):
//   - fields of the two season points around now (PlanetClouds, CloudFields.compute), blended: wind, cloud cover,
//     ascent, air and surface temperature;
//   - flow map: two layers of 3D noise, each carried along the wind for one cycle and cross-faded half a cycle apart,
//     with new noise offsets every cycle (so it never repeats and never stretches without bound);
//   - storms: swirls along the storm tracks (rising air at mid-latitudes) and rarer tropical cyclones over warm ocean,
//     turning counter-clockwise in the north and clockwise in the south (Coriolis), fading in and out over their life;
//   - steam deck: full overcast while the water is still steam (_Deck), with the glow of a molten surface below.
// Every time input (cycle phases, offsets) is computed on the CPU from the weather clock, so the same displayed frame
// always draws the same clouds. Plain CG pass with no LightMode tag (built-in pipeline and URP, like SurfaceNatural).
Shader "PlanetGen/CloudShell"
{
    Properties
    {
        _SunDir ("Direction to sun (world)", Vector) = (0.5, 0.6, -0.6, 0)
        _Ambient ("Ambient", Range(0, 0.5)) = 0.06
        _Opacity ("Opacity", Range(0, 1)) = 0.95
        [HideInInspector] _NoiseFreq ("Noise frequency (unit sphere)", Float) = 2.5
        [HideInInspector] _RadiusM ("Planet radius m", Float) = 6371000
        [HideInInspector] _SeasonW ("Season blend", Float) = 0
        [HideInInspector] _Flow ("Flow phases (f0, f1), cycle s", Vector) = (0, 0.5, 86400, 0)
        [HideInInspector] _FlowOff0 ("Flow offset 0", Vector) = (0, 0, 0, 0)
        [HideInInspector] _FlowOff1 ("Flow offset 1", Vector) = (0, 0, 0, 0)
        [HideInInspector] _Storm ("Storm phases (f0, f1), life s, strength", Vector) = (0, 0.5, 432000, 2.5)
        [HideInInspector] _StormSeed ("Storm cycle seeds", Vector) = (0, 0, 0, 0)
        [HideInInspector] _Deck ("Steam deck", Float) = 0
        [HideInInspector] _GlowExposure ("Glow exposure", Float) = 1
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent" "IgnoreProjector" = "True" }
        Cull Back
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 4.5
            #include "UnityCG.cginc"

            #define PI 3.14159265

            sampler2D _Wind0, _Wind1, _Fields0, _Fields1, _Geo;
            float4 _SunDir, _Flow, _FlowOff0, _FlowOff1, _Storm, _StormSeed;
            float _Ambient, _Opacity, _NoiseFreq, _RadiusM, _SeasonW, _Deck, _GlowExposure;

            struct appdata { float4 vertex : POSITION; };
            struct v2f { float4 pos : SV_POSITION; float3 dir : TEXCOORD0; float3 wn : TEXCOORD1; };

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.dir = normalize(v.vertex.xyz);
                o.wn = normalize(mul((float3x3)unity_ObjectToWorld, v.vertex.xyz));
                return o;
            }

            // ------------------------------------------------------------ noise
            float3 Hash33(float3 p)
            {
                p = frac(p * float3(0.1031, 0.1030, 0.0973));
                p += dot(p, p.yxz + 33.33);
                return frac((p.xxy + p.yxx) * p.zyx) * 2 - 1;
            }
            float Grad(float3 i, float3 f, float3 c) { return dot(Hash33(i + c), f - c); }
            float Noise(float3 p)   // gradient noise, about −0.7 … 0.7
            {
                float3 i = floor(p), f = frac(p);
                float3 u = f * f * f * (f * (f * 6 - 15) + 10);
                return lerp(lerp(lerp(Grad(i, f, float3(0, 0, 0)), Grad(i, f, float3(1, 0, 0)), u.x),
                                 lerp(Grad(i, f, float3(0, 1, 0)), Grad(i, f, float3(1, 1, 0)), u.x), u.y),
                            lerp(lerp(Grad(i, f, float3(0, 0, 1)), Grad(i, f, float3(1, 0, 1)), u.x),
                                 lerp(Grad(i, f, float3(0, 1, 1)), Grad(i, f, float3(1, 1, 1)), u.x), u.y), u.z);
            }
            float Fbm(float3 p)     // 0 … 1, mean ≈ 0.5
            {
                float s = 0, a = 0.5;
                const float3x3 R = float3x3(0.00, 0.80, 0.60, -0.80, 0.36, -0.48, -0.60, -0.48, 0.64);
                [unroll] for (int k = 0; k < 6; k++) { s += a * Noise(p); p = mul(R, p) * 2.03; a *= 0.5; }
                return saturate(s * 0.85 + 0.5);
            }
            // fbm with a low-frequency domain warp: filaments and curls instead of round puffs
            float WarpedFbm(float3 q)
            {
                float3 w = float3(Noise(q * 0.5 + 11.3), Noise(q * 0.5 + 27.1), Noise(q * 0.5 + 41.7));
                return Fbm(q + w * 1.6);
            }
            float Hash1(float2 p) { return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5453); }

            // ------------------------------------------------------------ fields
            float2 UVOf(float3 d) { return float2(atan2(d.z, d.x) / (2 * PI) + 0.5, asin(clamp(d.y, -1, 1)) / PI + 0.5); }
            float4 WindAt(float2 uv) { return lerp(tex2Dlod(_Wind0, float4(uv, 0, 0)), tex2Dlod(_Wind1, float4(uv, 0, 0)), _SeasonW); }
            float4 FieldsAt(float2 uv) { return lerp(tex2Dlod(_Fields0, float4(uv, 0, 0)), tex2Dlod(_Fields1, float4(uv, 0, 0)), _SeasonW); }
            float3 DirOf(float lon, float lat) { return float3(cos(lat) * cos(lon), sin(lat), cos(lat) * sin(lon)); }
            float3 Rotate(float3 v, float3 k, float a) { float c = cos(a), s = sin(a); return v * c + cross(k, v) * s + k * dot(k, v) * (1 - c); }

            // ------------------------------------------------------------ storms
            // Zonal-mean east wind at a latitude (8 samples around the circle), m/s.
            float ZonalU(float lat)
            {
                float s = 0;
                [unroll] for (int k = 0; k < 8; k++) s += WindAt(float2((k + 0.5) / 8, lat / PI + 0.5)).x;
                return s / 8;
            }

            // Cells of 15° longitude × 12° latitude; each may hold one storm per life cycle. All storms of a latitude
            // row drift east or west together with the row's zonal-mean wind, so for each row the pixel finds its
            // cell in the drifting frame exactly and searches ±2 cells (covers the largest storm radius up to 70°).
            // Returns the sample direction twisted around nearby storms; boost = extra cover.
            float3 Storms(float3 d, float lat, float lon, float f, float seed, inout float boost)
            {
                float env = sin(PI * f);
                if (env <= 0.001) return d;
                float tau = (f - 0.5) * _Storm.z;
                const float cellLon = 2 * PI / 24, cellLat = radians(12);
                float cj = floor((lat + 0.5 * PI) / cellLat);
                float3 p = d;
                [unroll] for (int dj = -1; dj <= 1; dj++)
                {
                    float row = cj + dj;
                    float latRow = (row + 0.5) * cellLat - 0.5 * PI;
                    if (abs(latRow) > radians(78)) continue;
                    float drift = ZonalU(latRow) * tau / (_RadiusM * max(cos(latRow), 0.1));
                    float ci = floor((lon - drift) / cellLon);
                    [unroll] for (int di = -2; di <= 2; di++)
                    {
                    float2 id = float2(fmod(ci + di + 240, 24), row);
                    float h0 = Hash1(id + seed);
                    if (h0 > 0.57) continue;   // above the largest chance (0.45 + 0.12): no storm, skip the lookups
                    float h1 = Hash1(id * 1.7 + seed + 3.1), h2 = Hash1(id * 2.3 + seed + 7.7);
                    float latC = (row + 0.2 + 0.6 * h1) * cellLat - 0.5 * PI;
                    float lonC = (ci + di + 0.2 + 0.6 * h2) * cellLon + drift;
                    float3 c = DirOf(lonC, latC);
                    float2 uvC = UVOf(c);
                    float4 wc = WindAt(uvC);
                    float al = abs(degrees(latC));
                    // mid-latitude storm tracks: rising air at 35–65°; tropical cyclones: warm open ocean at 8–25°
                    float mid = smoothstep(30, 40, al) * (1 - smoothstep(60, 70, al)) * saturate(wc.z / 0.01 + 0.3);
                    float trop = smoothstep(6, 10, al) * (1 - smoothstep(22, 28, al)) * saturate((wc.w - 299) / 3)
                                 * step(0.5, tex2Dlod(_Geo, float4(uvC, 0, 0)).y);
                    float isTrop = step(h0, trop * 0.12);
                    if (h0 > mid * 0.45 + trop * 0.12) continue;
                    float R = isTrop > 0.5 ? 0.04 + 0.03 * h1 : 0.09 + 0.06 * h1;   // radians of arc (×6371 km)
                    float r = acos(clamp(dot(d, c), -1, 1));
                    if (r >= R) continue;
                    float t = 1 - r / R;
                    float strength = _Storm.w * (isTrop > 0.5 ? 2.0 : 1.0);
                    float turn = (latC >= 0 ? -1 : 1) * strength * t * t * env;
                    p = Rotate(p, c, turn);
                    float eye = isTrop > 0.5 ? smoothstep(0.85, 0.95, t) : 0;
                    boost += env * (isTrop > 0.5 ? 0.9 * t : 0.45 * t) * (1 - eye) - eye * env;
                    }
                }
                return p;
            }

            // ------------------------------------------------------------ glow of a molten surface (dim, through the deck)
            float3 Glow(float tK)
            {
                float x = saturate((tK - 800) / 1200);
                float3 c = lerp(float3(0.6, 0.05, 0.0), float3(1.0, 0.55, 0.15), saturate(x * 1.5));
                c = lerp(c, float3(1.0, 0.9, 0.6), saturate(x * 2 - 1));
                return c * x * x;
            }

            float4 frag(v2f i) : SV_Target
            {
                float3 d = normalize(i.dir);
                float2 uv = UVOf(d);
                float lat = asin(clamp(d.y, -1, 1)), lon = atan2(d.z, d.x);
                float4 w = WindAt(uv), f = FieldsAt(uv);
                float cover = f.x;

                // storms (two staggered life cycles) twist the sample direction
                float boost = 0;
                float3 ds = Storms(d, lat, lon, _Storm.x, _StormSeed.x, boost);
                ds = Storms(ds, lat, lon, _Storm.y, _StormSeed.y, boost);
                cover = saturate(cover + boost * saturate(cover * 3 + 0.2));

                // flow map: carry the noise along the wind (east, north) for (f − 0.5) of a cycle; cross-fade two layers
                float3 E = normalize(float3(-sin(lon), 0, cos(lon)));
                float3 N = float3(-sin(lat) * cos(lon), cos(lat), -sin(lat) * sin(lon));
                float3 wv = (E * w.x + N * w.y) / _RadiusM;
                float3 p0 = ds - wv * (_Flow.x - 0.5) * _Flow.z;
                float3 p1 = ds - wv * (_Flow.y - 0.5) * _Flow.z;
                float a0 = 1 - abs(2 * _Flow.x - 1);
                float n = a0 * WarpedFbm(p0 * _NoiseFreq + _FlowOff0.xyz) + (1 - a0) * WarpedFbm(p1 * _NoiseFreq + _FlowOff1.xyz);
                // the noise sum clusters around 0.5 (sd ≈ 0.09): a logistic spreads it to roughly uniform, so that the
                // share of sky above the threshold (1 − cover) is about the cloud cover
                n = 1 / (1 + exp(-19 * (n - 0.5)));

                // the steam deck raises the cover as the water is still vapour; near full it becomes the banded overcast
                cover = 1 - (1 - cover) * (1 - _Deck);
                float dens = saturate((n - (1 - cover)) / max(cover, 0.05) * 1.2);
                dens = dens * dens * (3 - 2 * dens);
                dens = saturate(dens + 0.08 * cover * n);   // thin haze where it is cloudy
                dens = lerp(dens, 0.9 + 0.1 * n, smoothstep(0.75, 1.0, _Deck));

                float3 L = normalize(_SunDir.xyz), wn = normalize(i.wn);
                float day = smoothstep(-0.12, 0.3, dot(wn, L));
                float bright = lerp(0.72, 1.0, dens);
                float deckLook = smoothstep(0.75, 1.0, _Deck);
                if (deckLook > 0.001)
                {
                    // the deck: bands stretched along the latitude circles by the zonal winds, plus the flow noise
                    float3 q = float3(ds.x * 0.6, ds.y * 5.0, ds.z * 0.6) * _NoiseFreq * 0.5 + _FlowOff0.zxy * 0.1;
                    float band = Fbm(q);
                    bright = lerp(bright, 0.62 + 0.3 * band + 0.12 * (n - 0.5), deckLook);
                }
                float3 col = bright * (day + 0.4 * _Ambient) * float3(1, 1, 1);
                // glow from below where the surface is molten, dimmed by the cloud
                float tK = tex2Dlod(_Geo, float4(uv, 0, 0)).z;
                col += Glow(tK) * _GlowExposure * 0.25 * dens;
                return float4(col, dens * _Opacity);
            }
            ENDCG
        }
    }
}
