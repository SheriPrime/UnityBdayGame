using UnityEngine;

namespace DayNight
{
    [CreateAssetMenu(menuName="Wiss/Day and night")]
    public class DayNightSettings : ScriptableObject
    {
        [Min(1)] public float day = 270, dusk = 60, night = 150, dawn = 60;
        public float lampRadius = 2.5f, arrival = 1.5f, departure = 1.5f;
        [Range(0,14)] public int fireflies = 14;
        public Color daylight = Color.white;
        public Color sunset = Color.Lerp(new Color32(255,248,238,255), new Color32(229,107,127,255), .25f);
        public Color midnight = Color.Lerp(Color.white, new Color32(42,47,107,255), .55f);
        public Color brighter = Color.Lerp(Color.white, new Color32(42,47,107,255), .25f);
        public Color sunrise = Color.Lerp(new Color32(249,227,180,255), Color.white, .7f);
        public float sunsetPower = .9f, nightPower = .85f, brightPower = .95f, sunrisePower = .92f;
        public ClockMath Math => new ClockMath(day,dusk,night,dawn);
        public static DayNightSettings Load() => Resources.Load<DayNightSettings>("DayNightSettings");
        public void LightAt(float t, bool bright, out Color color, out float intensity)
        {
            var m = Math;
            var dark = bright ? brighter : midnight;
            float power = bright ? brightPower : nightPower;
            if (t < m.dusk) { color = daylight; intensity = 1; return; }
            if (t >= m.night && t < m.dawn) { color = dark; intensity = power; return; }
            bool rising = t >= m.dawn;
            float x = rising ? (t-m.dawn)/dawn : (m.night-t)/dusk;
            float f = ClockMath.Smooth(x < .5f ? x*2 : 2-2*x);
            color = Color.Lerp(x < .5f ? dark : daylight, rising ? sunrise : sunset, f);
            intensity = Mathf.Lerp(x < .5f ? power : 1, rising ? sunrisePower : sunsetPower, f);
        }
    }
}
