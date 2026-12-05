using Sirenix.OdinInspector;
using System;
using UnityEngine;

/// <summary>Player state: hearts, stamina, stance, input, water depth and locomotion helpers on top of CharacterStateBase.</summary>
public class PlayerState : CharacterStateBase
{
    private const float DivisionEpsilon = 0.0001f;

    private SO_PlayerStats playerStats;

    private readonly HeartPool hearts = new HeartPool();
    private readonly StaminaPool stamina = new StaminaPool();

    #region Hearts
    public event Action<int, int> OnHeartsChanged;

    /// <summary>Raised with the new value only when the rolling flag actually changes, whoever set it.</summary>
    public event Action<bool> OnRollingChanged;

    public override void SetRolling(bool value)
    {
        bool changed = isRolling != value;
        base.SetRolling(value);
        if (changed) OnRollingChanged?.Invoke(value);
    }

    [ShowInInspector, ReadOnly]
    public int CurrentHearts => hearts.Current;
    public int MaxHearts => playerStats.maxHearts;

    private void RaiseHeartsChanged() => OnHeartsChanged?.Invoke(hearts.Current, playerStats.maxHearts);

    [Button]
    public void DebugReceiveDamage(float points = 25f)
    {
        DamageInfo info = new DamageInfo(
            points, null, transform.position + transform.forward,
            ElementType.None, DamageSource.Weapon, false, 0f);
        ReceiveDamage(in info);
    }

    private PlayerGuard guard;
    private GamepadRumble rumble;

    public override void Initialize(CharacterControllerBase owner)
    {
        base.Initialize(owner);
        PlayerController player = owner as PlayerController;
        guard = player != null ? player.GetGuard : null;
        rumble = player != null ? player.GetRumble : null;
    }

    private void PlayDamageRumble()
    {
        if (rumble != null)
            rumble.PlayDamageTaken(hearts.Current <= 0);
    }

    protected override bool AbsorbIncoming(ref DamageInfo info, out DamageResult absorbed)
    {
        absorbed = default;
        return guard != null && guard.TryAbsorb(ref info, out absorbed);
    }

    protected override void PlayHitReaction(in DamageInfo info)
    {
        if (guard != null && guard.IsBroken) return;
        base.PlayHitReaction(in info);
    }

    /// <summary>Damage that leaks through a block: costs hearts and plays feedback but no hit reaction. Returns true on death.</summary>
    public bool ApplyChipDamage(float points)
    {
        if (points <= 0f || isDead) return false;

        ReduceHearts(points);
        PlayDamageFeedback();
        PlayDamageRumble();
        RaiseDamaged(new DamageInfo(points, null, transform.position, ElementType.None, DamageSource.Weapon, false, 0f),
            new DamageResult(points, true, false, hearts.Current <= 0));

        if (hearts.Current > 0) return false;

        Die();
        return true;
    }

    private void ReduceHearts(float points)
    {
        if (!hearts.ApplyDamage(points, playerStats.pointsPerHeart)) return;

        currentHp = hearts.Current;
        RaiseHeartsChanged();
        RaiseHpChanged();
    }

    protected override DamageResult ApplyDamage(in DamageInfo info)
    {
        if (info.points <= 0f) return default;

        ReduceHearts(info.points);

        InterruptAttack();
        PlayDamageFeedback();
        PlayDamageRumble();
        RaiseDamaged(in info, new DamageResult(info.points, false, false, hearts.Current <= 0));

        if (hearts.Current <= 0)
        {
            Die();
            return new DamageResult(info.points, false, false, true);
        }

        PlayHitReaction(in info);
        GrantInvulnerability(playerStats.invulnerabilityDuration);
        return new DamageResult(info.points, false, false, false);
    }

    private void InterruptAttack()
    {
        CharacterCombatBase combat = owner != null ? owner.GetCombat : null;
        if (combat != null)
            combat.DisableAllDamageColliders();
    }

    /// <summary>Restores up to amount hearts and returns how many were gained; does nothing while dead.</summary>
    [Button]
    public int Heal(int amount)
    {
        if (amount <= 0 || isDead) return 0;

        int healed = hearts.Heal(amount, playerStats.maxHearts);

        if (healed > 0)
        {
            currentHp = hearts.Current;
            RaiseHeartsChanged();
            RaiseHpChanged();
        }

        return healed;
    }
    #endregion

