using UnityEngine;
namespace MilkMoon
{
    public class CowInteractable:MonoBehaviour,IInteractable
    {
        public MilkMoonAssets assets;
        public ModalPanel panel;
        public Transform returnAnchor;
        public LevelLoader loader;
        InventoryController inventory;
        int fed=1;
        public string GetInteractPrompt()=>DayNight.WorldClock.Used ? "E  She is dreaming" : "E  A little lullaby";
        public void Interact()
        {
            if (!isActiveAndEnabled || !DayNight.WorldClock.IsNight || GameplayState.WorldInputBlocked) return;
            if (DayNight.WorldClock.Used)
            {
                panel.Show("SWEET DREAMS", "She is fast asleep. Come back tomorrow night.", 1, panel.Close, true);
                panel.Row(0, "Back", panel.Close);
                return;
            }
            inventory=FindAnyObjectByType<InventoryController>();MilkMoonRewards.SyncInventory(inventory);fed=1;ShowFeed();
        }
        void ShowFeed()
        {
            int count=inventory!=null?inventory.Model.Count(assets.wheatId):0;
            if(count==0)
            {panel.Show("A HUNGRY FRIEND","She is hungry. Bring some ripe wheat.",1,panel.Close,true);panel.Row(0,"Back",panel.Close);return;}
            fed=Mathf.Clamp(fed,1,Mathf.Min(3,count));
            panel.Show("A LITTLE LULLABY","She seems restless. Feed her ripe wheat?",4,panel.Close,true);
            panel.Row(0,"Wheat   <  "+fed+"  >",()=>Change(1),Change);
            panel.Row(1,"Feed and sing",Feed);panel.Row(2,"Settings",()=>panel.Settings(ShowFeed));panel.Row(3,"Back",panel.Close);panel.Select(1);
        }
        void Change(int delta)
        {fed=Mathf.Clamp(fed+delta,1,Mathf.Min(3,inventory.Model.Count(assets.wheatId)));panel.Label(0,"Wheat   <  "+fed+"  >");}
        public void Feed()
        {
            if (!isActiveAndEnabled || GameplayState.Transitioning || !DayNight.WorldClock.IsNight || DayNight.WorldClock.Used) return;
            int previousNight = DayNight.WorldClock.Data.lastMoonNight;
            string error=assets.song.Validate();
            if(error!=null||loader==null||!Application.CanStreamedLevelBeLoaded("MilkMoon"))
            {panel.Show("A LITTLE REST","Her meadow is not ready just yet. You keep your wheat.",1,panel.Close);panel.Row(0,"Back",panel.Close);Debug.LogWarning(error??"Milk Moon scene or fade loader is unavailable.");return;}
            MilkMoonSession.Preview=false;
            var run=MilkMoonRewards.Begin(fed,gameObject.scene.name,returnAnchor.position,assets,inventory);
            if(run==null){ShowFeed();return;}
            panel.Close();loader.LoadScene("MilkMoon");
            if(!GameplayState.Transitioning){DayNight.WorldClock.Data.lastMoonNight=previousNight;MilkMoonRewards.RefundRejected(run,assets);MilkMoonRewards.Deliver(inventory,assets);}
        }
    }
}
