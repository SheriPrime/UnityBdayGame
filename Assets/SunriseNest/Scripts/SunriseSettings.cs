using System;
using UnityEngine;
using MilkMoon;
using M=MilkMoon.MilkMoonSettings;

namespace SunriseNest
{
    public static class SunriseSettings
    {
        public static bool Longer=>PlayerPrefs.GetInt("sn_long")==1;
        public static bool Slower=>PlayerPrefs.GetInt("sn_slow")==1;
        public static bool Guide=>PlayerPrefs.GetInt("sn_guide")==1;
        static void Toggle(string key,bool old){PlayerPrefs.SetInt(key,old?0:1);PlayerPrefs.Save();}
        public static void Show(ModalPanel panel,Action back)
        {
            panel.Show("MORNING SETTINGS","Round length and sun speed change next round.",8,back);
            void Volume(int row,string label,float value,Action<float> set)
            {
                void Change(float v){set(Mathf.Round(v*20)/20);Refresh();}
                panel.Row(row,label+"   "+Mathf.RoundToInt(value*100)+"%",()=>{},d=>Change(value+d*.05f),value,Change);
            }
            void Option(int i,string label,bool value,Action set)=>
                panel.Row(i,label+(value?"   ON":"   OFF"),()=>{set();Refresh();});
            void Refresh()
            {
                Option(0,"Reduce glow",M.ReduceGlow,()=>M.ReduceGlow=!M.ReduceGlow);
                Option(1,"Longer rounds",Longer,()=>Toggle("sn_long",Longer));
                Option(2,"Slower sun",Slower,()=>Toggle("sn_slow",Slower));
                Option(3,"Beam guide",Guide,()=>Toggle("sn_guide",Guide));
                Volume(4,"Music",M.Music,v=>M.Music=v);
                Volume(5,"Effects",M.Sfx,v=>M.Sfx=v);
                Volume(6,"Ambience",M.Ambience,v=>M.Ambience=v);
                panel.Row(7,"Back",back);
            }
            Refresh();
        }
    }
}
