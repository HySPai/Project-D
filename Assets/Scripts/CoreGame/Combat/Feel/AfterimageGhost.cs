using DG.Tweening;
using UnityEngine;

/// <summary>
/// One pooled afterimage: holds a baked copy of the player's skinned mesh and fades its tint alpha to 0.
/// The prefab needs a MeshFilter and a MeshRenderer with an unlit transparent material; both are wired in the Inspector.
/// </summary>
public class AfterimageGhost : MonoBehaviour
{
    [SerializeField] private MeshFilter meshFilter;
    [SerializeField] private MeshRenderer meshRenderer;

    private Mesh mesh;
    private MaterialPropertyBlock block;
    private Tween fade;
    private int colorId;
    private Color tint;

    /// <summary>Bakes the current pose of source, places the ghost on it and fades it out over the config lifetime (scaled time).</summary>
    public void Show(SkinnedMeshRenderer source, SO_AfterimageConfig config)
    {
        if (source == null || config == null || meshFilter == null || meshRenderer == null) return;

        if (mesh == null)
        {
            mesh = new Mesh { name = source.name + " (Afterimage)" };
            meshFilter.sharedMesh = mesh;
        }

        source.BakeMesh(mesh, true);

        Transform sourceTransform = source.transform;
        transform.SetPositionAndRotation(sourceTransform.position, sourceTransform.rotation);
        transform.localScale = Vector3.one;

        colorId = Shader.PropertyToID(config.colorProperty);
        tint = config.tint;

        fade?.Kill();
        gameObject.SetActive(true);
        SetAlpha(config.startAlpha);

        fade = DOVirtual.Float(config.startAlpha, 0f, config.lifetime, SetAlpha)
            .SetEase(config.fadeEase)
            .SetLink(gameObject)
            .OnComplete(Hide);
    }

    /// <summary>Stops the fade and hides the ghost.</summary>
    public void Hide()
    {
        fade?.Kill();
        fade = null;
        gameObject.SetActive(false);
    }

    private void SetAlpha(float alpha)
    {
        block ??= new MaterialPropertyBlock();
        meshRenderer.GetPropertyBlock(block);
        Color color = tint;
        color.a = alpha;
        block.SetColor(colorId, color);
        meshRenderer.SetPropertyBlock(block);
    }

    private void OnDestroy()
    {
        fade?.Kill();
        if (mesh != null) Destroy(mesh);
    }
}
