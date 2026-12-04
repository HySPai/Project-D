using DG.Tweening;
using UnityEngine;

/// <summary>
/// Ink afterimage trail left while the player rolls. Implements design/quick-specs/game-feel-pass.md section 3
/// (moved from dash to roll: in this project the roll is the dash).
/// </summary>
[CreateAssetMenu(fileName = "SO_AfterimageConfig", menuName = "Game/Combat/Feel/Afterimage Config")]
public class SO_AfterimageConfig : ScriptableObject
{
    [Range(0.01f, 0.2f)] public float spawnInterval = 0.035f;
    [Range(0.05f, 0.5f)] public float lifetime = 0.18f;
    [Range(0f, 1f)] public float startAlpha = 0.45f;
    public Ease fadeEase = Ease.Linear;
    public Color tint = new Color(0.647f, 0.435f, 0.204f, 1f);
    [Range(1, 12)] public int maxGhosts = 6;
    public string colorProperty = "_BaseColor";
}
