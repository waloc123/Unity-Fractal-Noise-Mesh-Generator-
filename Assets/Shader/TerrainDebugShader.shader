Shader "Custom/TerrainDebugShader"
{
    Properties
    {
        _MainTex("Base Texture", 2D) = "white" {}
        _VertexColorBlend("Vertex Color Blend", Range(0, 1)) = 0.5
        _Smoothness("Smoothness", Range(0, 1)) = 0.5
        _Metallic("Metallic", Range(0, 1)) = 0.0
    }

        SubShader
        {
            Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalRenderPipeline" }

            Pass
            {
                HLSLPROGRAM
                #pragma vertex vert
                #pragma fragment frag
                #pragma multi_compile _ _MAIN_LIGHT_SHADOWS
                #pragma multi_compile _ _MAIN_LIGHT_SHADOWS_CASCADE
                #pragma multi_compile _ _SHADOWS_SOFT

                #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
                #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

                struct Attributes
                {
                    float4 positionOS : POSITION;
                    float3 normalOS : NORMAL;
                    float2 uv : TEXCOORD0;
                    float4 color : COLOR;
                };

                struct Varyings
                {
                    float4 positionHCS : SV_POSITION;
                    float2 uv : TEXCOORD0;
                    float3 normalWS : TEXCOORD1;
                    float3 positionWS : TEXCOORD2;
                    float4 vertexColor : COLOR;
                };

                TEXTURE2D(_MainTex);
                SAMPLER(sampler_MainTex);

                CBUFFER_START(UnityPerMaterial)
                    float4 _MainTex_ST;
                    float _VertexColorBlend;
                    float _Smoothness;
                    float _Metallic;
                CBUFFER_END

                Varyings vert(Attributes IN)
                {
                    Varyings OUT;

                    // 基本变换
                    OUT.positionHCS = TransformObjectToHClip(IN.positionOS.xyz);
                    OUT.positionWS = TransformObjectToWorld(IN.positionOS.xyz);
                    OUT.normalWS = TransformObjectToWorldNormal(IN.normalOS);
                    OUT.uv = TRANSFORM_TEX(IN.uv, _MainTex);
                    OUT.vertexColor = IN.color;

                    return OUT;
                }

                half4 frag(Varyings IN) : SV_Target
                {
                    // 采样基础纹理
                    half4 baseColor = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, IN.uv);

                    // 获取主光源信息
                    Light mainLight = GetMainLight();
                    float3 lightColor = mainLight.color * mainLight.shadowAttenuation;
                    float3 lightDir = mainLight.direction;

                    // 计算简单的漫反射光照
                    float NdotL = max(0, dot(normalize(IN.normalWS), lightDir));
                    float3 diffuse = lightColor * NdotL;

                    // 环境光
                    float3 ambient = SampleSH(IN.normalWS) * 0.5;

                    // 组合光照
                    float3 lighting = (diffuse + ambient) * baseColor.rgb;

                    // 混合顶点颜色（根据混合参数）
                    float3 finalColor = lerp(lighting, IN.vertexColor.rgb, _VertexColorBlend);

                    // 添加一些基于顶点颜色的特殊效果（可选）
                    finalColor *= (1.0 + IN.vertexColor.a * 0.3); // 使用alpha通道增加亮度变化

                    return half4(finalColor, 1.0);
                }
                ENDHLSL
            }

            // 阴影投射Pass（保持阴影效果）
            UsePass "Universal Render Pipeline/Lit/ShadowCaster"
        }

            FallBack "Universal Render Pipeline/Simple Lit"
}