using UnityEngine;
using UnityEngine.Rendering.Universal;

/// <summary>
/// Drifting, shape-changing cloud shadows on the ground at a fixed world speed that does not depend on the day length.
/// Paints the SG_Env_CloudNoise CustomRenderTexture over a world window that follows the focus and pushes it as a global
/// read by HD_CloudShadow.hlsl (SG_Lit_HandDrawn, SG_Env_Water). Also keeps the legacy globals for the demo ToonLit and
/// GrassBlade shaders. Clouds follow game time, so they stop while the game is paused.
/// </summary>
public class CloudShadows : MonoBehaviour
{
    private static readonly int CloudNoiseId = Shader.PropertyToID("_CloudNoise");
    private static readonly int CloudScaleId = Shader.PropertyToID("_CloudScale");
    private static readonly int CloudWorldYId = Shader.PropertyToID("_CloudWorldY");
    private static readonly int CloudContrastId = Shader.PropertyToID("_CloudContrast");
    private static readonly int CloudThresholdId = Shader.PropertyToID("_CloudThreshold");
    private static readonly int CloudDirectionId = Shader.PropertyToID("_CloudDirection");
    private static readonly int CloudShadowMinId = Shader.PropertyToID("_CloudShadowMin");
    private static readonly int CloudDivergeAngleId = Shader.PropertyToID("_CloudDivergeAngle");
    private static readonly int CloudPowerId = Shader.PropertyToID("_CloudPower");
    private static readonly int CloudLightDirectionId = Shader.PropertyToID("_CloudLightDirection");
    private static readonly int CloudTravelId = Shader.PropertyToID("_CloudTravel");

    private static readonly int CloudShadowTexId = Shader.PropertyToID("_CloudShadowTex");
    private static readonly int CloudShadowWindowId = Shader.PropertyToID("_CloudShadowWindow");
    private static readonly int CloudShadowParamsId = Shader.PropertyToID("_CloudShadowParams");
    private static readonly int CloudShadowParams2Id = Shader.PropertyToID("_CloudShadowParams2");

    private static readonly int NoiseWindowId = Shader.PropertyToID("_CloudWindow");
    private static readonly int NoiseTravelId = Shader.PropertyToID("_CloudTravel");
    private static readonly int NoiseEvolveId = Shader.PropertyToID("_CloudEvolve");
    private static readonly int NoiseDirectionId = Shader.PropertyToID("_CloudDirection");
    private static readonly int NoiseScaleId = Shader.PropertyToID("_CloudScale");
    private static readonly int NoiseWarpStrengthId = Shader.PropertyToID("_CloudWarpStrength");
    private static readonly int NoiseDetailScaleId = Shader.PropertyToID("_CloudDetailScale");
    private static readonly int NoiseSecondaryId = Shader.PropertyToID("_CloudSecondary");

    private const float MinSunHeight = 0.15f;

    [Header("Drift")]
    [Min(0f)]
    [SerializeField] private float driftSpeed = 0.7f;
    [SerializeField] private Vector2 cloudDirection = new Vector2(1f, 0f);

    [Header("Cloud Field (Shader Graph CRT)")]
    [SerializeField] private CustomRenderTexture cloudTexture;
    [SerializeField] private Material cloudNoiseMaterial;
    [SerializeField] private Transform focus;
    [Min(4f)]
    [SerializeField] private float windowSize = 64f;
    [SerializeField] private float cloudPlaneHeight = 8f;
    [Min(0f)]
    [SerializeField] private float evolveSpeed = 0.08f;
    [Min(0.5f)]
    [SerializeField] private float primaryCellSize = 14f;
    [Range(0f, 3f)]
    [SerializeField] private float warpStrength = 0.9f;
    [Min(0.01f)]
    [SerializeField] private float breakupCyclesPerMetre = 1.2f;
    [Min(0.5f)]
    [SerializeField] private float secondaryCellSize = 5f;
    [Min(0f)]
    [SerializeField] private float secondaryDriftMultiplier = 1.6f;

