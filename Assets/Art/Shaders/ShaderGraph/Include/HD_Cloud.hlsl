/*
 Project-D hand-drawn cloud layer: Custom Function body for SG_Env_CloudLayer (art spec: design/art/hand-drawn-visual-pass.md section E).
 Author: technical-artist. Purpose: thin drifting painterly cloud sheet on a flat plane between the camera and the ground.
 Target: URP 17 Forward+, Unlit target, transparent alpha blend, no depth write, ZTest Always. PC 1080p, GTX 1060 budget.
 Cost per pixel: 4 _CloudNoise taps (2 for the cloud, 2 for the 0.6 m offset underside lookup) + 7 value-noise ALU taps. No loops, no branches.
 Keywords: none. Variants: Unlit target defaults only.

 Drift and placement reuse the CloudShadows globals, sampled exactly like ToonLit.GetCloudNoise: each plane point is pushed along
 _CloudLightDirection up to _CloudWorldY before the lookup, so a visible cloud sits on the light ray of its own ground shadow.
 Ground shadows fall where noise product s = s1 * s2 is LOW, so the cloud mass is 1 - s / MassRange.

 Globals set by CloudLayer.cs: _CloudLayerPlayerPos (player chest, world), _CloudLayerCombat (0 explore .. 1 combat),
 _CloudLayerNight (0 day .. 1 night), _CloudLayerSuppress (0 visible .. 1 hidden), _CloudLayerOpacity (explore, combat, night max opacity),
 _CloudLayerClear (explore inner, explore outer, combat inner, combat outer clear radius in metres).
 Hard rule: opacity at the player's screen position is always 0 (the hole centre is the camera ray through the chest, see HD_CloudHole).
*/
#ifndef HD_CLOUD_INCLUDED
#define HD_CLOUD_INCLUDED

#include "HD_Common.hlsl"

#define HD_CLOUD_EPS 1e-4
#define HD_CLOUD_MIN_SCALE 0.01
#define HD_CLOUD_MIN_RAY_Y 0.05
#define HD_CLOUD_SECOND_TAP_SCALE 0.8
#define HD_CLOUD_SECOND_TAP_TRAVEL (0.89 * 1.047)
#define HD_CLOUD_STROKE_COUNT 3.0
#define HD_CLOUD_HOLE_MIN_WIDTH 0.01

#ifndef HD_CLOUD_GLOBALS_DECLARED
#define HD_CLOUD_GLOBALS_DECLARED
TEXTURE2D(_CloudNoise);
SAMPLER(sampler_CloudNoise);
float _CloudScale;
float _CloudWorldY;
float _CloudTravel;
float4 _CloudDirection;
float _CloudDivergeAngle;
float4 _CloudLightDirection;
#endif

float4 _CloudLayerPlayerPos;
float _CloudLayerCombat;
float _CloudLayerNight;
float _CloudLayerSuppress;
float4 _CloudLayerOpacity;
float4 _CloudLayerClear;

float2 HD_CloudRotate(float2 dir, float angleDeg)
{
    float rad = radians(angleDeg);
    float c = cos(rad);
    float s = sin(rad);
    return float2(dir.x * c - dir.y * s, dir.x * s + dir.y * c);
}

float2 HD_CloudDriftDir()
{
    float lenSq = dot(_CloudDirection.xy, _CloudDirection.xy);
    return lenSq > HD_CLOUD_EPS ? _CloudDirection.xy * rsqrt(lenSq) : float2(1.0, 0.0);
}

