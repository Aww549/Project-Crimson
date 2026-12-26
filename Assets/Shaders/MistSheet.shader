// The mist of the results, as pictures of the user interface. All of them see the same mist, because it only depends on the place
// on the screen. The clock is _MistTime, which goes on while the game stands still.
//   Cover: hides everything. The alpha of the image says how much is left, and it thins out in patches.
//   Ground: what everything lies in, darker toward the upper side.
//   Torn: the edge of a sheet of paper. Nothing inside, the ground outside, and between them a tear and a soft shadow.
//   Wisps: loose patches that drift across the paper, more of them near its edges.
Shader "The Last Mile/Mist Sheet"
{
    Properties
    {
        [PerRendererData] _MainTex("Not used", 2D) = "white" {}
        [Enum(Cover, 0, Ground, 1, Torn, 2, Wisps, 3)] _Kind("Kind", Float) = 0
        _StencilComp("Stencil Comparison", Float) = 8
        _Stencil("Stencil ID", Float) = 0
        _StencilOp("Stencil Operation", Float) = 0
        _StencilWriteMask("Stencil Write Mask", Float) = 255
        _StencilReadMask("Stencil Read Mask", Float) = 255
        _ColorMask("Color Mask", Float) = 15
    }

    SubShader
    {
        Tags { "Queue" = "Transparent" "IgnoreProjector" = "True" "RenderType" = "Transparent" "PreviewType" = "Plane" }

        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }
        Cull Off
        Lighting Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha
        ColorMask [_ColorMask]

        Pass
        {
            CGPROGRAM
            #pragma target 3.0
            #pragma vertex Vert
            #pragma fragment Frag
            #include "UnityCG.cginc"
            #include "Mist.hlsl"

            float _Kind, _MistTime;

            struct Attributes
            {
                float4 vertex : POSITION;
                fixed4 color  : COLOR;
                float2 uv     : TEXCOORD0;
            };

            struct Varyings
            {
                float4 position : SV_POSITION;
                fixed4 color    : COLOR;
                float2 uv       : TEXCOORD0;
                float4 screen   : TEXCOORD1;
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.position = UnityObjectToClipPos(input.vertex);
                output.color = input.color;
                output.uv = input.uv;
                output.screen = ComputeScreenPos(output.position);
                return output;
            }

            // The ground: slow banks of mist, lit from below, so the title above stands out.
            float3 Ground(float3 color, float2 place)
            {
                float noise = Mist(place * float2(1.5, 2.6), 4.0, _MistTime * 0.5);
                float dark = smoothstep(0.6, 0.9, place.y);
                return color * lerp(0.94, 0.25, dark) * (0.8 + 0.4 * noise);
            }

            // How far inside the paper a point is, in shares of the screen's height. Ragged, with a few deeper rips.
            float Inside(float2 uv, float2 size)
            {
                float2 at = uv * size, from = min(uv, 1.0 - uv) * size;
                float ragged = MistNoise(at * 9.0 + 3.1) * 0.014 + MistNoise(at * 34.0) * 0.006 + MistNoise(at * 110.0) * 0.0025;
                float rip = pow(MistNoise(at * 5.3 + 11.7), 7.0) * 0.026;
                return min(from.x, from.y) - 0.015 - ragged - rip;
            }

            fixed4 Frag(Varyings input) : SV_Target
            {
                // In shares of the screen's height, so every shape of screen gets the same mist.
                float2 place = input.screen.xy / input.screen.w;
                place.x *= _ScreenParams.x / _ScreenParams.y;
                float2 size = 1.0 / max(fwidth(input.uv), 1e-6) / _ScreenParams.y;
                fixed4 color = input.color;
                if (_Kind < 0.5)
                {
                    color.a = saturate((color.a * 1.75 - Mist(place * 3.2, 1.0, _MistTime)) * 1.6);
                }
                else if (_Kind < 1.5)
                {
                    color.rgb = Ground(color.rgb, place);
                }
                else if (_Kind < 2.5)
                {
                    float inside = Inside(input.uv, size), pixel = 1.0 / _ScreenParams.y;
                    // The light from above throws the shadow down.
                    float shadow = saturate(1.0 + Inside(input.uv + float2(0.0, 0.006) / size, size) / 0.016);
                    float3 ground = Ground(color.rgb, place) * lerp(1.0, 0.45, shadow * shadow);
                    float tear = saturate(1.0 - (inside - 0.0035) / 0.003);
                    float3 torn = lerp(float3(0.80, 0.70, 0.54), float3(0.95, 0.89, 0.77), MistNoise(input.uv * size * 60.0));
                    // Handled at the edges: a little darker just inside the tear.
                    float worn = saturate(1.0 - inside / 0.03) * 0.28;
                    float outside = saturate(0.5 - inside / pixel);
                    color.rgb = lerp(lerp(float3(0.28, 0.19, 0.11), torn, tear), ground, outside);
                    color.a *= max(outside, max(tear, worn * worn * 2.0));
                }
                else
                {
                    float2 from = min(input.uv, 1.0 - input.uv) * size;
                    float edge = 1.0 - saturate(min(from.x, from.y) / 0.16);
                    float noise = Mist(place * float2(1.7, 2.9), 7.0, _MistTime * 0.8), fine = Mist(place * float2(4.0, 6.5), 2.0, _MistTime * 1.1);
                    float patches = saturate((noise * 0.75 + fine * 0.25 - lerp(0.55, 0.32, edge)) * 3.2);
                    color.a *= patches * lerp(0.6, 0.92, edge) * (1.0 - smoothstep(0.76, 0.87, place.y)); // The title stays clear.
                }
                return color;
            }
            ENDCG
        }
    }
}
