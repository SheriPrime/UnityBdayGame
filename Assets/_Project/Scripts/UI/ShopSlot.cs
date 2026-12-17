using TMPro;
using UnityEngine;

public class ShopSlot : MonoBehaviour
{
    public GameObject currentItem;
    [Min(0)] public int itemPrice;
    public TMP_Text priceText;
    public bool isShopSlot = true;
    public InventoryController inventory;
    void Awake()
    {
        if (priceText == null) priceText = transform.Find("priceText")?.GetComponent<TMP_Text>();
        if (inventory == null) inventory = FindAnyObjectByType<InventoryController>();
        updatePriceDisplay();
        var button = GetComponent<UnityEngine.UI.Button>();
        if (button != null) button.onClick.AddListener(Buy);
    }
    public void updatePriceDisplay() { if (priceText != null) priceText.text = Mathf.Max(0, itemPrice).ToString(); }
    public void Buy()
    {
        var item = currentItem != null ? currentItem.GetComponent<Item>() : null;
        if (!isShopSlot || GameplayState.Transitioning || item == null || inventory == null || itemPrice < 0 || GameSession.Coins < itemPrice) return;
        if (inventory.AddItem(item.itemID, item.quantity)) GameSession.TrySpendCoins(itemPrice);
    }
}
