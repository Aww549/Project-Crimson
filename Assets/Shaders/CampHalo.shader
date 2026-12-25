// The light on the ground around everything in the camp that can be tapped. It breathes slowly, and a brighter spot walks
// around it. All of it runs on the graphics card, so nothing has to be updated.
// The mesh brings how far around a point is (u, 0 to 1), how far out (v, 0 to 1), and in its red channel a start of its own.
Shader "The Last Mile/Camp Halo"
{
    Properties
    {
        [MainColor] _BaseColor("Color", Color) = (1, 0.8, 0.5, 0.36)
        _Breath("How much it breathes", Range(0, 1)) = 0.3
        _Pace("Breaths (radians a second)", Float) = 1.7
        _Spot("Brightness of the walking spot", Range(0, 4)) = 1.6
        _Walk("Rounds a second", Float) = 0.14
    }

    SubShader
    {
        Tags { "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" "Queue" = "Transparent-20" "IgnoreProjector" = "True" }

        Pass
        {
            Tags { "LightMode" = "UniversalForward" }
            Blend SrcAlpha One
            ZWrite Off
            Offset -1, -1

            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                float _Breath;
                float _Pace;
                float _Spot;
                float _Walk;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv         : TEXCOORD0;
                half4 color       : COLOR;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 place      : TEXCOORD0; // Around, out, and its own start.
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.place = float3(input.uv, input.color.r);
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float out01 = saturate(input.place.y);
                // A crisp line close to the building, and a soft glow that fades away from it.
                float glow = (1.0 - out01) * (1.0 - out01) * 0.55 + smoothstep(0.16, 0.0, abs(out01 - 0.16)) * 0.45;
                glow *= smoothstep(0.0, 0.05, out01);
                float breath = 1.0 - _Breath * (0.5 + 0.5 * sin(_Time.y * _Pace + input.place.z * 6.2832));
                float along = frac(input.place.x - _Time.y * _Walk + input.place.z);
                float spot = smoothstep(0.16, 0.0, min(along, 1.0 - along));
                return half4(_BaseColor.rgb, saturate(_BaseColor.a * glow * (breath + spot * _Spot)));
            }
            ENDHLSL
        }
    }
}
