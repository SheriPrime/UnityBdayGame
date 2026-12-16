using System;

namespace DayNight
{
    public enum Phase { Day, Dusk, Night, Dawn }

    [Serializable]
    public class WorldClockSave
    {
        public bool started, cowHintShown;
        public int day, lastMoonNight = -1;
        public float cycleSeconds = 20;

        public static WorldClockSave Migrate(int version, WorldClockSave saved, bool openingSeen)
        {
            if (version < 4 || saved == null) return new WorldClockSave { started = true };
            saved.started |= openingSeen;
            return saved;
        }
    }

    public readonly struct ClockMath
    {
        public readonly float dusk, night, dawn, length;
        public ClockMath(float daySeconds, float duskSeconds, float nightSeconds, float dawnSeconds)
        {
            dusk = daySeconds;
            night = dusk + duskSeconds;
            dawn = night + nightSeconds;
            length = dawn + dawnSeconds;
        }
        public Phase At(float t) => t < dusk ? Phase.Day : t < night ? Phase.Dusk : t < dawn ? Phase.Night : Phase.Dawn;
        public float Start(Phase p) => p == Phase.Day ? 0 : p == Phase.Dusk ? dusk : p == Phase.Night ? night : dawn;
        public float Next(float t) => t < dusk ? dusk : t < night ? night : t < dawn ? dawn : length;
        public static float Smooth(float x)
        {
            x = Math.Max(0, Math.Min(1, x));
            return x * x * (3 - 2 * x);
        }
        public float NightFactor(float t) => t < night ? Smooth((t-dusk)/(night-dusk)) : Smooth((length-t)/(length-dawn));
        public float Lamps(float t) => t < night ? Smooth(2*(t-dusk)/(night-dusk)-1) : Smooth(1-2*(t-dawn)/(length-dawn));
        public void Jump(WorldClockSave clock, Phase target)
        {
            if (target < At(clock.cycleSeconds)) clock.day++;
            clock.cycleSeconds = Start(target);
        }
        public void Advance(WorldClockSave clock, float delta)
        {
            double total = (double)clock.cycleSeconds + delta;
            clock.day += (int)(total / length);
            clock.cycleSeconds = (float)(total % length);
            if (clock.cycleSeconds >= length) { clock.cycleSeconds = 0; clock.day++; }
        }
    }
}
