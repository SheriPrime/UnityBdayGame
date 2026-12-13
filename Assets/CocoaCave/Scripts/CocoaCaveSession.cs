using System;
using UnityEngine;

namespace CocoaCave
{
    public enum ForagerCocoaQuest { NotStarted, Active, Complete }

    [Serializable]
    public class CocoaSaveData
    {
        public ForagerCocoaQuest quest;
        public int pods, motes, pending, visits;
        public bool hesitated, singleVisit, warmerHints, nudge;
        public string returnScene = "EnterLobby";
        public int Count { get { int n = 0; for (int bits = pods & 1023; bits != 0; bits &= bits - 1) n++; return n; } }
    }

    public static class CocoaCaveSession
    {
        public const int Pod = 6, Chocolate = 7, Goal = 10;
        public static CocoaSaveData Data => GameSession.Data.cocoaCave ??= new CocoaSaveData();
        // LevelLoader captures the village position and confiner before travel.
        public static void Enter(LevelLoader loader)
        {
            Data.returnScene = loader.gameObject.scene.name;
            Data.visits++;
            MilkMoon.MilkMoonRewards.SyncInventory(UnityEngine.Object.FindAnyObjectByType<InventoryController>());
            loader.LoadScene("CocoaCave");
        }

        public static void StowPending(InventoryController bag)
        {
            if (Data.pending <= 0 || !bag.AddItem(Pod, Data.pending)) return;
            Data.pending = 0;
            MilkMoon.MilkMoonRewards.SyncInventory(bag);
            GameSession.Save();
        }

        public static bool Trade(InventoryController bag, bool raw)
        {
            if (Data.quest != ForagerCocoaQuest.Active || Data.Count != Goal) return false;
            var model = new InventoryModel(bag.slotCount);
            model.Restore(bag.GetInventoryItems(), MilkMoon.MilkMoonAssets.Load().StackLimit);
            if (!model.TryRemoveItem(Pod, Goal) || !model.TryAdd(raw ? Pod : Chocolate, 2, 99)) return false;
            bag.SetInventoryItems(model.Snapshot());
            Data.quest = ForagerCocoaQuest.Complete;
            SaveController.SaveBeforeTravel();
            return true;
        }
    }

    public sealed class CocoaPodTracker
    {
        public event Action<int,int> OnPodCollected;
        readonly MilkMoon.MilkMoonAssets catalog = MilkMoon.MilkMoonAssets.Load();
        public bool Collect(int index)
        {
            var data = CocoaCaveSession.Data;
            if (data.quest != ForagerCocoaQuest.Active || (data.pods & (1 << index)) != 0) return false;
            var bag = new InventoryModel(MilkMoon.MilkMoonRewards.Data.inventoryCapacity);
            bag.Restore(GameSession.Data.inventoryItems, catalog.StackLimit);
            if (bag.TryAdd(CocoaCaveSession.Pod, 1, 99)) GameSession.Data.inventoryItems = bag.Snapshot();
            else data.pending++;
            data.pods |= 1 << index;
            if (data.Count == CocoaCaveSession.Goal) data.singleVisit = data.visits == 1;
            GameSession.Save();
            OnPodCollected?.Invoke(data.Count, CocoaCaveSession.Goal);
            return true;
        }
    }
}
