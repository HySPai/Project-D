/*
 Project-D hand-drawn post effect: brown ink outline and paper / watercolour finish.
 Used by SG_Post_PaperInk (Shader Graph Fullscreen, Full Screen Pass Renderer Feature).
 Spec: design/art/hand-drawn-visual-pass.md sections A (ink), B (paper), H (acceptance).
 Target: URP 17.4 Forward+, fixed isometric orthographic camera, PC 1080p, GTX 1060.

 HD_Ink
   Silhouettes: linear eye depth jump on the nearer surface only, planar slope removed, slope-biased threshold.
   Creases: tangent break between neighbouring surface points (CreaseSource 0, reconstructed from depth, no prepass)
            or normal dot between neighbours (CreaseSource 1, needs the DepthNormals prepass).
   Boil: sample offset and width noise anchored to the reconstructed world position, re-seeded at BoilFps
         from scaled game time (freezes on pause and hitstop). Dry-brush gaps use the same anchor.
   Cost: 9 depth loads (centre + 4 silhouette + 4 crease) with CreaseSource 0,
         or 5 depth + 5 normal loads with CreaseSource 1. About 3 value-noise evaluations.
         Whole function skipped by a material-uniform branch when InkOpacity = 0.

 HD_Paper
   Procedural cold-press grain (two periodic value-noise octaves, world-anchored through the ortho view plane),
   paper tint applied in sRGB space, watercolour edge darkening from a 4-tap luminance gradient of the scene colour.
   Cost: 4 colour loads from _BlitTexture, about 8 hashes. Skipped by a material-uniform branch when PaperStrength = 0.

 Both: pixels with max(r,g,b) > 1.0 (HDR telegraph, embers, fire) receive no ink, grain, tint or edge darkening.
 All texture reads are LOADs (no gradients) so they are legal inside the uniform branches.
 No keywords, no extra variants.
*/
#ifndef HD_PAPERINK_INCLUDED
#define HD_PAPERINK_INCLUDED

#include "HD_Common.hlsl"

#if !defined(SHADERGRAPH_PREVIEW)
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareNormalsTexture.hlsl"
/*
 The graph has no URP Sample Buffer node: custom-function includes are emitted before that node's own
 _BlitTexture declaration, so the blit source is declared here and read through HD_SceneColor instead.
*/
TEXTURE2D_X(_BlitTexture);
#endif

#define HD_PI_REFERENCE_HEIGHT 1080.0
#define HD_PI_FAR_EPSILON 1e-6
#define HD_PI_SEED_PERIOD 4096.0
#define HD_PI_SEED_SPREAD 97.0
#define HD_PI_EDGE_SOFTNESS 0.25
#define HD_PI_CREASE_SOFTNESS 0.04
#define HD_PI_GAP_CALIBRATION 1.8
#define HD_PI_GAP_FREQUENCY_SCALE 0.7
#define HD_PI_WIDTH_NOISE_SCALE 1.37
#define HD_PI_PAPER_PERIOD 512.0
#define HD_PI_GRAIN_COARSE_SCALE 3.1
#define HD_PI_GRAIN_FINE_WEIGHT 0.65
#define HD_PI_SRGB_GAMMA 2.2

#if !defined(SHADERGRAPH_PREVIEW)

/* Screen UV to a clamped integer pixel in the camera target (render-scale aware). */
int2 HD_PI_Pixel(float2 uv)
{
    int2 size = int2(_ScaledScreenParams.xy);
    return clamp(int2(uv * _ScaledScreenParams.xy), int2(0, 0), size - 1);
}

float HD_PI_IsFar(float rawDepth)
{
#if UNITY_REVERSED_Z
    return step(rawDepth, HD_PI_FAR_EPSILON);
#else
    return step(1.0 - HD_PI_FAR_EPSILON, rawDepth);
#endif
}

/* World position from the depth texture. Works for orthographic and perspective projections. */
float3 HD_PI_WorldPos(float2 uv, out float rawDepth)
{
    rawDepth = LoadSceneDepth(HD_PI_Pixel(uv));
    return ComputeWorldSpacePosition(uv, rawDepth, UNITY_MATRIX_I_VP);
}

