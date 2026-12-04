using System;
using UnityEngine;
using MMF_Player = MoreMountains.Feedbacks.MMF_Player;

/// <summary>Shared character state: stats, action flags, permissions, ground and gravity, and the damage pipeline.</summary>
public abstract class CharacterStateBase : MonoBehaviour, IDamageable
{
    private const float DirectionEpsilon = 0.0001f;

    #region Stats
    [Header("Stats")]
    [SerializeField] protected CharacterStats stats;

    protected float maxHp;
    protected float moveSpeed;
    protected float runSpeed;
    protected float rotateSpeed;

    [SerializeField] protected float currentHp;

    public event Action<float, float> OnHpChanged;
    public event Action OnDied;

    /// <summary>Raised after a hit that played damage feedback (any non-Status hit, or a killing blow); never on reset or healing.</summary>
    public event Action<DamageInfo, DamageResult> OnDamaged;

    /// <summary>Raised on the frame the character touches ground again, with (fall speed of the last airborne frame, seconds airborne).</summary>
    public event Action<float, float> OnLanded;

    public float MaxHp => maxHp;
    public float CurrentHp => currentHp;
    public float MoveSpeed => moveSpeed;
    public float RunSpeed => runSpeed;
    public float RotateSpeed => rotateSpeed;

    /// <summary>Blood spray used when this character is hit; null means no blood.</summary>
    public virtual HitBloodProfile HitBlood => null;
    #endregion

    #region Layers
    [Header("Layers")]
    [SerializeField] protected LayerMask groundLayer;
    [SerializeField] private LayerMask obstacleLayer;

    public LayerMask GroundLayer => groundLayer;
    public LayerMask ObstacleLayer => obstacleLayer;
    #endregion

    #region Animation Config
    [Header("Animation Config")]
    [SerializeField] protected float moveSmoothSpeed = 8f;

    public float MoveSmoothSpeed => moveSmoothSpeed;
    #endregion

    #region Runtime Movement
    [Header("Runtime Movement")]
    [SerializeField] protected float currentMoveSpeed;
    [SerializeField] protected float targetMoveSpeed;

    public float CurrentMoveSpeed => currentMoveSpeed;
    public float TargetMoveSpeed => targetMoveSpeed;
    #endregion

    #region State Flags
    [Header("State Flags")]
    [SerializeField] protected bool isDead;
    [SerializeField] protected bool isAttacking;
    [SerializeField] protected bool isRunning;
    [SerializeField] protected bool isRolling;
    [SerializeField] protected bool isInvulnerable;

    public bool IsDead => isDead;
    public bool IsAttacking => isAttacking;
    public bool IsRunning => isRunning;
    public bool IsRolling => isRolling;
    public bool IsInvulnerable =>
        isInvulnerable || Time.time < invulnerableUntil || Time.unscaledTime < invulnerableUntilUnscaled;

    private float invulnerableUntil;
    private float invulnerableUntilUnscaled;
    #endregion

    #region Permissions
    [Header("Permissions")]
    [SerializeField] private bool applyRootMotion;
    [SerializeField] private bool canMove = true;
    [SerializeField] private bool canRotate = true;

    public bool ApplyRootMotion => applyRootMotion;
    public bool CanMove => canMove;
    public bool CanRotate => canRotate;
    #endregion

    #region Root Motion
    [Header("Root Motion")]
    [SerializeField] protected float rollDistanceMultiplier = 1f;

    public float RollDistanceMultiplier => rollDistanceMultiplier;
    #endregion

    #region Ground & Gravity
    [Header("Ground & Gravity")]
    [SerializeField] protected float gravityForce = -5.55f;
    [SerializeField] protected float groundCheckSphereRadius = 0.3f;
    [SerializeField] protected float groundedYVelocity = -20f;
    [SerializeField] protected float fallStartYVelocity = -5f;
    [SerializeField] protected float maxStepDownHeight = 1f;
    [SerializeField] protected float edgeCheckDistance = 1.5f;

    private readonly CharacterGroundProbe groundProbe = new CharacterGroundProbe();

    public float MaxStepDownHeight => maxStepDownHeight;
    public bool IsGrounded => groundProbe.IsGrounded;
    public Vector3 YVelocity => groundProbe.YVelocity;
    public float InAirTimer => groundProbe.InAirTimer;

    private GroundProbeSettings GroundSettings => new GroundProbeSettings(
        groundLayer, groundCheckSphereRadius, gravityForce, groundedYVelocity,
        fallStartYVelocity, maxStepDownHeight, edgeCheckDistance);
    #endregion

    #region Owner / Animations
    protected CharacterControllerBase owner;
    public CharacterControllerBase Owner => owner;

