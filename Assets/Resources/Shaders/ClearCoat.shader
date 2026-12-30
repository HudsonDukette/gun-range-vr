// Additive clear-coat layer for built-in render pipeline.
// It is drawn on a second submesh of every polished metal part, after the
// Standard PBR pass. It adds a faint environment reflection plus a Fresnel
// rim, which reads as a lacquer / oil clear coat on blued steel and brass.
Shader "GunRange/ClearCoat"
{
    Properties
    {
        _Color ("Tint", Color) = (1,1,1,1)
        _CoatStrength ("Coat Strength", Range(0,4)) = 1
        _FresnelPower ("Fresnel Power", Range(1,8)) = 4
        _Reflectivity ("Reflection", Range(0,2)) = 1
    }
    SubShader
    {
        Tags { "Queue"="Geometry+1" "RenderType"="Opaque" "IgnoreProjector"="True" }
        Pass
        {
            Blend One One
            ZWrite Off
            ZTest LEqual
            Cull Back
            Offset -1, -1

            CGPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            fixed4 _Color;
            float _CoatStrength;
            float _FresnelPower;
            float _Reflectivity;

            struct v2f
            {
                float4 pos : SV_POSITION;
                float3 worldNormal : TEXCOORD0;
                float3 worldPos : TEXCOORD1;
                float3 refl : TEXCOORD2;
            };

            v2f vert (appdata_base v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                float3 wn = UnityObjectToWorldNormal(v.normal);
                float3 wp = mul(unity_ObjectToWorld, v.vertex).xyz;
                float3 vd = normalize(_WorldSpaceCameraPos - wp);
                o.worldNormal = wn;
                o.worldPos = wp;
                o.refl = reflect(-vd, wn);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float3 n = normalize(i.worldNormal);
                float3 vd = normalize(_WorldSpaceCameraPos - i.worldPos);
                float ndv = saturate(dot(n, vd));
                float fres = pow(1.0 - ndv, _FresnelPower);
                float3 env = UNITY_SAMPLE_TEXCUBE_LOD(unity_SpecCube0, normalize(i.refl), 1.0).rgb;
                float3 col = env * _Reflectivity * (0.05 + fres) * _CoatStrength * _Color.rgb;
                col += float3(0.02, 0.022, 0.026) * fres * _CoatStrength * _Color.rgb;
                return fixed4(col, 1.0);
            }
            ENDCG
        }
    }
    FallBack Off
}