    #region Stamina
    /// <summary>Raised with (current, max) only when stamina actually changes.</summary>
    public event Action<float, float> OnStaminaChanged;

    public float Stamina => playerStats.maxStamina;
    [ShowInInspector, ReadOnly]
    public float CurrentStamina => stamina.Current;
    public bool HasStamina => stamina.Current > 0f;
    public bool HasEnoughStamina(float amount) => stamina.Current >= amount;

    public float RollStaminaCost => playerStats.rollStaminaCost;
    public float BackstepStaminaCost => playerStats.backstepStaminaCost;
    public float RunStaminaDrainRate => playerStats.runStaminaDrainRate;

    public float RollCancelNormalizedTime => playerStats.rollCancelNormalizedTime;
    public float RollCancelBlendTime => playerStats.rollCancelBlendTime;
    public float RollExitSpeedRatio => playerStats.rollExitSpeedRatio;

    /// <summary>Always true while exploring; in combat, false from empty stamina until it refills to runResumeStamina.</summary>
    public bool CanRun => !isCombatStance || stamina.UpdateRunGate(playerStats.runResumeStamina);

    private void RaiseStaminaChanged() => OnStaminaChanged?.Invoke(stamina.Current, playerStats.maxStamina);

    public void DrainStamina(float amount)
    {
        if (stamina.Drain(amount, Time.time))
            RaiseStaminaChanged();
    }

    private void RegenerateStamina()
    {
        if (playerStats == null) return;
        if (guard != null && guard.IsGuardActive) return;

        if (stamina.Regenerate(playerStats.maxStamina, playerStats.staminaRegenRate,
                playerStats.staminaRegenDelay, Time.time, Time.deltaTime))
            RaiseStaminaChanged();
    }
    #endregion

    #region Stance
    private bool isCombatStance;

    /// <summary>True while the sword and shield are drawn; false while exploring.</summary>
    public bool IsCombatStance => isCombatStance;

    public void SetCombatStance(bool value) => isCombatStance = value;
    #endregion

    #region Ground Check Extra
    [Header("Ground Check")]
    [SerializeField] protected float groundCheckDistance = 5f;
    [SerializeField] protected float edgeCheckForwardDistance = 0.5f;

    public float GroundCheckDistance => groundCheckDistance;
    public float EdgeCheckForwardDistance => edgeCheckForwardDistance;
    #endregion

    #region Input
    [Header("Input")]
    [SerializeField] private float fullSpeedInputThreshold = 0.7f;
    [SerializeField] private Vector2 currentInput;
    [SerializeField] private Vector2 currentCameraInput;

    public float FullSpeedInputThreshold => fullSpeedInputThreshold;
    public Vector2 CurrentInput => currentInput;
    public Vector2 CurrentCameraInput => currentCameraInput;

    public void SetCurrentInput(Vector2 value) => currentInput = value;
    public void SetCurrentCameraInput(Vector2 value) => currentCameraInput = value;
    #endregion

    #region Water
    [Header("Water")]
    [SerializeField] private LayerMask waterLayer;

    private readonly Collider[] waterHits = new Collider[4];
    private int waterSampleFrame = -1;
    private float waterDepth;

    /// <summary>True while the feet are inside a water volume (wading or deeper).</summary>
    public bool IsInWater => WaterDepth > 0f;

    /// <summary>How far the water surface sits above the feet, in metres; 0 on dry ground. Sampled once per frame.</summary>
    public float WaterDepth
    {
        get
        {
            if (waterSampleFrame == Time.frameCount) return waterDepth;
            waterSampleFrame = Time.frameCount;

            Vector3 feet = transform.position;
            int count = Physics.OverlapSphereNonAlloc(
                feet + Vector3.up * playerStats.waterCheckHeight, playerStats.waterCheckRadius,
                waterHits, waterLayer, QueryTriggerInteraction.Collide);

            waterDepth = 0f;
            for (int i = 0; i < count; i++)
                waterDepth = Mathf.Max(waterDepth, waterHits[i].bounds.max.y - feet.y);
            return waterDepth;
        }
    }

