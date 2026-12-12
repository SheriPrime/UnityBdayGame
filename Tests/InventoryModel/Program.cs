using System;
using System.Collections.Generic;

static class Program
{
    static int checks;
    static void Check(bool condition, string message)
    {
        if (!condition) throw new Exception(message);
        checks++;
    }
    static void Main()
    {
        var inventory = new InventoryModel(2);
        Check(inventory.TryAdd(3, 4, 3), "Adding across stacks failed");
        Check(inventory.Get(0).quantity == 3 && inventory.Get(1).quantity == 1, "Wrong stack distribution");
        Check(!inventory.TryAdd(4, 1, 3), "Full inventory accepted a different item");
        Check(!inventory.TryAdd(3, 3, 3) && inventory.Get(1).quantity == 1, "Failed add partially mutated inventory");
        Check(inventory.Swap(0, 1) && inventory.Get(0).quantity == 1, "Swap failed");
        var save = inventory.Snapshot();
        Check(inventory.TryRemove(0, 1) && inventory.Get(0) == null, "Remove failed");
        Check(save[0].quantity == 1, "Snapshot changed after inventory mutation");
        inventory.Restore(save, _ => 3);
        inventory.Restore(save, _ => 3);
        Check(inventory.Get(0).quantity == 1 && inventory.Get(1).quantity == 3, "Repeated reload lost items");
        inventory.Restore(new List<InventorySaveData> {
            new InventorySaveData { itemID = 3, slotIndex = -1 },
            new InventorySaveData { itemID = 99, slotIndex = 0 },
            new InventorySaveData { itemID = 3, slotIndex = 0, quantity = 2 },
            new InventorySaveData { itemID = 4, slotIndex = 0 },
            new InventorySaveData { itemID = 3, slotIndex = 1, quantity = 4 }
        }, id => id == 99 ? 0 : 3);
        Check(inventory.Snapshot().Count == 1 && inventory.Get(0).itemID == 3, "Invalid or duplicate save entries accepted");
        Check(!inventory.TryAdd(3, int.MaxValue, 3), "Overflowing add accepted");
        Check(!inventory.TryAdd(3, -1, 3), "Negative quantity accepted");
        Check(!inventory.TryRemove(-1, 1), "Invalid removal accepted");
        Check(!inventory.Swap(-1, 0), "Invalid swap accepted");
        Check(new InventoryModel(0).TryAdd(1, 1, 1) == false, "Zero-capacity inventory accepted item");
        // Catalog order has no bearing on the identity stored in a slot.
        var reorderedCatalog = new Dictionary<int, int> { { 4, 99 }, { 3, 99 } };
        inventory.Restore(save, id => reorderedCatalog.TryGetValue(id, out int max) ? max : 0);
        Check(inventory.Get(0).itemID == 3 && inventory.Get(1).itemID == 3, "Reordered catalog changed item identity");
        Console.WriteLine($"PASS: {checks} inventory regression checks.");
    }
}
