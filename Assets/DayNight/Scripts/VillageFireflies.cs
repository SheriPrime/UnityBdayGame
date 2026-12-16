using UnityEngine;

namespace DayNight
{
    public class VillageFireflies : MonoBehaviour
    {
        public SpriteRenderer[] pool;
        public Camera view;
        public void Tick(float factor)
        {
            float t = Time.time;
            for (int i=0; i<pool.Length; i++)
            {
                var fly = pool[i];
                float alpha = Mathf.Clamp01(factor * WorldClock.Settings.fireflies - i);
                fly.enabled = alpha > 0;
                if (!fly.enabled) continue;
                float x = Mathf.Sin(i*7.2f + .19f*t) * view.aspect * .9f;
                float y = Mathf.Cos(i*4.8f + .28f*t) * .76f;
                Vector3 pos = view.transform.position + new Vector3(x,y,0) * view.orthographicSize;
                pos.z = 0;
                fly.transform.position = pos;
                fly.color = new Color(1,1,1,alpha*(MilkMoon.MilkMoonSettings.ReduceGlow ? .65f : .63f+.22f*Mathf.Sin(i+t*2)));
            }
        }
    }
}
