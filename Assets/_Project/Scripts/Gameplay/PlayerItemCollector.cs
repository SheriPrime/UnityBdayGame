using UnityEngine;

public class PlayerItemCollector : MonoBehaviour
{
    private InventoryController inventory;
    void Start() => inventory = FindAnyObjectByType<InventoryController>();
    void OnTriggerEnter2D(Collider2D other)
    {
        if (inventory == null || !other.CompareTag("Item") || !other.gameObject.activeInHierarchy) return;
        if (!other.TryGetComponent<Item>(out var item) || !inventory.AddItem(item.itemID, item.quantity)) return;
        item.pickup();
        other.gameObject.SetActive(false); // Prevent a second collider collecting it in the same frame.
        Destroy(other.gameObject);
    }
}