    /// <summary>Speed multiplier while wading: 1 on dry ground, easing down to the minimum at full slow depth.</summary>
    public float WadeSpeedMultiplier =>
        GetWadeSpeedMultiplier(WaterDepth, playerStats.waterFullSlowDepth, playerStats.waterMinSpeedMultiplier);

    /// <summary>Linear slow-down from 1 at depth 0 to minMultiplier at fullSlowDepth and beyond.</summary>
    public static float GetWadeSpeedMultiplier(float depth, float fullSlowDepth, float minMultiplier)
    {
        if (depth <= 0f) return 1f;
        float t = fullSlowDepth > 0f ? Mathf.Clamp01(depth / fullSlowDepth) : 1f;
        return Mathf.Lerp(1f, minMultiplier, t);
    }
    #endregion

    #region Locomotion
    public float MoveInputDeadzone => playerStats.moveInputDeadzone;
    public float MoveAnimSpeedThreshold => playerStats.moveAnimSpeedThreshold;
    public float MoveAcceleration => playerStats.moveAcceleration;
    public float MoveDeceleration => playerStats.moveDeceleration;

    /// <summary>Moves current toward target by acceleration (rising) or deceleration (falling) times dt; a rate of 0 snaps.</summary>
    public static float StepMoveSpeed(float current, float target, float acceleration, float deceleration, float dt)
    {
        float rate = target >= current ? acceleration : deceleration;
        if (rate <= 0f) return target;
        return Mathf.MoveTowards(current, target, rate * dt);
    }

    /// <summary>Stick magnitude with the deadzone removed and rescaled, then mapped so FullSpeedInputThreshold reaches 1.</summary>
    public float GetMoveAmount(Vector2 input)
    {
        float deadzone = playerStats.moveInputDeadzone;
        float magnitude = input.magnitude;
        if (magnitude <= deadzone) return 0f;

        float live = (magnitude - deadzone) / Mathf.Max(DivisionEpsilon, 1f - deadzone);
        float fullSpeed = (fullSpeedInputThreshold - deadzone) / Mathf.Max(DivisionEpsilon, 1f - deadzone);
        return Mathf.Clamp01(live / Mathf.Max(DivisionEpsilon, fullSpeed));
    }

    /// <summary>Locomotion blend value from the real speed: 0 idle, 1 at walk speed, 2 at run speed.</summary>
    public float AnimationMoveAmount
    {
        get
        {
            float speed = currentMoveSpeed;
            if (speed <= playerStats.moveAnimSpeedThreshold) return 0f;
            if (speed <= moveSpeed) return speed / Mathf.Max(DivisionEpsilon, moveSpeed);
            return 1f + Mathf.Clamp01((speed - moveSpeed) / Mathf.Max(DivisionEpsilon, runSpeed - moveSpeed));
        }
    }
    #endregion

    #region Lifecycle
    /// <summary>Fills hearts and stamina without moving or reviving the character, as resting at a rest point does.</summary>
    public void RestoreVitals()
    {
        if (isDead) return;

        hearts.Fill(playerStats.maxHearts);
        currentHp = hearts.Current;
        stamina.Fill(playerStats.maxStamina);

        RaiseHeartsChanged();
        RaiseHpChanged();
        RaiseStaminaChanged();
    }

    protected override void InitializeStats()
    {
        base.InitializeStats();

        playerStats = stats as SO_PlayerStats;
        if (playerStats == null)
        {
            Debug.LogError($"{name}: stats phải là SO_PlayerStats", this);
            return;
        }

        stamina.Fill(playerStats.maxStamina);
        hearts.Fill(playerStats.maxHearts);
        maxHp = playerStats.maxHearts;
    }

    private void Update()
    {
        RegenerateStamina();
    }

    protected override void Die()
    {
        base.Die();
        GameEvent.OnPlayerDied?.Invoke();
    }

    public override void ResetState()
    {
        base.ResetState();

        hearts.Fill(playerStats.maxHearts);
        currentHp = hearts.Current;

        stamina.Fill(playerStats.maxStamina);
        stamina.ResetUseTime();

        currentInput = Vector2.zero;
        currentCameraInput = Vector2.zero;

        RaiseHeartsChanged();
        RaiseHpChanged();
        RaiseStaminaChanged();
    }
    #endregion
}
