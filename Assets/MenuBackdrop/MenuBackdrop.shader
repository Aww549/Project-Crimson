// Flat vertex colors for the main menu backdrop. No textures and no lights. One shader for everything in it, so it batches.
Shader "The Last Mile/Menu Backdrop"
{
    Properties
    {
        _Tint ("Tint", Color) = (1, 1, 1, 1)
        _HazeColor ("Haze Color", Color) = (0.4, 0.25, 0.2, 1)
        _HazeStart ("Haze Start", Float) = 100000
        _HazeEnd ("Haze End", Float) = 200000
        [Enum(UnityEngine.Rendering.BlendMode)] _Source ("Source Blend", Float) = 1
        [Enum(UnityEngine.Rendering.BlendMode)] _Destination ("Destination Blend", Float) = 0
        [Toggle] _WriteDepth ("Write Depth", Float) = 1
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Opaque" }
        Pass
        {
            Tags { "LightMode" = "UniversalForward" }
            Cull Off
            Blend [_Source] [_Destination]
            ZWrite [_WriteDepth]

            HLSLPROGRAM
            #pragma vertex Vertex
            #pragma fragment Fragment
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Tint;
                half4 _HazeColor;
                float _HazeStart;
                float _HazeEnd;
                float _Source;
                float _Destination;
                float _WriteDepth;
            CBUFFER_END

            struct Attributes
            {
                float4 position : POSITION;
                half4 color : COLOR;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 position : SV_POSITION;
                half4 color : COLOR;
            };

            Varyings Vertex(Attributes input)
            {
                UNITY_SETUP_INSTANCE_ID(input);
                Varyings output;
                output.position = TransformObjectToHClip(input.position.xyz);
                half4 color = input.color;
                #ifndef UNITY_COLORSPACE_GAMMA
                color.rgb = SRGBToLinear(color.rgb);
                #endif
                color *= _Tint;
                float haze = saturate((output.position.w - _HazeStart) / (_HazeEnd - _HazeStart));
                color.rgb = lerp(color.rgb, _HazeColor.rgb, haze);
                output.color = color;
                return output;
            }

            half4 Fragment(Varyings input) : SV_Target
            {
                // A little noise, or the sky would show bands on 8-bit phone screens.
                half noise = InterleavedGradientNoise(input.position.xy, 0) - 0.5;
                input.color.rgb *= 1 + noise * 0.03;
                return input.color;
            }
            ENDHLSL
        }
    }
}