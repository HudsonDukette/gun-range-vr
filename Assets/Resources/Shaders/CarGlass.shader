// Tinted reflective car glass for the built-in render pipeline.
// Dark tint, alpha blend, plus a Fresnel-driven environment reflection from the reflection probe.
Shader "GunRange/CarGlass"
{
    Properties
    {
        _Color ("Tint", Color) = (0.015,0.02,0.03,0.55)
        _FresnelPower ("Fresnel Power", Range(1,8)) = 3
        _Reflectivity ("Reflection", Range(0,3)) = 1.3
        _Alpha ("Base Alpha", Range(0,1)) = 0.62
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off

        Pass
        {
            CGPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            fixed4 _Color;
            float _FresnelPower;
            float _Reflectivity;
            float _Alpha;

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
                float ndv = saturate(abs(dot(n, vd)));
                float fres = pow(1.0 - ndv, _FresnelPower);
                float3 env = UNITY_SAMPLE_TEXCUBE_LOD(unity_SpecCube0, normalize(i.refl), 1.0).rgb;
                float3 col = _Color.rgb * (0.6 + 0.8 * ndv) + env * _Reflectivity * (0.10 + fres * 1.2);
                float alpha = saturate(lerp(_Alpha, 0.94, fres));
                return fixed4(col, alpha);
            }
            ENDCG
        }
    }
    FallBack Off
}
