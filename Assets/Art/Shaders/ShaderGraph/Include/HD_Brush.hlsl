/*
 Project-D hand-drawn VFX: Custom Function body for SG_FX_Brush (procedural brush-stroke particle shapes, no textures).
 Author: technical-artist. Spec: design/art/hand-drawn-visual-pass.md section F, recipes in design/art/vfx-recipes.md.
 Target: URP 17 Unlit target, transparent alpha blend, two-sided, ZWrite off, no shadows. PC 1080p, GTX 1060 budget.
 Cost: 1 texture read (camera depth, for the soft fade; result ignored when SoftFade = 0), 4 to 6 value-noise taps per pixel, no loops.
 Requires the URP asset Depth Texture option (already needed by the ink pass).
 Shape selection: Shape is a material constant, so the if-chain below is a uniform branch (every pixel of a draw takes
 the same path, no divergence). It replaces 4 shader variants. Keywords: none added.

 Vertex stream contract (ParticleSystemRenderer Custom Vertex Streams, in this order):
   Position (POSITION), Color (COLOR), UV (TEXCOORD0.xy), Custom1.xy (TEXCOORD0.zw), StableRandom.x (TEXCOORD1.x).
   Mesh render mode may add Normal (NORMAL semantic); it does not shift the TEXCOORD packing.
   UV0.xy   quad UV.
   UV0.z    Custom1.x = erosion 0..1 over lifetime (0 = whole shape, 1 = fully eroded). Added to the _Dissolve property.
   UV0.w    Custom1.y = slash draw-on hide 0..1 (0 = whole stroke shown, 1 = nothing yet). Other shapes ignore it.
   UV1.x    StableRandom.x = per-particle seed for noise offset and star arm count.
   A missing stream reads 0, which means: fully drawn, not eroded, seed 0.

 Tones (section F): core = ColorA (light tone, 1.0), shade band = ColorA * ShadeTone (dark tone, 0.7),
 rim = ColorB (ink tone, 0.25 or a hex ink colour). All multiplied by particle vertex colour; alpha = shape * vertex alpha * ColorA.a.
 Erosion: visible where the per-shape erosion field is above the erosion value; the fresh eroded edge gets an ink band
 (ErodeRim) so strokes break up like drying ink instead of fading.
*/
#ifndef HD_BRUSH_INCLUDED
#define HD_BRUSH_INCLUDED

#include "HD_Common.hlsl"

#if !defined(SHADERGRAPH_PREVIEW)
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
#endif

#define HD_BRUSH_TAU 6.28318530
#define HD_BRUSH_SEED_SCALE 37.0

/* Rotates p by an angle in radians. */
float2 HD_BrushRotate(float2 p, float ang)
{
    float s = sin(ang);
    float c = cos(ang);
    return float2(c * p.x - s * p.y, s * p.x + c * p.y);
}

/* Shape 0: crescent slash. Arc centred on the quad centre, sweep symmetric around +V (forward), tail at -U side (t = 0),
   head at +U side (t = 1). Outer edge = blade path at SlashRadius; thickness grows from a pointed tail to a thick head.
   The tail splits into dry-brush fibres. Outputs signed distance d, rim distance (outer edge only), shade, erosion field. */
void HD_BrushSlash(float2 p, float seed, float edgeNoise, float edgeScale, float dryBrush, float streakCount,
    float sweepDeg, float radius, float thickness, float hide,
    out float d, out float dRim, out float shade, out float field)
{
    float halfSweep = radians(sweepDeg) * 0.5;
    float r = length(p);
    float ang = atan2(p.x, p.y);
    float t = (ang + halfSweep) / max(2.0 * halfSweep, 0.001);
    float tc = saturate(t);

    float headBlunt = lerp(0.6, 1.0, smoothstep(1.0, 0.85, tc));
    float w = thickness * pow(tc, 0.55) * headBlunt;

    float2 strokeCoord = float2(tc * edgeScale * 2.0, r * edgeScale) + seed * HD_BRUSH_SEED_SCALE;
    float wobble = (HD_BrushNoise(strokeCoord) - 0.5) * edgeNoise;

    float outerD = r - radius + wobble * 0.5;
    float innerD = (radius - w) - r + wobble;
    float endD = max(-t, t - 1.0) * 2.0 * halfSweep * radius;
    float drawn = 1.0 - saturate(hide);
    float drawD = (t - drawn) * 2.0 * halfSweep * radius;

    float s = saturate((radius - r) / max(w, 0.001));
    float fibreN = HD_ValueNoise(float2(s * streakCount, tc * 1.5 + seed * HD_BRUSH_SEED_SCALE));
    float fibreCut = dryBrush * pow(1.0 - tc, 1.5);
    float fibreD = (fibreCut - fibreN) * 0.25;

    d = max(max(max(outerD, innerD), max(endD, drawD)), fibreD);
    dRim = outerD;
    shade = step(0.6, s);
    field = saturate(tc * 0.7 + HD_ValueNoise(strokeCoord * 1.7 + 5.3) * 0.3);
}

