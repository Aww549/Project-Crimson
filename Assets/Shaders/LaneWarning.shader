// A lane that is about to be hit, or that burns: unlit, see-through, with chevrons that point at the squad and a bright border.
// Drawn in meters, so a stretched box shows the same pattern at any length. On the strip that fills the lane, the border
// closes in from both sides as the strip gets longer.
Shader "The Last Mile/Lane Warning"
{
    Properties
    {
        [MainColor] _BaseColor("Fill", Color) = (0.835, 0.369, 0, 0.3)
        _MarkColor("Chevrons", Color) = (1, 0.5, 0.1, 0.6)
        _EdgeColor("Border", Color) = (1, 0.42, 0.05, 1)
        _Border("Border (meters)", Range(0, 1)) = 0.14
        _Closing("Border once the strip is full (0 stays the same)", Range(0, 3)) = 0
        _FullLength("Length of a full strip", Float) = 32
        _Front("Bright front edge (meters)", Range(0, 2)) = 0
        _Spacing("Meters between chevrons (0 for none)", Float) = 3.2
        _Flow("Chevrons move (meters a second)", Float) = 5
    }

    SubShader
    {
        Tags { "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" "Queue" = "Transparent-10" "IgnoreProjector" = "True" }

        Pass
        {
            Tags { "LightMode" = "UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off

            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                half4 _MarkColor;
                half4 _EdgeColor;
                float _Border;
                float _Closing;
                float _FullLength;
                float _Front;
                float _Spacing;
                float _Flow;
            CBUFFER_END

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 meters     : TEXCOORD0; // From the middle.
                float2 size       : TEXCOORD1; // Half of it.
            };

            Varyings Vert(float4 positionOS : POSITION)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(positionOS.xyz);
                float2 scale = float2(length(UNITY_MATRIX_M._m00_m10_m20), length(UNITY_MATRIX_M._m02_m12_m22));
                output.meters = positionOS.xz * scale;
                output.size = scale * 0.5;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float2 inside = input.size - abs(input.meters); // Meters to the sides, and to both ends.
                float soft = max(fwidth(input.meters.x), fwidth(input.meters.y));
                half4 color = _BaseColor;

                if (_Spacing > 0.0)
                {
                    float along = input.meters.y - abs(input.meters.x) * 0.75 + _Time.y * _Flow;
                    float place = abs(frac(along / _Spacing) - 0.5) * _Spacing;
                    float mark = smoothstep(soft, -soft, place - 0.32) * smoothstep(0.0, soft, inside.x - 0.55);
                    color = lerp(color, _MarkColor, mark);
                }

                float border = _Border + _Closing * saturate(input.size.y * 2.0 / _FullLength);
                float edge = smoothstep(soft, -soft, min(inside.x - border, inside.y - _Border));
                edge = max(edge, smoothstep(soft, -soft, input.meters.y + input.size.y - _Front) * step(0.001, _Front));
                return lerp(color, _EdgeColor, edge);
            }
            ENDHLSL
        }
    }
}