/* Same two-tap lookup as ToonLit.GetCloudNoise, taken at a point already projected to _CloudWorldY. Returns the raw product s. */
float HD_CloudShadowNoise(float2 shadowXZ, float2 drift)
{
    float invScale = 1.0 / max(_CloudScale, HD_CLOUD_MIN_SCALE);
    float2 dirA = HD_CloudRotate(drift, _CloudDivergeAngle);
    float2 dirB = HD_CloudRotate(drift, -_CloudDivergeAngle);
    float tapA = SAMPLE_TEXTURE2D(_CloudNoise, sampler_CloudNoise, shadowXZ * invScale + _CloudTravel * dirA).r;
    float tapB = SAMPLE_TEXTURE2D(_CloudNoise, sampler_CloudNoise,
        shadowXZ * (invScale * HD_CLOUD_SECOND_TAP_SCALE) + _CloudTravel * dirB * HD_CLOUD_SECOND_TAP_TRAVEL).r;
    return tapA * tapB;
}

/* Cloud density at a plane point: large mass from the shadow noise, multiplied by a finer ~DetailScale metre layer drifting faster. */
float HD_CloudDensity(float2 shadowXZ, float2 planeXZ, float2 drift, float travelWorld,
    float MassRange, float DetailScale, float DetailStrength, float DetailDrift)
{
    float mass = saturate(1.0 - HD_CloudShadowNoise(shadowXZ, drift) / max(MassRange, HD_CLOUD_EPS));
    float2 detailUV = (planeXZ - drift * travelWorld * DetailDrift) / max(DetailScale, HD_CLOUD_MIN_SCALE);
    float detail = HD_BrushNoise(detailUV);
    return mass * lerp(1.0 - DetailStrength, 1.0, detail);
}

/* Clear zone. Centre = where the camera ray through the player's chest meets this plane (ortho: camera forward; perspective: eye ray),
   so the hole sits on the player on screen instead of 8 m off. The final factor forces exactly 0 at the centre regardless of tuning. */
float HD_CloudHole(float3 PositionWS, float jitterNoise, float ClearJitter)
{
    float3 chest = _CloudLayerPlayerPos.xyz;
    float3 orthoDir = -UNITY_MATRIX_V[2].xyz;
    float3 perspDir = chest - _WorldSpaceCameraPos.xyz;
    float3 rayDir = lerp(perspDir, orthoDir, unity_OrthoParams.w);
    float rayY = abs(rayDir.y) > HD_CLOUD_MIN_RAY_Y ? rayDir.y : (rayDir.y < 0.0 ? -HD_CLOUD_MIN_RAY_Y : HD_CLOUD_MIN_RAY_Y);
    float2 centre = chest.xz + rayDir.xz * ((PositionWS.y - chest.y) / rayY);
    float dist = length(PositionWS.xz - centre);

    float inner = lerp(_CloudLayerClear.x, _CloudLayerClear.z, _CloudLayerCombat);
    float outer = lerp(_CloudLayerClear.y, _CloudLayerClear.w, _CloudLayerCombat);
    outer = max(outer, inner + HD_CLOUD_HOLE_MIN_WIDTH);
    float jitter = (jitterNoise - 0.5) * 2.0 * ClearJitter;
    float ring = smoothstep(inner + jitter, outer + jitter, dist);
    float centreLock = saturate(dist / max(inner * 0.5, HD_CLOUD_HOLE_MIN_WIDTH));
    return ring * centreLock;
}

