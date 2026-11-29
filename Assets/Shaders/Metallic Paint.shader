Shader "Custom/PaintedMetal"
{
    Properties
    {
        _BaseColor ("Paint Color", Color) = (1,1,1,1)
        _Metallic ("Metallic", Range(0,1)) = 0.4
        _Smoothness ("Smoothness", Range(0,1)) = 0.85
        _FlakeStrength ("Paint Variation", Range(0,0.1)) = 0.02
        _FresnelPower ("Fresnel Power", Range(1,8)) = 3
        _FresnelStrength ("Fresnel Strength", Range(0,1)) = 0.15
    }

    SubShader
    {
        Tags
        {
            "RenderType"="Opaque"
            "Queue"="Geometry"
        }

        Cull Back

        Pass
        {
            HLSLPROGRAM

            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
            };

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                float _Metallic;
                float _Smoothness;
                float _FlakeStrength;
                float _FresnelPower;
                float _FresnelStrength;
            CBUFFER_END

            Varyings vert(Attributes IN)
            {
                Varyings OUT;

                OUT.positionHCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.positionWS = TransformObjectToWorld(IN.positionOS.xyz);
                OUT.normalWS = TransformObjectToWorldNormal(IN.normalOS);

                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                float3 normalWS = normalize(IN.normalWS);
                float3 viewDir = normalize(GetCameraPositionWS() - IN.positionWS);
                float fresnel = pow(1.0 - saturate(dot(normalWS, viewDir)), _FresnelPower);
                float noise = frac(sin(dot(IN.positionWS.xy, float2(12.9898,78.233))) * 43758.5453);
                half4 color = _BaseColor;

                color.rgb += (noise - 0.5) * _FlakeStrength;
                color.rgb += fresnel * _FresnelStrength * _Metallic;
                color.rgb *= lerp(1.0, 1.15, _Smoothness);
                return color;
            }
            ENDHLSL
        }
    }
}