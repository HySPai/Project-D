/*
 Project-D hand-drawn look: ground cloud shadows shared by HD_Lit and HD_Water.
 Target: URP 17 Forward+, PC 1080p (GTX 1060 budget). Cost: 1 texture sample, ALU only, fragment stage only (uses fwidth).
 Source: _CloudShadowTex is the CustomRenderTexture painted by SG_Env_CloudNoise and pushed as a global by CloudShadows.cs.
   R = primary density, G = brush breakup, B = secondary density, A = breathing field that moves the threshold.
 Projection: the surface point is pushed along the sun direction up to the cloud plane (_CloudShadowWindow.w), so shadows
 slant with the sun instead of falling straight down, then mapped into the world window the CRT covers.
 Edge: narrow-band threshold, band = max(_CloudShadowParams.y, fwidth(density)), so edges stay crisp at any texel size.
 Globals:
   _CloudShadowWindow  xy world origin (m), z world size (m), w cloud plane height (m)
   _CloudShadowParams  x coverage threshold, y edge band, z shadow strength, w breakup amplitude
   _CloudShadowParams2 x secondary layer weight, y breathing amplitude, z enabled (0 or 1),
                       w secondary threshold offset (only the peaks of the small, fast layer become extra puffs)
*/
#ifndef HD_CLOUD_SHADOW_INCLUDED
#define HD_CLOUD_SHADOW_INCLUDED

#define HD_CLOUD_MIN_SUN_HEIGHT 0.15
#define HD_CLOUD_WINDOW_FADE 0.08

TEXTURE2D(_CloudShadowTex);
SAMPLER(sampler_CloudShadowTex);
float4 _CloudShadowWindow;
float4 _CloudShadowParams;
float4 _CloudShadowParams2;

/* Returns 0 (open sky) .. strength (fully under a cloud). */
float HD_CloudShadow(float3 positionWS, float3 lightDirWS)
{
#if defined(SHADERGRAPH_PREVIEW)
    return 0.0;
#else
    float sunHeight = max(lightDirWS.y, HD_CLOUD_MIN_SUN_HEIGHT);
    float3 onPlane = positionWS + lightDirWS * ((_CloudShadowWindow.w - positionWS.y) / sunHeight);
    float2 uv = (onPlane.xz - _CloudShadowWindow.xy) / max(_CloudShadowWindow.z, 0.001);

    float4 field = SAMPLE_TEXTURE2D_LOD(_CloudShadowTex, sampler_CloudShadowTex, uv, 0);
    float breakup = (field.g - 0.5) * _CloudShadowParams.w;
    float threshold = _CloudShadowParams.x + (field.a - 0.5) * _CloudShadowParams2.y;

    float primary = field.r + breakup;
    float band = max(_CloudShadowParams.y, fwidth(primary));
    float cover = smoothstep(threshold - band, threshold + band, primary);

    float secondary = field.b + breakup;
    float secondaryBand = max(_CloudShadowParams.y, fwidth(secondary));
    float secondaryThreshold = threshold + _CloudShadowParams2.w;
    cover = max(cover, smoothstep(secondaryThreshold - secondaryBand, secondaryThreshold + secondaryBand, secondary) * _CloudShadowParams2.x);

    /* Fade near the window border so the CRT edge never shows as a hard line. */
    float2 inside = smoothstep(0.0, HD_CLOUD_WINDOW_FADE, uv) * smoothstep(0.0, HD_CLOUD_WINDOW_FADE, 1.0 - uv);

    return cover * inside.x * inside.y * _CloudShadowParams.z * _CloudShadowParams2.z;
#endif
}

#endif
