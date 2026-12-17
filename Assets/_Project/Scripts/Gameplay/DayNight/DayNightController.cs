using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace DayNight
{
    [DefaultExecutionOrder(-90)]
    public class DayNightController : MonoBehaviour
    {
        public Light2D sky;
        public LampGlow[] lamps;
        public SpriteRenderer[] windows;
        public Sprite[] panes;
        public VillageFireflies flies;
        public AudioSource birds, crickets;
        float mix;
        float Target => WorldClock.Current == Phase.Night || WorldClock.Current == Phase.Dusk ? 1 : 0;
        void Awake()
        {
            mix = Target;
            Apply();
            birds.Play();
            crickets.Play();
        }
        void OnEnable()
        {
            WorldClock.OnPhaseChanged += Change;
            SaveController.Restored += Restore;
        }
        void OnDisable()
        {
            WorldClock.OnPhaseChanged -= Change;
            SaveController.Restored -= Restore;
        }
        void Restore(SaveController s) { mix = Target; Apply(); }
        void Change(Phase p)
        {
            if (p != Phase.Night || WorldClock.Data.cowHintShown || !ItemPickupUIController.instance) return;
            ItemPickupUIController.instance.ShowPopup("A soft moo drifts over the western meadow.", null);
            WorldClock.Data.cowHintShown = true;
            SaveController.SaveBeforeTravel();
        }
        void LateUpdate()
        {
            mix = Mathf.MoveTowards(mix, Target, Time.deltaTime/3);
            Apply();
        }
        public void Apply()
        {
            float t = WorldClock.Data.cycleSeconds;
            var cfg = WorldClock.Settings;
            cfg.LightAt(t,WorldClock.Brighter,out var color,out float power);
            sky.color = color;
            sky.intensity = power;
            float warm = cfg.Math.Lamps(t);
            foreach (var lamp in lamps) lamp.Apply(warm);
            for (int i=0;i<windows.Length;i++)
            {
                windows[i].color = new Color(1,1,1,warm);
                windows[i].sprite = panes[MilkMoon.MilkMoonSettings.ReduceGlow ? 0 : ((int)(Time.time*.7f)+i)%3];
            }
            flies.Tick(cfg.Math.NightFactor(t));
            float level = MilkMoon.MilkMoonSettings.Ambience * .52f;
            birds.volume = level * (1-mix);
            crickets.volume = level * mix;
        }
    }
}
