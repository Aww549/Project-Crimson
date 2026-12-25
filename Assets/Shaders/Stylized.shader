// The look of every solid model. The mesh carries the paint, the occlusion, the glow and the limbs, so most models share
// one material. Lit surfaces always stay below the bloom threshold; only the glow mask may go over it.
Shader "The Last Mile/Stylized"
{
    Properties
    {
        [MainColor] _BaseColor("Tint", Color) = (1, 1, 1, 1)
        [HDR] _GlowColor("Glow (times the glow mask)", Color) = (0, 0, 0, 1)
        [Toggle] _GlowPaint("Glow in the mesh's own color", Float) = 0
        _SkinColor("Skin, on Specialists", Color) = (1, 1, 1, 1)
        _Fogged("How much the fog covers it", Range(0, 1)) = 1
        _Gradient("Darker toward the ground", Range(0, 1)) = 0

        _Rim("Rim light (0 for the ground)", Range(0, 1)) = 1

        [Header(Flash)]
        _FlashColor("Flash Color", Color) = (1, 1, 1, 1)
        _FlashAmount("Flash Amount", Range(0, 1)) = 0

        [Header(Walk)]
        [Enum(None, 0, Squad, 1, Zombie, 2)] _Walk("Driven By", Float) = 0
        _StepLength("Meters Per Step", Float) = 1
        _Swing("Swing (radians)", Range(0, 1.2)) = 0.5
        _Bob("Bob (meters)", Range(0, 0.3)) = 0.05
        _Sway("Sway (meters)", Range(0, 0.4)) = 0
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry" "IgnoreProjector" = "True" }

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "Stylized.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            // Below the bloom threshold of 1, with room for its soft edge.
            #define LIT_LIMIT 0.9

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                half3 normalWS    : TEXCOORD1;
                half4 color       : TEXCOORD2;
                half3 detail      : TEXCOORD3; // Height, glow, fog.
            };

            Varyings Vert(StylizedAttributes input)
            {
                ApplyWalk(input);
                Varyings output;
                output.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                output.positionCS = TransformWorldToHClip(output.positionWS);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                output.color = half4(SkinPaint(input), input.color.a);
                output.detail = half3(input.detail, ComputeFogFactor(output.positionCS.z));
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                half3 normal = normalize(input.normalWS);
                half3 view = GetWorldSpaceNormalizeViewDir(input.positionWS);
                Light sun = GetMainLight(TransformWorldToShadowCoord(input.positionWS));

                half3 paint = input.color.rgb * _BaseColor.rgb;
                paint *= lerp(1.0h, lerp(0.45h, 1.0h, smoothstep(0.0h, 0.75h, input.detail.x)), _Gradient);
                paint = lerp(paint, _FlashColor.rgb, _FlashAmount);

                // Wraps around the form, so a shaded side still shows its shape.
                half facing = dot(normal, sun.direction), wrap = facing * 0.5h + 0.5h;
                // Surfaces turned away count as shaded, whatever the shadow map says: it streaks there.
                half cast = lerp(sun.shadowAttenuation, 1.0h, GetMainLightShadowFade(input.positionWS));
                half shade = min(cast, smoothstep(0.0h, 0.2h, facing)) * sun.distanceAttenuation;
                half3 light = sun.color * (wrap * wrap * lerp(0.25h, 1.0h, shade));
                half3 ambient = SampleSH(normal) * lerp(0.75h, 1.0h, normal.y * 0.5h + 0.5h);
                half3 color = paint * (light + ambient) * input.color.a;

                half rim = saturate(normal.y) * pow(1.0h - saturate(dot(normal, view)), 4.0h);
                color += _RimColor.rgb * (rim * _Rim * input.color.a);
                color += _FlashColor.rgb * (_FlashAmount * 0.35h);

                half brightest = max(color.r, max(color.g, color.b));
                color *= min(1.0h, LIT_LIMIT / max(brightest, 0.001h));
                color += _GlowColor.rgb * lerp(1.0h, input.color.rgb, _GlowPaint) * max(input.detail.y, 0.0h); // Wires have a mask below 0.

                return half4(lerp(color, MixFog(color, InitializeInputDataFog(float4(input.positionWS, 1.0), input.detail.z)), _Fogged), 1.0h);
            }
            ENDHLSL
        }

        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode" = "ShadowCaster" }
            ColorMask 0

            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Stylized.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"

            float3 _LightDirection;

            float4 Vert(StylizedAttributes input) : SV_POSITION
            {
                // A glow mask below 0 marks wires: too thin for the shadow map, which would turn them into dots.
                if (input.detail.y < -0.5h) return float4(0, 0, 0, 1);
                ApplyWalk(input);
                float3 position = TransformObjectToWorld(input.positionOS.xyz);
                float3 normal = TransformObjectToWorldNormal(input.normalOS);
                return ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(position, normal, _LightDirection)));
            }

            half4 Frag() : SV_Target { return 0; }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ColorMask R

            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Stylized.hlsl"

            float4 Vert(StylizedAttributes input) : SV_POSITION
            {
                ApplyWalk(input);
                return TransformObjectToHClip(input.positionOS.xyz);
            }

            half4 Frag(float4 position : SV_POSITION) : SV_Target { return position.z; }
            ENDHLSL
        }

        // Only for the ambient occlusion on PC.
        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode" = "DepthNormals" }

            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Stylized.hlsl"

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                half3 normalWS    : TEXCOORD0;
            };

            Varyings Vert(StylizedAttributes input)
            {
                ApplyWalk(input);
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                return output;
            }

            half4 Frag(Varyings input) : SV_Target { return half4(NormalizeNormalPerPixel(input.normalWS), 0); }
            ENDHLSL
        }
    }
}