    [Header("Cloud Shadow Look")]
    [Range(0f, 1f)]
    [SerializeField] private float coverage = 0.6f;
    [Range(0.001f, 0.2f)]
    [SerializeField] private float edgeBand = 0.004f;
    [Range(0f, 1f)]
    [SerializeField] private float shadowStrength = 1f;
    [Range(0f, 0.5f)]
    [SerializeField] private float breakupAmplitude = 0.08f;
    [Range(0f, 1f)]
    [SerializeField] private float secondaryWeight = 0.85f;
    [Range(0f, 0.6f)]
    [SerializeField] private float breathAmplitude = 0.2f;
    [Range(0f, 0.5f)]
    [SerializeField] private float secondaryThresholdOffset = 0.2f;
    [Min(0.01f)]
    [SerializeField] private float fullStrengthSunIntensity = 1f;

    [Header("Legacy Shader Clouds")]
    [SerializeField] private Texture2D cloudNoise;
    [Min(0.01f)]
    [SerializeField] private float cloudScale = 60f;
    [SerializeField] private float cloudWorldY = 20f;
    [SerializeField] private float cloudContrast = 20f;
    [Range(-1f, 1f)]
    [SerializeField] private float cloudThreshold = 0.47f;
    [Range(0f, 1f)]
    [SerializeField] private float cloudShadowMin = 0.05f;
    [Range(0f, 45f)]
    [SerializeField] private float cloudDivergeAngle = 10f;
    [Range(1f, 5f)]
    [SerializeField] private float cloudPower = 3f;
    [SerializeField] private Vector3 cloudLightDirection = new Vector3(0.2f, -1f, 0.2f);

    [Header("Sun")]
    [SerializeField] private Light sunLight;
    [SerializeField] private UniversalAdditionalLightData sunLightData;
    [SerializeField] private bool useSunCookie;
    [SerializeField] private Texture2D cloudCookie;
    [SerializeField] private Vector2 cookieSize = new Vector2(40f, 40f);

    private float travelMetres;
    private float legacyTravel;
    private float evolve;
    private Vector2 cookieOffset;

    /// <summary>World distance the clouds cover per second of game time.</summary>
    public float DriftSpeed => driftSpeed;

    /// <summary>Shader-space offset reached after moving a world distance at the given cloud scale.</summary>
    public static float WorldToShaderTravel(float worldDistance, float scale) => worldDistance / Mathf.Max(scale, 0.01f);

    /// <summary>
    /// World-space origin (xz) of the cloud window centred on a point, snapped to the CRT texel grid so the field never
    /// swims between frames.
    /// </summary>
    public static Vector2 SnappedWindowOrigin(Vector2 centre, float size, int resolution)
    {
        float texel = size / Mathf.Max(resolution, 1);
        Vector2 origin = centre - new Vector2(size, size) * 0.5f;
        return new Vector2(Mathf.Floor(origin.x / texel) * texel, Mathf.Floor(origin.y / texel) * texel);
    }

    /// <summary>
    /// Point on the cloud plane that casts its shadow onto a ground point, following the direction toward the sun.
    /// </summary>
    public static Vector2 ProjectToCloudPlane(Vector3 groundPoint, Vector3 towardSun, float planeHeight)
    {
        float sunHeight = Mathf.Max(towardSun.y, MinSunHeight);
        Vector3 onPlane = groundPoint + towardSun * ((planeHeight - groundPoint.y) / sunHeight);
        return new Vector2(onPlane.x, onPlane.z);
    }

    private void Awake() => ApplySunCookie();

    private void OnEnable() => ApplySettings();

    private void OnValidate()
    {
        ApplySunCookie();
        ApplySettings();
    }

    private void Update()
    {
        float step = driftSpeed * Time.deltaTime;
        travelMetres += step;
        legacyTravel += WorldToShaderTravel(step, cloudScale);
        evolve += evolveSpeed * Time.deltaTime;
        Shader.SetGlobalFloat(CloudTravelId, legacyTravel);

        UpdateCloudField();
        UpdateCookie(step);
    }

