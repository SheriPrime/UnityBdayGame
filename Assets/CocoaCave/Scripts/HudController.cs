using UnityEngine;
using TMPro;
using UnityEngine.UI;

namespace CocoaCave
{
    [System.Serializable]
    public class HudController
    {
        public TMP_Text percent, count, intro;
        public Image fill, vignette;
        int last = -1;
        public void Light(float value)
        {
            fill.fillAmount = value / 100;
            int rounded = Mathf.RoundToInt(value);
            if (last != rounded) percent.text = "LIGHT  " + rounded + "%";
            last = rounded;
            var c = vignette.color;
            c.a = Mathf.InverseLerp(15,0,value) * .16f;
            vignette.color = c;
        }
        public void Count(int n, int goal) => count.text = n + " / " + goal;
    }
}
