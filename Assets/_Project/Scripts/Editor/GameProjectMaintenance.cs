using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

// Explicit, repeatable migration. Nothing runs automatically on import.
public static class GameProjectMaintenance
{
    [MenuItem("Tools/Wissgame/Apply Gameplay Improvements")]
    public static void Apply()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Exit Play Mode before applying asset changes.");
        var wheat = AssetDatabase.LoadAssetAtPath<CropDefinition>("Assets/_Project/Data/Crops/SO_Wheat.asset");
        var wheatItem = CreateWheat(wheat);
        UpdatePlayerPrefab();
        UpdateShopPrefab();
        foreach (var guid in AssetDatabase.FindAssets("t:NpcDialogue"))
        {
            var dialogue = AssetDatabase.LoadAssetAtPath<NpcDialogue>(AssetDatabase.GUIDToAssetPath(guid));
            dialogue.MigrateLines(); EditorUtility.SetDirty(dialogue);
        }
        Scene originalActive = SceneManager.GetActiveScene();
        foreach (string path in new[] { "Assets/_Project/Scenes/EnterLobby.unity", "Assets/_Project/Scenes/home.unity" })
        {
            Scene scene = SceneManager.GetSceneByPath(path);
            bool alreadyLoaded = scene.IsValid() && scene.isLoaded;
            if (!alreadyLoaded) scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Additive);
            foreach (var root in scene.GetRootGameObjects())
            {
                foreach (var player in root.GetComponentsInChildren<CatActionController>(true))
                {
                    Ensure<CatMovement>(player.gameObject);
                    Ensure<ChoppingSystem>(player.gameObject);
                    MergePlayerOverrides(player.gameObject);
                    var body = Ensure<Rigidbody2D>(player.gameObject);
                    body.gravityScale = 0; body.freezeRotation = true;
                    body.interpolation = RigidbodyInterpolation2D.Interpolate;
                    body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
                }
                foreach (var catalog in root.GetComponentsInChildren<ItemDictionary>(true))
                {
                    if (!catalog.itemPrefabs.Contains(wheatItem)) catalog.itemPrefabs.Add(wheatItem);
                    EditorUtility.SetDirty(catalog);
                }
                foreach (var chopping in root.GetComponentsInChildren<ChoppingSystem>(true))
                {
                    if (chopping.treeTilemap != null && chopping.trees.Length == 0) AuthorTrees(chopping);
                    EditorUtility.SetDirty(chopping);
                }
                foreach (var boundary in root.GetComponentsInChildren<PolygonCollider2D>(true))
                {
                    var id = Ensure<StableSceneId>(boundary.gameObject);
                    id.EnsureId(); EditorUtility.SetDirty(id);
                }
            }
            if (!scene.GetRootGameObjects().Any(root => root.GetComponentInChildren<SaveController>(true) != null))
            {
                var saver = new GameObject("SaveController");
                SceneManager.MoveGameObjectToScene(saver, scene); saver.AddComponent<SaveController>();
            }
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            if (!alreadyLoaded) EditorSceneManager.CloseScene(scene, true);
        }
        if (originalActive.IsValid() && originalActive.isLoaded) SceneManager.SetActiveScene(originalActive);
        var buildScenes = EditorBuildSettings.scenes.Where(s => s.path != "Assets/_Project/Scenes/menu.unity").ToList();
        buildScenes.Insert(0, new EditorBuildSettingsScene("Assets/_Project/Scenes/menu.unity", true));
        EditorBuildSettings.scenes = buildScenes.ToArray();
        AssetDatabase.SaveAssets();
        Debug.Log("Wissgame migration complete: wheat, tree identities, player components, dialogue, shop buttons, saving, menu entry.");
    }

    static T Ensure<T>(GameObject target) where T : Component => target.GetComponent<T>() ?? target.AddComponent<T>();

    static void MergePlayerOverrides(GameObject player)
    {
        // The lobby had scene-added components before the prefab acquired them.
        // Preserve those configured overrides on the inherited component.
        var chops = player.GetComponents<ChoppingSystem>();
        if (chops.Length > 1)
        {
            var configured = chops.FirstOrDefault(c => c.treeTilemap != null) ?? chops[0];
            if (configured != chops[0]) EditorUtility.CopySerialized(configured, chops[0]);
            for (int i = 1; i < chops.Length; i++) UnityEngine.Object.DestroyImmediate(chops[i]);
            PrefabUtility.RecordPrefabInstancePropertyModifications(chops[0]);
        }
        var movements = player.GetComponents<CatMovement>();
        for (int i = 1; i < movements.Length; i++) UnityEngine.Object.DestroyImmediate(movements[i]);
    }

    static Item CreateWheat(CropDefinition crop)
    {
        if (crop == null || crop.growthTiles == null || crop.growthTiles.Length == 0) throw new InvalidOperationException("Wheat crop is missing.");
        const string path = "Assets/_Project/Prefabs/Items/Wheat.prefab";
        var existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (existing != null) return existing.GetComponent<Item>();
        var source = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/Items/Item.prefab");
        var instance = (GameObject)PrefabUtility.InstantiatePrefab(source);
        try
        {
            instance.name = "Wheat";
            var item = instance.GetComponent<Item>(); item.itemID = 4; item.itemName = "Wheat"; item.maxStack = 99; item.quantity = 1;
            var tile = crop.growthTiles[crop.growthTiles.Length - 1] as Tile;
            if (tile != null)
            {
                instance.GetComponent<UnityEngine.UI.Image>().sprite = tile.sprite;
                instance.GetComponent<SpriteRenderer>().sprite = tile.sprite;
            }
            crop.harvestItemId = 4; EditorUtility.SetDirty(crop);
            return PrefabUtility.SaveAsPrefabAsset(instance, path).GetComponent<Item>();
        }
        finally { UnityEngine.Object.DestroyImmediate(instance); }
    }

    static void UpdatePlayerPrefab()
    {
        const string path = "Assets/_Project/Prefabs/Characters/Player.prefab";
        var player = PrefabUtility.LoadPrefabContents(path);
        try
        {
            Ensure<CatMovement>(player); Ensure<ChoppingSystem>(player);
            var body = Ensure<Rigidbody2D>(player); body.gravityScale = 0; body.freezeRotation = true;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
            body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            PrefabUtility.SaveAsPrefabAsset(player, path);
        }
        finally { PrefabUtility.UnloadPrefabContents(player); }
    }

    static void UpdateShopPrefab()
    {
        const string path = "Assets/_Project/Prefabs/UI/ShopSlot.prefab";
        var slot = PrefabUtility.LoadPrefabContents(path);
        try
        {
            var button = Ensure<UnityEngine.UI.Button>(slot);
            button.targetGraphic = slot.GetComponent<UnityEngine.UI.Image>();
            var shop = slot.GetComponent<ShopSlot>();
            if (shop != null) shop.updatePriceDisplay();
            PrefabUtility.SaveAsPrefabAsset(slot, path);
        }
        finally { PrefabUtility.UnloadPrefabContents(slot); }
    }

    // Import the existing separated tree clusters once. Runtime chopping only uses
    // these authored memberships, so later touching trees cannot flood into neighbors.
    static void AuthorTrees(ChoppingSystem chopping)
    {
        var tilemap = chopping.treeTilemap;
        var unassigned = new HashSet<Vector3Int>();
        foreach (var cell in tilemap.cellBounds.allPositionsWithin) if (tilemap.HasTile(cell)) unassigned.Add(cell);
        var groups = new List<ChoppingSystem.TreeGroup>();
        var directions = new[] { Vector3Int.up, Vector3Int.down, Vector3Int.left, Vector3Int.right };
        while (unassigned.Count > 0)
        {
            var start = unassigned.OrderBy(c => c.y).ThenBy(c => c.x).First();
            var queue = new Queue<Vector3Int>(); var cells = new List<Vector3Int>();
            queue.Enqueue(start); unassigned.Remove(start);
            while (queue.Count > 0)
            {
                var cell = queue.Dequeue(); cells.Add(cell);
                foreach (var direction in directions) if (unassigned.Remove(cell + direction)) queue.Enqueue(cell + direction);
            }
            groups.Add(new ChoppingSystem.TreeGroup { id = $"tree-{start.x}-{start.y}-{start.z}", cells = cells.ToArray() });
        }
        chopping.trees = groups.ToArray();
        Debug.Log($"Authored {groups.Count} tree identities covering {groups.Sum(g => g.cells.Length)} tiles.");
    }
}
