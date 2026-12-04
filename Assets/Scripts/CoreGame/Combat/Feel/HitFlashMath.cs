using DG.Tweening;
using UnityEngine;

/// <summary>Pure rules of the hit flash: when a hit may flash, and the flash value over time.</summary>
public static class HitFlashMath
{
    /// <summary>True when a hit should flash: not burn damage, not blocked or parried, and it dealt damage.</summary>
    public static bool ShouldFlash(DamageSource source, DamageResult result)
    {
        if (source == DamageSource.Status) return false;
        if (result.blocked || result.parried) return false;
        return result.appliedPoints > 0f;
    }

    /// <summary>True once minInterval seconds have passed since the last flash, capping flashes per second.</summary>
    public static bool CanRetrigger(float now, float lastFlashTime, float minInterval) =>
        now - lastFlashTime >= minInterval;

    /// <summary>Flash value elapsed seconds after the hit: peak*intensity during hold, then eased down to 0 over fade.</summary>
    public static float Evaluate(float elapsed, float peak, float intensity, float hold, float fade, Ease fadeEase)
    {
        float top = Mathf.Clamp01(peak) * Mathf.Clamp01(intensity);
        if (elapsed < hold) return top;
        if (fade <= 0f) return 0f;

        float t = Mathf.Clamp01((elapsed - hold) / fade);
        return DOVirtual.EasedValue(top, 0f, t, fadeEase);
    }
}
