/*
 Project-D hand-drawn waterfall: Custom Function body for SG_Env_Waterfall (port of StylizedWaterfall.shader).
 Target: URP 17 Forward+ Unlit target (opaque, two-sided), PC 1080p, GTX 1060 budget. No texture reads, 3 value-noise taps.
 Mesh contract: uv.y runs 0 at the base to 1 at the lip. _WaterTime is a global pushed by WaterController.
 Keywords: main light (Keep Lighting Variants) only, used to read the light level for day/night dimming.
*/
#ifndef HD_WATERFALL_INCLUDED
#define HD_WATERFALL_INCLUDED

#include "HD_Common.hlsl"

#ifndef HD_WATER_TIME_DECLARED
#define HD_WATER_TIME_DECLARED
float _WaterTime;
#endif

void HD_Waterfall_float(float3 PositionWS, float2 UV,
    float4 TopColor, float4 BottomColor, float4 FoamColor,
    float StreakScaleX, float StreakScaleY, float FlowSpeed, float StreakThreshold, float StreakSoftness, float StreakStrength,
    float LipHeight, float BaseHeight, float FoamNoiseScale, float NightDim, float DayLightLevel,
    out float3 Color)
{
    float across = PositionWS.x + PositionWS.z;
    float flow = PositionWS.y + _WaterTime * FlowSpeed;

    float3 color = lerp(BottomColor.rgb, TopColor.rgb, UV.y);

    float streakNoise = HD_ValueNoise(float2(across * StreakScaleX, flow * StreakScaleY));
    float streak = smoothstep(StreakThreshold, StreakThreshold + StreakSoftness, streakNoise) * StreakStrength;

    float lipNoise = HD_ValueNoise(float2(across * FoamNoiseScale, flow * 0.5));
    float lip = step(1.0 - LipHeight * (0.35 + lipNoise * 1.3), UV.y);

    float baseNoise = HD_ValueNoise(float2(across * FoamNoiseScale, _WaterTime * 0.9));
    float baseFoam = step(UV.y, BaseHeight * (0.35 + baseNoise * 1.3));

    float foam = saturate(max(max(streak, lip), baseFoam));

#if defined(SHADERGRAPH_PREVIEW)
    float lightLevel = 1.0;
#else
    float lightLevel = saturate(dot(GetMainLight().color, float3(0.3, 0.59, 0.11)) / DayLightLevel);
#endif
    float brightness = lerp(NightDim, 1.0, lightLevel);

    Color = lerp(color, FoamColor.rgb, foam) * brightness;
}

#endif