    protected virtual AnimationAction DeathAnimation => CharacterAnimations.Death;
    #endregion

    #region Init
    public virtual void Initialize(CharacterControllerBase owner)
    {
        this.owner = owner;
    }

    protected virtual void Awake()
    {
        InitializeStats();
        currentHp = maxHp;
        currentMoveSpeed = 0f;
        targetMoveSpeed = 0f;
    }

    protected virtual void InitializeStats()
    {
        if (stats == null)
        {
            Debug.LogError($"{name}: chưa gán CharacterStats", this);
            return;
        }

        maxHp = stats.maxHp;
        moveSpeed = stats.moveSpeed;
        runSpeed = stats.runSpeed;
        rotateSpeed = stats.rotateSpeed;
    }
    #endregion

    #region Ground Check & Gravity
    /// <summary>Updates grounded state and vertical velocity; the controller calls it first thing every frame.</summary>
    public virtual void HandleGroundCheckAndGravity()
    {
        GroundProbeSettings settings = GroundSettings;
        groundProbe.Tick(transform.position, Time.deltaTime, in settings);

        if (groundProbe.JustLanded)
            OnLanded?.Invoke(groundProbe.LastLandingSpeed, groundProbe.LastAirTime);
    }

    /// <summary>Vertical displacement for this frame, to add to CharacterController.Move.</summary>
    public Vector3 GetGravityDelta() => groundProbe.GetGravityDelta(Time.deltaTime);

    /// <summary>Drops each horizontal axis of the delta that would step off a ledge; used by locomotion and root motion.</summary>
    public virtual Vector3 ResolveEdgeGuard(Vector3 horizontalDelta)
    {
        if (!groundProbe.IsGrounded) return horizontalDelta;

        GroundProbeSettings settings = GroundSettings;
        return groundProbe.ResolveEdgeGuard(transform.position, horizontalDelta, in settings);
    }
    #endregion

    #region State Setters
    public virtual void SetRunning(bool value) => isRunning = value;
    public virtual void SetAttacking(bool value) => isAttacking = value;
    public virtual void SetRolling(bool value) => isRolling = value;
    #endregion

    #region Permission Setters
    public void SetApplyRootMotion(bool value) => applyRootMotion = value;
    public void SetCanMove(bool value) => canMove = value;
    public void SetCanRotate(bool value) => canRotate = value;
    #endregion

    #region Runtime Setters
    public virtual void SetCurrentMoveSpeed(float value) => currentMoveSpeed = value;
    public virtual void SetTargetMoveSpeed(float value) => targetMoveSpeed = value;
    #endregion

    #region Config Setters
    public virtual void SetMoveSpeed(float value) => moveSpeed = value;
    public virtual void SetRunSpeed(float value) => runSpeed = value;
    public virtual void SetRotateSpeed(float value) => rotateSpeed = value;
    #endregion

    #region Health
    protected void RaiseHpChanged() => OnHpChanged?.Invoke(currentHp, maxHp);

    public DamageResult ReceiveDamage(in DamageInfo info)
    {
        if (isDead) return default;
        if (IsInvulnerable) return default;

        DamageInfo resolved = ResolveIncoming(in info);

        if (AbsorbIncoming(ref resolved, out DamageResult absorbed))
        {
            NotifyAttacker(in resolved, absorbed);
            return absorbed;
        }

        DamageResult result = ApplyDamage(in resolved);
        NotifyAttacker(in resolved, result);
        return result;
    }

    protected virtual DamageInfo ResolveIncoming(in DamageInfo info) => info;

    protected virtual bool AbsorbIncoming(ref DamageInfo info, out DamageResult absorbed)
    {
        absorbed = default;
        return false;
    }

    #region Balance
    private float offBalanceUntil;

    public bool IsOffBalance => Time.time < offBalanceUntil;
    public void MarkOffBalance(float duration) => offBalanceUntil = Time.time + duration;
    public void ClearOffBalance() => offBalanceUntil = 0f;

    public virtual void OnParried(float staggerDuration) { }
    #endregion

    protected virtual DamageResult ApplyDamage(in DamageInfo info)
    {
        currentHp -= info.points;

        if (currentHp <= 0f)
        {
            currentHp = 0f;
            Die();
        }
        else if (info.source != DamageSource.Status)
        {
            PlayHitReaction(in info);
        }

        bool feedback = isDead || info.source != DamageSource.Status;
        if (feedback)
            PlayDamageFeedback();
        RaiseHpChanged();

        DamageResult result = new DamageResult(info.points, false, false, isDead);
        if (feedback)
            RaiseDamaged(in info, result);
        return result;
    }

