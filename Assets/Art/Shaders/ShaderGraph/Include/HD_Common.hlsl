/*
 Project-D hand-drawn look: shared noise and stroke helpers for the SG_* Shader Graphs.
 Target: URP 17 Forward+, PC 1080p (GTX 1060 budget). ALU only, no texture reads.
*/
#ifndef HD_COMMON_INCLUDED
#define HD_COMMON_INCLUDED

float HD_Hash21(float2 p)
{
    p = frac(p * float2(123.34, 456.21));
    p += dot(p, p + 45.32);
    return frac(p.x * p.y);
}

float2 HD_Hash22(float2 p)
{
    float n = HD_Hash21(p);
    return float2(n, HD_Hash21(p + n + 17.17));
}

float HD_ValueNoise(float2 p)
{
    float2 i = floor(p);
    float2 f = frac(p);
    f = f * f * (3.0 - 2.0 * f);
    float a = HD_Hash21(i);
    float b = HD_Hash21(i + float2(1, 0));
    float c = HD_Hash21(i + float2(0, 1));
    float d = HD_Hash21(i + float2(1, 1));
    return lerp(lerp(a, b, f.x), lerp(c, d, f.x), f.y);
}

float HD_BrushNoise(float2 p)
{
    return HD_ValueNoise(p) * 0.6 + HD_ValueNoise(p * 2.7 + 11.3) * 0.4;
}

float HD_Fbm(float2 p)
{
    float v = HD_ValueNoise(p) * 0.5;
    v += HD_ValueNoise(p * 2.03 + 3.1) * 0.25;
    v += HD_ValueNoise(p * 4.01 + 7.7) * 0.125;
    v += HD_ValueNoise(p * 7.97 + 1.3) * 0.0625;
    return v / 0.9375;
}

float3 HD_TriplanarWeights(float3 normalWS)
{
    float3 w = pow(abs(normalWS), 4.0);
    return w / max(w.x + w.y + w.z, 1e-4);
}

/*
 Triplanar brush noise in world space, centred on 0 (range about -0.5..0.5).
*/
float HD_WorldBrush(float3 positionWS, float3 normalWS, float scale)
{
    float3 w = HD_TriplanarWeights(normalWS);
    return HD_BrushNoise(positionWS.zy * scale) * w.x
         + HD_BrushNoise(positionWS.xz * scale) * w.y
         + HD_BrushNoise(positionWS.xy * scale) * w.z - 0.5;
}

half3 HD_AdjustSaturation(half3 c, half s)
{
    half l = dot(c, half3(0.299, 0.587, 0.114));
    return lerp(l.xxx, c, s);
}

#endif
