using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class ChoppingSystem : MonoBehaviour
{
    [System.Serializable]
    public class TreeGroup { public string id; public Vector3Int[] cells; }
    public float detectionRange = 1.5f;
    public LayerMask treeLayer;
    public Tilemap treeTilemap;
    public GameObject plankPrefab;
    [Min(0.1f)] public float chopDuration = 1f;
    public TreeGroup[] trees = new TreeGroup[0];
    private readonly Dictionary<Vector3Int, TreeGroup> treeByCell = new Dictionary<Vector3Int, TreeGroup>();
    private readonly Dictionary<Vector3Int, TileBase> originalTiles = new Dictionary<Vector3Int, TileBase>();
    private readonly HashSet<string> removed = new HashSet<string>();
    private Animator animator;
    private Coroutine chopping;
    public bool IsChopping { get; private set; }
    void Awake() { animator = GetComponent<Animator>(); InitializeTrees(); }
    void InitializeTrees()
    {
        if (treeTilemap == null || treeByCell.Count > 0) return;
        foreach (var tree in trees)
        {
            if (tree == null || string.IsNullOrEmpty(tree.id) || tree.cells == null) continue;
            foreach (var cell in tree.cells)
            {
                if (!treeByCell.TryAdd(cell, tree)) { Debug.LogError($"Tree groups overlap at {cell}.", this); continue; }
                originalTiles[cell] = treeTilemap.GetTile(cell);
            }
        }
    }
    public void TryChop()
    {
        if (GameplayState.WorldInputBlocked || IsChopping || treeTilemap == null) return;
        var movement = GetComponent<CatMovement>();
        Vector2 direction = movement != null ? movement.Facing : Vector2.down;
        var hit = Physics2D.Raycast(transform.position, direction, detectionRange, treeLayer);
        if (hit.collider == null) return;
        var cell = treeTilemap.WorldToCell(hit.point + direction * 0.05f);
        InitializeTrees();
        if (!treeByCell.TryGetValue(cell, out var tree) || removed.Contains(tree.id) || !treeTilemap.HasTile(cell)) return;
        IsChopping = true;
        if (animator != null)
        {
            animator.ResetTrigger("chopRight"); animator.ResetTrigger("chopLeft");
            animator.ResetTrigger("chopUp"); animator.ResetTrigger("chopDown");
            animator.SetTrigger(direction.x > 0 ? "chopRight" : direction.x < 0 ? "chopLeft" : direction.y > 0 ? "chopUp" : "chopDown");
        }
        chopping = StartCoroutine(CompleteChop(tree, hit.point));
    }
    IEnumerator CompleteChop(TreeGroup tree, Vector3 dropPosition)
    {
        yield return new WaitForSeconds(Mathf.Max(0.1f, chopDuration));
        // One identity, one removal, one reward — regardless of repeated input.
        if (removed.Add(tree.id))
        {
            foreach (var cell in tree.cells) treeTilemap.SetTile(cell, null);
            if (plankPrefab != null)
            {
                var drop = Instantiate(plankPrefab, dropPosition, Quaternion.identity);
                var bounce = drop.GetComponent<ItemDropBounce>();
                if (bounce == null) bounce = drop.AddComponent<ItemDropBounce>();
                bounce.Play();
            }
        }
        IsChopping = false; chopping = null;
    }
    void OnDisable()
    {
        if (chopping != null) StopCoroutine(chopping);
        chopping = null; IsChopping = false;
    }
    public List<string> Capture() => new List<string>(removed);
    public void Restore(List<string> saved)
    {
        OnDisable(); InitializeTrees(); removed.Clear();
        if (treeTilemap == null) return;
        foreach (var entry in originalTiles) treeTilemap.SetTile(entry.Key, entry.Value);
        if (saved == null) return;
        foreach (var id in saved) removed.Add(id);
        foreach (var tree in trees)
            if (tree != null && removed.Contains(tree.id)) foreach (var cell in tree.cells) treeTilemap.SetTile(cell, null);
    }
}
