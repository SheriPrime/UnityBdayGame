using UnityEngine;

// Animate only the artwork so saved positions and pickup physics stay on the ground.
[DisallowMultipleComponent]
[RequireComponent(typeof(SpriteRenderer))]
public class ItemDropBounce : MonoBehaviour
{
    [Min(0.05f)] public float duration = 0.65f;
    [Min(0)] public float height = 0.65f;
    private SpriteRenderer source;
    private Transform visual;
    private Collider2D[] colliders;
    private bool[] colliderStates;
    private bool sourceWasEnabled;
    private float elapsed;

    public void Play()
    {
        Finish();
        source = GetComponent<SpriteRenderer>();
        sourceWasEnabled = source.enabled;
        var artwork = new GameObject("Drop bounce visual");
        visual = artwork.transform;
        visual.SetParent(transform, false);
        var renderer = artwork.AddComponent<SpriteRenderer>();
        renderer.sprite = source.sprite;
        renderer.sharedMaterial = source.sharedMaterial;
        renderer.color = source.color;
        renderer.sortingLayerID = source.sortingLayerID;
        renderer.sortingOrder = source.sortingOrder;
        renderer.flipX = source.flipX;
        renderer.flipY = source.flipY;
        renderer.enabled = sourceWasEnabled;
        source.enabled = false;
        colliders = GetComponents<Collider2D>();
        colliderStates = new bool[colliders.Length];
        for (int i = 0; i < colliders.Length; i++)
        {
            colliderStates[i] = colliders[i].enabled;
            colliders[i].enabled = false;
        }
        elapsed = 0;
        enabled = true;
    }

    void Update()
    {
        if (visual == null) return;
        elapsed += Time.deltaTime;
        float t = Mathf.Clamp01(elapsed / Mathf.Max(0.05f, duration));
        // A large parabolic hop, followed by a smaller settling hop.
        float phase = t < 0.7f ? t / 0.7f : (t - 0.7f) / 0.3f;
        float lift = 4 * phase * (1 - phase) * height * (t < 0.7f ? 1 : 0.22f);
        visual.localPosition = Vector3.up * lift;
        visual.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(t * Mathf.PI * 2) * 12 * (1 - t));
        if (t >= 1) Finish();
    }

    void OnDisable() => Finish();

    void Finish()
    {
        if (visual == null) return;
        visual.gameObject.SetActive(false);
        Destroy(visual.gameObject);
        visual = null;
        if (source != null) source.enabled = sourceWasEnabled;
        for (int i = 0; i < colliders.Length; i++)
            if (colliders[i] != null) colliders[i].enabled = colliderStates[i];
    }
}