/* Linear eye depth in metres via the view matrix (LinearEyeDepth(raw, _ZBufferParams) is perspective-only). */
float HD_PI_EyeDepth(float3 positionWS)
{
    return -dot(UNITY_MATRIX_V[2], float4(positionWS, 1.0));
}

float HD_PI_EyeAt(float2 uv)
{
    float rawDepth;
    return HD_PI_EyeDepth(HD_PI_WorldPos(uv, rawDepth));
}

/*
 Planar slope along one axis: when the centre lies between its neighbours (same sign steps) the smaller step is the
 surface's own slope and is subtracted, so tilted floors give no jump. A local minimum (thin object) keeps slope 0.
*/
float HD_PI_AxisSlope(float eNeg, float eC, float ePos)
{
    float a = eC - eNeg;
    float b = ePos - eC;
    return min(abs(a), abs(b)) * step(0.0, a * b);
}

/* Value noise whose lattice wraps every `period` cells, so large world-anchored coordinates keep hash precision. */
float HD_PI_PeriodicNoise(float2 p, float period)
{
    float2 i = floor(p);
    float2 f = frac(p);
    f = f * f * (3.0 - 2.0 * f);
    float2 i0 = i - period * floor(i / period);
    float2 i1 = (i0 + 1.0) - period * floor((i0 + 1.0) / period);
    float a = HD_Hash21(i0);
    float b = HD_Hash21(float2(i1.x, i0.y));
    float c = HD_Hash21(float2(i0.x, i1.y));
    float d = HD_Hash21(i1);
    return lerp(lerp(a, b, f.x), lerp(c, d, f.x), f.y);
}

float HD_PI_Luma(float3 c)
{
    return dot(c, float3(0.2126, 0.7152, 0.0722));
}

float HD_PI_LumaAt(int2 px)
{
    int2 size = int2(_ScaledScreenParams.xy);
    return HD_PI_Luma(LOAD_TEXTURE2D_X(_BlitTexture, clamp(px, int2(0, 0), size - 1)).rgb);
}

#endif

void HD_SceneColor_float(float2 UV, out float4 Out)
{
#if defined(SHADERGRAPH_PREVIEW)
    Out = float4(UV, 0.0, 1.0);
#else
    Out = LOAD_TEXTURE2D_X(_BlitTexture, HD_PI_Pixel(UV));
#endif
}

