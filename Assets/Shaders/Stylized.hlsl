#ifndef LAST_MILE_STYLIZED_INCLUDED
#define LAST_MILE_STYLIZED_INCLUDED

#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

// The same block in every pass, or the SRP Batcher refuses the shader.
CBUFFER_START(UnityPerMaterial)
    half4 _BaseColor;
    half4 _FlashColor;
    half4 _GlowColor;
    half _FlashAmount;
    half _Gradient;
    half _Rim;
    half _Walk;
    half _StepLength;
    half _Swing;
    half _Bob;
    half _Sway;
CBUFFER_END

// Set once per frame by PlayerVisuals. X is how far the squad is into its stride: 0 braced, 1 running.
float _RoadScrollDist;
float4 _SquadPose;
// Set once per run by BiomeApplier.
half4 _RimColor;

#define WALK_SQUAD 1
#define WALK_ZOMBIE 2
#define BRACED_ANGLE 0.32
// As far as every zombie's lunge reaches; ModelArt checks that. From there on its feet also cover part of the gap it closes.
#define LUNGE_DISTANCE 9.0
#define LUNGE_STRIDE 0.35

struct StylizedAttributes
{
    float4 positionOS : POSITION;
    float3 normalOS   : NORMAL;
    half4 color       : COLOR;      // RGB is the paint, A the ambient occlusion.
    half2 detail      : TEXCOORD1;  // Height from 0 to 1, glow mask.
    float4 limb       : TEXCOORD2;  // Swing, pivot height, pivot depth, length of a step.
};

// Swings the limbs and moves the body, from distance alone: whoever stands still, stands still.
void ApplyWalk(inout StylizedAttributes input)
{
    if (_Walk < 0.5) return;

    float objectZ = UNITY_MATRIX_M._m23;
    bool isSquad = _Walk < WALK_SQUAD + 0.5;
    // Whoever walks farther back is out of step with those in front, or the squad would march.
    // A lunging zombie keeps up with the squad, so it hardly moves over the road itself, and would glide without the gap.
    float ahead = objectZ - _RoadScrollDist;
    float travelled = isSquad ? _RoadScrollDist + ahead * 1.3 : max(0.0, LUNGE_DISTANCE - ahead) * LUNGE_STRIDE - objectZ;
    float stride = isSquad ? _SquadPose.x : 1.0;

    float swing, lift;
    sincos(travelled * PI / max(_StepLength * input.limb.w, 0.01), swing, lift);

    float angle = input.limb.x * lerp(BRACED_ANGLE, swing * _Swing, stride);
    float turnSin, turnCos;
    sincos(angle, turnSin, turnCos);
    float2 arm = input.positionOS.yz - input.limb.yz;
    input.positionOS.yz = input.limb.yz + float2(arm.x * turnCos - arm.y * turnSin, arm.x * turnSin + arm.y * turnCos);
    input.normalOS.yz = float2(input.normalOS.y * turnCos - input.normalOS.z * turnSin, input.normalOS.y * turnSin + input.normalOS.z * turnCos);

    input.positionOS.y += abs(lift) * _Bob * stride;
    input.positionOS.x += swing * _Sway * input.detail.x * stride;
}

#endif