    protected void RaiseDamaged(in DamageInfo info, DamageResult result) => OnDamaged?.Invoke(info, result);

    private void NotifyAttacker(in DamageInfo info, DamageResult result)
    {
        if (info.attacker == null) return;

        CharacterCombatBase attackerCombat = info.attacker.GetCombat;
        if (attackerCombat != null)
            attackerCombat.RaiseHitLanded(this, result);
    }

    protected void PlayDamageFeedback()
    {
        if (owner == null) return;

        MMF_Player feedback = isDead && owner.DeathFeedback != null
            ? owner.DeathFeedback
            : owner.DamageFeedback;

        if (feedback != null)
            feedback.PlayFeedbacks(transform.position);
    }

    /// <summary>Restores the character to a fresh, alive state with full health.</summary>
    public virtual void ResetState()
    {
        isDead = false;
        isAttacking = false;
        isRunning = false;
        isRolling = false;
        isInvulnerable = false;
        invulnerableUntil = 0f;
        invulnerableUntilUnscaled = 0f;

        canMove = true;
        canRotate = true;
        applyRootMotion = false;

        currentMoveSpeed = 0f;
        targetMoveSpeed = 0f;

        groundProbe.Reset();

        currentHp = maxHp;
        ClearOffBalance();
        RaiseHpChanged();
    }

    /// <summary>Animation-event window, e.g. roll i-frames; it never cuts short a timed window from GrantInvulnerability.</summary>
    public virtual void EnableIsInvulnerable() => isInvulnerable = true;

    /// <summary>Closes the animation-event window opened by EnableIsInvulnerable.</summary>
    public virtual void DisableIsInvulnerable() => isInvulnerable = false;

    /// <summary>Keeps the character invulnerable for at least duration seconds; overlapping grants extend, never shorten.</summary>
    public void GrantInvulnerability(float duration, bool unscaledTime = false)
    {
        if (duration <= 0f) return;

        if (unscaledTime)
            invulnerableUntilUnscaled = Mathf.Max(invulnerableUntilUnscaled, Time.unscaledTime + duration);
        else
            invulnerableUntil = Mathf.Max(invulnerableUntil, Time.time + duration);
    }

    protected virtual void Die()
    {
        isDead = true;

        var combat = owner != null ? owner.GetCombat : null;
        if (combat != null)
            combat.DisableAllDamageColliders();

        var animation = owner != null ? owner.GetAnimation : null;
        if (animation != null)
            animation.Play(DeathAnimation);
        else
            GameLog.Warn($"{name}: Die() nhưng thiếu owner/Animation để play death anim", this);

        OnDied?.Invoke();
    }
    #endregion

    #region Hit Reaction
    protected enum HitDirection { Forward, Backward, Left, Right }

    protected virtual void PlayHitReaction(in DamageInfo info)
    {
        var animation = owner != null ? owner.GetAnimation : null;
        if (animation == null) return;

        AnimationAction? hit = ResolveHitReaction(info.sourcePosition);
        if (hit.HasValue)
            animation.Play(hit.Value);
    }

    /// <summary>Hit clip for a hit from damageSourcePosition: four directions by default, one fixed clip, or null for none.</summary>
    protected virtual AnimationAction? ResolveHitReaction(Vector3 damageSourcePosition)
    {
        return GetHitAnimation(ComputeHitDirection(damageSourcePosition));
    }

    protected HitDirection ComputeHitDirection(Vector3 damageSourcePosition)
    {
        Vector3 toSource = damageSourcePosition - transform.position;
        toSource.y = 0f;

        if (toSource.sqrMagnitude < DirectionEpsilon)
            return HitDirection.Forward;

        Vector3 local = transform.InverseTransformDirection(toSource.normalized);

        if (Mathf.Abs(local.z) >= Mathf.Abs(local.x))
            return local.z >= 0f ? HitDirection.Forward : HitDirection.Backward;

        return local.x >= 0f ? HitDirection.Left : HitDirection.Right;
    }

    protected virtual AnimationAction GetHitAnimation(HitDirection dir)
    {
        switch (dir)
        {
            case HitDirection.Forward: return CharacterAnimations.HitForward;
            case HitDirection.Backward: return CharacterAnimations.HitBackward;
            case HitDirection.Left: return CharacterAnimations.HitLeft;
            case HitDirection.Right: return CharacterAnimations.HitRight;
            default: return CharacterAnimations.HitForward;
        }
    }
    #endregion

#if UNITY_EDITOR
    protected virtual void OnDrawGizmosSelected()
    {
        Gizmos.color = IsGrounded ? Color.green : Color.red;
        Gizmos.DrawWireSphere(transform.position, groundCheckSphereRadius);
    }
#endif
}