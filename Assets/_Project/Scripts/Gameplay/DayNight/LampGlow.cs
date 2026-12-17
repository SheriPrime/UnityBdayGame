using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace DayNight
{
    public class LampGlow : MonoBehaviour
    {
        public Light2D lightSource;
        public SpriteRenderer bulb;
        public void Apply(float amount)
        {
            lightSource.enabled = amount > 0;
            lightSource.intensity = .9f * amount;
            bulb.color = new Color(1,1,1,amount);
        }
    }
}