void HD_Ink_float(float2 UV, float4 SceneColor, float4 InkColor, float InkOpacity, float InkWidth, float CreaseWidth,
    float DepthThreshold, float SlopeBias, float CreaseAngle, float CreaseSource, float BoilAmplitude, float BoilWidth,
    float BoilFps, float BoilFrequency, float GapAmount, float SceneInkMix, float SceneInkDarken, out float3 Color)
{
    Color = SceneColor.rgb;
#if !defined(SHADERGRAPH_PREVIEW)
    [branch] if (InkOpacity <= 0.0)
        return;

    float2 res = _ScaledScreenParams.xy;
    float2 texel = 1.0 / res;
    float resScale = res.y / HD_PI_REFERENCE_HEIGHT;

    float rawC;
    float3 posC = HD_PI_WorldPos(UV, rawC);
    float eC = HD_PI_EyeDepth(posC);
    float notFar = 1.0 - HD_PI_IsFar(rawC);

    /* Boil: stepped seed from scaled game time; world-anchored domain (xz plus y sheared so walls vary too). */
    float stepSeed = fmod(floor(_Time.y * BoilFps), HD_PI_SEED_PERIOD);
    float2 seedOffset = HD_Hash22(float2(stepSeed, stepSeed * 0.5 + 0.37)) * HD_PI_SEED_SPREAD;
    float2 boilP = (posC.xz + posC.y * float2(0.61, -0.83)) * BoilFrequency;
    float jx = HD_ValueNoise(boilP + seedOffset) - 0.5;
    float jy = HD_ValueNoise(boilP + seedOffset + 41.3) - 0.5;
    float jw = HD_ValueNoise(boilP * HD_PI_WIDTH_NOISE_SCALE + seedOffset + 83.9) - 0.5;
    float2 uvJ = UV + float2(jx, jy) * 2.0 * BoilAmplitude * resScale * texel;

    /* Widths are output pixels at 1080p; resScale also folds in render scale. Minimum 1 internal pixel. */
    float widthPx = max(1.0, InkWidth * resScale * (1.0 + jw * 2.0 * BoilWidth));
    float creasePx = max(1.0, CreaseWidth * resScale);
    float2 dS = widthPx * texel;
    float2 dK = creasePx * texel;

    float eL = HD_PI_EyeAt(uvJ - float2(dS.x, 0.0));
    float eR = HD_PI_EyeAt(uvJ + float2(dS.x, 0.0));
    float eD = HD_PI_EyeAt(uvJ - float2(0.0, dS.y));
    float eU = HD_PI_EyeAt(uvJ + float2(0.0, dS.y));
    float slopeH = HD_PI_AxisSlope(eL, eC, eR);
    float slopeV = HD_PI_AxisSlope(eD, eC, eU);

    float rawT;
    float3 pKL = HD_PI_WorldPos(uvJ - float2(dK.x, 0.0), rawT);
    float3 pKR = HD_PI_WorldPos(uvJ + float2(dK.x, 0.0), rawT);
    float3 pKD = HD_PI_WorldPos(uvJ - float2(0.0, dK.y), rawT);
    float3 pKU = HD_PI_WorldPos(uvJ + float2(0.0, dK.y), rawT);

    /* Centre normal for the slope bias: one-sided differences on the smoother side avoid silhouette jumps. */
    float eKL = HD_PI_EyeDepth(pKL);
    float eKR = HD_PI_EyeDepth(pKR);
    float eKD = HD_PI_EyeDepth(pKD);
    float eKU = HD_PI_EyeDepth(pKU);
    float3 tx = abs(eC - eKL) < abs(eKR - eC) ? posC - pKL : pKR - posC;
    float3 ty = abs(eC - eKD) < abs(eKU - eC) ? posC - pKD : pKU - posC;
    float3 normalC = SafeNormalize(cross(ty, tx));
    float cosCrease = cos(radians(CreaseAngle));
    float minDot;

    [branch] if (CreaseSource > 0.5)
    {
        normalC = LoadSceneNormals(HD_PI_Pixel(UV));
        minDot = min(min(dot(normalC, LoadSceneNormals(HD_PI_Pixel(uvJ - float2(dK.x, 0.0)))),
                         dot(normalC, LoadSceneNormals(HD_PI_Pixel(uvJ + float2(dK.x, 0.0))))),
                     min(dot(normalC, LoadSceneNormals(HD_PI_Pixel(uvJ - float2(0.0, dK.y)))),
                         dot(normalC, LoadSceneNormals(HD_PI_Pixel(uvJ + float2(0.0, dK.y))))));
    }
    else
    {
        /* On a plane the two tangent segments are parallel (dot 1); a fold bends them by roughly the crease angle. */
        float dotH = dot(SafeNormalize(posC - pKL), SafeNormalize(pKR - posC));
        float dotV = dot(SafeNormalize(posC - pKD), SafeNormalize(pKU - posC));
        minDot = min(dotH, dotV);
    }

    float3 viewFwd = -UNITY_MATRIX_V[2].xyz;
    float nDotV = saturate(abs(dot(normalC, viewFwd)));
    float threshold = DepthThreshold * (1.0 + SlopeBias * (1.0 - nDotV));

    /* Silhouette: a neighbour farther than the centre, so the stroke sits on the nearer surface only. */
    float farJump = max(max(eL, eR) - eC - slopeH, max(eD, eU) - eC - slopeV);
    float silhouette = smoothstep(threshold, threshold * (1.0 + HD_PI_EDGE_SOFTNESS), farJump);

    /* Crease, suppressed on the far side of a silhouette so it never haloes onto the background. */
    float nearJump = max(eC - min(eL, eR) - slopeH, eC - min(eD, eU) - slopeV);
    float crease = 1.0 - smoothstep(cosCrease - HD_PI_CREASE_SOFTNESS, cosCrease + HD_PI_CREASE_SOFTNESS, minDot);
    crease *= 1.0 - step(threshold, nearJump);

    float gapNoise = HD_ValueNoise(boilP * HD_PI_GAP_FREQUENCY_SCALE + seedOffset * 0.5 + 151.7);
    float gapKeep = step(GapAmount * HD_PI_GAP_CALIBRATION, gapNoise);

    float maxC = max(SceneColor.r, max(SceneColor.g, SceneColor.b));
    float hdrKeep = step(maxC, 1.0);

    float inkMask = max(silhouette, crease) * notFar * gapKeep * hdrKeep;
    float3 inkRGB = lerp(InkColor.rgb, SceneColor.rgb * SceneInkDarken, SceneInkMix);
    Color = lerp(SceneColor.rgb, inkRGB, saturate(inkMask * InkOpacity));
#endif
}

