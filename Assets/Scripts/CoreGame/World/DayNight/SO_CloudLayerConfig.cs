using UnityEngine;

/// <summary>Tunables for the painterly cloud layer (art spec: design/art/hand-drawn-visual-pass.md section E).</summary>
[CreateAssetMenu(fileName = "SO_CloudLayerConfig", menuName = "ScriptableObjects/World/Cloud Layer Config")]
public class SO_CloudLayerConfig : ScriptableObject
{
    [Header("Placement")]
    public float heightAboveFloor = 4f;
    [Min(0f)] public float cameraClearance = 1.5f;
    public float playerChestHeight = 0.5f;
    public float meshSize = 10f;
    [Min(1f)] public float coverageMargin = 1.2f;
    [Min(1f)] public float perspectiveSize = 120f;
    [Range(0.01f, 1f)] public float minViewRayY = 0.05f;

    [Header("Max Opacity")]
    [Range(0f, 1f)] public float exploreOpacity = 0.35f;
    [Range(0f, 1f)] public float combatOpacity = 0.2f;
    [Range(0f, 1f)] public float nightOpacity = 0.18f;

    [Header("Clear Zone (m)")]
    [Min(0f)] public float exploreClearInner = 3f;
    [Min(0f)] public float exploreClearOuter = 6f;
    [Min(0f)] public float combatClearInner = 4f;
    [Min(0f)] public float combatClearOuter = 7.5f;

    [Header("Transitions (s)")]
    [Min(0f)] public float combatBlendDuration = 0.6f;
    [Min(0f)] public float suppressFadeDuration = 1f;
    [Range(0f, 1f)] public float hiddenThreshold = 0.999f;
}
