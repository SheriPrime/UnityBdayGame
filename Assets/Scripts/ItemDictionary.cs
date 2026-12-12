using System.Collections.Generic;
using UnityEngine;

public class ItemDictionary : MonoBehaviour
{
    public List<Item> itemPrefabs = new List<Item>();
    private readonly Dictionary<int, Item> items = new Dictionary<int, Item>();
    void Awake() => Rebuild();
    public void Rebuild()
    {
        items.Clear();
        foreach (var item in itemPrefabs)
        {
            if (item == null || item.itemID <= 0) { Debug.LogError("Item catalog contains a missing item or invalid ID.", this); continue; }
            if (!items.TryAdd(item.itemID, item)) Debug.LogError($"Duplicate item ID {item.itemID}.", this);
        }
    }
    public Item GetItem(int id) { items.TryGetValue(id, out var item); return item; }
    public GameObject GetItemPrefab(int id) => GetItem(id)?.gameObject;
}