/* Shape 1: irregular ink star, 5 + floor(seed * (ArmsRandom + 1)) arms with random lengths, biased toward +U by StarBias.
   Each arm is split into a lit and a shaded half for a faceted 2-tone read. */
void HD_BrushStar(float2 p, float seed, float edgeNoise, float edgeScale, float inner, float jitter, float bias,
    out float d, out float dRim, out float shade, out float field)
{
    float arms = 5.0 + floor(seed * 2.999);
    float r = length(p);
    float ang = atan2(p.y, p.x);
    float armCoord = ang / HD_BRUSH_TAU * arms + 0.5;
    float k = floor(armCoord);
    k = k - arms * floor(k / arms);
    float f = frac(armCoord);
    float armAng = (k / arms) * HD_BRUSH_TAU;

    float armLen = 0.95 - jitter * HD_Hash21(float2(k, seed * HD_BRUSH_SEED_SCALE));
    armLen *= lerp(1.0 - bias * 0.5, 1.0, saturate(cos(armAng) * 0.5 + 0.5));
    float tri = 1.0 - abs(f * 2.0 - 1.0);
    float starR = inner + (armLen - inner) * pow(tri, 2.2);

    float2 dir = p / max(r, 0.0001);
    float wobble = (HD_BrushNoise(dir * edgeScale + seed * HD_BRUSH_SEED_SCALE) - 0.5) * edgeNoise;

    d = r - starR + wobble;
    dRim = d;
    shade = step(f, 0.5) * step(inner * 1.15, r);
    field = saturate((1.0 - r) * 0.6 + HD_ValueNoise(p * edgeScale * 0.8 + seed * HD_BRUSH_SEED_SCALE + 3.1) * 0.4);
}

/* Shape 2: soft dust puff. Lumpy circle (low-frequency lobes) with a ragged rim (high-frequency noise),
   lower part shaded, erodes into blotches from the rim inward. */
void HD_BrushDust(float2 p, float seed, float edgeNoise, float edgeScale, float ragged,
    out float d, out float dRim, out float shade, out float field)
{
    float r = length(p);
    float2 dir = p / max(r, 0.0001);
    float2 sOff = seed * HD_BRUSH_SEED_SCALE;
    float lobes = HD_ValueNoise(dir * 1.6 + sOff) - 0.5;
    float rag = HD_ValueNoise(dir * edgeScale + sOff + 9.7) - 0.5;

    d = r - (0.78 + lobes * 0.3 + rag * ragged) + (HD_ValueNoise(p * edgeScale + sOff) - 0.5) * edgeNoise;
    dRim = d;
    float shadeLine = -0.15 + (HD_ValueNoise(p.xx * 3.0 + sOff + 1.9) - 0.5) * 0.25;
    shade = step(p.y, shadeLine);
    field = saturate((1.0 - r) * 0.4 + HD_ValueNoise(p * 2.6 + sOff + 4.4) * 0.6);
}

/* Shape 3: leaf / petal / ink flick. Pointed vesica along V (or along U when alongU = 1, for stretched billboards)
   with a slight bend; one half and the midrib shaded. */
void HD_BrushLeaf(float2 p, float seed, float edgeNoise, float edgeScale, float alongU,
    out float d, out float dRim, out float shade, out float field)
{
    const float tipY = 0.92;
    const float halfW = 0.42;
    float cOff = (tipY * tipY - halfW * halfW) / (2.0 * halfW);
    float cRad = cOff + halfW;

    float2 q = lerp(p, p.yx, step(0.5, alongU));
    q.x += 0.12 * (q.y * q.y - tipY * tipY * 0.5);
    float2 a = abs(q);
    float tipSide = step(a.x * tipY, (a.y - tipY) * cOff);
    float dTip = length(a - float2(0.0, tipY));
    float dBody = length(a + float2(cOff, 0.0)) - cRad;

    float wobble = (HD_BrushNoise(float2(q.y * edgeScale, sign(q.x) * 3.3) + seed * HD_BRUSH_SEED_SCALE) - 0.5) * edgeNoise;
    d = lerp(dBody, dTip, tipSide) + wobble;
    dRim = d;
    float rib = step(abs(q.x), 0.035) * step(abs(q.y), tipY * 0.8);
    shade = max(step(q.x, 0.0), rib);
    field = saturate((1.0 - length(p)) * 0.5 + HD_ValueNoise(p * 3.0 + seed * HD_BRUSH_SEED_SCALE + 6.1) * 0.5);
}

