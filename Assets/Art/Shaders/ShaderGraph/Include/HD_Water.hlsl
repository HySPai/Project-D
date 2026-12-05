/*
 Project-D hand-drawn water: Custom Function body for SG_Env_Water (port of StylizedWater.shader).
 Target: URP 17 Forward+ Unlit target (transparent, Keep Lighting Variants on), PC 1080p, GTX 1060 budget.
 Cost: 1 texture sample, 6 value-noise taps outside loops, loop over 16 ripples (brush rings) and 8 bodies. No texture reads in loops.
 Keywords: main light shadow variants only (from Keep Lighting Variants).
 Globals pushed by WaterController: _WaterRipples, _WaterRippleData, _WaterRippleParams, _WaterBodies, _WaterBodyMotion, _WaterTime.
 _WaterSdfTex / _WaterSdfRect / _WaterSdfMax are per-material, set by WaterVolume through a MaterialPropertyBlock.
 Brush ring: slightly irregular circle of tapered strokes with uneven gaps and lumpy thickness; erodes from the tips with age.
 Shore lines: brush strokes too; world-space noise decides where each contour line is present.
*/
#ifndef HD_WATER_INCLUDED
#define HD_WATER_INCLUDED

#include "HD_Common.hlsl"
#include "HD_CloudShadow.hlsl"

#define WATER_MAX_RIPPLES 16
#define WATER_MAX_BODIES 8
#define RIPPLE_STRENGTH_MIN 0.001
#define RIPPLE_FLAG_MIN 0.001
#define RIPPLE_INNER_GATE_MIN 0.35
#define RIPPLE_INNER_GATE_MAX 0.7

float4 _WaterRipples[WATER_MAX_RIPPLES];
float4 _WaterRippleData[WATER_MAX_RIPPLES];
float4 _WaterBodies[WATER_MAX_BODIES];
float4 _WaterBodyMotion[WATER_MAX_BODIES];
float4 _WaterRippleParams;
float _WaterTime;

float HD_WaterBand(float signedDistance, float width, float aa)
{
    return 1.0 - smoothstep(width * 0.5, width * 0.5 + aa, abs(signedDistance));
}

/* Line whose thickness follows the taper, so stroke tips come to a point instead of a square cut. */
float HD_WaterTaperedBand(float signedDistance, float width, float aa, float taper)
{
    return HD_WaterBand(signedDistance, width * sqrt(taper), aa) * smoothstep(0.0, 0.25, taper);
}

/*
 One irregular ring of tapered brush strokes. Noise is sampled on the unit circle (dir), so it has no seam.
 seed: xy noise offset, z erosion side (0..1 turns), w erosion threshold jitter.
*/
float HD_WaterBrushRing(float2 offset, float radius, float width, float k, float4 seed, float erodeStart, float erodeEnd, float aa,
    float strokeFrequency, float lumpFrequency, float lumpAmount, float sideErode, float strokeSoftness, float radiusWobble)
{
    float len = max(length(offset), 0.0001);
    float2 dir = offset / len;
    float strokeNoise = HD_ValueNoise(dir * strokeFrequency + seed.xy);
    float lumpNoise = HD_ValueNoise(dir * lumpFrequency + seed.xy * 1.7 + 11.3);
    float wobbleNoise = HD_ValueNoise(dir * lumpFrequency * 0.5 + seed.xy * 0.5 + 27.0);
    float sideAngle = seed.z * 6.2831853;
    float sideBias = sideErode * saturate(dot(dir, float2(cos(sideAngle), sin(sideAngle))));
    float strokeField = strokeNoise + (lumpNoise - 0.5) * lumpAmount - sideBias;
    float erodeLevel = lerp(erodeStart, erodeEnd, k) + (seed.w - 0.5) * 0.1;
    float strokeAmount = saturate((strokeField - erodeLevel) / strokeSoftness);
    float ringRadius = radius + (wobbleNoise - 0.5) * radiusWobble;
    return HD_WaterTaperedBand(len - ringRadius, width, aa, strokeAmount);
}

