using System;
using System.Collections.Generic;

// Inventory data is independent of its Canvas views.
public sealed class InventoryModel
{
    private readonly InventorySaveData[] slots;
    public int Capacity => slots.Length;
    public InventoryModel(int capacity) { slots = new InventorySaveData[Math.Max(0, capacity)]; }
    public InventorySaveData Get(int index) => index >= 0 && index < Capacity ? slots[index] : null;

    public bool TryAdd(int itemId, int quantity, int stackLimit)
    {
        if (itemId <= 0 || quantity <= 0 || stackLimit <= 0) return false;
        long available = 0;
        foreach (var slot in slots)
            available += slot == null ? stackLimit : slot.itemID == itemId ? Math.Max(0, stackLimit - slot.quantity) : 0;
        if (available < quantity) return false;
        // Fill existing stacks first. Capacity is checked before changing anything.
        for (int pass = 0; pass < 2; pass++)
        for (int i = 0; i < Capacity && quantity > 0; i++)
        {
            var slot = slots[i];
            if (pass == 0 && (slot == null || slot.itemID != itemId)) continue;
            if (pass == 1 && slot != null) continue;
            if (slot == null) slot = slots[i] = new InventorySaveData { itemID = itemId, slotIndex = i, quantity = 0 };
            int count = Math.Min(quantity, Math.Max(0, stackLimit - slot.quantity));
            slot.quantity += count;
            quantity -= count;
        }
        return true;
    }

    public int Count(int itemId)
    {
        int result = 0;
        foreach (var slot in slots) if (slot != null && slot.itemID == itemId) result += slot.quantity;
        return result;
    }
    public bool TryRemoveItem(int itemId, int quantity)
    {
        if (quantity <= 0 || Count(itemId) < quantity) return false;
        for (int i = 0; i < Capacity && quantity > 0; i++)
        {
            var slot = slots[i];
            if (slot == null || slot.itemID != itemId) continue;
            int take = Math.Min(quantity, slot.quantity);
            TryRemove(i, take); quantity -= take;
        }
        return true;
    }

    public bool TryRemove(int index, int quantity)
    {
        var slot = Get(index);
        if (slot == null || quantity <= 0 || slot.quantity < quantity) return false;
        slot.quantity -= quantity;
        if (slot.quantity == 0) slots[index] = null;
        return true;
    }

    public bool Swap(int from, int to)
    {
        if (from < 0 || to < 0 || from >= Capacity || to >= Capacity) return false;
        (slots[from], slots[to]) = (slots[to], slots[from]);
        if (slots[from] != null) slots[from].slotIndex = from;
        if (slots[to] != null) slots[to].slotIndex = to;
        return true;
    }

    public List<InventorySaveData> Snapshot()
    {
        var result = new List<InventorySaveData>();
        foreach (var slot in slots)
            if (slot != null) result.Add(new InventorySaveData { itemID = slot.itemID, quantity = slot.quantity, slotIndex = slot.slotIndex });
        return result;
    }

    public void Restore(IEnumerable<InventorySaveData> saved, Func<int, int> stackLimit)
    {
        Array.Clear(slots, 0, slots.Length);
        if (saved == null) return;
        foreach (var item in saved)
        {
            if (item == null || item.slotIndex < 0 || item.slotIndex >= Capacity || slots[item.slotIndex] != null) continue;
            int limit = stackLimit(item.itemID);
            if (limit <= 0 || item.quantity <= 0 || item.quantity > limit) continue;
            slots[item.slotIndex] = new InventorySaveData { itemID = item.itemID, slotIndex = item.slotIndex, quantity = item.quantity };
        }
    }
}
