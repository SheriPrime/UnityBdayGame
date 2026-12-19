using UnityEngine;

namespace SunriseNest
{
    public sealed class Mirror : MonoBehaviour,IInteractable
    {
        public SunriseNestGameManager game;
        public int index;
        [Range(0,23)] public int startStep;
        public SpriteRenderer plate,outline;
        public string GetInteractPrompt()=>"E  Turn mirror";
        public void Interact()=>game.Turn(this,-1);
    }
}
