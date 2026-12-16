using MilkMoon;
using UnityEngine;

namespace DayNight
{
    public sealed class NightCow : MonoBehaviour
    {
        public enum State { Away, Arriving, Awake, Asleep, Leaving }
        public State Presence { get; private set; }
        public SpriteRenderer art;
        public Sprite awakePose;
        public Sprite[] sleep;
        public BoxCollider2D area;
        public CapsuleCollider2D solid;
        public CowInteractable cow;
        public SparklePool stars;
        public AudioSource hum, chime;
        float elapsed, alpha;

        void OnEnable()
        {
            WorldClock.OnPhaseChanged += Change;
            SaveController.Restored += Restore;
            Refresh();
        }
        void OnDisable()
        {
            WorldClock.OnPhaseChanged -= Change;
            SaveController.Restored -= Restore;
        }
        void Restore(SaveController saver) { if (saver.gameObject.scene == gameObject.scene) Refresh(); }
        public void Refresh()
        {
            Presence = !WorldClock.IsNight ? State.Away : WorldClock.Used ? State.Asleep : State.Awake;
            solid.enabled = area.enabled = cow.enabled = WorldClock.IsNight;
            art.sprite = Presence == State.Asleep ? sleep[0] : awakePose;
            Fade(WorldClock.IsNight ? 1 : 0);
        }
        void Fade(float value)
        {
            alpha = value;
            art.enabled = value > 0;
            art.color = new Color(1,1,1,value);
            hum.volume = .16f * value * MilkMoonSettings.Ambience;
            if (value > 0 && !hum.isPlaying) hum.Play();
            if (value == 0) hum.Stop();
        }
        void Change(Phase phase)
        {
            bool arriving = phase == Phase.Night;
            if (!arriving && (phase != Phase.Dawn || Presence == State.Away)) { Refresh(); return; }
            elapsed = 0;
            solid.enabled = area.enabled = cow.enabled = false;
            Presence = arriving ? State.Arriving : State.Leaving;
            if (arriving) { art.sprite = awakePose; Fade(0); }
            if (Camera.main && Vector2.Distance(Camera.main.transform.position, transform.position) < 9)
            {
                stars.Burst(art.bounds.center, arriving ? 16 : 8);
                if (arriving) { chime.volume = .45f * MilkMoonSettings.Sfx; chime.Play(); }
            }
        }
        void Update()
        {
            if (GameplayState.WorldInputBlocked) return;
            float dt = Time.deltaTime;
            stars.Tick(dt);
            elapsed += dt;
            if (Presence == State.Arriving || Presence == State.Leaving)
            {
                bool entering = Presence == State.Arriving;
                float t = elapsed / (entering ? WorldClock.Settings.arrival : WorldClock.Settings.departure);
                Fade(ClockMath.Smooth(entering ? t : 1-t));
                if (t >= 1) Refresh();
            }
            if (Presence == State.Asleep) art.sprite = sleep[(int)(elapsed / 1.6f) % 2];
            hum.volume = .16f * alpha * MilkMoonSettings.Ambience;
        }
    }
}
