// Flat map of the tectonics preview: vertex positions are already map coordinates in [-1, 1] (MeshMapJob),
// drawn with identity model/view and a GPU-adjusted identity projection into the map render texture.
// Plain CG pass with no LightMode tag, drawn explicitly from a CommandBuffer.
Shader "PlanetGen/TectonicMap"
{
    SubShader
    {
        Tags { "RenderType" = "Opaque" }
        Cull Off
        ZWrite Off
        ZTest Always

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata { float4 vertex : POSITION; fixed4 color : COLOR; };
            struct v2f { float4 pos : SV_POSITION; half4 color : COLOR; };

            v2f vert (appdata v)
            {
                v2f o;
                o.pos = mul(UNITY_MATRIX_P, float4(v.vertex.xy, 0, 1));
                o.color = v.color;
                #if !defined(UNITY_COLORSPACE_GAMMA)
                o.color.rgb = GammaToLinearSpace(o.color.rgb);   // same colours as the 3D preview
                #endif
                return o;
            }

            half4 frag (v2f i) : SV_Target { return i.color; }
            ENDCG
        }
    }
}
