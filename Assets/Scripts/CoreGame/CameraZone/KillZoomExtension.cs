using DG.Tweening;
using Unity.Cinemachine;
using UnityEngine;

/// <summary>Pure timing of the kill micro-zoom.</summary>
public static class KillZoomMath
{
    /// <summary>Hold at the zoomed-in size: the rest of the kill hit stop after the zoom-in, never shorter than holdMin.</summary>
    public static float HoldDuration(float hitStopKill, float inDuration, float holdMin) =>
        Mathf.Max(holdMin, hitStopKill - inDuration);
}

/// <summary>
/// Kill micro-zoom: when the player's hit kills something, adds a short negative offset to the lens ortho size on top
/// of whatever CameraOffsetController and CameraZoneExtension set. Unscaled time; one zoom per frame even when a sweep
/// kills several enemies. Implements design/quick-specs/game-feel-pass.md section 4.
/// </summary>
public class KillZoomExtension : CinemachineExtension
{
    private const float MinOrthographicSize = 0.1f;

    [SerializeField] private PlayerController playerController;
    [SerializeField] private CameraFeelProfile profile;

    private CharacterCombatBase combat;
    private Sequence sequence;
    private float sizeOffset;
    private int lastTriggerFrame = -1;

    private void Start()
    {
        combat = playerController != null ? playerController.GetCombat : null;
        if (combat != null)
            combat.OnHitLanded += HandleHitLanded;
    }

    protected override void OnDestroy()
    {
        if (combat != null)
            combat.OnHitLanded -= HandleHitLanded;
        sequence?.Kill();
        base.OnDestroy();
    }

    protected override void PostPipelineStageCallback(
        CinemachineVirtualCameraBase vcam, CinemachineCore.Stage stage, ref CameraState state, float deltaTime)
    {
        if (stage != CinemachineCore.Stage.Body || Mathf.Approximately(sizeOffset, 0f)) return;

        LensSettings lens = state.Lens;
        lens.OrthographicSize = Mathf.Max(MinOrthographicSize, lens.OrthographicSize + sizeOffset);
        state.Lens = lens;
    }

    private void HandleHitLanded(CharacterStateBase target, DamageResult result)
    {
        if (!result.targetDied || profile == null) return;
        if (lastTriggerFrame == Time.frameCount) return;
        lastTriggerFrame = Time.frameCount;

        float hold = KillZoomMath.HoldDuration(CurrentKillHitStop(), profile.KillZoomInDuration, profile.KillZoomHoldMin);

        sequence?.Kill();
        sequence = DOTween.Sequence()
            .Append(DOVirtual.Float(sizeOffset, profile.KillZoomSizeDelta, profile.KillZoomInDuration, SetOffset)
                .SetEase(profile.KillZoomInEase))
            .AppendInterval(hold)
            .Append(DOVirtual.Float(profile.KillZoomSizeDelta, 0f, profile.KillZoomOutDuration, SetOffset)
                .SetEase(profile.KillZoomOutEase))
            .SetUpdate(true)
            .SetLink(gameObject);
    }

    private float CurrentKillHitStop()
    {
        PlayerCombat playerCombat = playerController.GetPlayerCombat;
        WeaponItem weapon = playerCombat != null ? playerCombat.CurrentWeapon : null;
        return weapon != null && weapon.feelProfile != null ? weapon.feelProfile.GetHitStop(HitFeelTier.Kill) : 0f;
    }

    private void SetOffset(float value) => sizeOffset = value;
}
