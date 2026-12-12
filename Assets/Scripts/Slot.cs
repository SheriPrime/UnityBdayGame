using TMPro;
using UnityEngine;

public class Slot : MonoBehaviour
{
    public GameObject currentItem;
    public InventoryController Owner { get; private set; }
    public int Index { get; private set; }
    private UnityEngine.UI.Image icon;
    private TMP_Text quantityText;
    public void Bind(InventoryController owner, int index) { Owner = owner; Index = index; }
    public void Render(InventorySaveData entry, Item definition)
    {
        if (icon == null)
        {
            if (currentItem != null) { currentItem.SetActive(false); Destroy(currentItem); }
            currentItem = new GameObject("ItemView", typeof(RectTransform), typeof(CanvasGroup), typeof(UnityEngine.UI.Image), typeof(ItemDragHandler));
            var rect = (RectTransform)currentItem.transform;
            rect.SetParent(transform, false);
            rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one;
            rect.offsetMin = new Vector2(5, 5); rect.offsetMax = new Vector2(-5, -5);
            icon = currentItem.GetComponent<UnityEngine.UI.Image>();
            icon.preserveAspect = true;
            currentItem.GetComponent<ItemDragHandler>().Bind(this);
            var label = new GameObject("Quantity", typeof(RectTransform), typeof(TextMeshProUGUI));
            var labelRect = (RectTransform)label.transform;
            labelRect.SetParent(rect, false);
            labelRect.anchorMin = Vector2.zero; labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = new Vector2(2, 2); labelRect.offsetMax = new Vector2(-2, -2);
            quantityText = label.GetComponent<TMP_Text>();
            quantityText.fontSize = 22;
            quantityText.alignment = TextAlignmentOptions.BottomRight;
            quantityText.raycastTarget = false;
            quantityText.color = new Color(0.2f, 0.12f, 0.08f);
            quantityText.fontStyle = FontStyles.Bold;
        }
        currentItem.SetActive(entry != null && definition != null);
        if (entry == null || definition == null) return;
        icon.sprite = definition.Icon;
        quantityText.text = entry.quantity > 1 ? entry.quantity.ToString() : "";
    }
}