void HD_Water_float(UnityTexture2D WaterSdfTex, float3 PositionWS,
    float4 DeepColor, float4 ShallowColor, float4 InnerColor, float4 ShadowTint, float ShallowRange, float InnerStrength,
    float ShallowAlpha, float DeepAlpha,
    float4 SwellColor, float SwellScale, float SwellSpeed, float SwellStrength,
    float4 LineColor, float LineOffset, float LineWidth, float Line2Offset, float Line2Strength, float LinePulseSpeed, float LinePulseAmount,
    float WobbleScale, float WobbleSpeed, float WobbleAmount,
    float4 ContactColor, float ContactGap, float ContactWidth, float ContactBreathSpeed, float ContactBreathAmount, float HeightMatch,
    float EntryWidthScale, float EntryErodeStart, float EntryInnerErodeBoost,
    float ShoreStrokeScale, float ShoreLumpScale, float ShoreStrokeDrift, float ShoreInnerErode, float ShoreOuterErode,
    float ShoreLumpAmount, float ShoreStrokeSoftness,
    float CrescentShift, float CrescentBackWidth, float CrescentFrontFade, float FrontArcGap, float FrontArcSpan, float FrontArcStrength,
    float TrailWidthScale, float TrailFadePower, float TrailStrokeFrequency, float TrailLumpFrequency, float TrailLumpAmount,
    float TrailErodeStart, float TrailErodeEnd, float TrailStrokeSoftness, float TrailSideErode, float TrailRadiusWobble,
    float NightDim, float DayLightLevel,
    float4 WaterSdfRect, float WaterSdfMax,
    out float3 Color, out float Alpha)
{
    float2 p = PositionWS.xz;
    float time = _WaterTime;

    float2 sdfUv = (p - WaterSdfRect.xy) / WaterSdfRect.zw;
    float distanceToSolid = SAMPLE_TEXTURE2D(WaterSdfTex.tex, WaterSdfTex.samplerstate, sdfUv).r * WaterSdfMax;

    float wobble = (HD_ValueNoise(p * WobbleScale + time * WobbleSpeed) - 0.5) * 2.0 * WobbleAmount;
    float wobbled = distanceToSolid + wobble;
    float pulse = sin(time * LinePulseSpeed) * LinePulseAmount;
    float aa = max(fwidth(wobbled), 0.002);

    float depthFade = smoothstep(0.0, ShallowRange, distanceToSolid);
    float3 color = lerp(ShallowColor.rgb, DeepColor.rgb, depthFade);

    float swell = HD_ValueNoise(p * SwellScale + float2(time, -time * 0.6) * SwellSpeed);
    color = lerp(color, SwellColor.rgb, smoothstep(0.45, 0.8, swell) * SwellStrength);

    float inside = 1.0 - smoothstep(-aa, aa, wobbled - (LineOffset + pulse));
    color = lerp(color, InnerColor.rgb, inside * InnerStrength);

    /* Shore strokes: drifting world-space noise sets where each contour line is present. */
    float2 strokeDrift1 = float2(0.8, 0.6) * (time * ShoreStrokeDrift);
    float2 strokeDrift2 = float2(-0.6, 0.8) * (time * ShoreStrokeDrift);
    float2 strokeP1 = p * ShoreStrokeScale + strokeDrift1 + float2(3.7, 8.1);
    float2 strokeP2 = p * ShoreStrokeScale + strokeDrift2 + float2(41.3, 17.9);
    float2 lumpP1 = p * ShoreLumpScale + strokeDrift1 * 0.5 + float2(23.1, 5.3);
    float2 lumpP2 = p * ShoreLumpScale + strokeDrift2 * 0.5 + float2(7.7, 61.9);
    float shoreField1 = HD_ValueNoise(strokeP1) + (HD_ValueNoise(lumpP1) - 0.5) * ShoreLumpAmount;
    float shoreField2 = HD_ValueNoise(strokeP2) + (HD_ValueNoise(lumpP2) - 0.5) * ShoreLumpAmount;
    float shoreAmount1 = saturate((shoreField1 - ShoreInnerErode) / ShoreStrokeSoftness);
    float shoreAmount2 = saturate((shoreField2 - ShoreOuterErode) / ShoreStrokeSoftness);

    float lineMask = HD_WaterTaperedBand(wobbled - (LineOffset + pulse), LineWidth, aa, shoreAmount1);
    lineMask = max(lineMask, HD_WaterTaperedBand(wobbled - (Line2Offset - pulse), LineWidth * 0.6, aa, shoreAmount2) * Line2Strength);

    float contactMask = 0.0;

    float entryLife = max(_WaterRippleParams.x, 0.001);
    float trailLife = lerp(entryLife, max(_WaterRippleParams.z, 0.001), step(0.001, _WaterRippleParams.z));
    float rippleWidth = _WaterRippleParams.y;

    [loop]
    for (int r = 0; r < WATER_MAX_RIPPLES; r++)
    {
        float4 ripple = _WaterRipples[r];
        float4 data = _WaterRippleData[r];
        float strength = data.x;

        /* data.w > 0 marks a trail patch: thin ring, broken outer dashes, shorter life. */
        float isTrail = step(RIPPLE_FLAG_MIN, data.w);
        float life = lerp(entryLife, trailLife, isTrail);
        float age = time - ripple.w;

        [branch]
        if (age < 0.0 || age > life || abs(PositionWS.y - ripple.y) > HeightMatch || strength < RIPPLE_STRENGTH_MIN)
            continue;

        float k = saturate(age / life);

        /* Cubic ease-out: the ring pops open, then settles and fades at its small final radius. */
        float ease = 1.0 - (1.0 - k) * (1.0 - k) * (1.0 - k);
        float radius = lerp(data.y, data.z, ease);
        float2 rippleOffset = p - ripple.xz;
        float width = rippleWidth * (1.0 - 0.55 * k);
        float fade = pow(1.0 - k, lerp(1.0, TrailFadePower, isTrail));

        float4 ringSeed = float4(frac(ripple.w * 1.37 + ripple.x * 3.71) * 37.0, frac(ripple.w * 2.11 + ripple.z * 5.13) * 37.0,
            frac(ripple.w * 3.37 + ripple.x * 1.91), frac(ripple.w * 5.77 + ripple.z * 2.9));
        float4 innerSeed = float4(ringSeed.xy * 1.3 + 53.7, frac(ringSeed.z + 0.43), frac(ringSeed.w + 0.29));

        float ringWidth = width * lerp(EntryWidthScale, TrailWidthScale, isTrail);
        float ringErodeStart = lerp(EntryErodeStart, TrailErodeStart, isTrail);
        float mainRing = HD_WaterBrushRing(rippleOffset, radius, ringWidth, k, ringSeed, ringErodeStart, TrailErodeEnd, aa,
            TrailStrokeFrequency, TrailLumpFrequency, TrailLumpAmount, TrailSideErode, TrailStrokeSoftness, TrailRadiusWobble);

        float innerRing = 0.0;
        [branch]
        if (isTrail < 0.5 && strength > RIPPLE_INNER_GATE_MIN)
        {
            float innerGate = smoothstep(RIPPLE_INNER_GATE_MIN, RIPPLE_INNER_GATE_MAX, strength);
            float innerRadius = lerp(data.y, radius, 0.55);
            innerRing = HD_WaterBrushRing(rippleOffset, innerRadius, ringWidth * 0.7, k, innerSeed,
                EntryErodeStart + EntryInnerErodeBoost, TrailErodeEnd + EntryInnerErodeBoost, aa,
                TrailStrokeFrequency, TrailLumpFrequency, TrailLumpAmount, TrailSideErode, TrailStrokeSoftness, TrailRadiusWobble) * 0.6 * innerGate;
        }

        float rings = max(mainRing, innerRing);
        contactMask = max(contactMask, rings * fade);
    }

    [loop]
    for (int b = 0; b < WATER_MAX_BODIES; b++)
    {
        float4 body = _WaterBodies[b];

        [branch]
        if (body.w < RIPPLE_STRENGTH_MIN || abs(PositionWS.y - body.y) > HeightMatch)
            continue;

        /* motion = (direction x, direction z, speed 0..1). Walking slides the ring behind the body and makes a crescent. */
        float4 motion = _WaterBodyMotion[b];
        float2 heading = motion.xy;
        float moving = saturate(motion.z);
        float2 centre = body.xz - heading * CrescentShift * moving;
        float2 bodyOffset = p - centre;
        float bodyDistance = length(bodyOffset) - body.w;
        float2 bodyDir = bodyOffset / max(length(bodyOffset), 0.0001);
        float frontDot = dot(bodyDir, heading);
        float backDot = saturate(-frontDot);

        float breath = sin(time * ContactBreathSpeed + b * 1.7) * ContactBreathAmount * (1.0 - moving);
        float bodyLump = 1.0 + (HD_ValueNoise(bodyDir * TrailLumpFrequency + b * 5.31) - 0.5) * 2.0 * TrailLumpAmount;
        float crescentWidth = ContactWidth * lerp(1.0, lerp(0.35, CrescentBackWidth, backDot), moving) * bodyLump;
        float frontKeep = lerp(1.0, 1.0 - CrescentFrontFade * smoothstep(-0.2, 0.9, frontDot), moving);
        float ring = HD_WaterBand(bodyDistance - (ContactGap + breath + crescentWidth * 0.5), crescentWidth, aa) * frontKeep;

        float arcTaper = saturate((frontDot - FrontArcSpan) / max(1.0 - FrontArcSpan, 0.001));
        float frontArc = HD_WaterTaperedBand(bodyDistance - (ContactGap + FrontArcGap), ContactWidth * bodyLump, aa, arcTaper) * FrontArcStrength * moving;

        contactMask = max(contactMask, max(ring, frontArc));
    }

    contactMask = saturate(contactMask);

#if defined(SHADERGRAPH_PREVIEW)
    float shadow = 1.0;
    float lightLevel = 1.0;
#else
    Light mainLight = GetMainLight(TransformWorldToShadowCoord(PositionWS));
    float shadow = mainLight.shadowAttenuation * (1.0 - HD_CloudShadow(PositionWS, mainLight.direction));
    float lightLevel = saturate(dot(mainLight.color, float3(0.3, 0.59, 0.11)) / DayLightLevel);
#endif
    float brightness = lerp(NightDim, 1.0, lightLevel);

    color = lerp(color * ShadowTint.rgb * 2.0, color, shadow) * brightness;
    float3 lineColor = LineColor.rgb * lerp(0.55, 1.0, shadow) * brightness;
    color = lerp(color, lineColor, lineMask);
    color = lerp(color, ContactColor.rgb * lerp(0.6, 1.0, shadow) * brightness, contactMask);

    float alpha = lerp(ShallowAlpha, DeepAlpha, depthFade);
    Alpha = max(alpha, max(lineMask, contactMask));
    Color = color;
}

#endif