void HD_Paper_float(float2 UV, float4 SceneColor, float3 Base, float PaperStrength, float4 PaperTint,
    float PaperTintWeight, float GrainLight, float GrainDark, float GrainSettle, float EdgeDarken, float EdgeWidth,
    float EdgeThreshold, out float3 Color)
{
    Color = Base;
#if !defined(SHADERGRAPH_PREVIEW)
    [branch] if (PaperStrength <= 0.0)
        return;

    float2 res = _ScaledScreenParams.xy;
    float resScale = res.y / HD_PI_REFERENCE_HEIGHT;

    /*
     Grain anchor: project the pixel onto the camera's view plane in world units (ortho, so this is a parallel
     projection), then convert to 1080p output pixels. The grain therefore travels with the world when the camera pans.
     World units per internal pixel = 2 * orthoSize / height = 2 / (P[1][1] * height).
    */
    float3 nearWS = ComputeWorldSpacePosition(UV, UNITY_NEAR_CLIP_VALUE, UNITY_MATRIX_I_VP);
    float worldPerPixel = 2.0 / (abs(UNITY_MATRIX_P[1][1]) * res.y);
    float2 planeP = float2(dot(nearWS, UNITY_MATRIX_V[0].xyz), dot(nearWS, UNITY_MATRIX_V[1].xyz));
    float2 grainP = planeP / (worldPerPixel * resScale);
    float grain = HD_PI_PeriodicNoise(grainP, HD_PI_PAPER_PERIOD) * HD_PI_GRAIN_FINE_WEIGHT
                + HD_PI_PeriodicNoise(grainP / HD_PI_GRAIN_COARSE_SCALE + 19.7, HD_PI_PAPER_PERIOD)
                  * (1.0 - HD_PI_GRAIN_FINE_WEIGHT);

    /* Grain strength by perceptual lightness: lights GrainLight, mids and darks GrainDark, x GrainSettle in 0.3-0.7. */
    float lightness = PositivePow(saturate(HD_PI_Luma(Base)), 1.0 / HD_PI_SRGB_GAMMA);
    float strength = lerp(GrainDark, GrainLight, smoothstep(0.65, 0.8, lightness));
    float settleBand = smoothstep(0.25, 0.3, lightness) * (1.0 - smoothstep(0.7, 0.75, lightness));
    strength *= lerp(1.0, GrainSettle, settleBand);
    float3 c = Base * (1.0 + (grain - 0.5) * 2.0 * strength * PaperStrength);

    /* Spec tint math (c *= lerp(1, tint, w)) is written for sRGB values; the colour property arrives linearised. */
    float3 tintSRGB = PositivePow(saturate(PaperTint.rgb), 1.0 / HD_PI_SRGB_GAMMA);
    c *= lerp(float3(1.0, 1.0, 1.0), tintSRGB, PaperTintWeight * PaperStrength);

    /* Watercolour edge darkening: cross-tap luminance gradient at EdgeWidth output pixels, both sides of the edge. */
    int2 px = HD_PI_Pixel(UV);
    int edgePx = max(1, (int)round(EdgeWidth * resScale));
    float lL = HD_PI_LumaAt(px - int2(edgePx, 0));
    float lR = HD_PI_LumaAt(px + int2(edgePx, 0));
    float lD = HD_PI_LumaAt(px - int2(0, edgePx));
    float lU = HD_PI_LumaAt(px + int2(0, edgePx));
    float gradient = 0.5 * length(float2(lR - lL, lU - lD));
    float pooled = EdgeDarken * smoothstep(EdgeThreshold, EdgeThreshold * 2.0, gradient);
    c *= 1.0 - pooled * PaperStrength;

    float maxC = max(SceneColor.r, max(SceneColor.g, SceneColor.b));
    Color = lerp(Base, c, step(maxC, 1.0));
#endif
}

#endif
