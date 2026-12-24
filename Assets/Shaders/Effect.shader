// Rings, blood, sparks and muzzle flashes: unlit, colored by the mesh or the particle, and see-through.
Shader "The Last Mile/Effect"
{
    Properties
    {
        [HDR][MainColor] _BaseColor("Color", Color) = (1, 1, 1, 1)
        [Toggle] _Round("Cut to a round drop", Float) = 0
        [Toggle] _FadeWithScale("Alpha follows the Y scale (flat meshes)", Float) = 0
        [Enum(UnityEngine.Rendering.BlendMode)] _DstBlend("Blend Onto (1 adds light, 10 covers)", Float) = 10
    }

    SubShader
    {
        Tags { "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" "Queue" = "Transparent" "IgnoreProjector" = "True" }

        Pass
        {
            Tags { "LightMode" = "UniversalForward" }
            Blend SrcAlpha [_DstBlend]
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                half _Round;
                half _FadeWithScale;
                half _DstBlend;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                half4 color       : COLOR;
                float2 uv         : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                half4 color       : TEXCOORD0;
                float2 uv         : TEXCOORD1;
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.color = input.color * _BaseColor;
                float scaleY = length(float3(UNITY_MATRIX_M._m01, UNITY_MATRIX_M._m11, UNITY_MATRIX_M._m21));
                output.color.a *= lerp(1.0, saturate(scaleY), _FadeWithScale);
                output.uv = input.uv * 2.0 - 1.0;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                half4 color = input.color;
                color.a *= lerp(1.0h, 1.0h - smoothstep(0.75h, 1.0h, (half)length(input.uv)), _Round);
                return color;
            }
            ENDHLSL
        }
    }
}
