using DG.Tweening;
using UnityEngine;

/// <summary>
/// Volume-preserving squash and stretch of the player's visual (never the CharacterController root) on attack,
/// roll, backstep, landing and hits. One pulse at a time; higher priority pulses win while the active one is easing in.
/// Runs on scaled time so the pose freezes during hit stop. Implements design/quick-specs/game-feel-pass.md section 1.
/// </summary>
public class PlayerSquashStretch : MonoBehaviour
{
    private const int NoPriority = 0;
    private const int AttackPriority = 1;
    private const int RollPriority = 2;
    private const int LandPriority = 3;
    private const int HitPriority = 4;
    private const float RestStretch = 1f;

    [SerializeField] private SO_SquashStretchConfig config;
    [SerializeField] private Transform squashTarget;

    private PlayerState state;
    private PlayerMovement movement;
    private PlayerCombat combat;

    private Quaternion restRotation = Quaternion.identity;
    private Vector3 restScale = Vector3.one;
    private SquashAxis currentAxis = SquashAxis.Y;
    private float currentStretch = RestStretch;

    private Sequence sequence;
    private int activePriority;
    private bool activeInPhaseIn;
    private bool holdingAnticipation;

    /// <summary>Wires the event sources; PlayerController calls it once in Awake.</summary>
    public void Initialize(PlayerState state, PlayerMovement movement, PlayerCombat combat)
    {
        this.state = state;
        this.movement = movement;
        this.combat = combat;

        if (squashTarget != null)
        {
            restRotation = squashTarget.localRotation;
            restScale = squashTarget.localScale;
        }

        state.OnRollingChanged += HandleRollingChanged;
        state.OnLanded += HandleLanded;
        state.OnDamaged += HandleDamaged;
        state.OnDied += ResetPose;
        movement.OnBackstep += HandleBackstep;
        combat.OnAttackStarted += HandleAttackStarted;
        combat.OnSwingStarted += HandleSwingStarted;
    }

    private void OnDestroy()
    {
        sequence?.Kill();
        if (state == null) return;

        state.OnRollingChanged -= HandleRollingChanged;
        state.OnLanded -= HandleLanded;
        state.OnDamaged -= HandleDamaged;
        state.OnDied -= ResetPose;
        movement.OnBackstep -= HandleBackstep;
        combat.OnAttackStarted -= HandleAttackStarted;
        combat.OnSwingStarted -= HandleSwingStarted;
    }

    private void Update()
    {
        if (holdingAnticipation && state != null && !state.IsAttacking)
            ReturnToRest();
    }

    /// <summary>Kills any pulse and snaps the visual back to its rest scale, e.g. on death or world reset.</summary>
    public void ResetPose()
    {
        sequence?.Kill();
        sequence = null;
        ClearActive();
        ApplyStretch(SquashAxis.Y, RestStretch);
    }

    private void HandleAttackStarted(AttackData attack)
    {
        if (config == null || attack == null) return;
        Play(attack.weight == AttackWeight.Heavy ? config.attackAnticipationHeavy : config.attackAnticipationLight,
            AttackPriority);
    }

    private void HandleSwingStarted(AttackData attack)
    {
        if (config == null || attack == null) return;
        Play(attack.weight == AttackWeight.Heavy ? config.swingHeavy : config.swingLight, AttackPriority);
    }

    private void HandleRollingChanged(bool rolling)
    {
        if (config == null || state.IsDead) return;
        Play(rolling ? config.rollStart : config.rollEnd, RollPriority);
    }

    private void HandleBackstep()
    {
        if (config == null) return;
        Play(config.rollStart, RollPriority);
    }

    private void HandleLanded(float fallSpeed, float airTime)
    {
        if (config == null || state.IsDead || airTime < config.landMinAirTime) return;

        float stretch = SquashStretchMath.LandingStretch(
            fallSpeed, config.landMinSpeed, config.landMaxSpeed, config.landSquashMax);
        Play(new SquashPulse(SquashAxis.Y, stretch, config.landInDuration, config.landOutDuration,
            config.landInEase, config.landOutEase), LandPriority);
    }

    private void HandleDamaged(DamageInfo info, DamageResult result)
    {
        if (config == null || state.IsDead) return;
        Play(config.hitTaken, HitPriority);
    }

    private void Play(SquashPulse pulse, int priority)
    {
        if (squashTarget == null) return;
        if (!SquashStretchMath.CanReplace(priority, activePriority, activeInPhaseIn)) return;

        sequence?.Kill();

        SquashAxis axis = pulse.axis;
        float from = axis == currentAxis ? currentStretch : RestStretch;
        float peak = Mathf.Clamp(pulse.stretch, config.minStretch, config.maxStretch);

        activePriority = priority;
        activeInPhaseIn = true;
        holdingAnticipation = pulse.outDuration <= 0f;

        sequence = DOTween.Sequence()
            .Append(DOVirtual.Float(from, peak, pulse.inDuration, value => ApplyStretch(axis, value))
                .SetEase(pulse.inEase))
            .AppendCallback(EndPhaseIn)
            .SetLink(gameObject);

        if (holdingAnticipation) return;

        sequence
            .Append(DOVirtual.Float(peak, RestStretch, pulse.outDuration, value => ApplyStretch(axis, value))
                .SetEase(pulse.outEase, config.outBackOvershoot))
            .OnComplete(ClearActive);
    }

    private void ReturnToRest()
    {
        sequence?.Kill();
        ClearActive();

        SquashAxis axis = currentAxis;
        sequence = DOTween.Sequence()
            .Append(DOVirtual.Float(currentStretch, RestStretch, config.interruptReturnDuration,
                    value => ApplyStretch(axis, value))
                .SetEase(config.interruptReturnEase))
            .SetLink(gameObject);
    }

    private void EndPhaseIn() => activeInPhaseIn = false;

    private void ClearActive()
    {
        activePriority = NoPriority;
        activeInPhaseIn = false;
        holdingAnticipation = false;
    }

    private void ApplyStretch(SquashAxis axis, float stretch)
    {
        currentAxis = axis;
        currentStretch = stretch;
        if (squashTarget == null) return;

        float min = config != null ? config.minStretch : RestStretch;
        float max = config != null ? config.maxStretch : RestStretch;
        Vector3 scale = SquashStretchMath.StretchToScale(axis, stretch, min, max);
        squashTarget.localScale = Vector3.Scale(restScale, SquashStretchMath.ToLocalAxes(scale, restRotation));
    }
}