    private void UpdateCloudField()
    {
        if (cloudTexture == null || cloudNoiseMaterial == null)
        {
            Shader.SetGlobalVector(CloudShadowParams2Id, Vector4.zero);
            return;
        }

        Vector3 towardSun = sunLight != null ? -sunLight.transform.forward : Vector3.up;
        Vector3 centrePoint = focus != null ? focus.position : transform.position;
        Vector2 centre = ProjectToCloudPlane(centrePoint, towardSun, cloudPlaneHeight);
        Vector2 origin = SnappedWindowOrigin(centre, windowSize, cloudTexture.width);
        Vector2 direction = cloudDirection.sqrMagnitude > 0f ? cloudDirection.normalized : Vector2.right;

        cloudNoiseMaterial.SetVector(NoiseWindowId, new Vector4(origin.x, origin.y, windowSize, 0f));
        cloudNoiseMaterial.SetFloat(NoiseTravelId, travelMetres);
        cloudNoiseMaterial.SetFloat(NoiseEvolveId, evolve);
        cloudNoiseMaterial.SetVector(NoiseDirectionId, new Vector4(direction.x, direction.y, 0f, 0f));
        cloudNoiseMaterial.SetFloat(NoiseScaleId, primaryCellSize);
        cloudNoiseMaterial.SetFloat(NoiseWarpStrengthId, warpStrength);
        cloudNoiseMaterial.SetFloat(NoiseDetailScaleId, breakupCyclesPerMetre);
        cloudNoiseMaterial.SetVector(NoiseSecondaryId, new Vector4(secondaryCellSize, secondaryDriftMultiplier, 0f, 0f));
        cloudTexture.Update();

        float sunFactor = sunLight != null && sunLight.isActiveAndEnabled
            ? Mathf.Clamp01(sunLight.intensity / fullStrengthSunIntensity)
            : 0f;

        Shader.SetGlobalTexture(CloudShadowTexId, cloudTexture);
        Shader.SetGlobalVector(CloudShadowWindowId, new Vector4(origin.x, origin.y, windowSize, cloudPlaneHeight));
        Shader.SetGlobalVector(CloudShadowParamsId, new Vector4(coverage, edgeBand, shadowStrength * sunFactor, breakupAmplitude));
        Shader.SetGlobalVector(CloudShadowParams2Id, new Vector4(secondaryWeight, breathAmplitude, 1f, secondaryThresholdOffset));
    }

    private void UpdateCookie(float step)
    {
        if (!useSunCookie || sunLightData == null) return;

        cookieOffset += cloudDirection.normalized * step;
        cookieOffset.x = Mathf.Repeat(cookieOffset.x, cookieSize.x);
        cookieOffset.y = Mathf.Repeat(cookieOffset.y, cookieSize.y);
        sunLightData.lightCookieOffset = cookieOffset;
    }

    private void ApplySunCookie()
    {
        if (sunLight == null) return;

        if (!useSunCookie || cloudCookie == null)
        {
            sunLight.cookie = null;
            return;
        }

        sunLight.cookie = cloudCookie;
        if (sunLightData != null) sunLightData.lightCookieSize = cookieSize;
    }

    private void ApplySettings()
    {
        Shader.SetGlobalTexture(CloudNoiseId, cloudNoise);
        Shader.SetGlobalFloat(CloudScaleId, cloudScale);
        Shader.SetGlobalFloat(CloudWorldYId, cloudWorldY);
        Shader.SetGlobalFloat(CloudContrastId, cloudContrast);
        Shader.SetGlobalFloat(CloudThresholdId, cloudThreshold);
        Shader.SetGlobalFloat(CloudShadowMinId, cloudShadowMin);
        Shader.SetGlobalFloat(CloudDivergeAngleId, cloudDivergeAngle);
        Shader.SetGlobalFloat(CloudPowerId, cloudPower);
        Shader.SetGlobalVector(CloudDirectionId, new Vector4(cloudDirection.x, cloudDirection.y, 0f, 0f));
        Shader.SetGlobalVector(CloudLightDirectionId, cloudLightDirection.normalized);
        Shader.SetGlobalFloat(CloudTravelId, legacyTravel);
    }
}