/* Main entry. Returns linear colour (HDR allowed through ColorA) and alpha. */
void HD_Brush_float(float4 UV0, float4 UV1, float4 VertexColor, float3 PositionWS, float4 ScreenPos,
    float Shape, float4 ColorA, float4 ColorB, float ShadeTone, float RimWidthPx, float EdgeNoise, float EdgeNoiseScale,
    float Dissolve, float ErodeRim, float DryBrush, float StreakCount, float SlashSweep, float SlashRadius,
    float SlashThickness, float StarInner, float StarJitter, float StarBias, float DustRagged, float LeafAlongU, float SoftFade,
    out float3 Color, out float Alpha)
{
    float2 p = UV0.xy * 2.0 - 1.0;
    float seed = UV1.x;
    float erosion = saturate(Dissolve + UV0.z);

    float d = 1.0;
    float dRim = 1.0;
    float shade = 0.0;
    float field = 1.0;

    [branch] if (Shape < 0.5)
    {
        HD_BrushSlash(p, seed, EdgeNoise, EdgeNoiseScale, DryBrush, StreakCount, SlashSweep, SlashRadius, SlashThickness,
            UV0.w, d, dRim, shade, field);
    }
    else if (Shape < 1.5)
    {
        HD_BrushStar(p, seed, EdgeNoise, EdgeNoiseScale, StarInner, StarJitter, StarBias, d, dRim, shade, field);
    }
    else if (Shape < 2.5)
    {
        HD_BrushDust(p, seed, EdgeNoise, EdgeNoiseScale, DustRagged, d, dRim, shade, field);
    }
    else
    {
        HD_BrushLeaf(p, seed, EdgeNoise, EdgeNoiseScale, LeafAlongU, d, dRim, shade, field);
    }

    /* Pixel footprint in shape units (p spans -1..1 across the quad), used for AA and a pixel-constant ink rim. */
    float2 fw = fwidth(p);
    float px = max(0.5 * (fw.x + fw.y), 0.00001);
    float rimW = min(RimWidthPx * px, 0.35);

    float shapeMask = saturate(0.5 - d / px);
    float coreMask = saturate(0.5 - (dRim + rimW) / px);

    /* Erosion: field in 0..1, offset so erosion 0 keeps everything and erosion 1 removes everything. */
    float fieldN = 0.04 + field * 0.96;
    float erodeMask = saturate((fieldN - erosion) / 0.03);
    float erodeBand = step(fieldN - erosion, ErodeRim) * step(0.001, erosion);

    float rimMask = max(1.0 - coreMask, erodeBand);
    float3 core = ColorA.rgb * lerp(1.0, ShadeTone, shade);
    float3 tone = lerp(core, ColorB.rgb, rimMask);

    float soft = 1.0;
#if !defined(SHADERGRAPH_PREVIEW)
    /* Soft-particle depth fade, branchless so the depth sample keeps its derivatives. Ortho depth is linear in raw
       depth (near..far), perspective uses LinearEyeDepth; unity_OrthoParams.w picks. SoftFade 0 disables it. */
    float rawDepth = SampleSceneDepth(ScreenPos.xy);
    float fragEye = -TransformWorldToView(PositionWS).z;
    float persEye = LinearEyeDepth(rawDepth, _ZBufferParams);
    #if UNITY_REVERSED_Z
    float orthoRaw = 1.0 - rawDepth;
    #else
    float orthoRaw = rawDepth;
    #endif
    float orthoEye = lerp(_ProjectionParams.y, _ProjectionParams.z, orthoRaw);
    float sceneEye = lerp(persEye, orthoEye, unity_OrthoParams.w);
    float softOn = step(0.0001, SoftFade);
    soft = lerp(1.0, saturate((sceneEye - fragEye) / max(SoftFade, 0.0001)), softOn);
#endif

    Color = tone * VertexColor.rgb;
    Alpha = shapeMask * erodeMask * soft * VertexColor.a * ColorA.a;
}

#endif
