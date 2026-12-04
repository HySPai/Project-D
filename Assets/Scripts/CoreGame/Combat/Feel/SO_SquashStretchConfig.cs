using System;
using DG.Tweening;
using UnityEngine;

/// <summary>Main axis a squash pulse stretches; the two other axes shrink or grow to keep the volume at 1.</summary>
public enum SquashAxis
{
    Y,
    Z
}

/// <summary>One squash and stretch pulse: tween to the peak stretch over inDuration, then back to 1 over outDuration (0 = hold at peak).</summary>
[Serializable]
public struct SquashPulse
{
    public SquashAxis axis;
    [Range(0.5f, 1.5f)] public float stretch;
    [Range(0f, 0.3f)] public float inDuration;
    [Range(0f, 0.5f)] public float outDuration;
    public Ease inEase;
    public Ease outEase;

    public SquashPulse(SquashAxis axis, float stretch, float inDuration, float outDuration, Ease inEase, Ease outEase)
    {
        this.axis = axis;
        this.stretch = stretch;
        this.inDuration = inDuration;
        this.outDuration = outDuration;
        this.inEase = inEase;
        this.outEase = outEase;
    }
}

/// <summary>
/// Player squash and stretch pulses. Implements design/quick-specs/game-feel-pass.md section 1 and 7.
/// </summary>
[CreateAssetMenu(fileName = "SO_SquashStretchConfig", menuName = "Game/Combat/Feel/Squash Stretch Config")]
public class SO_SquashStretchConfig : ScriptableObject
{
    [Header("Safety Limits")]
    [Range(0.5f, 1f)] public float minStretch = 0.75f;
    [Range(1f, 1.5f)] public float maxStretch = 1.25f;
    [Range(0f, 3f)] public float outBackOvershoot = 1.5f;

    [Header("Attack")]
    public SquashPulse attackAnticipationLight = new SquashPulse(SquashAxis.Y, 0.92f, 0.06f, 0f, Ease.OutQuad, Ease.OutBack);
    public SquashPulse attackAnticipationHeavy = new SquashPulse(SquashAxis.Y, 0.88f, 0.08f, 0f, Ease.OutQuad, Ease.OutBack);
    public SquashPulse swingLight = new SquashPulse(SquashAxis.Y, 1.08f, 0.04f, 0.12f, Ease.OutQuad, Ease.OutBack);
    public SquashPulse swingHeavy = new SquashPulse(SquashAxis.Y, 1.12f, 0.04f, 0.15f, Ease.OutQuad, Ease.OutBack);

    [Header("Roll / Backstep")]
    public SquashPulse rollStart = new SquashPulse(SquashAxis.Y, 0.85f, 0.05f, 0.18f, Ease.OutQuad, Ease.OutQuad);
    public SquashPulse rollEnd = new SquashPulse(SquashAxis.Y, 1.06f, 0.05f, 0.12f, Ease.OutQuad, Ease.OutBack);

    [Header("Landing (stretch = 1 - landSquashMax * t)")]
    [Range(0f, 0.5f)] public float landSquashMax = 0.25f;
    [Range(0f, 30f)] public float landMinSpeed = 6f;
    [Range(0f, 40f)] public float landMaxSpeed = 14f;
    [Range(0f, 1f)] public float landMinAirTime = 0.15f;
    [Range(0f, 0.3f)] public float landInDuration = 0.04f;
    [Range(0f, 0.5f)] public float landOutDuration = 0.2f;
    public Ease landInEase = Ease.OutQuad;
    public Ease landOutEase = Ease.OutBack;

    [Header("Hit Taken")]
    public SquashPulse hitTaken = new SquashPulse(SquashAxis.Y, 0.88f, 0.04f, 0.18f, Ease.OutQuad, Ease.OutBack);

    [Header("Interrupted Anticipation")]
    [Range(0f, 0.3f)] public float interruptReturnDuration = 0.1f;
    public Ease interruptReturnEase = Ease.OutQuad;
}