void HD_CloudLayer_float(float3 PositionWS,
    float4 LightColor, float4 DarkColor, float4 NightColor,
    float MassRange, float CoverageThreshold, float EdgeBand, float DetailScale, float DetailStrength, float DetailDrift,
    float BrushFrequency, float BrushStretch, float BrushAmplitude,
    float DarkOffset, float DarkThreshold, float DarkBand, float ClearJitter,
    out float3 Color, out float Alpha)
{
    float2 drift = HD_CloudDriftDir();
    float2 across = float2(-drift.y, drift.x);
    float travelWorld = _CloudTravel * max(_CloudScale, HD_CLOUD_MIN_SCALE);

    /* Push the plane point along the light ray up to the shadow height, like ToonLit does for ground points. */
    float3 lightDir = _CloudLightDirection.xyz;
    float lightY = abs(lightDir.y) > HD_CLOUD_MIN_RAY_Y ? lightDir.y : -1.0;
    float2 shadowXZ = PositionWS.xz + lightDir.xz * ((_CloudWorldY - PositionWS.y) / lightY);

    float density = HD_CloudDensity(shadowXZ, PositionWS.xz, drift, travelWorld, MassRange, DetailScale, DetailStrength, DetailDrift);

    /* Dry-brush strokes live in the drifting frame, stretched BrushStretch:1 along the drift, BrushFrequency cycles per metre across it. */
    float2 strokeXZ = PositionWS.xz - drift * travelWorld;
    float2 strokeUV = float2(dot(strokeXZ, drift) / max(BrushStretch, HD_CLOUD_EPS), dot(strokeXZ, across)) * BrushFrequency;
    float strokeA = HD_ValueNoise(strokeUV);
    float strokeB = HD_ValueNoise(strokeUV * 1.7 + float2(13.1, 7.3));
    float strokeC = HD_ValueNoise(strokeUV * 2.3 + float2(31.7, 19.9));

    /* Three stroke bands spread over EdgeBand, each threshold pushed +-BrushAmplitude (fraction of the threshold) by its own stroke noise. */
    float bandStep = EdgeBand / HD_CLOUD_STROKE_COUNT;
    float halfStep = bandStep * 0.5;
    float thrA = CoverageThreshold * (1.0 + (strokeA - 0.5) * 2.0 * BrushAmplitude) - bandStep;
    float thrB = CoverageThreshold * (1.0 + (strokeB - 0.5) * 2.0 * BrushAmplitude);
    float thrC = CoverageThreshold * (1.0 + (strokeC - 0.5) * 2.0 * BrushAmplitude) + bandStep;
    float mask = (smoothstep(thrA - halfStep, thrA + halfStep, density)
                + smoothstep(thrB - halfStep, thrB + halfStep, density)
                + smoothstep(thrC - halfStep, thrC + halfStep, density)) / HD_CLOUD_STROKE_COUNT;

    /* Underside: the dense core looked up DarkOffset metres toward the sun, which shifts the dark tone to the side away from it. */
    float2 sunAway = lightDir.xz;
    float sunAwayLenSq = dot(sunAway, sunAway);
    float2 toSun = sunAwayLenSq > HD_CLOUD_EPS ? -sunAway * rsqrt(sunAwayLenSq) : float2(0.0, 0.0);
    float2 darkShift = toSun * DarkOffset;
    float darkDensity = HD_CloudDensity(shadowXZ + darkShift, PositionWS.xz + darkShift, drift, travelWorld,
        MassRange, DetailScale, DetailStrength, DetailDrift);
    float darkThr = DarkThreshold * (1.0 + (strokeB - 0.5) * 2.0 * BrushAmplitude);
    float darkMask = smoothstep(darkThr - DarkBand * 0.5, darkThr + DarkBand * 0.5, darkDensity);

    float night = saturate(_CloudLayerNight);
    float3 nightDark = NightColor.rgb * DarkColor.rgb / max(LightColor.rgb, HD_CLOUD_EPS);
    float3 litTone = lerp(LightColor.rgb, NightColor.rgb, night);
    float3 darkTone = lerp(DarkColor.rgb, nightDark, night);
    Color = lerp(litTone, darkTone, darkMask);

    float maxOpacity = lerp(_CloudLayerOpacity.x, _CloudLayerOpacity.y, saturate(_CloudLayerCombat));
    maxOpacity = lerp(maxOpacity, min(maxOpacity, _CloudLayerOpacity.z), night);

    float hole = HD_CloudHole(PositionWS, HD_ValueNoise(PositionWS.xz * BrushFrequency + float2(5.3, 2.9)), ClearJitter);
    Alpha = saturate(mask * maxOpacity * hole * (1.0 - saturate(_CloudLayerSuppress)));
}

#endif
