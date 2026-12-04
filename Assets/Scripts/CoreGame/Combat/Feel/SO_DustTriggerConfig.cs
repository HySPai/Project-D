using UnityEngine;

/// <summary>
/// When and which dust puffs the player kicks up. Implements design/quick-specs/game-feel-pass.md section 6.
/// </summary>
[CreateAssetMenu(fileName = "SO_DustTriggerConfig", menuName = "Game/Combat/Feel/Dust Trigger Config")]
public class SO_DustTriggerConfig : ScriptableObject
{
    [Header("Footstep (running only)")]
    public VFXName footstepVfx = VFXName.vfx_dust_footstep;
    [Range(0.1f, 0.5f)] public float footstepCooldown = 0.22f;
    [Range(0.1f, 3f)] public float footstepLifetime = 0.6f;

    [Header("Roll / Backstep")]
    public VFXName rollVfx = VFXName.vfx_dust_roll;
    [Range(0.1f, 0.6f)] public float rollDustCooldown = 0.3f;
    [Range(0.1f, 3f)] public float rollLifetime = 0.8f;

    [Header("Landing (scale = Lerp(range.x, range.y, t))")]
    public VFXName landVfx = VFXName.vfx_dust_land;
    [Range(0.1f, 0.5f)] public float landDustCooldown = 0.2f;
    [Range(0.1f, 3f)] public float landLifetime = 0.8f;
    [Range(0f, 1f)] public float landMinAirTime = 0.15f;
    [Range(0f, 30f)] public float landMinSpeed = 6f;
    [Range(0f, 40f)] public float landMaxSpeed = 14f;
    public Vector2 landDustScaleRange = new Vector2(0.6f, 1.4f);
}
