using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DayNight
{
    public static class WorldClock
    {
        static DayNightSettings settings;
        public static DayNightSettings Settings => settings ? settings : settings = DayNightSettings.Load();
        public static WorldClockSave Data => GameSession.Data.worldClock;
        public static Phase Current => Settings.Math.At(Data.cycleSeconds);
        public static bool IsNight => Current == Phase.Night;
        public static bool Used => Data.lastMoonNight == Data.day;
        public static event Action<Phase> OnPhaseChanged;
        public static event Action<int> OnDayChanged;
        public static bool Brighter
        {
            get => PlayerPrefs.GetInt("wiss_brighter_nights",0) != 0;
            set { PlayerPrefs.SetInt("wiss_brighter_nights", value ? 1 : 0); PlayerPrefs.Save(); }
        }
#if UNITY_EDITOR
        public static float Speed = 1;
#endif
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset()
        {
            settings = null;
            OnPhaseChanged = null;
            OnDayChanged = null;
#if UNITY_EDITOR
            Speed = 1;
#endif
        }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Install()
        {
            var host = new GameObject("Village clock") { hideFlags = HideFlags.HideInHierarchy };
            UnityEngine.Object.DontDestroyOnLoad(host);
            host.AddComponent<ClockTicker>();
        }
        public static bool CanTick(string scene) => (scene == "EnterLobby" || scene == "home") &&
            Data.started && Time.timeScale > 0 && !GameplayState.WorldInputBlocked;
        public static void MarkCowFed() => Data.lastMoonNight = Data.day;
        public static void SetPhase(Phase target)
        {
            var old = Current;
            int day = Data.day;
            Settings.Math.Jump(Data,target);
            Notify(old,day);
        }
        internal static void Tick(float dt)
        {
            var old = Current;
            int day = Data.day;
            Settings.Math.Advance(Data,dt);
            Notify(old,day);
        }
        static void Notify(Phase old, int day)
        {
            if (day != Data.day) OnDayChanged?.Invoke(Data.day);
            if (old != Current) OnPhaseChanged?.Invoke(Current);
        }
    }

}
