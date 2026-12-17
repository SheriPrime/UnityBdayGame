using UnityEngine;

public class Item : MonoBehaviour
{
    [Min(1)] public int itemID;
    public string itemName;
    [Min(1)] public int maxStack = 99;
    [Min(1)] public int quantity = 1;
    public Sprite Icon
    {
        get
        {
            var image = GetComponent<UnityEngine.UI.Image>();
            return image != null && image.sprite != null ? image.sprite : GetComponent<SpriteRenderer>()?.sprite;
        }
    }
    public virtual void pickup()
    {
        if (ItemPickupUIController.instance != null)
            ItemPickupUIController.instance.ShowPopup(quantity > 1 ? $"{itemName} x{quantity}" : itemName, Icon);
    }
}
