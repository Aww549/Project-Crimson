// Mist that stands across the road: soft layers in the color of the fog. The vertex color says how dense a layer is, and
// uv.y how high above the road it reaches. A layer clears right in front of the camera, so nobody sees it cut through.
Shader "The Last Mile/Mist Bank"
{
    SubShader
    {
        Tags { "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" "Queue" = "Transparent" "IgnoreProjector" = "True" }

        Pass
        {
            Tags { "LightMode" = "UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Mist.hlsl"

            half _MistShown; // Global: 0 to 1, how far it has gathered.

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
                float4 place      : TEXCOORD1; // Across, up, height from 0 to 1, distance from the camera.
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                float3 world = TransformObjectToWorld(input.positionOS.xyz);
                output.positionCS = TransformWorldToHClip(world);
                output.color = input.color;
                output.place = float4(world.xy, input.uv.y, output.positionCS.w);
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float noise = Mist(input.place.xy * float2(0.11, 0.17), input.color.r * 8.0, _Time.y);
                float density = saturate(1.35 * (1.0 - input.place.z) + (noise - 0.55) * 1.1);
                float ground = smoothstep(0.0, 2.6, input.place.y); // Thin at the road, or every layer would draw a line across it.
                float ahead = saturate((input.place.w - 2.0) / 7.0);
                return half4(unity_FogColor.rgb * (0.98 + noise * 0.06), input.color.a * density * density * ground * ahead * _MistShown);
            }
            ENDHLSL
        }
    }
}
