using UnityEngine;
using static CocoaCave.CocoaCaveSession;

namespace CocoaCave
{
    public class CaveGameManager : MonoBehaviour
    {
        public enum Phase { Entering, Exploring, Complete }
        public Phase State { get; private set; }
        public Transform cat, view;
        public Door exit;
        public PlayerLight lantern;
        public DarkPatch[] patches;
        public GlowMushroom[] mushrooms;
        public FireflyMote[] motes;
        public Sprite[] moteFrames;
        public CocoaPod[] pods;
        public HintAudio sound;
        public HudController hud;
        public MilkMoon.SparklePool sparks;
        public SpriteRenderer[] spores;
        public readonly LightMeter Meter = new LightMeter();
        CocoaPodTracker tracker;
        float entered, lastFind, nudgeUntil;

        void Start()
        {
#if UNITY_EDITOR
            // Direct scene previews use the editor's isolated save.
            if (Data.quest == ForagerCocoaQuest.NotStarted) Data.quest = ForagerCocoaQuest.Active;
#endif
            entered = lastFind = Time.time;
            tracker = new CocoaPodTracker();
            exit.sceneToLoad = Data.returnScene;
            for (int i=0; i<pods.Length; i++) pods[i].Init(Data.quest != ForagerCocoaQuest.Active || (Data.pods & (1<<i)) != 0);
            for (int i=0; i<motes.Length; i++) motes[i].mote.enabled = (Data.motes & (1<<i)) == 0;
            hud.Count(Data.Count,Goal);
            hud.Light(Meter.Value);
            tracker.OnPodCollected += hud.Count;
            Meter.OnLightChanged += hud.Light;
            Meter.OnLowLight += low => { if (low) sound.effects.PlayOneShot(sound.low,.34f); };
        }

        void Update()
        {
            float dt = Time.deltaTime, t = Time.time;
            Vector2 point = cat.position;
            hud.intro.alpha = Mathf.Clamp01(6 - (t - entered));
            sparks.Tick(dt);
            for (int i=0; i<spores.Length; i++)
            {
                float a = t * .36f + i * 2.4f;
                spores[i].transform.localPosition = new Vector3(Mathf.Sin(a),Mathf.Cos(a*.7f),0) * .65f;
                spores[i].color = new Color(1,1,1,.28f + .18f * Mathf.Sin(a));
            }
            if (GameplayState.WorldInputBlocked) return;
            State = Data.Count == Goal ? Phase.Complete : Phase.Exploring;
            bool dark = false, charging = false;
            foreach (var patch in patches) dark |= patch.Tick(point,t);
            foreach (var cap in mushrooms) charging |= cap.Tick(point,t);
            Meter.Tick(dt,dark,charging);
            for (int i=0; i<motes.Length; i++)
                if (motes[i].Tick(point,i,moteFrames))
                {
                    Meter.Add(15);
                    sparks.Burst(motes[i].mote.transform.position,6);
                    sound.effects.PlayOneShot(sound.pickup,.16f);
                }
            lantern.Tick(Meter.Value,dark,dt);
            float first = float.MaxValue, second = float.MaxValue;
            int nearest = -1;
            for (int i=0; i<pods.Length; i++)
            {
                var pod = pods[i];
                if (pod.Taken) continue;
                float d = Vector2.Distance(point,pod.shell.transform.position);
                if (d <= Mathf.Min(.68f,lantern.Radius) && tracker.Collect(i))
                {
                    lastFind = t;
                    nudgeUntil = 0;
                    pod.Init(true);
                    sparks.Burst(pod.shell.transform.position,10);
                    sound.effects.PlayOneShot(sound.pickup,.42f);
                    if (Data.Count == Goal)
                    {
                        State = Phase.Complete;
                        sound.effects.PlayOneShot(sound.finish,.32f);
                        lantern.Flare();
                    }
                    continue;
                }
                if (d < first) { second = first; first = d; nearest = i; }
                else if (d < second) second = d;
                pod.Show(d,lantern.Radius,false);
            }
            if (nearest >= 0 && Data.nudge && first <= lantern.Radius)
            {
                if (t-lastFind >= 45) { nudgeUntil = t + 2; lastFind = t; }
                if (t < nudgeUntil) pods[nearest].Show(first,lantern.Radius,true);
            }
            sound.Mix(first,second,charging,dt);
        }

        void LateUpdate()
        {
            var p = cat.position;
            view.position = new Vector3(Mathf.Round(p.x*16)/16,Mathf.Round(p.y*16)/16,-10);
        }
    }
}
