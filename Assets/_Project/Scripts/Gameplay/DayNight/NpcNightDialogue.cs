using UnityEngine;
namespace DayNight
{
    public class NpcNightDialogue : MonoBehaviour
    {
        public NPC villager;
        public NpcDialogue day, night;
        void Update()
        {
            if (NPC.Active != villager) villager.dialogue = WorldClock.IsNight ? night : day;
        }
    }
}
