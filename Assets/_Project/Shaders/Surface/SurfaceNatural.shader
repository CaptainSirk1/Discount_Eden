// Realism ("Natural") view of the planet surface (Docs/Surface/SURFACE_COMPOSITION.md).
// Per vertex (authoritative, CPU): rock reflectance (COLOR, sRGB), relief normal (NORMAL), thermal emission + molten
//   fraction (TEXCOORD1), material coordinate + elevation km (TEXCOORD2).
// Per pixel (cosmetic detail, §7.1), noise indexed by the interpolated material coordinate (SurfaceDetail.hlsl, the
//   same definition as the C# SurfaceDetail):
//   - relief detail (km) added to the interpolated elevation. The coastline is where it crosses the sea level, so it
//     cuts across triangles instead of following them. Also bump-maps the land (surface-gradient method on
//     screen-space derivatives; the macro relief stays in the vertex normal).
//   - water per pixel: depth = sea level − detailed elevation. Floor seen through the water with two-way absorption,
//     deep body colour, sky reflection, or sea ice (final planets: per location from the formation climate). Sun glint (normalised Blinn-Phong, Schlick F0 = 0.02).
//   - albedo texture on land: a small log-reflectance variation.
//   - magma: while the surface solidifies (molten fraction below ~1) a chilled skin with glowing cracks (Worley cell
//     borders); the vertex emission is redistributed, so the mean stays about the same. Molten surfaces get a mild
//     convective brightness variation.
// Lighting: Lambert on the normal × the sphere's own soft day/night term, plus ambient. Emission added on top
// (also on the night side), then a hue-preserving soft clip.
// Plain CG pass with no LightMode tag, so it renders in both the built-in pipeline and URP (like TectonicPreview).
Shader "PlanetGen/SurfaceNatural"
{
    Properties
    {
        _SunDir ("Direction to sun (world)", Vector) = (0.5, 0.6, -0.6, 0)
        _Ambient ("Ambient", Range(0, 0.5)) = 0.06
        _EmissionExposure ("Emission exposure", Range(0, 50)) = 1
        _Glint ("Water glint", Range(0, 5)) = 1
        _Shininess ("Water shininess", Range(10, 2000)) = 300
        // set by PlanetEnvironment on every redraw
        [HideInInspector] _SeaLevel ("Sea level km", Float) = -1000000
        [HideInInspector] _ShowWater ("Water opacity (0 = hidden)", Float) = 0
        [HideInInspector] _ShowIce ("Snow and ice (0 = hidden)", Float) = 1
        [HideInInspector] _Frozen ("Frozen", Float) = 0
        [HideInInspector] _WaterDeep ("Deep water colour", Vector) = (0.006, 0.02, 0.06, 0)
        [HideInInspector] _SkyRefl ("Sky reflection", Vector) = (0, 0, 0, 0)
        [HideInInspector] _SeaIce ("Sea ice", Vector) = (0.55, 0.6, 0.66, 0)
        [HideInInspector] _Absorb ("Absorption per m", Vector) = (0.35, 0.06, 0.02, 0)
        [HideInInspector] _DetailFreq ("Detail frequency", Float) = 4
        [HideInInspector] _DetailOctaves ("Detail octaves", Float) = 7
        [HideInInspector] _DetailRelief ("Detail relief km", Float) = 0.6
        [HideInInspector] _ElevVersion ("Elevation function version (2: features and grain streams)", Float) = 1
        [HideInInspector] _DetailAlbedo ("Detail albedo", Float) = 0.15
        [HideInInspector] _BumpScale ("Bump scale", Float) = 0
        [HideInInspector] _CrackFreq ("Crack frequency", Float) = 21
        [HideInInspector] _MagmaDetail ("Magma detail", Float) = 1
        [HideInInspector] _Seams ("Primordial seams", Float) = 1
        [HideInInspector] _ReliefNoon ("Relief shading with the sun overhead (1 = as at the terminator)", Float) = 1
        [HideInInspector] _Cover ("Surface cover from the formation climate (0 = off)", Float) = 0
        [HideInInspector] _SeaIceStored ("Sea ice from the climate (contract 0.7.0) in the climate buffer", Float) = 0
        [HideInInspector] _ShelfTint ("Sediment tint of shallow water (0 = off)", Float) = 0
        // ocean mist (Docs/Surface/ATMOSPHERE_VIEW.md), set per redraw from the climate state
        [HideInInspector] _Mist ("Mist amount", Float) = 0
        [HideInInspector] _SteamSea ("Steam blanket over the basins", Float) = 0
        [HideInInspector] _MistLevel ("Mist basin level km", Float) = -1000000
        [HideInInspector] _MistFreq ("Mist frequency", Float) = 6
        [HideInInspector] _MistPhase ("Mist drift", Float) = 0
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry" }
        Cull Back
        ZWrite On

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 4.5
            #include "UnityCG.cginc"
            #include "SurfaceDetail.hlsl"
            #include "ElevationV2.hlsl"

            float4 _SunDir;
            float _Ambient, _EmissionExposure, _Glint, _Shininess;
            // water (set per redraw from the climate state)
            float _SeaLevel, _ShowWater, _Frozen;
            float _ShowIce;                        // view only: 0 hides snow, ice sheets and sea ice
            float4 _WaterDeep, _SkyRefl, _SeaIce, _Absorb;   // linear; _Absorb: per metre
            // detail
            float _ElevVersion, _EvRadiusKm;
            float _DetailFreq, _DetailOctaves, _DetailRelief, _DetailAlbedo, _BumpScale, _CrackFreq, _MagmaDetail, _Seams;
            float _BaseSlopeScale;                // version 3: relief exaggeration / planet radius km (slope of the base)
            StructuredBuffer<uint> _NvColor;      // version 3: per-vertex rock colour (Color32, sRGB), read at the warped position
            // surface look (Docs/World/FINAL_DETAIL_PASS.md §5.2)
            float _ReliefNoon, _Cover, _ShelfTint, _SeaIceStored;
            StructuredBuffer<float4> _NvClimate;  // final planet, per vertex: formation climate (mean K, warmest month K, precipitation mm/yr, ice fraction)
            StructuredBuffer<float> _NvWater;     // hydrology phase B, per vertex: Hydrology.WaterCodes (land, sea, lake level km, dry)
            StructuredBuffer<float> _NvSalt;      // per vertex: Hydrology.SaltLevels (salt-pan level km around terminal lakes and in dry basins, else −1e6)
            float _Lakes;
            // a measured planet (Docs/World/EARTH_BASELINE.md): the relief raster, km (u = lon/2π + ½, v = lat/π + ½)
            Texture2D _ReliefTex; SamplerState sampler_ReliefTex;
            float _Measured;
            float _SubGrid;   // version 7: the raster is the eroded grid (gets sub-grid noise), not a measurement
            // ocean mist
            float _Mist, _SteamSea, _MistLevel, _MistFreq, _MistPhase;

            struct appdata
            {
                float4 vertex : POSITION; float3 normal : NORMAL; fixed4 color : COLOR;
                float4 emission : TEXCOORD1; float4 detail : TEXCOORD2;
                // elevation function version 2 (ElevationInputs): the grain tensor and relief
                float4 fab0 : TEXCOORD3; float4 fab1 : TEXCOORD4; float4 oc : TEXCOORD5;
            };
            struct v2f
            {
                float4 pos : SV_POSITION;
                half4 albedo : COLOR;          // rgb linear rock reflectance, a primordial crack persistence
                float3 nrm : TEXCOORD0;        // relief normal (world)
                float4 emission : TEXCOORD1;   // rgb relative emission, w molten fraction
                float3 sph : TEXCOORD2;        // sphere normal (world)
                float3 wpos : TEXCOORD3;
                float4 detail : TEXCOORD4;     // material coordinate, elevation km
                float3 dir : TEXCOORD5;        // direction in the planet frame (mist: fixed to the planet, not the plates)
                float4 fab0 : TEXCOORD6; float4 fab1 : TEXCOORD7; float4 oc : TEXCOORD8;
            };

            v2f vert (appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.nrm = UnityObjectToWorldNormal(v.normal);
                o.sph = UnityObjectToWorldNormal(normalize(v.vertex.xyz));
                o.wpos = mul(unity_ObjectToWorld, v.vertex).xyz;
                o.albedo = v.color;
                #if !defined(UNITY_COLORSPACE_GAMMA)
                o.albedo.rgb = GammaToLinearSpace(o.albedo.rgb);   // vertex colours are authored in sRGB
                #endif
                o.emission = v.emission;
                o.detail = v.detail;
                o.dir = normalize(v.vertex.xyz);
                o.fab0 = v.fab0; o.fab1 = v.fab1; o.oc = v.oc;
                return o;
            }

            // Tone curve with logarithmic headroom: linear up to 0.6, then 0.6 → 1 over two decades (0.6 … ~90), so
            // overexposed magma still dims visibly as it cools (1500 °C → 0.98, 1300 °C → 0.84 at exposure 15).
            float3 ToneCurve(float3 x)
            {
                const float k = 0.6;
                return x <= k ? x : k + (1 - k) * saturate(log(x / k) / log(150.0));
            }

            // Hue-preserving: compress by the brightest channel so the hue of incandescence is kept (it reddens as the
            // surface cools); a per-channel share that grows with overexposure adds the yellow-white of the hottest
            // magma (as an eye or camera sees it).
            float3 SoftClip(float3 c)
            {
                float m = max(c.r, max(c.g, c.b));
                if (m <= 0.6) return c;
                float3 hue = c * (ToneCurve(m).x / m);
                float3 chan = ToneCurve(c);
                return lerp(hue, chan, 0.12 * saturate(log10(m) / 2.0));
            }

            // Primordial cracks: one Worley layer whose crack WIDTH follows the cooling. The crack distance is
            // F2 − F1 + 0.12 × roughness (SurfaceDetail.CrackDistance); a pixel is in a crack of width w where the
            // distance is below w (soft edge from 0.6 w). Mean crack area as a function of w, measured with the C# twin
            // (20k samples), interpolated linearly: needed to conserve the mean emission per vertex.
            static const float CrackW[12] = { 0.02, 0.04, 0.06, 0.08, 0.12, 0.16, 0.24, 0.32, 0.48, 0.64, 0.8, 1.0 };
            static const float CrackA[12] = { 0.079, 0.123, 0.173, 0.225, 0.324, 0.416, 0.570, 0.693, 0.858, 0.945, 0.983, 0.997 };
            static const float CrackWMin = 0.04, CrackWMax = 1.0;

            float CrackAreaOf(float w)
            {
                if (w <= CrackW[0]) return CrackA[0] * w / CrackW[0];
                [unroll] for (int k = 1; k < 12; k++)
                    if (w <= CrackW[k]) return lerp(CrackA[k - 1], CrackA[k], (w - CrackW[k - 1]) / (CrackW[k] - CrackW[k - 1]));
                return 1.0;
            }

            // Crack mask of width w at crack distance d, faded to its mean area when the crack is thinner than
            // ~⅓ to ⅙ pixel (x = cells per pixel).
            float CrackMask(float d, float w, float x)
            {
                float fade = saturate(2.0 - x / (3.0 * w));
                float m = 1.0 - smoothstep(0.6 * w, w, d);
                return lerp(CrackAreaOf(w), m, fade);
            }

            // Perturbs normal n by the screen-space gradient of height h (world units): surface-gradient method.
            float3 BumpNormal(float3 n, float3 wpos, float h)
            {
                float3 dpdx = ddx(wpos), dpdy = ddy(wpos);
                float dhx = ddx(h), dhy = ddy(h);
                float3 r1 = cross(dpdy, n), r2 = cross(n, dpdx);
                float det = dot(dpdx, r1);
                float3 grad = sign(det) * (dhx * r1 + dhy * r2);
                return normalize(abs(det) * n - grad);
            }

            // Snow and ice tone (linear albedo) from the formation climate: fresh snow where snowfall outpaces sublimation
            // (FormationClimate.SublimationMmYr0, falling 7%/K below 0 °C), bare blue ice where it does not (Antarctica's
            // blue-ice areas; the cold, dry band of a frozen ocean). Sinusoidal year: the coldest month mirrors the
            // warmest about the mean. mottle: noise about −1…1, patches the boundary.
            float3 IceTone(float meanC, float warmC, float precip, float mottle)
            {
                float amp = max(warmC - meanC, 0.5);
                float frozenYear = 1.0 - acos(clamp(-meanC / amp, -1.0, 1.0)) / UNITY_PI;   // share of the year below 0 °C
                float subl = 150.0 * exp(0.07 * min(meanC, 0.0)) * frozenYear;                // mm/yr
                float snowfall = max(precip, 0.0) * frozenYear;
                float fresh = saturate(0.5 * log2(max(snowfall, 1.0) / max(subl, 1.0)) + 0.3 * mottle);
                return lerp(float3(0.40, 0.50, 0.61), float3(0.80, 0.82, 0.86), fresh);
            }

            // Water level (km) of a triangle: Hydrology.WaterLevelKm's twin (FINAL_DETAIL_PASS.md §6.3 phase B). Codes:
            // 3e6 coast, 2e6 land, 1e6 sea, else a lake level (km), −1e6 a dry basin. A triangle touching an inland depression or a
            // lake's ring has the highest lake level among its vertices (none if no lake; at least the sea if it touches
            // the sea); any other the sea. inland: whether it touches an inland depression or a lake's ring.
            void WaterCode(float x, inout float L, inout bool inland, inout bool sea)
            {
                if (x == 1e6) sea = true;
                else if (x != 2e6 && x != 3e6) { inland = true; L = max(L, x); }
            }
            // w: the point's barycentric weights. Toward vertices outside the lake and its ring the level falls by
            // Hydrology.ShoreFadeKm (0.5 km), so the shore follows the terrain instead of ending at a triangle edge.
            float WaterLevelKm(uint t, float3 w, out bool inland)
            {
                float a = _NvWater[_EvTri[t * 3]], b = _NvWater[_EvTri[t * 3 + 1]], c = _NvWater[_EvTri[t * 3 + 2]];
                float L = -1e6; bool sea = false; inland = false;
                WaterCode(a, L, inland, sea); WaterCode(b, L, inland, sea); WaterCode(c, L, inland, sea);
                // the sea, lowered toward land away from the coast: inland dips below sea level stay dry
                if (!inland) return _SeaLevel - 0.5 * (1.0 - dot(float3(a >= 5e5 && a != 2e6, b >= 5e5 && b != 2e6, c >= 5e5 && c != 2e6), w));
                float3 isLake = float3(a > -5e5 && a < 5e5, b > -5e5 && b < 5e5, c > -5e5 && c < 5e5);
                float o = 1.0 - dot(isLake, w);
                if (L > -5e5) L -= 0.5 * o * o * o * o;   // level over most of the triangle (Hydrology.WaterLevelKm)
                return sea ? max(L, _SeaLevel) : L;
            }

            // Sea ice from the formation climate (final planets; replaces the planet-wide frozen switch there): f, the
            // share of the year under ice, from the climate's sea surface (contract 0.7.0) or, for older worlds,
            // estimated from months below −1.8 °C (FormationClimate.FreezeK); drawn is the annual mean. Where f is middling the pack is broken into floes (the marginal ice
            // zone), where it is high it is solid; ice present only part of the year is thinner and greyer, ice that
            // lasts the year carries snow (IceTone). Reads the climate of the ocean vertices of the triangle. Returns the
            // ice cover 0…1 and its colour.
            // Lakes (lake = true) freeze at 0 °C, estimated from the air over their vertices (all of them land).
            float SeaIce(float3 pd, uint t, float3 w, float fwd, bool lake, out float3 col)
            {
                uint ia = _EvTri[t * 3], ib = _EvTri[t * 3 + 1], ic = _EvTri[t * 3 + 2];
                if (!lake)
                {
                    float3 hv = float3(_EvVertBase[ia].w, _EvVertBase[ib].w, _EvVertBase[ic].w);
                    float3 wo = w * saturate((_SeaLevel - hv) / 0.05 + 0.5);
                    float so = wo.x + wo.y + wo.z;
                    w = so > 1e-4 ? wo / so : w;
                }
                float4 cl = w.x * _NvClimate[ia] + w.y * _NvClimate[ib] + w.z * _NvClimate[ic];
                float meanC = cl.x - 273.15, warmC = cl.y - 273.15;
                float amp = max(warmC - meanC, 0.5);
                // the climate's own sea ice (contract 0.7.0: share of the year, from its sea surface); older worlds:
                // estimated from the (air) temperature
                float frz = lake ? 0.0 : -1.8;
                float f = _SeaIceStored > 0.5 && !lake ? cl.w : 1.0 - acos(clamp((frz - meanC) / amp, -1.0, 1.0)) / UNITY_PI;
                float fF = _EvRadiusKm / 250.0;
                // floe field, 250 km down to the pixel; warped so the value-noise lattice does not show as square floes
                float3 q = pd * fF;
                q += 0.9 * SD_Value3(q * 0.7, 505u) + 0.35 * SD_Value3(q * 2.3, 506u);
                float nF = SD_Fbm(q, 6, 504u, fwd * fF * 1.5);
                float conc = saturate((f - 0.15) / 0.55);
                // floes larger than a pixel break the edge up; smaller ones average to the concentration (a grey, thinning pack)
                float floes = saturate((1.15 * conc - (0.5 + 0.5 * nF)) / 0.2);
                float cover = lerp(conc, floes, 0.6);
                float thick = warmC < frz ? 1.0 : saturate((f - 0.4) / 0.6);
                col = lerp(float3(0.30, 0.35, 0.40), IceTone(meanC, warmC, cl.z, nF), saturate(0.3 + 0.7 * thick));
                return cover;
            }

            // Salt pan of a closed basin, around its terminal lake or on a dry floor (Hydrology.SaltLevelKm's twin): the highest pan level among the triangle's
            // vertices, falling 0.5 km toward vertices outside the basin. Returns the cover 0…1 where the elevation is below it.
            float SaltPan(uint t, float3 w, float hKm)
            {
                float a = _NvSalt[_EvTri[t * 3]], b = _NvSalt[_EvTri[t * 3 + 1]], c = _NvSalt[_EvTri[t * 3 + 2]];
                float L = max(a, max(b, c));
                if (L <= -5e5) return 0.0;
                float m = dot(float3(a > -5e5, b > -5e5, c > -5e5), w);
                L -= 0.5 * (1.0 - m);
                return saturate((L - hKm) / 0.06 + 0.5);
            }

            // Abiotic surface cover from the formation climate (final planets): bare rock on slopes and ridges,
            // sediment in the lowlands, sand seas where it is dry and flat, darker damp ground where it is wet, snow
            // where the warmest month stays below freezing at the pixel's own height, and glaciers. No vegetation:
            // the planet has no life until the player brings it. Boundaries broken up by noise.
            float3 SurfaceCover(float3 rock, float3 pd, uint t, float3 w, float hKm, float slope, float ridge, float fwd, bool inland)
            {
                uint ia = _EvTri[t * 3], ib = _EvTri[t * 3 + 1], ic = _EvTri[t * 3 + 2];
                // land climate only: a vertex under the sea has the ocean's climate, which would trace its triangle fan
                // into the land around it (inland depressions are land, even below sea level)
                float3 hv = float3(_EvVertBase[ia].w, _EvVertBase[ib].w, _EvVertBase[ic].w);
                float3 wl = inland ? w : w * saturate((hv - _SeaLevel) / 0.05 + 0.5);
                float sl = wl.x + wl.y + wl.z;
                w = sl > 1e-4 ? wl / sl : w;
                float4 cl = w.x * _NvClimate[ia] + w.y * _NvClimate[ib] + w.z * _NvClimate[ic];
                float hRef = dot(w, hv);
                // the climate was computed at the vertex heights: correct to the pixel's height (6.5 K/km above sea level)
                float dh = max(hKm - _SeaLevel, 0.0) - max(hRef - _SeaLevel, 0.0);
                float warmC = cl.y - 273.15 - 6.5 * dh;
                float precip = max(cl.z, 0.0);
                float f1 = _EvRadiusKm / 350.0, f2 = _EvRadiusKm / 60.0;
                float nA = SD_Fbm(pd * f1, 4, 501u, fwd * f1);           // regional
                float nB = SD_Fbm(pd * f2, 3, 502u, fwd * f2);           // local mottling
                // humidity 0 (arid, < ~150 mm/yr) … 1 (humid, > ~700 mm/yr), boundaries frayed
                float humid = saturate((log(max(precip, 1.0)) - log(150.0)) / (log(700.0) - log(150.0)) + 0.25 * nA);
                // bare rock: steeper slopes (true slope, ~1% over the mesh scale) and the crests of the detail relief
                float bare = saturate(slope / 0.012 + 0.7 * ridge + 0.35 * nB - 0.2);
                float3 fresh = rock * 0.62;                              // unweathered, rough and shadowed: darker
                float3 sediment = rock * 1.15;                           // fine weathered material in the lowlands
                float3 sand = saturate(rock * float3(1.65, 1.55, 1.35)); // sorted grains and dust of the local rock, bright and dry
                float3 damp = rock * 0.62;                               // wet ground and soils are darker
                float sandy = (1.0 - humid) * saturate(1.0 - slope / 0.012) * saturate(0.6 - ridge) * saturate(0.75 + 0.6 * nB);
                float3 low = lerp(lerp(sediment, damp, humid), sand, sandy);
                float3 c = lerp(low, fresh, bare);
                // salt flats: the shores of terminal lakes and floors of dry closed basins, crusted by evaporating
                // floodwater (hydrology phase B; the lake's water is drawn over it).
                // Bright halite where it is thick, greyer and tan where mud and gypsum mix in; a darker damp fringe
                [branch] if (_Lakes > 0.5)
                {
                    // flat floors only: on slopes the old shorelines are terraces, not crust
                    float pan = SaltPan(t, w, hKm) * saturate(2.0 - slope / 0.01);
                    if (pan > 0.0)
                    {
                        // tan-grey mud and gypsum to white halite, patchy; relative to the local ground so it stays in key
                        float3 crust = lerp(float3(0.40, 0.38, 0.34), float3(0.66, 0.65, 0.62), saturate(0.45 + 0.5 * nB + 0.35 * nA));
                        float fringe = pan * (1.0 - pan) * 4.0;
                        c = lerp(c, crust, pan);
                        c *= 1.0 - 0.25 * fringe;
                    }
                }
                // cold ground: frost-shattered and little oxidised (the reds and oranges of iron oxides form faster where
                // it is warm), so greyer, a little lighter; a mild effect, the rock still dominates
                float meanC = cl.x - 273.15 - 6.5 * dh;
                float cold = saturate(-meanC / 15.0);
                c = lerp(c, dot(c, float3(0.3, 0.5, 0.2)) * float3(1.04, 1.03, 1.01), 0.35 * cold);
                // permanent snow and glaciers
                float snowT = saturate((1.0 - warmC) / 4.0 + 0.3 * nA);   // regional noise: a fine one reads as speckle
                float snow = max(snowT * saturate(precip / 120.0), saturate(cl.w * (1.3 + 0.5 * nA)));
                // seasonal snow, as the annual mean: lying through the frozen part of the year where the snowfall over
                // it outlasts sublimation (part of it: a seasonal pack loses less than an ice sheet's surface); thin on
                // windswept slopes and crests
                {
                    float ampS = max(warmC - meanC, 0.5);
                    float frozenYr = 1.0 - acos(clamp(-meanC / ampS, -1.0, 1.0)) / UNITY_PI;
                    float sublS = 150.0 * exp(0.07 * min(meanC, 0.0)) * frozenYr;
                    float lying = saturate((precip * frozenYr - 0.3 * sublS) / 20.0);   // ~20 mm of water as snow covers tundra
                    // partial cover as coherent patches (drifts and bare ground at ~100–300 km, softly edged) rather than a
                    // per-pixel blend, which let the fine relief show through as speckle; steep slopes shed it
                    float fP = _EvRadiusKm / 150.0;
                    float nP = SD_Fbm(pd * fP, 3, 503u, fwd * fP);
                    // higher ground (the detail relief above the mesh's height, dh km) keeps it longer, so the patches
                    // follow hills and valleys instead of floating like clouds
                    // (at least 0.3: with no snow lying, the edge's lower end stays at zero cover; high ground far above
                    // the vertex, as on a measured planet's escarpments, pushed it below and drew half-snow on bare rock)
                    float u = clamp(0.5 + 0.3 * (0.6 * nA + 0.4 * nP) - 1.5 * dh, 0.3, 1.0);   // noise only frays the edge
                    float cover = frozenYr * lying * (1.0 - 0.6 * saturate(slope / 0.03 - 0.3));
                    float seasonal = 0.85 * smoothstep(u - 0.3, u + 0.3, cover * 1.15);
                    snow = max(snow, 0.9 * seasonal);
                }
                float3 snowCol = IceTone(cl.x - 273.15 - 6.5 * dh, warmC, precip, nA);
                c = lerp(c, snowCol, snow * _ShowIce);
                return lerp(rock, c, _Cover);
            }

            half4 frag (v2f i, uint prim : SV_PrimitiveID) : SV_Target
            {
                float3 L = normalize(_SunDir.xyz);
                float3 n = normalize(i.nrm);
                float3 s = normalize(i.sph);
                float day = saturate(dot(s, L) * 8 + 0.15);          // soft terminator of the sphere itself

                // ---- detail noise on the material coordinate (pixel footprint in material space for antialiasing)
                float3 mc = normalize(i.detail.xyz);
                float fw = max(length(ddx(mc)), length(ddy(mc)));
                int oct = (int)_DetailOctaves;
                // relief: the shared elevation function (ElevationFunction.ElevationKm), additive octaves.
                // Version 1: isotropic detail on the material coordinate. Version 2 (final planets): feature profiles
                // and grain-aligned detail in the planet frame (ElevationV2.hlsl).
                float3 pd = normalize(i.dir);
                float fwd = max(length(ddx(pd)), length(ddy(pd)));
                // version 3: the smooth base at a warped position (ElevationV3), and the rock colour read there too,
                // so neither shows the triangles; lighting from the gradient of base + detail
                float baseKm = i.detail.w;
                float4 rockIn = i.albedo;
                float3 nIn = n;
                uint covT = prim; float3 covW = float3(1.0 / 3.0, 1.0 / 3.0, 1.0 / 3.0);   // where the climate is read
                float3 ctGrad = 0.0;   // version 6: the Clough–Tocher base's own gradient (lighting and gullies)
                [branch] if (_ElevVersion >= 3.0)
                {
                    uint tw; float3 ww;
                    [branch] if (_ElevVersion >= 6.0)
                    {
                        float3 qw, vGrad;
                        baseKm = EV6_BaseKm(pd, prim, _EvRadiusKm, tw, ww, ctGrad, qw);
                        baseKm -= EV6_ValleyKm(qw, tw, _EvRadiusKm, vGrad);   // valleys along the drainage
                        ctGrad += vGrad;
                    }
                    else baseKm = EV3_BaseKm(pd, prim, _EvRadiusKm, tw, ww);
                    covT = tw; covW = ww;
                    uint ca = _NvColor[_EvTri[tw * 3]], cb = _NvColor[_EvTri[tw * 3 + 1]], cc = _NvColor[_EvTri[tw * 3 + 2]];
                    float4 col = ww.x * float4(ca & 255u, (ca >> 8) & 255u, (ca >> 16) & 255u, ca >> 24)
                               + ww.y * float4(cb & 255u, (cb >> 8) & 255u, (cb >> 16) & 255u, cb >> 24)
                               + ww.z * float4(cc & 255u, (cc >> 8) & 255u, (cc >> 16) & 255u, cc >> 24);
                    rockIn = col / 255.0;
                    #if !defined(UNITY_COLORSPACE_GAMMA)
                    rockIn.rgb = GammaToLinearSpace(rockIn.rgb);
                    #endif
                    // smooth relief normal: the blended vertex gradients, exaggerated as the vertex normals are
                    float3 g = _ElevVersion >= 6.0 ? ctGrad : EV3_SmoothGradient(tw, ww);
                    float3 gw = mul((float3x3)unity_ObjectToWorld, g);
                    gw -= s * dot(gw, s);
                    nIn = normalize(s - gw * _BaseSlopeScale);
                }
                float relief, detailKm;
                [branch] if (_ElevVersion >= 2.0)
                {
                    // version 6: the terrain style's ridged share replaces part of the grain; gullies down the slope
                    float4 st6 = 0.0; float3 grad6 = 0.0;
                    [branch] if (_ElevVersion >= 6.0) { EV6_StyleAt(covT, covW, st6, grad6); grad6 = ctGrad; }
                    detailKm = EV_HeightAboveBaseKm(pd, pd * _DetailFreq, i.fab0, i.fab1, i.oc, prim, oct, _DetailRelief,
                                                    _EvRadiusKm, fwd * _DetailFreq, 2.0 * fwd * _EvRadiusKm,   // profiles: ~2 px filter
                                                    _ElevVersion >= 6.0 ? EV6_GRAIN_SCALE * (1.0 - EV6_RIDGED_REPLACE * st6.x) : 1.0);
                    [branch] if (_ElevVersion >= 6.0)
                        detailKm += (1.0 - saturate(i.oc.y)) * EV6_ExtraKm(pd, pd * _DetailFreq, i.fab0.w, st6, grad6, oct,
                                        _DetailRelief, _EvRadiusKm / max(_DetailFreq, 1e-6), _EvRadiusKm, fwd * _DetailFreq, fwd);
                    relief = detailKm / max(_DetailRelief, 1e-3);
                }
                else
                {
                    relief = SD_FbmAdditive(mc * _DetailFreq, oct, 0u, fw * _DetailFreq);
                    detailKm = _DetailRelief * relief;
                }
                float hKm = baseKm + detailKm;
                [branch] if (_Measured > 0.5)
                {
                    // measured planet: the raster is the elevation; the smooth base (vertex means) stays for the
                    // broad shading, the rest becomes "detail" (bump, ridges)
                    float2 uv = float2(atan2(pd.z, pd.x) / (2.0 * UNITY_PI) + 0.5, asin(clamp(pd.y, -1.0, 1.0)) / UNITY_PI + 0.5);
                    float2 rel = _ReliefTex.SampleLevel(sampler_ReliefTex, uv, 0).rg;
                    hKm = rel.x;
                    // version 7 (the eroded grid): sub-grid noise from ~20 km down, its amplitude from the raster's local
                    // relief (G channel); twin ElevationV7.SubGridKm
                    [branch] if (_ElevVersion >= 7.0 && _SubGrid > 0.5)
                    {
                        float fq = _DetailFreq * 64.0;   // 2^ElevationV7.OctaveSkip
                        float4 st7; float3 g7; EV6_StyleAt(covT, covW, st7, g7);
                        float n7 = SD_FbmAdditive(pd * fq, oct, 411u, fwd * fq);
                        [branch] if (st7.x > 0.0) n7 = (1.0 - st7.x) * n7 + st7.x * 1.5 * EV6_Ridged(pd * fq, oct, fwd * fq);   // ElevationV7.RidgedScale
                        hKm += rel.y * n7;
                    }
                    detailKm = hKm - baseKm;
                    relief = detailKm / max(_DetailRelief, 1e-3);
                }

                // ---- water per pixel (antialiased shoreline): the sea, or per triangle a lake's level (hydrology phase B)
                float levelKm = _SeaLevel;
                bool inland = false;
                [branch] if (_Lakes > 0.5)
                {
                    float3 lw = covW;
                    if (_ElevVersion < 3.0)
                    {
                        lw = max(EV3_Weights(pd, _EvVertBase[_EvTri[prim * 3]].xyz, _EvVertBase[_EvTri[prim * 3 + 1]].xyz,
                                             _EvVertBase[_EvTri[prim * 3 + 2]].xyz), 0.0);
                        lw /= max(lw.x + lw.y + lw.z, 1e-12);
                    }
                    levelKm = WaterLevelKm(covT, lw, inland);
                }
                float dKm = levelKm - hKm;
                // the level is constant per triangle: antialias with the terrain's own gradient (a level step between
                // triangles must not widen the edge)
                float wet = _ShowWater * saturate(0.5 + dKm / max(fwidth(hKm), 1e-5));

                // ---- land: albedo texture and bump
                // in the crust's material coordinates while it moves; a final planet's crust no longer moves, and its
                // material coordinates, stretched by billions of years of deformation and interpolated per triangle,
                // draw the texture as polygon rings around the vertices: use the position instead
                bool finalPlanet = _ElevVersion >= 2.0;
                float3 texPos = finalPlanet ? pd : mc;
                float tex = SD_Fbm(texPos * (_DetailFreq * 4.0), 3, 101u, (finalPlanet ? fwd : fw) * _DetailFreq * 4.0);
                float3 rock = rockIn.rgb * exp(_DetailAlbedo * 2.0 * tex);

                // ---- primordial crack pattern (chilled magma skin): glowing while hot, dark glassy seams afterwards
                float3 E = i.emission.rgb;
                float molten = i.emission.w;
                float primordial = rockIn.a * _Seams;                 // per-vertex persistence (colour alpha)
                bool glowing = _MagmaDetail > 0.0 && max(E.r, max(E.g, E.b)) > 1e-5;
                float3 crackPos = mc * _CrackFreq + 0.35 * float3(relief, tex, relief * tex);   // slight warp
                float xCells = fw * _CrackFreq;                       // crack cells per pixel
                // roughness: fbm at 4× the cell frequency (antialiased). Frays the crack edges, varies the glow along
                // the cracks, and mottles the old crust.
                float rough = 0.0, crackD = 1.0;
                [branch] if (glowing || primordial > 0.004)
                {
                    rough = SD_Fbm(crackPos * 4.0, 4, 222u, xCells * 4.0);
                    float2 F = SD_Worley(crackPos, 202u);
                    crackD = F.y - F.x + 0.12 * rough;
                }
                // seams (after the glow): the final, narrow cracks as dark glass; plates mottled by the roughness
                float seam = CrackMask(crackD, CrackWMin, xCells);
                rock *= (1.0 - 0.85 * primordial * seam) * (1.0 - 0.3 * primordial * saturate(0.5 + rough));
                // ---- surface cover (final planets; version 2 reads the climate in the drawn triangle)
                [branch] if (_Cover > 0.0 && _ElevVersion >= 2.0)
                {
                    if (_ElevVersion < 3.0)
                    {
                        covW = max(EV3_Weights(pd, _EvVertBase[_EvTri[prim * 3]].xyz, _EvVertBase[_EvTri[prim * 3 + 1]].xyz,
                                               _EvVertBase[_EvTri[prim * 3 + 2]].xyz), 0.0);
                        covW /= max(covW.x + covW.y + covW.z, 1e-12);
                    }
                    float exag = max(_BaseSlopeScale * _EvRadiusKm, 1e-3);
                    float cn = dot(nIn, s);
                    float slope = length(nIn - s * cn) / max(cn, 0.05) / exag;   // true slope of the broad relief
                    float ridge = detailKm / max(_DetailRelief, 1e-3);          // crests > 0, hollows < 0
                    rock = SurfaceCover(rock, pd, covT, covW, hKm, slope, ridge, fwd, inland);
                }
                float3 nl = BumpNormal(nIn, i.wpos, _BumpScale * detailKm);
                // relief shading fades as the sun climbs: from orbit, mountains read near the terminator, hardly at noon
                {
                    float mu = saturate(dot(s, L));
                    float cs = dot(nl, s);
                    nl = normalize(s * cs + (nl - s * cs) * lerp(1.0, _ReliefNoon, mu));
                }

                float3 water;
                // sea ice: per location from the formation climate on final planets, else the planet-wide switch
                float seaIce = _Frozen > 0.5 ? 1.0 : 0.0;
                float3 iceCol = _SeaIce.rgb;
                [branch] if (_Cover > 0.0 && _ElevVersion >= 2.0)
                {
                    float3 ic;
                    float cov = SeaIce(pd, covT, covW, fwd, inland, ic);
                    seaIce = lerp(seaIce, cov, _Cover);
                    iceCol = lerp(iceCol, ic, _Cover);
                }
                {
                    float3 t2 = exp(-2.0 * _Absorb.rgb * (max(dKm, 0.0) * 1000.0));
                    water = _WaterDeep.rgb * (1.0 - t2) + rock * t2 + _SkyRefl.rgb;
                    // sediment held in shallow shelf water scatters light back: lighter, greener coastal seas, clear by
                    // ~150 m; patchy. (Rivers will add plumes with hydrology.)
                    float dM = max(dKm, 0.0) * 1000.0;
                    float fT = _EvRadiusKm / 200.0;
                    float turb = _ShelfTint * pow(saturate(1.0 - dM / 150.0), 2.0)
                               * saturate(0.65 + 0.5 * SD_Fbm(pd * fT, 3, 503u, fwd * fT));
                    water += turb * float3(0.025, 0.045, 0.035);
                }
                seaIce *= _ShowIce;
                water = lerp(water, iceCol, seaIce);
                float3 albedo = lerp(rock, water, wet);
                float3 nn = normalize(lerp(nl, s, wet));              // water is flat
                float ndl = saturate(dot(nn, L)) * day;
                float3 c = albedo * (ndl + _Ambient);

                // ---- sun glint on open water (flat: sphere normal)
                float glintW = wet * (1.0 - seaIce);
                if (glintW > 0.001)
                {
                    float3 V = normalize(_WorldSpaceCameraPos - i.wpos);
                    float3 H = normalize(L + V);
                    float ndh = saturate(dot(s, H));
                    float vdh = saturate(dot(V, H));
                    float fres = 0.02 + 0.98 * pow(1 - vdh, 5);
                    float spec = (_Shininess + 8) / (8 * UNITY_PI) * pow(ndh, _Shininess) * fres * saturate(dot(s, L));
                    c += glintW * _Glint * spec;
                }

                // ---- thermal emission with magma detail
                [branch] if (glowing)
                {
                    // cooling progress: 0 fully molten → 1 at the solidus, advanced by a low-frequency nucleation field,
                    // so the skin starts in patches (the vertex temperature already favours high crust) and spreads
                    float nuc = SD_Fbm(mc * (_CrackFreq * 0.12), 3, 404u, fw * _CrackFreq * 0.12);
                    // (the noise only acts once the surface has started to cool below the liquidus)
                    float cool = 1.0 - molten;
                    float prog = cool + 1.3 * nuc * saturate(cool * 4.0);
                    // crack width narrows as the skin grows: plates nucleate at the cell centres as dark specks, grow,
                    // and leave ever narrower glowing cracks (width 1 → 0.04 cell, quadratic in the progress)
                    float s = saturate(prog);
                    float w = CrackWMin + (CrackWMax - CrackWMin) * (1.0 - s) * (1.0 - s);
                    float m = CrackMask(crackD, w, xCells);
                    float A = CrackAreaOf(w);
                    // plates: the chilled skin radiates to space and is several hundred K cooler than the melt
                    // (lava-lake crusts), so its glow is orders of magnitude dimmer (Planck, 610 nm: 400 K cooler at
                    // 1500 K → ~0.3%). Cracks expose the melt, unevenly (roughness). Mean ≈ 1 (vertex emission conserved)
                    // down to a crack area of ⅓; narrower cracks are capped at 3× the vertex mean (the melt in a crack
                    // is no hotter than before), so the planet's glow fades as the cracks close.
                    float g = (0.003 + 0.997 * m * (1.0 + 0.5 * rough)) / max(0.003 + 0.997 * A, 1.0 / 3.0);
                    float conv = 1.0 + 0.35 * SD_Fbm(mc * (_CrackFreq * 0.5), 3, 303u, fw * _CrackFreq * 0.5);
                    E *= lerp(1.0, lerp(conv, g, saturate(prog * 3.0)), _MagmaDetail);
                }
                E *= 1.0 - wet * saturate(dKm / 0.1);                 // quenched under water
                // film-like colour response for incandescence: channel ratios to the brightest raised to 1.8.
                // Planck light of 950–1500 °C is orange in linear RGB (G/R 0.2–0.37) and looks peach after sRGB;
                // eyes and film see cooling magma go from yellow-orange to deep red because the weaker channels are
                // crushed. Brightness (the brightest channel) is unchanged.
                float Em = max(E.r, max(E.g, E.b));
                if (Em > 0.0) E = Em * pow(saturate(E / Em), 1.8);
                c += E * _EmissionExposure;

                // ---- steam blanket: the whole future ocean basin (below the full-inventory sea level) under steam, ahead
                // of condensation, so the water appears beneath it and is uncovered as the blanket clears. Ragged,
                // slightly overspilling edge and cloud-like shading; drifts at half the mist speed.
                [branch] if (_SteamSea > 0.001)
                {
                    float3 sd = normalize(i.dir);
                    float3 sp = sd * (_MistFreq * 0.7) + float3(-0.5 * _MistPhase, 0.2 * _MistPhase, 0.4 * _MistPhase) + 3.3;
                    float sfw = fwidth(sp.x) + fwidth(sp.y);
                    float sn = SD_Fbm(sp, 6, 507u, sfw);                       // ~ -1..1
                    float edge = saturate(0.5 + (_MistLevel - hKm) / 0.8 + 0.9 * sn);
                    // thins from the edges inwards as it clears (the shallow margins open first)
                    float depthK = saturate((_MistLevel - hKm) / 2.0);
                    float clear = saturate((_SteamSea - 0.15 * (1.0 - depthK)) / 0.85);
                    float dens = edge * saturate(clear * (0.9 + 0.35 * sn));
                    float shade = 0.72 + 0.28 * saturate(0.5 + sn);            // cloud relief
                    float3 steamLit = 0.86 * shade * (saturate(dot(s, L)) * day + 0.35 * _Ambient)
                                    + E * _EmissionExposure * 0.35;
                    c = lerp(c, steamLit, dens * 0.95);
                }

                // ---- ocean mist: steam over the (future) ocean basins, in patches that drift slowly; lit by the sun,
                // and by the glow of the surface below while it is still hot
                [branch] if (_Mist > 0.001)
                {
                    float basin = saturate((_MistLevel - hKm) / 0.4);
                    float3 md = normalize(i.dir);
                    float3 mp = md * _MistFreq + float3(_MistPhase, 0.37 * _MistPhase, -0.21 * _MistPhase);
                    float mfw = fwidth(mp.x) + fwidth(mp.y);
                    float mn = SD_Fbm(mp, 5, 505u, mfw) + 0.5 * SD_Fbm(mp * 0.31 + 7.1, 3, 506u, mfw * 0.31);
                    float m = _Mist * basin * smoothstep(-0.05, 0.75, mn) * 0.6;
                    float3 mistLit = 0.82 * (saturate(dot(s, L)) * day + 0.4 * _Ambient) + E * _EmissionExposure * 0.25;
                    c = lerp(c, mistLit, m);
                }
                return half4(SoftClip(c), 1);
            }
            ENDCG
        }
    }
}
