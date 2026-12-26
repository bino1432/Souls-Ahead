// Unlit sprite layer that bends in the wind. The mask decides how far each pixel moves:
// black is pinned, white moves most. The sprite must use a Full Rect mesh and not be in an atlas.
Shader "Souls Ahead/Background Sway"
{
    Properties
    {
        [HideInInspector] _MainTex ("Sprite Texture", 2D) = "white" {}
        [NoScaleOffset] _SwayMask ("Sway Mask (linear)", 2D) = "black" {}
        _Amplitude ("Sway Amount (pixels)", Float) = 40
        _Shade ("Flat Shadow (alpha = strength, 0 = off)", Color) = (0,0,0,0)
    }

    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" }

        Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
        Cull Off
        ZWrite Off

        Pass
        {
            HLSLPROGRAM
            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/Core2D.hlsl"

            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing

            struct Attributes
            {
                COMMON_2D_INPUTS
                half4 color : COLOR;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                half4 color : COLOR;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);
            TEXTURE2D(_SwayMask);
            SAMPLER(sampler_SwayMask);

            CBUFFER_START(UnityPerMaterial)
                half4 _Shade;
                float _Amplitude;
            CBUFFER_END

            // Set by ArenaBackground.
            float _BackgroundTime;
            float _BackgroundWind;

            Varyings Vert(Attributes input)
            {
                Varyings o = (Varyings)0;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.positionCS = TransformObjectToHClip(UnityFlipSprite(input.positionOS, unity_SpriteProps.xy));
                o.uv = input.uv;
                o.color = input.color * unity_SpriteColor;
                return o;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float2 uv = input.uv;
                float t = _BackgroundTime;
                float weight = SAMPLE_TEXTURE2D(_SwayMask, sampler_SwayMask, uv).r;
                weight = weight * weight * 0.55 + weight * 0.45;

                // Neighbours move slightly later, so a gust travels across the layer.
                float phase = uv.x * 19.0 + (1.0 - uv.y) * 3.0;
                float gust = 0.65 + 0.35 * sin(t * 0.37 + uv.x * 5.0);
                float amount = _Amplitude * _BackgroundWind * gust * weight;

                // 4096 x 2304 is the size the artwork's pixel amounts refer to.
                uv.x -= amount * (sin(t * 1.25 - phase) + 0.38 * sin(t * 2.9 - phase * 2.3)) / 4096.0;
                uv.y -= amount * 0.22 * (1.0 - cos(t * 1.25 - phase)) / 2304.0;

                // Mirror at the borders so edge pixels don't smear.
                uv = 1.0 - abs(1.0 - abs(uv));

                half4 color = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv) * input.color;
                if (_Shade.a > 0.0)
                    color = half4(_Shade.rgb, color.a * _Shade.a);
                return color;
            }
            ENDHLSL
        }
    }
}
