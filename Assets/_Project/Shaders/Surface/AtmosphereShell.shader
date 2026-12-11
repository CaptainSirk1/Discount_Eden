// Atmosphere tint seen from space (Docs/Surface/ATMOSPHERE_VIEW.md; Experimental, view only).
// A sphere around the planet; per pixel the view ray is intersected analytically with the atmosphere shell and the
// planet, and single scattering is summed in 12 steps through an exponential layer (density scale = shell height / 4):
//   molecules: Rayleigh, per-channel vertical optical depth _RayleighTau, phase 3/4 (1 + cos²);
//   aerosols:  grey extinction _HazeTau with colour _HazeColour, Henyey–Greenstein phase (g = 0.6);
//   sunlight reaching each point is attenuated along its slant path (sunset reddening at the terminator).
// Output is premultiplied: in-scattered light, alpha = the extinction of what lies behind (the surface).
// Back faces with ZTest Always: drawn once per covered pixel from outside and inside; the planet is occluded
// analytically. Plain CG pass with no LightMode tag (built-in pipeline and URP).
Shader "PlanetGen/AtmosphereShell"
{
    Properties
    {
        _SunDir ("Direction to sun (world)", Vector) = (0.5, 0.6, -0.6, 0)
        [HideInInspector] _Center ("Planet centre (world)", Vector) = (0, 0, 0, 0)
        [HideInInspector] _Radii ("Planet radius, shell radius (world)", Vector) = (10, 10.3, 0, 0)
        [HideInInspector] _RayleighTau ("Rayleigh vertical optical depth (RGB)", Vector) = (0.052, 0.097, 0.22, 0)
        [HideInInspector] _HazeTau ("Haze vertical optical depth", Float) = 0
        [HideInInspector] _HazeColour ("Haze colour", Vector) = (1, 1, 1, 0)
        [HideInInspector] _Strength ("Strength", Float) = 1
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent+10" "IgnoreProjector" = "True" }
        Cull Front
        ZWrite Off
        ZTest Always
        Blend One OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 4.5
            #include "UnityCG.cginc"

            float4 _SunDir, _Center, _Radii, _RayleighTau, _HazeColour;
            float _HazeTau, _Strength;

            struct v2f { float4 pos : SV_POSITION; float3 wpos : TEXCOORD0; };

            v2f vert(float4 vertex : POSITION)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(vertex);
                o.wpos = mul(unity_ObjectToWorld, vertex).xyz;
                return o;
            }

            // ray o + t·d against a sphere at the origin: (t near, t far), or (1, −1) on a miss
            float2 Sphere(float3 o, float3 d, float r)
            {
                float b = dot(o, d), c = dot(o, o) - r * r, h = b * b - c;
                if (h < 0) return float2(1, -1);
                h = sqrt(h);
                return float2(-b - h, -b + h);
            }

            float4 frag(v2f i) : SV_Target
            {
                float Rp = _Radii.x, Rs = _Radii.y, H = max((Rs - Rp) / 4, 1e-4);
                float3 o = _WorldSpaceCameraPos - _Center.xyz;
                float3 d = normalize(i.wpos - _WorldSpaceCameraPos);
                float2 ts = Sphere(o, d, Rs);
                if (ts.y < 0 || ts.x > ts.y) return 0;
                float t0 = max(ts.x, 0), t1 = ts.y;
                float2 tp = Sphere(o, d, Rp);
                if (tp.x <= tp.y && tp.x > 0) t1 = min(t1, tp.x);
                if (t1 <= t0) return 0;

                float3 L = normalize(_SunDir.xyz);
                float mu = dot(d, L);
                float pR = 0.75 * (1 + mu * mu);
                const float g = 0.6;
                float pH = (1 - g * g) / pow(1 + g * g - 2 * g * mu, 1.5);
                // displayed optical depth, softly capped so the surface always shows (the physical depths are in the
                // inspector): molecules scaled together (the blue-to-red ratio is kept, so it stays a tint), the
                // bluest channel at most ~0.25; hazes, which carry the composition's colour, at most ~0.2
                float3 tR = _RayleighTau.xyz / (1 + _RayleighTau.z / 0.25);
                float tHz = _HazeTau / (1 + _HazeTau / 0.2);
                float3 tauR = tR / H, tauH = tHz / H;   // extinction per unit length at the surface

                const int N = 12;
                float dt = (t1 - t0) / N;
                float3 T = 1, S = 0;
                [unroll] for (int k = 0; k < N; k++)
                {
                    float3 p = o + d * (t0 + (k + 0.5) * dt);
                    float r = length(p);
                    float rho = exp(-max(r - Rp, 0) / H);
                    float3 n = p / r;
                    float cs = dot(n, L);
                    // sunlight at p: lit side, attenuated along the slant path toward the sun (column ≈ ρ·H / cos)
                    float lit = smoothstep(-0.3, 0.2, cs);
                    float air = rho / max(cs + 0.15, 0.05);
                    float3 Tsun = exp(-(tR + tHz) * min(air, 40));
                    float3 ext = (tauR + tauH) * rho * dt;
                    float3 Tk = exp(-ext);
                    float3 scat = (tauR * pR + tauH * pH * _HazeColour.rgb) * rho;
                    // integrate the in-scattering over the step with its own extinction
                    S += T * lit * Tsun * scat * (1 - Tk) / max(tauR + tauH, 1e-6) / max(rho, 1e-6);
                    T *= Tk;
                }
                float3 col = S * _Strength;
                float a = saturate(1 - dot(T, float3(0.3, 0.4, 0.3)));
                return float4(col, a * saturate(_Strength));
            }
            ENDCG
        }
    }
}
