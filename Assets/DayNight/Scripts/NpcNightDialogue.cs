using UnityEngine;
namespace DayNight
{
    public class NpcNightDialogue : MonoBehaviour
    {
        public NPC villager;
        public npcDialogue day, night;
        void Update()
        {
            if (NPC.Active != villager) villager.dialogue = WorldClock.IsNight ? night : day;
        }
    }
}
