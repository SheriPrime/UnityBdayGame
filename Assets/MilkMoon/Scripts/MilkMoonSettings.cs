using UnityEngine;
namespace MilkMoon
{
    public static class MilkMoonSettings
    {
        public static bool ReduceGlow {get=>PlayerPrefs.GetInt("mm_reduce_glow",0)!=0;set=>Set("mm_reduce_glow",value?1:0);}
        public static bool Relaxed {get=>PlayerPrefs.GetInt("mm_relaxed_timing",0)!=0;set=>Set("mm_relaxed_timing",value?1:0);}
        public static bool TapOnly {get=>PlayerPrefs.GetInt("mm_tap_only",0)!=0;set=>Set("mm_tap_only",value?1:0);}
        public static float Music {get=>Read("mm_music_volume",.7f);set=>Set("mm_music_volume",Mathf.Clamp01(value));}
        public static float Sfx {get=>Read("mm_sfx_volume",.7f);set=>Set("mm_sfx_volume",Mathf.Clamp01(value));}
        public static float Ambience {get=>Read("mm_ambience_volume",.5f);set=>Set("mm_ambience_volume",Mathf.Clamp01(value));}
        public static float Offset {get {float v=PlayerPrefs.GetFloat("mm_offset_ms",0);return float.IsFinite(v)?Mathf.Clamp(v,-150,150):0;} }
        static float Read(string key,float fallback) {float v=PlayerPrefs.GetFloat(key,fallback);return float.IsFinite(v)?Mathf.Clamp01(v):fallback;}
        static void Set(string key,int v) {PlayerPrefs.SetInt(key,v);PlayerPrefs.Save();}
        static void Set(string key,float v) {PlayerPrefs.SetFloat(key,v);PlayerPrefs.Save();}
    }
}
