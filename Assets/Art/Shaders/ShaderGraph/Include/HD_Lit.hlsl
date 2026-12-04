/*
 Project-D hand-drawn lit: Custom Function bodies for SG_Lit_HandDrawn.
 Target: URP 17 Forward+ Unlit target with "Keep Lighting Variants" on, PC 1080p.
 Lighting = 3-tone painted ramp (cool violet shadow, warm highlight), soft rim, toon spec, Forward+ additional lights, main light cookie (cloud shadows).
*/
#ifndef HD_LIT_INCLUDED
#define HD_LIT_INCLUDED

#include "HD_Common.hlsl"

void HD_Wind_float(float3 PositionOS, float WindStrength, float WindSpeed, float WindScale, out float3 Out)
{
    float mask = saturate(PositionOS.y);
    mask *= mask;
    float3 positionWS = TransformObjectToWorld(PositionOS);
    float phase = _Time.y * WindSpeed + (positionWS.x + positionWS.z) * WindScale;
    float sway = sin(phase) + 0.5 * sin(phase * 2.3 + 1.7);
    Out = PositionOS;
    Out.x += sway * WindStrength * mask;
    Out.z += cos(phase * 0.8) * WindStrength * 0.6 * mask;
}

void HD_Albedo_float(UnityTexture2D BaseMap, float2 UV, float4 BaseColor, float Saturation,
    float PaintScale, float PaintColorVariation, float PaintWorld,
    float3 PositionWS, float3 NormalWS,
    out float3 Albedo, out float Alpha, out float Paint)
{
    float2 uv = BaseMap.GetTransformedUV(UV);
    float4 tex = SAMPLE_TEXTURE2D(BaseMap.tex, BaseMap.samplerstate, uv);
    float3 n = normalize(NormalWS);

    float uvNoise = HD_BrushNoise(uv * PaintScale) - 0.5;
    float worldNoise = HD_WorldBrush(PositionWS, n, PaintScale * 0.35);
    Paint = lerp(uvNoise, worldNoise, PaintWorld);

    float3 albedo = tex.rgb * BaseColor.rgb;
    albedo = HD_AdjustSaturation(albedo, Saturation);
    Albedo = albedo * (1.0 + Paint * 2.0 * PaintColorVariation);
    Alpha = tex.a * BaseColor.a;
}

half3 HD_ToneRamp(half3 albedo, half lit, half3 shadowTint, half3 midTint, half3 highTint,
    half shadowThreshold, half highlightThreshold, half softness, half highlightStrength)
{
    half t1 = smoothstep(shadowThreshold - softness, shadowThreshold + softness, lit);
    half t2 = smoothstep(highlightThreshold - softness, highlightThreshold + softness, lit);
    half3 c = lerp(albedo * shadowTint, albedo * midTint, t1);
    return lerp(c, albedo * highTint, t2 * highlightStrength);
}

