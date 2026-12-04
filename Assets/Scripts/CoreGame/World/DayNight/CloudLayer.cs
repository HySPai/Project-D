using DG.Tweening;
using UnityEngine;

/// <summary>
/// Thin painterly cloud sheet drawn between the camera and the ground. Keeps the cloud plane centred on the camera view at a fixed
/// height above the area's base floor and feeds the SG_Env_CloudLayer globals: player chest position for the clear zone, the
/// explore/combat blend, the night tint weight and a suppression fade. Drift comes from CloudShadows, so the clouds follow game time.
/// </summary>
public class CloudLayer : MonoBehaviour
{
    private static readonly int PlayerPosId = Shader.PropertyToID("_CloudLayerPlayerPos");
    private static readonly int CombatId = Shader.PropertyToID("_CloudLayerCombat");
    private static readonly int NightId = Shader.PropertyToID("_CloudLayerNight");
    private static readonly int SuppressId = Shader.PropertyToID("_CloudLayerSuppress");
    private static readonly int OpacityId = Shader.PropertyToID("_CloudLayerOpacity");
    private static readonly int ClearId = Shader.PropertyToID("_CloudLayerClear");

    [SerializeField] private SO_CloudLayerConfig config;
    [SerializeField] private Camera viewCamera;
    [SerializeField] private Transform player;
    [SerializeField] private Renderer layerRenderer;
    [SerializeField] private PlayerStance playerStance;
    [SerializeField] private DayNightCycle dayNightCycle;
    [SerializeField] private float areaFloorY;

    private float combatWeight;
    private float nightWeight;
    private float suppressWeight;
    private Tween combatTween;
    private Tween suppressTween;

    /// <summary>Current explore (0) to combat (1) blend.</summary>
    public float CombatWeight => combatWeight;

    /// <summary>World Y of the cloud plane: the area's base floor plus the configured height.</summary>
    public float PlaneY => areaFloorY + config.heightAboveFloor;

    private void OnEnable()
    {
        if (playerStance != null)
        {
            playerStance.OnStanceChanged += HandleStanceChanged;
            combatWeight = playerStance.IsCombat ? 1f : 0f;
        }

        FollowCamera();
        PushGlobals();
    }

    private void OnDisable()
    {
        if (playerStance != null) playerStance.OnStanceChanged -= HandleStanceChanged;
        combatTween?.Kill();
        suppressTween?.Kill();
    }

    private void LateUpdate()
    {
        if (dayNightCycle != null) nightWeight = dayNightCycle.NightFactor;

        FollowCamera();
        PushGlobals();
    }

    /// <summary>Blends between the explore and combat clear zone and opacity over the configured duration (Linear, game time).</summary>
    public void SetCombat(bool combat)
    {
        combatTween?.Kill();
        combatTween = DOTween.To(() => combatWeight, value => combatWeight = value, combat ? 1f : 0f, config.combatBlendDuration)
            .SetEase(Ease.Linear)
            .SetLink(gameObject);
    }

    /// <summary>Sets the night tint weight (0 day, 1 night). Overwritten every frame while a DayNightCycle is assigned.</summary>
    public void SetNightWeight(float weight) => nightWeight = Mathf.Clamp01(weight);

    /// <summary>Fades the whole layer out (true) or back in (false), e.g. near a Threshold, indoors or in a boss arena.</summary>
    public void SetSuppressed(bool suppressed)
    {
        suppressTween?.Kill();
        suppressTween = DOTween.To(() => suppressWeight, value => suppressWeight = value, suppressed ? 1f : 0f, config.suppressFadeDuration)
            .SetEase(Ease.Linear)
            .SetLink(gameObject);
    }

    /// <summary>Moves the cloud plane to a new area: the plane sits at this base floor Y plus the configured height.</summary>
    public void SetAreaFloor(float floorY) => areaFloorY = floorY;

    private void HandleStanceChanged(PlayerStanceMode mode) => SetCombat(mode == PlayerStanceMode.Combat);

    private void FollowCamera()
    {
        if (viewCamera == null || config == null) return;

        Transform cameraTransform = viewCamera.transform;
        Vector3 forward = cameraTransform.forward;
        if (Mathf.Abs(forward.y) < config.minViewRayY) return;

        Vector3 origin = cameraTransform.position;
        float planeY = Mathf.Min(PlaneY, origin.y - config.cameraClearance);
        Vector3 centre = origin + forward * ((planeY - origin.y) / forward.y);
        centre.y = planeY;
        transform.position = centre;

        float side = config.perspectiveSize;
        if (viewCamera.orthographic)
        {
            float width = 2f * viewCamera.orthographicSize * viewCamera.aspect;
            float depth = 2f * viewCamera.orthographicSize / Mathf.Abs(forward.y);
            side = Mathf.Sqrt(width * width + depth * depth);
        }

        float scale = side * config.coverageMargin / Mathf.Max(config.meshSize, 0.01f);
        transform.localScale = new Vector3(scale, 1f, scale);
    }

    private void PushGlobals()
    {
        if (config == null) return;

        if (player != null) Shader.SetGlobalVector(PlayerPosId, player.position + Vector3.up * config.playerChestHeight);
        Shader.SetGlobalFloat(CombatId, combatWeight);
        Shader.SetGlobalFloat(NightId, nightWeight);
        Shader.SetGlobalFloat(SuppressId, suppressWeight);
        Shader.SetGlobalVector(OpacityId, new Vector4(config.exploreOpacity, config.combatOpacity, config.nightOpacity, 0f));
        Shader.SetGlobalVector(ClearId, new Vector4(config.exploreClearInner, config.exploreClearOuter,
            config.combatClearInner, config.combatClearOuter));

        if (layerRenderer != null) layerRenderer.enabled = suppressWeight < config.hiddenThreshold;
    }
}
