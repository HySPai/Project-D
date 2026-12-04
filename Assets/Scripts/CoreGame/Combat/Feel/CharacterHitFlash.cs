using DG.Tweening;
using UnityEngine;

/// <summary>
/// White hit flash on a character's renderers through a MaterialPropertyBlock (_HitFlash, _HitFlashColor).
/// Runs on unscaled time so it shows during hit stop, and never flashes more than once per minRetriggerInterval.
/// Implements design/quick-specs/game-feel-pass.md section 2.
/// </summary>
public class CharacterHitFlash : MonoBehaviour
{
    private static readonly int HitFlashId = Shader.PropertyToID("_HitFlash");
    private static readonly int HitFlashColorId = Shader.PropertyToID("_HitFlashColor");

    private static float globalIntensity = 1f;

    [SerializeField] private CharacterStateBase state;
    [SerializeField] private Renderer[] renderers;
    [SerializeField] private SO_HitFlashConfig config;

    private MaterialPropertyBlock block;
    private Tween tween;
    private float lastFlashTime = float.NegativeInfinity;
    private float elapsed;
    private bool flashing;

    /// <summary>Accessibility multiplier for every hit flash, 0 (off) to 1 (full); meant to be set by a settings menu.</summary>
    public static float GlobalIntensity
    {
        get => globalIntensity;
        set => globalIntensity = Mathf.Clamp01(value);
    }

    private void OnEnable()
    {
        if (state != null) state.OnDamaged += HandleDamaged;
    }

    private void OnDisable()
    {
        if (state != null) state.OnDamaged -= HandleDamaged;
        Stop();
    }

    private void HandleDamaged(DamageInfo info, DamageResult result)
    {
        if (HitFlashMath.ShouldFlash(info.source, result))
            Flash();
    }

    /// <summary>Plays one flash unless the last one was less than minRetriggerInterval ago (real time).</summary>
    public void Flash()
    {
        if (config == null || renderers == null) return;
        if (globalIntensity <= 0f) return;

        float now = Time.unscaledTime;
        if (!HitFlashMath.CanRetrigger(now, lastFlashTime, config.minRetriggerInterval)) return;
        lastFlashTime = now;

        tween?.Kill();
        flashing = true;
        elapsed = 0f;
        ApplyValue(Sample());

        float total = config.holdDuration + config.fadeDuration;
        tween = DOTween.To(() => elapsed, SetElapsed, total, total)
            .SetEase(Ease.Linear)
            .SetUpdate(true)
            .SetLink(gameObject)
            .OnComplete(Stop);
    }

    /// <summary>Kills any running flash and writes _HitFlash = 0, e.g. before the death dissolve swaps materials.</summary>
    public void Stop()
    {
        tween?.Kill();
        tween = null;
        if (!flashing) return;

        flashing = false;
        ApplyValue(0f);
    }

    private void SetElapsed(float value)
    {
        elapsed = value;
        ApplyValue(Sample());
    }

    private float Sample() => HitFlashMath.Evaluate(
        elapsed, config.peak, globalIntensity, config.holdDuration, config.fadeDuration, config.fadeEase);

    private void ApplyValue(float value)
    {
        block ??= new MaterialPropertyBlock();
        Color color = config != null ? config.flashColor : Color.white;

        for (int i = 0; i < renderers.Length; i++)
        {
            Renderer target = renderers[i];
            if (target == null) continue;

            target.GetPropertyBlock(block);
            block.SetFloat(HitFlashId, value);
            block.SetColor(HitFlashColorId, color);
            target.SetPropertyBlock(block);
        }
    }
}