void HD_Lighting_float(float3 Albedo, float Paint, float3 PositionWS, float3 NormalWS, float3 ViewWS, float4 ScreenPos,
    float4 ShadowColor, float4 MidColor, float4 HighlightColor,
    float ShadowThreshold, float HighlightThreshold, float Softness, float HighlightStrength,
    float LightInfluence, float AmbientStrength, float ShadowReceive, float AdditionalLightStrength, float PaintStrength,
    float4 RimColor, float RimPower, float RimStrength, float RimSoftness, float RimLightMask,
    float4 SpecColor, float SpecSize, float SpecSoftness, float SpecStrength,
    out float3 Color)
{
    float3 normalWS = normalize(NormalWS);
    float3 viewWS = normalize(ViewWS);

#if defined(SHADERGRAPH_PREVIEW)
    float3 lightDir = normalize(float3(0.4, 0.8, -0.3));
    float3 lightColor = 1.0;
    float shadowAtten = 1.0;
    float3 ambient = 0.35;
#else
    InputData inputData = (InputData)0;
    inputData.positionWS = PositionWS;
    inputData.normalWS = normalWS;
    inputData.viewDirectionWS = viewWS;
    inputData.normalizedScreenSpaceUV = ScreenPos.xy;
    inputData.shadowCoord = TransformWorldToShadowCoord(PositionWS);
    half4 shadowMask = half4(1, 1, 1, 1);
    Light mainLight = GetMainLight(inputData.shadowCoord, PositionWS, shadowMask);
    float3 lightDir = mainLight.direction;
    float3 lightColor = mainLight.color;
    float shadowAtten = mainLight.shadowAttenuation;
    float3 ambient = SampleSH(normalWS);
#endif

    half ndl = dot(normalWS, lightDir);
    half wrapped = ndl * 0.5 + 0.5;
    half shadowTerm = lerp(1.0, shadowAtten, ShadowReceive);
    half lit = (wrapped + Paint * PaintStrength) * shadowTerm;

    half3 lightTint = lerp(half3(1, 1, 1), saturate(lightColor), LightInfluence);
    half3 color = HD_ToneRamp(Albedo, lit, ShadowColor.rgb, MidColor.rgb, HighlightColor.rgb,
        ShadowThreshold, HighlightThreshold, Softness, HighlightStrength) * lightTint;
    color += Albedo * ambient * AmbientStrength;

#if !defined(SHADERGRAPH_PREVIEW) && defined(_ADDITIONAL_LIGHTS)
    half3 extra = 0;
    uint pixelLightCount = GetAdditionalLightsCount();
    #if USE_CLUSTER_LIGHT_LOOP
    [loop] for (uint dirIndex = 0; dirIndex < min(URP_FP_DIRECTIONAL_LIGHTS_COUNT, MAX_VISIBLE_LIGHTS); dirIndex++)
    {
        Light dl = GetAdditionalLight(dirIndex, PositionWS, shadowMask);
        half dndl = saturate(dot(normalWS, dl.direction) * 0.5 + 0.5);
        extra += Albedo * dl.color * dl.distanceAttenuation * dl.shadowAttenuation * smoothstep(0.3, 0.85, dndl);
    }
    #endif
    LIGHT_LOOP_BEGIN(pixelLightCount)
        Light al = GetAdditionalLight(lightIndex, PositionWS, shadowMask);
        half andl = saturate(dot(normalWS, al.direction) * 0.5 + 0.5);
        extra += Albedo * al.color * al.distanceAttenuation * al.shadowAttenuation * smoothstep(0.3, 0.85, andl);
    LIGHT_LOOP_END
    color += extra * AdditionalLightStrength;
#endif

    half fres = pow(1.0 - saturate(dot(normalWS, viewWS)), RimPower);
    half rim = smoothstep(0.5 - RimSoftness, 0.5 + RimSoftness, fres);
    half litSide = lerp(1.0, saturate(wrapped * shadowTerm), RimLightMask);
    color += RimColor.rgb * rim * RimStrength * litSide * lightTint;

    float3 halfDir = normalize(lightDir + viewWS);
    half nh = saturate(dot(normalWS, halfDir));
    half spec = smoothstep(1.0 - SpecSize - SpecSoftness, 1.0 - SpecSize + SpecSoftness, nh);
    color += SpecColor.rgb * spec * SpecStrength * shadowTerm * lightTint;

    Color = color;
}

/*
 Reveal cut (weapon draw). Signed distance from the sweeping front: positive = visible,
 values below RevealEdgeWidth glow. Clips inside the function so every pass that evaluates
 Alpha (forward, shadow, depth, depth-normals) cuts the same shape.
*/
void HD_Reveal_float(float3 PositionOS, float Alpha, float RevealProgress, float4 RevealAxis, float4 RevealRange,
    float RevealEdgeWidth, float4 RevealEdgeColor, float RevealNoiseScale, float RevealNoiseStrength,
    out float AlphaOut, out float3 Glow)
{
    AlphaOut = Alpha;
    Glow = 0;
#if defined(_REVEAL_ON)
    float span = max(RevealRange.y - RevealRange.x, 1e-4);
    float along = (dot(PositionOS, RevealAxis.xyz) - RevealRange.x) / span;
    float jitter = (HD_ValueNoise(PositionOS.xy * RevealNoiseScale) * 0.5
                  + HD_ValueNoise(PositionOS.yz * RevealNoiseScale + 7.1) * 0.5 - 0.5) * RevealNoiseStrength;
    float halfJitter = 0.5 * RevealNoiseStrength;
    float front = lerp(-halfJitter - 1e-3, 1.0 + halfJitter + RevealEdgeWidth, RevealProgress);
    float d = front - (along + jitter);
    clip(d);
    Glow = RevealEdgeColor.rgb * (1.0 - saturate(d / RevealEdgeWidth));
#endif
}

void HD_LitEmission_float(UnityTexture2D EmissionMap, float2 UV, float4 EmissionColor, out float4 Out)
{
    float2 uv = EmissionMap.GetTransformedUV(UV);
    Out = SAMPLE_TEXTURE2D(EmissionMap.tex, EmissionMap.samplerstate, uv) * EmissionColor;
}

void HD_Compose_float(float3 Lit, float4 Emission, float3 Glow, float4 HitFlashColor, float HitFlash, out float3 Out)
{
    float3 c = Lit + Emission.rgb + Glow;
    Out = lerp(c, HitFlashColor.rgb, saturate(HitFlash));
}

#endif
