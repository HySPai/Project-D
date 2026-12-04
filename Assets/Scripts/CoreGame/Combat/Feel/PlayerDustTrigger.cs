using UnityEngine;

/// <summary>Pure cooldown gate in scaled seconds.</summary>
public sealed class CooldownGate
{
    private float readyAt = float.NegativeInfinity;

    /// <summary>True and restarts the cooldown when now has reached the ready time; false otherwise.</summary>
    public bool TryConsume(float now, float cooldown)
    {
        if (now < readyAt) return false;
        readyAt = now + cooldown;
        return true;
    }

    public void Reset() => readyAt = float.NegativeInfinity;
}

/// <summary>
/// Spawns dust puffs at the player's feet on running footsteps, roll and backstep starts, and landings.
/// No dust while in water. Scaled time. Implements design/quick-specs/game-feel-pass.md section 6.
/// </summary>
public class PlayerDustTrigger : MonoBehaviour
{
    [SerializeField] private SO_DustTriggerConfig config;
    [SerializeField] private EffectController effectController;

    private readonly CooldownGate footstepGate = new CooldownGate();
    private readonly CooldownGate rollGate = new CooldownGate();
    private readonly CooldownGate landGate = new CooldownGate();

    private PlayerState state;
    private PlayerMovement movement;
    private PlayerAnimation anim;

    /// <summary>Wires the event sources; PlayerController calls it once in Awake.</summary>
    public void Initialize(PlayerState state, PlayerMovement movement, PlayerAnimation anim)
    {
        this.state = state;
        this.movement = movement;
        this.anim = anim;

        anim.Footstep += HandleFootstep;
        state.OnRollingChanged += HandleRollingChanged;
        state.OnLanded += HandleLanded;
        movement.OnBackstep += HandleBackstep;
    }

    private void OnDestroy()
    {
        if (state == null) return;

        anim.Footstep -= HandleFootstep;
        state.OnRollingChanged -= HandleRollingChanged;
        state.OnLanded -= HandleLanded;
        movement.OnBackstep -= HandleBackstep;
    }

    private bool CanSpawn => config != null && !state.IsDead && state.IsGrounded && !state.IsInWater;

    private void HandleFootstep()
    {
        if (!CanSpawn || state.CurrentMoveSpeed <= state.MoveSpeed) return;
        if (!footstepGate.TryConsume(Time.time, config.footstepCooldown)) return;

        Spawn(config.footstepVfx, config.footstepLifetime, 1f);
    }

    private void HandleRollingChanged(bool rolling)
    {
        if (rolling) SpawnRollDust();
    }

    private void HandleBackstep() => SpawnRollDust();

    private void SpawnRollDust()
    {
        if (!CanSpawn) return;
        if (!rollGate.TryConsume(Time.time, config.rollDustCooldown)) return;

        Spawn(config.rollVfx, config.rollLifetime, 1f);
    }

    private void HandleLanded(float fallSpeed, float airTime)
    {
        if (!CanSpawn || airTime < config.landMinAirTime) return;
        if (!landGate.TryConsume(Time.time, config.landDustCooldown)) return;

        float t = SquashStretchMath.LandingStrength(fallSpeed, config.landMinSpeed, config.landMaxSpeed);
        float scale = Mathf.Lerp(config.landDustScaleRange.x, config.landDustScaleRange.y, t);
        Spawn(config.landVfx, config.landLifetime, scale);
    }

    private void Spawn(VFXName vfx, float lifetime, float scale)
    {
        EffectController effects = effectController != null ? effectController : EffectController.Instance;
        if (effects == null) return;

        Transform root = state.transform;
        Vector3 forward = root.forward;
        forward.y = 0f;
        Quaternion rotation = forward.sqrMagnitude > 0f ? Quaternion.LookRotation(forward) : Quaternion.identity;

        effects.SpawnFx(vfx, root.position, rotation, lifetime, scale);
    }
}
