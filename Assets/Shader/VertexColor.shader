Shader "Custom/VertexColorShader"
{
    Properties
    {
        // 为了兼容性保留一些基本属性
        _Smoothness("Smoothness", Range(0,1)) = 0.5
        _Metallic("Metallic", Range(0,1)) = 0.0
    }

        SubShader
    {
        Tags
        {
            "RenderType" = "Opaque"
            "RenderPipeline" = "UniversalPipeline"
            "RenderType" = "Opaque"
        }
        LOD 100

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM

            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float4 color : COLOR;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float3 normalWS : TEXCOORD0;
                float4 color : COLOR;
                float3 viewDirWS : TEXCOORD1;
            };

            CBUFFER_START(UnityPerMaterial)
                half _Smoothness;
                half _Metallic;
            CBUFFER_END

            Varyings vert(Attributes IN)
            {
                Varyings OUT;

                VertexPositionInputs vertexInput = GetVertexPositionInputs(IN.positionOS.xyz);
                OUT.positionHCS = vertexInput.positionCS;

                VertexNormalInputs normalInput = GetVertexNormalInputs(IN.normalOS);
                OUT.normalWS = normalInput.normalWS;

                // 计算视图方向
                OUT.viewDirWS = GetWorldSpaceNormalizeViewDir(vertexInput.positionWS);

                OUT.color = IN.color;

                return OUT;
            }

            // 简化的Lambert光照函数
            half3 LambertLighting(half3 albedo, half3 normal, half3 lightDir, half3 lightColor)
            {
                half NdotL = max(0, dot(normal, lightDir));
                return albedo * lightColor * NdotL;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                // 准备基础数据
                half3 normalWS = normalize(IN.normalWS);
                half3 viewDirWS = normalize(IN.viewDirWS);

                // 获取主光源信息
                Light mainLight = GetMainLight();
                half3 lightDir = mainLight.direction;
                half3 lightColor = mainLight.color * mainLight.distanceAttenuation * mainLight.shadowAttenuation;

                // 应用Lambert光照 - 只使用主光源
                half3 diffuse = LambertLighting(IN.color.rgb, normalWS, lightDir, lightColor);

                // 添加环境光（但保持较暗的效果）
                half3 ambient = SampleSH(normalWS) * 0.1; // 降低环境光强度

                half3 finalColor = diffuse + ambient;

                return half4(finalColor, IN.color.a);
            }
            ENDHLSL
        }

        // 添加阴影投射Pass以确保阴影正常工作
        Pass
        {
            Name "ShadowCaster"
            Tags{"LightMode" = "ShadowCaster"}

            ZWrite On
            ZTest LEqual
            ColorMask 0
            Cull Back

            HLSLPROGRAM
            #pragma vertex ShadowPassVertex
            #pragma fragment ShadowPassFragment

            #include "Packages/com.unity.render-pipelines.universal/Shaders/ShadowCasterPass.hlsl"
            ENDHLSL
        }
    }

        FallBack "Universal Render Pipeline/Simple Lit"
}