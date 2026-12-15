using UnityEngine;

namespace Honeywick
{
    public sealed class MarketCounter : MonoBehaviour, IInteractable
    {
        public MilkMoon.ModalPanel panel;
        public bool bakery;
        InventoryController bag;
        const int Wheat=4, Egg=1;
        public string GetInteractPrompt()=>bakery?"E  Baker's counter":"E  Farm stall";
        public void Interact()
        {
            if(GameplayState.WorldInputBlocked)return;
            bag=FindAnyObjectByType<InventoryController>();
            if(bag)Show(bakery?"Bram needs wheat for tomorrow's loaves.":"Fresh eggs from the hillside coop.");
        }
        void Show(string message)
        {
            panel.Show(bakery?"BAKER'S COUNTER":"FARM STALL",message+"\n"+GameSession.Coins+" coins   /   "+bag.Model.Count(Wheat)+" wheat",2,panel.Close);
            panel.Row(0,bakery?"Sell 1 wheat for 2 coins":"Buy 1 egg for 2 coins",Trade);
            panel.Row(1,"Leave",panel.Close);
        }
        void Trade()
        {
            if(bakery)
            {
                if(GameSession.Coins>int.MaxValue-2){Show("Your coin purse is full.");return;}
                if(!bag.TryRemoveItem(Wheat,1)){Show("Bring ripe wheat from the garden.");return;}
                GameSession.AddCoins(2);
            }
            else
            {
                if(GameSession.Coins<2){Show("You need two coins for an egg.");return;}
                if(!bag.AddItem(Egg,1)){Show("Make room in your bag first.");return;}
                GameSession.TrySpendCoins(2);
            }
            var saver=FindAnyObjectByType<SaveController>();
            if(saver)saver.Capture();
            Show(!GameSession.Save()?"Trade complete. Saving is unavailable.":bakery?"Thank you! Two coins for the wheat.":"One fresh egg for your basket.");
        }
    }
}
