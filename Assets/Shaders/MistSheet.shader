// The same mist as a picture of the user interface. The alpha of the image says how much of it is left: it thins out in
// patches. With Edge it only lies around the rim.
Shader "The Last Mile/Mist Sheet"
{
    Properties
    {
        [PerRendererData] _MainTex("Not used", 2D) = "white" {}
        _Edge("How far the rim reaches in, as a share of the screen's height. 0 covers everything", Range(0, 0.5)) = 0
        [Toggle] _Fall("Hangs from the upper side, and thins out downward", Float) = 0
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

            float _Edge, _Fall;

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
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.position = UnityObjectToClipPos(input.vertex);
                output.color = input.color;
                output.uv = input.uv;
                return output;
            }

            fixed4 Frag(Varyings input) : SV_Target
            {
                // In shares of the screen's height, so every shape of screen gets the same mist.
                float2 size = 1.0 / max(fwidth(input.uv), 1e-6) / _ScreenParams.y;
                float noise = Mist(input.uv * size * 3.2, 1.0, _Time.y);
                fixed4 color = input.color;
                if (_Edge > 0.0)
                {
                    float2 rim = min(input.uv, 1.0 - input.uv) * size;
                    float near = 1.0 - saturate(min(rim.x, rim.y) / _Edge);
                    color.a *= saturate(near * 1.75 - (1.0 - near) * noise * 1.6);
                }
                else if (_Fall > 0.5) color.a *= smoothstep(0.0, 1.0, saturate(input.uv.y * 2.3 - (1.0 - input.uv.y) * noise * 0.9));
                else color.a = saturate((color.a * 1.75 - noise) * 1.6);
                return color;
            }
            ENDCG
        }
    }
}
