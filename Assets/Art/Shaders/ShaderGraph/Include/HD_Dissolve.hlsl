/*
 Project-D enemy death dissolve: Custom Function bodies for SG_FX_EnemyDissolve (port of S_EnemyDissolve.shader).
 Target: URP 17 Forward+ Unlit target (opaque + alpha clip), PC 1080p, GTX 1060 budget. 16 hash taps, no texture reads in the dissolve.
 Lighting reuses HD_Lit.hlsl (HD_Albedo / HD_Lighting / HD_Compose) so a dissolving enemy keeps the painted 3-tone look.
 Clipping happens inside HD_Dissolve_float and the same cut is returned as Alpha, so forward, shadow, depth and depth-normals passes agree.
 Keywords: none of its own.
*/
#ifndef HD_DISSOLVE_INCLUDED
#define HD_DISSOLVE_INCLUDED

#include "HD_Lit.hlsl"

float HD_Hash31(float3 p)
{
    p = frac(p * 0.1031);
    p += dot(p, p.zyx + 31.32);
    return frac((p.x + p.y) * p.z);
}

float HD_ValueNoise3(float3 p)
{
    float3 i = floor(p);
    float3 f = frac(p);
    f = f * f * (3.0 - 2.0 * f);

    float n000 = HD_Hash31(i);
    float n100 = HD_Hash31(i + float3(1, 0, 0));
    float n010 = HD_Hash31(i + float3(0, 1, 0));
    float n110 = HD_Hash31(i + float3(1, 1, 0));
    float n001 = HD_Hash31(i + float3(0, 0, 1));
    float n101 = HD_Hash31(i + float3(1, 0, 1));
    float n011 = HD_Hash31(i + float3(0, 1, 1));
    float n111 = HD_Hash31(i + float3(1, 1, 1));

    float x00 = lerp(n000, n100, f.x);
    float x10 = lerp(n010, n110, f.x);
    float x01 = lerp(n001, n101, f.x);
    float x11 = lerp(n011, n111, f.x);
    return lerp(lerp(x00, x10, f.y), lerp(x01, x11, f.y), f.z);
}

/*
 d = noise - amount*1.02: visible where d >= 0, glow within EdgeWidth of the front.
 Glow is zero while DissolveAmount is ~0 so an intact enemy never shows the edge.
*/
void HD_Dissolve_float(float3 PositionOS, float DissolveAmount, float EdgeWidth, float NoiseScale, float4 EdgeColor,
    out float Alpha, out float3 Glow)
{
    float3 p = PositionOS * NoiseScale;
    float noise = HD_ValueNoise3(p) * 0.65 + HD_ValueNoise3(p * 2.13 + 17.1) * 0.35;
    float d = noise - DissolveAmount * 1.02;
    clip(d);
    Alpha = step(0.0, d);
    float edge = (1.0 - saturate(d / max(EdgeWidth, 0.0001))) * step(0.001, DissolveAmount);
    Glow = EdgeColor.rgb * edge;
}

void HD_Emission_float(UnityTexture2D EmissionMap, float2 UV, float4 EmissionColor, out float4 Out)
{
    float2 uv = EmissionMap.GetTransformedUV(UV);
    Out = float4(SAMPLE_TEXTURE2D(EmissionMap.tex, EmissionMap.samplerstate, uv).rgb * EmissionColor.rgb, 1.0);
}

#endif
