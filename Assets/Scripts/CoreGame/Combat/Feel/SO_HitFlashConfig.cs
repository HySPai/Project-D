using DG.Tweening;
using UnityEngine;

/// <summary>
/// Timing and colour of the white hit flash drawn through _HitFlash / _HitFlashColor.
/// Implements design/quick-specs/game-feel-pass.md section 2.
/// </summary>
[CreateAssetMenu(fileName = "SO_HitFlashConfig", menuName = "Game/Combat/Feel/Hit Flash Config")]
public class SO_HitFlashConfig : ScriptableObject
{
    [ColorUsage(false, true)] public Color flashColor = Color.white;
    [Range(0f, 1f)] public float peak = 1f;
    [Range(0f, 0.05f)] public float holdDuration = 0.0167f;
    [Range(0.01f, 0.15f)] public float fadeDuration = 0.05f;
    public Ease fadeEase = Ease.OutQuad;
    [Range(0.34f, 1f)] public float minRetriggerInterval = 0.34f;
}
