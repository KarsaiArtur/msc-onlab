Shader "RetroTerrain/Terrain_URP"
{
    Properties
    {
        _MainTex("MainTex", 2D) = "white" {}
        _Layer1("Layer1", 2D) = "white" {}
        _Layer2("Layer2", 2D) = "white" {}
        _Layer3("Layer3", 2D) = "white" {}
        _Layer4("Layer4", 2D) = "white" {}
        _Layer5("Layer5", 2D) = "white" {}
        _Layer6("Layer6", 2D) = "white" {}
        _Layer7("Layer7", 2D) = "white" {}
        _Layer8("Layer8", 2D) = "white" {}
        _Layer9("Layer9", 2D) = "white" {}
        _LineThickness("LineThickness", Range(0, 0.025)) = 0.02
        _LineVisibility("LineVisibility", Range(0, 1)) = 0.2
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry" }
        LOD 200

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS_CASCADE

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                float2 uv2 : TEXCOORD1;
                float2 uv3 : TEXCOORD2;
                float2 uv4 : TEXCOORD3;
                float4 color : COLOR;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float2 uv2 : TEXCOORD1;
                float2 uv3 : TEXCOORD2;
                float2 uv4 : TEXCOORD3;
                float4 color : COLOR;
                float3 worldPos : TEXCOORD4;
                float4 shadowCoord : TEXCOORD5;
            };

            TEXTURE2D(_MainTex);  SAMPLER(sampler_MainTex);
            TEXTURE2D(_Layer1);   SAMPLER(sampler_Layer1);
            TEXTURE2D(_Layer2);   SAMPLER(sampler_Layer2);
            TEXTURE2D(_Layer3);   SAMPLER(sampler_Layer3);
            TEXTURE2D(_Layer4);   SAMPLER(sampler_Layer4);
            TEXTURE2D(_Layer5);   SAMPLER(sampler_Layer5);
            TEXTURE2D(_Layer6);   SAMPLER(sampler_Layer6);
            TEXTURE2D(_Layer7);   SAMPLER(sampler_Layer7);
            TEXTURE2D(_Layer8);   SAMPLER(sampler_Layer8);
            TEXTURE2D(_Layer9);   SAMPLER(sampler_Layer9);

            float _LineThickness;
            float _LineVisibility;

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                float3 worldPos = TransformObjectToWorld(IN.positionOS.xyz);
                OUT.positionHCS = TransformWorldToHClip(worldPos);
                OUT.worldPos = worldPos;
                OUT.shadowCoord = TransformWorldToShadowCoord(worldPos);
                OUT.uv = IN.uv;
                OUT.uv2 = IN.uv2;
                OUT.uv3 = IN.uv3;
                OUT.uv4 = IN.uv4;
                OUT.color = IN.color;
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                // Alap színek lekérése
                float2 uv = IN.uv;

                float4 layer0 = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv) * IN.color.r;
                float4 layer1 = SAMPLE_TEXTURE2D(_Layer1, sampler_Layer1, uv) * IN.color.g;
                float4 layer2 = SAMPLE_TEXTURE2D(_Layer2, sampler_Layer2, uv) * IN.color.b;
                float4 layer3 = SAMPLE_TEXTURE2D(_Layer3, sampler_Layer3, uv) * IN.color.a;

                float4 layer4 = SAMPLE_TEXTURE2D(_Layer4, sampler_Layer4, uv) * IN.uv2.x;
                float4 layer5 = SAMPLE_TEXTURE2D(_Layer5, sampler_Layer5, uv) * IN.uv2.y;

                float4 layer6 = SAMPLE_TEXTURE2D(_Layer6, sampler_Layer6, uv) * IN.uv3.x;
                float4 layer7 = SAMPLE_TEXTURE2D(_Layer7, sampler_Layer7, uv) * IN.uv3.y;

                float4 layer8 = SAMPLE_TEXTURE2D(_Layer8, sampler_Layer8, uv) * IN.uv4.x;
                float4 layer9 = SAMPLE_TEXTURE2D(_Layer9, sampler_Layer9, uv) * IN.uv4.y;

                float lineFactor = 1.0;
                if (uv.x < _LineThickness || uv.x > 1.0 - _LineThickness || uv.y < _LineThickness || uv.y > 1.0 - _LineThickness)
                {
                    lineFactor = 1.0 - _LineVisibility;
                }

                float4 finalColor = (layer0 + layer1 + layer2 + layer3 + layer4 + layer5 + layer6 + layer7 + layer8 + layer9) * lineFactor;

                float2 texelSize = float2(1.0 / 1024.0, 1.0 / 1024.0);

                float shadowSample = 0.0;
                float numSamples = 9.0;
                for (int x = -1; x <= 1; x++)
                {
                    for (int y = -1; y <= 1; y++)
                    {
                        float2 offset = float2(x, y) * texelSize;
                        float2 sampleCoord = IN.shadowCoord.xy + offset;
                        shadowSample += MainLightRealtimeShadow(float4(sampleCoord, IN.shadowCoord.zw));
                    }
                }

                float shadowAttenuation = lerp(0.25, 1.0, shadowSample / numSamples);

                float3 normal = float3(0, 1, 0);
                Light mainLight = GetMainLight();
                float3 lightDir = normalize(mainLight.direction);
                float NdotL = saturate(dot(normal, lightDir));

                float3 lighting = finalColor.rgb * mainLight.color.rgb * NdotL * shadowAttenuation;

                return float4(lighting, 1.0);
            }
            ENDHLSL
        }

        UsePass "Universal Render Pipeline/Lit/ShadowCaster"
    }
}