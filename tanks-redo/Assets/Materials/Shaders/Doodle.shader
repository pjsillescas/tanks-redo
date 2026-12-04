// Custom URP sprite shader (ported from built-in Sprites/Doodle)

Shader "Sprites/Doodle"
{
    Properties
    {
        [PerRendererData] _MainTex("Sprite Texture", 2D) = "white" {}
        _Color("Tint", Color) = (1,1,1,1)
        [MaterialToggle] PixelSnap("Pixel snap", Float) = 0
        [HideInInspector] _RendererColor("RendererColor", Color) = (1,1,1,1)
        [HideInInspector] _Flip("Flip", Vector) = (1,1,1,1)
        [PerRendererData] _AlphaTex("External Alpha", 2D) = "white" {}
        [PerRendererData] _EnableExternalAlpha("Enable External Alpha", Float) = 0
        _NoiseSnap("Noise Snap",Float) = 0.08
        _NoiseScale("Noise Scale",Float) = 0.008
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "IgnoreProjector" = "True"
            "RenderType" = "Transparent"
            "PreviewType" = "Plane"
            "CanUseSpriteAtlas" = "True"
            "RenderPipeline" = "UniversalPipeline"
        }

        Cull Off
        ZWrite Off
        Blend One OneMinusSrcAlpha

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_local _ PIXELSNAP_ON
            #pragma multi_compile _ ETC1_EXTERNAL_ALPHA

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

        #if defined(ETC1_EXTERNAL_ALPHA)
            TEXTURE2D(_AlphaTex);
            SAMPLER(sampler_AlphaTex);
        #endif

            CBUFFER_START(UnityPerMaterial)
                float4 _Color;
                float4 _Flip;
                float _NoiseSnap;
                float _NoiseScale;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv_MainTex : TEXCOORD0;
                float4 color : COLOR;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv_MainTex : TEXCOORD0;
                float4 color : TEXCOORD1;
            };

            float Snap(float x, float step)
            {
                return step * round(x / step);
            }

            float Rand(float2 co)
            {
                return frac(sin(dot(co.xy, float2(12.9898, 78.233))) * 43758.5453);
            }

            float3 Random3(float2 co)
            {
                return float3(Rand(co), Rand(co), Rand(co));
            }

            float4 FlipSprite(float4 v, float4 flip)
            {
                return float4(v.x * flip.x, v.y * flip.y, v.z, v.w);
            }

            float4 PixelSnapVertex(float4 v)
            {
                v.xy = round(v.xy);
                return v;
            }

            half4 SampleSpriteTexture(float2 uv)
            {
        #if defined(ETC1_EXTERNAL_ALPHA)
                half4 rgba = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv);
                half4 a    = SAMPLE_TEXTURE2D(_AlphaTex, sampler_AlphaTex, uv);
                return half4(rgba.rgb, a.r);
        #else
                return SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv);
        #endif
            }

            Varyings vert(Attributes v)
            {
                Varyings o;

                v.positionOS = FlipSprite(v.positionOS, _Flip);

                float time = Snap(_Time.y, _NoiseSnap);
                float2 noise = Random3(v.positionOS.xyz + float3(time, 0.0, 0.0)).xy * _NoiseScale;
                v.positionOS.xy += noise;

            #if defined(PIXELSNAP_ON)
                v.positionOS = PixelSnapVertex(v.positionOS);
            #endif

                o.positionCS = TransformObjectToHClip(v.positionOS);
                o.uv_MainTex = v.uv_MainTex;
                o.color = v.color + _Color;
                return o;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                half4 c = SampleSpriteTexture(IN.uv_MainTex) * IN.color;

                // Premultiplied alpha output, matching the original
                // o.Albedo = c.rgb * c.a; o.Alpha = c.a;
                // with Blend One OneMinusSrcAlpha.
                half4 outColor;
                outColor.rgb = c.rgb * c.a;
                outColor.a   = c.a;
                return outColor;
            }
            ENDHLSL
        }
    }
}
