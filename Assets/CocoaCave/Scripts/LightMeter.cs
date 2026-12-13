using System;
using UnityEngine;

namespace CocoaCave
{
    public sealed class LightMeter
    {
        public float Value { get; private set; } = 100;
        public event Action<float> OnLightChanged;
        public event Action<bool> OnLowLight;
        public void Tick(float dt, bool shadow, bool mushroom) =>
            Add(dt * (-1f/3 - (shadow ? 4 : 0) + (mushroom ? 3 : 0)));
        public void Add(float amount)
        {
            bool low = Value < 25;
            Value = Mathf.Clamp(Value + amount, 0, 100);
            if (low != (Value < 25)) OnLowLight?.Invoke(!low);
            OnLightChanged?.Invoke(Value);
        }
    }

    [Serializable]
    public class PlayerLight
    {
        public SpriteRenderer glow;
        public float Radius { get; private set; } = 2.4f;
        float pinch, flare;
        public void Flare() => flare = 1;
        public void Tick(float value, bool dark, float dt)
        {
            pinch = Mathf.MoveTowards(pinch, dark ? 1 : 0, dt);
            flare = Mathf.Max(0, flare - dt);
            Radius = Mathf.Max(.9f, Mathf.Lerp(.9f,2.4f,value/100) * (1 - .4f * Mathf.SmoothStep(0,1,pinch)));
            glow.transform.localScale = Vector3.one * (Radius / 4);
            glow.color = new Color(1,1,1,.18f + value * .004f + .4f * flare);
        }
    }
}
