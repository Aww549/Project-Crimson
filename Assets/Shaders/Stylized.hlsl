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
    half _GlowPaint;
    half4 _SkinColor;
    half _Fogged;
CBUFFER_END

// Set once per frame by PlayerVisuals. X is how far the squad is into its stride: 0 braced, 1 running. Y is how far weapons are lowered.
float _RoadScrollDist;
float4 _SquadPose;
// Set once per run by BiomeApplier.
half4 _RimColor;

#define WALK_SQUAD 1
// Alone, in the camp: a person, and a zombie. Everyone has a way and a stride of their own.
#define WALK_ALONE 3
#define PROWL_ALONE 4
#define TOOL_ANGLE 1.15
#define BRACED_ANGLE 0.32
// Arms and weapon have this in place of a swing.
#define HELD 3.5
#define LOWERED_ANGLE 0.8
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
    // Only on enemies.
    float4 joint      : TEXCOORD3;  // Elbow, knee or jaw: bend, pivot height, pivot depth. Then how far the limb is out of step, in radians.
    float4 habit      : TEXCOORD4;  // Angle it lifts in a lunge, angle it turns aside, twitch. Then the body: above 0 it sways, below 0 it rocks.
};

// Bare skin has a glow mask of its own, between the wires at -1 and everything else at 0, and is painted white. So one body
// fits people of every color.
half3 SkinPaint(StylizedAttributes input)
{
    return input.detail.y < -0.1h && input.detail.y > -0.5h ? input.color.rgb * _SkinColor.rgb : input.color.rgb;
}

void TurnAcross(inout float3 position, inout float3 normal, float2 pivot, float angle)
{
    float turnSin, turnCos;
    sincos(angle, turnSin, turnCos);
    float2 arm = position.yz - pivot;
    position.yz = pivot + float2(arm.x * turnCos - arm.y * turnSin, arm.x * turnSin + arm.y * turnCos);
    normal.yz = float2(normal.y * turnCos - normal.z * turnSin, normal.y * turnSin + normal.z * turnCos);
}

void TurnAside(inout float3 position, inout float3 normal, float pivotZ, float angle)
{
    float turnSin, turnCos;
    sincos(angle, turnSin, turnCos);
    float2 arm = float2(position.x, position.z - pivotZ);
    position.xz = float2(arm.x * turnCos + arm.y * turnSin, pivotZ + arm.y * turnCos - arm.x * turnSin);
    normal.xz = float2(normal.x * turnCos + normal.z * turnSin, normal.z * turnCos - normal.x * turnSin);
}

// What CampWalker packs into its renderer: the way in 1/256 of a meter, the stride and the tool from 0 to 1.
float3 Alone()
{
    uint packed = unity_RendererUserValue;
    return float3((packed & 0xFFFF) / 256.0, ((packed >> 16) & 0xFF) / 255.0, (packed >> 24) / 255.0);
}

// Uneven on purpose: every limb has its own rhythm, steps snap forward and drag back, and it never quite stands still.
void ApplyProwl(inout StylizedAttributes input)
{
    float ahead = UNITY_MATRIX_M._m23 - _RoadScrollDist;
    // A lunging enemy keeps up with the squad, so it hardly moves over the road itself, and would glide without the gap.
    float travelled = max(0.0, LUNGE_DISTANCE - ahead) * LUNGE_STRIDE - UNITY_MATRIX_M._m23;
    float lunge = smoothstep(LUNGE_DISTANCE, LUNGE_DISTANCE * 0.45, ahead);
    float own = UNITY_MATRIX_M._m03 * 2.7, stride = 1.0;
    if (_Walk > PROWL_ALONE - 0.5)
    {
        float3 alone = Alone();
        travelled = alone.x;
        stride = alone.y;
        lunge = own = 0.0;
    }
    float body = travelled * PI / max(_StepLength * input.limb.w, 0.01), beat = body + input.joint.w;

    // Short spasms with rests between them.
    float clock = _Time.y + own;
    float spasm = pow(saturate(sin(clock * 1.9) * sin(clock * 3.1 + 1.0)), 3.0) * sin(clock * 31.0) + sin(clock * 2.3 + input.joint.w) * 0.35;
    float twitch = spasm * input.habit.z;

    float swing = sin(beat + 0.45 * sin(beat)) * stride;
    float bend = max(0.0, sin(beat + 1.1)) * (1.0 + lunge * 0.5) * stride;
    float3 position = input.positionOS.xyz, normal = input.normalOS;
    TurnAcross(position, normal, input.joint.yz, input.joint.x * bend + twitch * 0.5);
    TurnAside(position, normal, input.limb.z, input.habit.y * (sin(beat * 0.5) + spasm * 0.8));
    TurnAcross(position, normal, input.limb.yz, input.limb.x * swing * _Swing + input.habit.x * lunge + twitch);

    // Rises slowly and comes down hard.
    float rise = abs(sin(body * 0.5 + 0.25 * sin(body)));
    float weight = input.habit.w;
    if (weight < 0.0) TurnAcross(position, normal, float2(0.0, 0.0), weight * sin(body + 0.6));
    position.y += rise * _Bob * input.limb.w;
    position.x += sin(body) * max(weight, 0.0) * input.detail.x;
    input.positionOS.xyz = position;
    input.normalOS = normal;
}

// Swings the limbs and moves the body, from distance alone: whoever stands still, stands still.
void ApplyWalk(inout StylizedAttributes input)
{
    if (_Walk < 0.5) return;

    if (abs(_Walk - WALK_ALONE) < 0.5)
    {
        // Limbs beyond 2 hold a tool, and tip it instead of swinging.
        float3 alone = Alone();
        float step, rise;
        sincos(alone.x * PI / max(_StepLength * input.limb.w, 0.01), step, rise);
        float3 moved = input.positionOS.xyz;
        TurnAcross(moved, input.normalOS, input.limb.yz, input.limb.x > 2.0 ? (input.limb.x > HELD ? 0.0 : alone.z * TOOL_ANGLE) : input.limb.x * step * _Swing * alone.y);
        moved.y += abs(rise) * _Bob * alone.y;
        input.positionOS.xyz = moved;
        return;
    }
    if (_Walk > WALK_SQUAD + 0.5)
    {
        ApplyProwl(input);
        return;
    }

    // Whoever walks farther back is out of step with those in front, or the squad would march.
    float travelled = _RoadScrollDist + (UNITY_MATRIX_M._m23 - _RoadScrollDist) * 1.3;
    float stride = _SquadPose.x;

    float swing, lift;
    sincos(travelled * PI / max(_StepLength * input.limb.w, 0.01), swing, lift);

    float3 position = input.positionOS.xyz;
    float angle = input.limb.x * lerp(BRACED_ANGLE, swing * _Swing, stride);
    if (abs(input.limb.x) > HELD)
    {
        // Low ready. Everyone has a moment of their own, which only depends on their place in the squad.
        float own = frac(UNITY_MATRIX_M._m03 * 0.61 + (UNITY_MATRIX_M._m23 - _RoadScrollDist) * 0.37 + 8.0) * 0.45;
        float lowered = smoothstep(0.0, 1.0, saturate(_SquadPose.y * 1.45 - own));
        angle = sign(input.limb.x) * lowered * (LOWERED_ANGLE + 0.035 * swing * stride);
    }
    TurnAcross(position, input.normalOS, input.limb.yz, angle);
    input.positionOS.xyz = position;

    input.positionOS.y += abs(lift) * _Bob * stride;
    input.positionOS.x += swing * _Sway * input.detail.x * stride;
}

#endif
